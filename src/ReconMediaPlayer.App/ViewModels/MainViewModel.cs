using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReconMediaPlayer.Core.Playback;

namespace ReconMediaPlayer.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private const string Nothing = "Open a file or a folder, or drop one here";

    private List<string> _files = [];
    private int _index;
    private bool _fromEngine;

    public PlayerEngine Engine { get; }

    public MainViewModel(PlayerEngine engine)
    {
        Engine = engine;
        _volume = engine.Volume;
        engine.StateChanged += () => Dispatcher.UIThread.Post(OnStateChanged);
        engine.TimeChanged += () => Dispatcher.UIThread.Post(OnTimeChanged);
    }

    public IReadOnlyList<double> Speeds { get; } = [0.5, 0.75, 1.0, 1.25, 1.5, 1.75, 2.0];

    [ObservableProperty] private string _title = Nothing;
    [ObservableProperty] private string _message = "";
    [ObservableProperty] private double _positionSeconds;
    [ObservableProperty] private double _durationSeconds;
    [ObservableProperty] private string _timeText = "0:00 / 0:00";
    [ObservableProperty] private double _volume;
    [ObservableProperty] private bool _muted;
    [ObservableProperty] private double _speed = 1.0;
    [ObservableProperty] private bool _isPlaying;
    [ObservableProperty] private bool _hasPicture;

    /// <summary>Plays the given files and folders from the first one.</summary>
    public void Open(IEnumerable<string> paths)
    {
        var files = MediaFiles.Expand(paths);
        if (files.Count == 0)
        {
            Message = "Nothing there that can be played.";
            return;
        }
        _files = files;
        PlayAt(0);
    }

    [RelayCommand]
    private void PlayPause()
    {
        if (Engine.State == PlayerState.Playing) Engine.Pause();
        else Engine.Play();
    }

    [RelayCommand]
    private void Stop() => Engine.Stop();

    [RelayCommand]
    private void Next()
    {
        if (_index + 1 < _files.Count) PlayAt(_index + 1);
    }

    [RelayCommand]
    private void Previous()
    {
        // As players usually do: go to the start first, then to the file before.
        if (Engine.Position > TimeSpan.FromSeconds(3) || _index == 0) Engine.Seek(TimeSpan.Zero);
        else PlayAt(_index - 1);
    }

    partial void OnPositionSecondsChanged(double value)
    {
        if (!_fromEngine) Engine.Seek(TimeSpan.FromSeconds(value));
    }

    partial void OnVolumeChanged(double value) => Engine.Volume = (int)Math.Round(value);

    partial void OnMutedChanged(bool value) => Engine.Muted = value;

    partial void OnSpeedChanged(double value) => Engine.Speed = value;

    private void PlayAt(int index)
    {
        _index = index;
        var path = _files[index];
        Title = Path.GetFileNameWithoutExtension(path);
        Message = "";
        HasPicture = false;
        Engine.Open(path);
    }

    private void OnStateChanged()
    {
        IsPlaying = Engine.State == PlayerState.Playing;
        switch (Engine.State)
        {
            case PlayerState.Ended:
                Next();
                break;
            case PlayerState.Failed:
                Message = $"Can't play {Path.GetFileName(Engine.Path)}.";
                break;
            case PlayerState.Stopped:
                HasPicture = false;
                SetTime(TimeSpan.Zero, Engine.Duration);
                break;
        }
    }

    private void OnTimeChanged()
    {
        if (Engine.State is PlayerState.Playing or PlayerState.Paused) SetTime(Engine.Position, Engine.Duration);
    }

    private void SetTime(TimeSpan position, TimeSpan duration)
    {
        _fromEngine = true;
        DurationSeconds = duration.TotalSeconds;
        PositionSeconds = position.TotalSeconds;
        _fromEngine = false;
        TimeText = $"{Clock(position)} / {Clock(duration)}";
    }

    internal static string Clock(TimeSpan time) =>
        time.TotalHours >= 1 ? time.ToString(@"h\:mm\:ss") : time.ToString(@"m\:ss");
}
