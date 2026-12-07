using System.Runtime.InteropServices;

namespace ReconMediaPlayer.Core.Playback;

/// <summary>
/// The picture, handed over by the engine one frame at a time (32-bit BGRX) so that we draw it
/// ourselves and controls can sit on top of it.
/// </summary>
public sealed class VideoFrames
{
    private readonly object _gate = new();
    private IntPtr _buffer;

    public int Width { get; private set; }
    public int Height { get; private set; }

    /// <summary>Raised on an engine thread. Handlers must not block.</summary>
    public event Action? FrameReady;

    /// <summary>Runs <paramref name="read"/> on the latest frame, if there is one.</summary>
    public bool TryRead(Action<IntPtr, int, int> read)
    {
        lock (_gate)
        {
            if (_buffer == IntPtr.Zero) return false;
            read(_buffer, Width, Height);
            return true;
        }
    }

    internal void Allocate(int width, int height)
    {
        lock (_gate)
        {
            Marshal.FreeHGlobal(_buffer);
            Width = width;
            Height = height;
            _buffer = Marshal.AllocHGlobal(width * height * 4);
        }
    }

    internal void Free()
    {
        lock (_gate)
        {
            Marshal.FreeHGlobal(_buffer);
            _buffer = IntPtr.Zero;
            Width = Height = 0;
        }
    }

    // The engine writes between Lock and Unlock, on one thread.
    internal IntPtr Lock()
    {
        Monitor.Enter(_gate);
        return _buffer;
    }

    internal void Unlock() => Monitor.Exit(_gate);

    internal void Show() => FrameReady?.Invoke();
}
