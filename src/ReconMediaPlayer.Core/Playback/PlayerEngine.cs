using System.Runtime.InteropServices;
using LibVLCSharp.Shared;

namespace ReconMediaPlayer.Core.Playback;

public enum PlayerState
{
    Stopped,
    Opening,
    Playing,
    Paused,
    Ended,
    Failed
}

/// <summary>
/// Plays one local file at a time. Events arrive on engine threads: a handler must move to
/// another thread before calling back into the player. Late messages can arrive after
/// <see cref="Dispose"/>, so everything is safe to call then: the native player is gone, and
/// touching it would crash the app.
/// </summary>
public sealed class PlayerEngine : IDisposable
{
    public const double MinSpeed = 0.5;
    public const double MaxSpeed = 2.0;

    private readonly LibVLC _vlc;
    private readonly MediaPlayer _player;
    private Media? _media;
    private int _volume = 80;
    private bool _muted;
    private double _speed = 1.0;
    private volatile bool _disposed;
    private readonly object _shutdown = new();

    public VideoFrames Video { get; } = new();

    public event Action? StateChanged;
    public event Action? TimeChanged;

    /// <param name="extraOptions">Engine switches, for the tests (for example no sound card).</param>
    public PlayerEngine(params string[] extraOptions)
    {
        Initialise();
        _vlc = new LibVLC(["--quiet", "--no-video-title-show", "--no-metadata-network-access", .. extraOptions]);
        _player = new MediaPlayer(_vlc);
        _player.SetVideoFormatCallbacks(SetFormat, CleanUpFormat);
        _player.SetVideoCallbacks(LockFrame, UnlockFrame, DisplayFrame);

        _player.Playing += (_, _) =>
        {
            Change(PlayerState.Playing);
            // The sound output only exists once playing, and forgets these between files.
            ThreadPool.QueueUserWorkItem(_ => ApplySettings());
        };
        _player.Paused += (_, _) => Change(PlayerState.Paused);
        _player.EndReached += (_, _) => Change(PlayerState.Ended);
        _player.EncounteredError += (_, _) => Change(PlayerState.Failed);
        _player.TimeChanged += (_, _) => TimeChanged?.Invoke();
        _player.LengthChanged += (_, e) =>
        {
            if (e.Length > 0) HasLength = true;
            TimeChanged?.Invoke();
        };
    }

    public PlayerState State { get; private set; }

    public string? Path { get; private set; }

    /// <summary>
    /// True once the engine has worked out how long the current file is. A broken file can
    /// "end" like a good one, but never gets this far.
    /// </summary>
    public bool HasLength { get; private set; }

    public TimeSpan Position => _disposed ? TimeSpan.Zero : FromMilliseconds(_player.Time);

    public TimeSpan Duration => _disposed ? TimeSpan.Zero : FromMilliseconds(_player.Length);

    /// <summary>How many blocks of sound and pictures have been decoded from the current file.</summary>
    public (int Sound, int Pictures) Decoded
    {
        get
        {
            if (_disposed || _media is null) return (0, 0);
            var statistics = _media.Statistics;
            return (statistics.DecodedAudio, statistics.DecodedVideo);
        }
    }

    /// <summary>Width of one pixel against its height. Not 1 for some DVD-style video.</summary>
    public double PixelAspect
    {
        get
        {
            foreach (var track in (_disposed ? null : _media?.Tracks) ?? [])
            {
                if (track.TrackType != TrackType.Video) continue;
                var video = track.Data.Video;
                if (video.SarNum > 0 && video.SarDen > 0) return (double)video.SarNum / video.SarDen;
            }
            return 1;
        }
    }

    /// <summary>0 to 100.</summary>
    public int Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0, 100);
            if (!_disposed) _player.Volume = _volume;
        }
    }

    public bool Muted
    {
        get => _muted;
        set
        {
            _muted = value;
            if (!_disposed) _player.Mute = value;
        }
    }

    /// <summary>0.5 to 2 times normal, with the pitch kept.</summary>
    public double Speed
    {
        get => _speed;
        set
        {
            _speed = Math.Clamp(value, MinSpeed, MaxSpeed);
            if (!_disposed) _player.SetRate((float)_speed);
        }
    }

    public void Open(string path)
    {
        if (_disposed) return;
        Path = System.IO.Path.GetFullPath(path);
        Start(TimeSpan.Zero);
    }

    public void Play()
    {
        if (_disposed) return;
        if (State == PlayerState.Paused) _player.SetPause(false);
        else if (State is not (PlayerState.Playing or PlayerState.Opening) && Path is not null) Start(TimeSpan.Zero);
    }

    public void Pause()
    {
        if (!_disposed && State == PlayerState.Playing) _player.SetPause(true);
    }

    public void Stop()
    {
        if (_disposed) return;
        _player.Stop();
        Change(PlayerState.Stopped);
    }

    public void Seek(TimeSpan position)
    {
        if (_disposed) return;
        if (position < TimeSpan.Zero) position = TimeSpan.Zero;
        if (State is PlayerState.Playing or PlayerState.Paused) _player.Time = (long)position.TotalMilliseconds;
        else if (State == PlayerState.Ended) Start(position);
    }

    public void Dispose()
    {
        lock (_shutdown)
        {
            if (_disposed) return;
            _disposed = true;
        }
        State = PlayerState.Stopped;
        _player.Stop();
        _player.Dispose();
        _media?.Dispose();
        _vlc.Dispose();
        Video.Free();
    }

    private void Start(TimeSpan from)
    {
        // A finished player has to be stopped before it will start again.
        _player.Stop();
        // Said at once, so a late message about the file before is not taken for this one.
        HasLength = false;
        Change(PlayerState.Opening);
        _media?.Dispose();
        _media = new Media(_vlc, Path!, FromType.FromPath);
        if (from > TimeSpan.Zero)
            _media.AddOption(FormattableString.Invariant($":start-time={from.TotalSeconds:F3}"));
        if (!File.Exists(Path) || !_player.Play(_media)) Change(PlayerState.Failed);
    }

    private void ApplySettings()
    {
        lock (_shutdown)
        {
            if (_disposed) return;
            _player.Volume = _volume;
            _player.Mute = _muted;
            _player.SetRate((float)_speed);
        }
    }

    private void Change(PlayerState state)
    {
        State = state;
        StateChanged?.Invoke();
    }

    private static TimeSpan FromMilliseconds(long ms) => TimeSpan.FromMilliseconds(Math.Max(0, ms));

    private static void Initialise()
    {
        // Windows finds the engine shipped beside the app and Linux the system's own.
        // RMP_LIBVLC_DIR points elsewhere, which the Mac build needs for now.
        var folder = Environment.GetEnvironmentVariable("RMP_LIBVLC_DIR");
        LibVLCSharp.Shared.Core.Initialize(string.IsNullOrEmpty(folder) ? null : folder);
    }

    private uint SetFormat(ref IntPtr opaque, IntPtr chroma, ref uint width, ref uint height, ref uint pitches, ref uint lines)
    {
        Marshal.Copy("RV32"u8.ToArray(), 0, chroma, 4);
        (width, height) = VisibleSize(width, height);
        pitches = width * 4;
        lines = height;
        Video.Allocate((int)width, (int)height);
        return 1;
    }

    /// <summary>
    /// The engine offers the decoder's frame size, which is often rounded up (1090 rows for a
    /// 1080 picture). Asking for the file's own size keeps the padding out of the picture.
    /// </summary>
    private (uint Width, uint Height) VisibleSize(uint width, uint height)
    {
        foreach (var track in _media?.Tracks ?? [])
        {
            if (track.TrackType != TrackType.Video) continue;
            var (w, h) = (track.Data.Video.Width, track.Data.Video.Height);
            if (Fits(w, h)) return (w, h);
            if (Fits(h, w)) return (h, w); // a phone video turned on its side
        }
        return (width, height);

        bool Fits(uint w, uint h) => w > 0 && h > 0 && w <= width && h <= height && width - w < 64 && height - h < 64;
    }

    private void CleanUpFormat(ref IntPtr opaque) => Video.Free();

    private IntPtr LockFrame(IntPtr opaque, IntPtr planes)
    {
        Marshal.WriteIntPtr(planes, Video.Lock());
        return IntPtr.Zero;
    }

    private void UnlockFrame(IntPtr opaque, IntPtr picture, IntPtr planes) => Video.Unlock();

    private void DisplayFrame(IntPtr opaque, IntPtr picture) => Video.Show();
}
