using System.Collections.ObjectModel;

namespace ReconMediaPlayer.Core.Queue;

public enum RepeatMode
{
    Off,
    All,
    One
}

/// <summary>The list of what's next. Shuffle changes the order of playing, never the list.</summary>
public sealed class PlayQueue
{
    private readonly ObservableCollection<QueueItem> _items = [];
    private readonly List<QueueItem> _order = []; // the order of playing
    private readonly Random _random;
    private bool _shuffle;
    private QueueItem? _current;

    public PlayQueue(Random? random = null)
    {
        _random = random ?? Random.Shared;
        Items = new ReadOnlyObservableCollection<QueueItem>(_items);
    }

    public ReadOnlyObservableCollection<QueueItem> Items { get; }

    public RepeatMode Repeat { get; set; }

    /// <summary>How the playlist the queue came from was written. Null for a queue built by hand.</summary>
    public M3uStyle? Style { get; set; }

    public QueueItem? Current
    {
        get => _current;
        private set
        {
            if (_current is not null) _current.IsCurrent = false;
            _current = value;
            if (_current is not null) _current.IsCurrent = true;
        }
    }

    public bool Shuffle
    {
        get => _shuffle;
        set
        {
            if (_shuffle == value) return;
            _shuffle = value;
            _order.Clear();
            _order.AddRange(_items);
            if (!value) return;
            Mix(_order, 0);
            // What is playing now counts as the first of the new order.
            if (Current is not null && _order.Remove(Current)) _order.Insert(0, Current);
        }
    }

    public void Replace(IEnumerable<QueueItem> items, M3uStyle? style = null)
    {
        Clear();
        Add(items);
        Style = style;
    }

    public void Add(IEnumerable<QueueItem> items)
    {
        foreach (var item in items)
        {
            _items.Add(item);
            item.Number = _items.Count;
            if (!Shuffle)
            {
                _order.Add(item);
                continue;
            }
            // Somewhere among those still to come.
            var after = Current is null ? 0 : _order.IndexOf(Current) + 1;
            _order.Insert(_random.Next(after, _order.Count + 1), item);
        }
    }

    /// <summary>
    /// Takes entries out. If the current one goes, the next one that stays becomes current.
    /// Returns true in that case.
    /// </summary>
    public bool Remove(IEnumerable<QueueItem> items)
    {
        var going = items.ToHashSet();
        var currentGoes = Current is not null && going.Contains(Current);
        var next = currentGoes
            ? _order.Skip(_order.IndexOf(Current!) + 1).FirstOrDefault(i => !going.Contains(i))
            : Current;

        Current = null;
        foreach (var item in going)
        {
            _items.Remove(item);
            _order.Remove(item);
        }
        Current = next;
        Renumber();
        // An emptied queue is a new one: nothing of the old playlist file stays with it.
        if (_items.Count == 0) Style = null;
        return currentGoes;
    }

    public void Clear()
    {
        Current = null;
        _items.Clear();
        _order.Clear();
        Style = null;
    }

    /// <summary>Moves an entry up (negative) or down the list.</summary>
    public void Move(QueueItem item, int by)
    {
        var from = _items.IndexOf(item);
        if (from < 0) return;
        var to = Math.Clamp(from + by, 0, _items.Count - 1);
        if (to == from) return;
        _items.Move(from, to);
        Renumber();
        if (Shuffle) return;
        _order.RemoveAt(from);
        _order.Insert(to, item);
    }

    /// <summary>The person picked this one.</summary>
    public void Select(QueueItem item)
    {
        if (!_items.Contains(item) || item == Current) return;
        if (Shuffle)
        {
            // Bring it forward, so the others still to come are not skipped.
            _order.Remove(item);
            _order.Insert(Current is null ? 0 : _order.IndexOf(Current) + 1, item);
        }
        Current = item;
    }

    /// <summary>
    /// Moves on and returns what to play, or null when the queue is finished.
    /// </summary>
    /// <param name="finished">True when the file ran to its end; false when the person skipped.</param>
    public QueueItem? Next(bool finished = false)
    {
        if (_order.Count == 0) return null;
        if (finished && Repeat == RepeatMode.One && Current is not null) return Current;

        var index = Current is null ? 0 : _order.IndexOf(Current) + 1;
        if (index >= _order.Count)
        {
            if (Repeat == RepeatMode.Off) return null;
            if (Shuffle)
            {
                Mix(_order, 0);
                // Don't play the same file twice in a row across the join.
                if (_order.Count > 1 && _order[0] == Current) (_order[0], _order[^1]) = (_order[^1], _order[0]);
            }
            index = 0;
        }
        return Current = _order[index];
    }

    public QueueItem? Previous()
    {
        if (_order.Count == 0 || Current is null) return null;
        var index = _order.IndexOf(Current) - 1;
        if (index < 0)
        {
            if (Repeat == RepeatMode.Off) return null;
            index = _order.Count - 1;
        }
        return Current = _order[index];
    }

    private void Renumber()
    {
        for (var i = 0; i < _items.Count; i++) _items[i].Number = i + 1;
    }

    private void Mix(List<QueueItem> list, int from)
    {
        for (var i = list.Count - 1; i > from; i--)
        {
            var j = _random.Next(from, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
