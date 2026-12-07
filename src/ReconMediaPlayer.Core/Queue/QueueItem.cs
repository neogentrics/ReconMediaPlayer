using System.ComponentModel;

namespace ReconMediaPlayer.Core.Queue;

public enum QueueProblem
{
    None,
    WebAddress,
    OtherComputer,
    ListInsideList
}

/// <summary>One entry of the queue. The same file can be in the queue twice.</summary>
public sealed class QueueItem : INotifyPropertyChanged
{
    private bool _isCurrent;

    public QueueItem(string path, string? title = null)
    {
        Path = path;
        Title = string.IsNullOrWhiteSpace(title) ? System.IO.Path.GetFileNameWithoutExtension(path) : title;
    }

    /// <summary>The full path of the file, or the address as written if it can't be played.</summary>
    public string Path { get; }

    public string Title { get; }

    public QueueProblem Problem { get; init; }

    // What a loaded playlist said, so that saving it again changes nothing.
    internal IReadOnlyList<string>? Lines { get; init; }
    internal string? Written { get; init; }
    internal string? WrittenFrom { get; init; }

    public bool IsCurrent
    {
        get => _isCurrent;
        internal set
        {
            if (_isCurrent == value) return;
            _isCurrent = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCurrent)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
