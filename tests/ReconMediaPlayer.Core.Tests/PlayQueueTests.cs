using ReconMediaPlayer.Core.Queue;

namespace ReconMediaPlayer.Core.Tests;

public class PlayQueueTests
{
    private static PlayQueue Queue(params string[] names)
    {
        var queue = new PlayQueue(new Random(7));
        queue.Add(names.Select(n => new QueueItem(n)));
        return queue;
    }

    private static string Names(PlayQueue queue) => string.Join("", queue.Items.Select(i => i.Path));

    private static string PlayThrough(PlayQueue queue, int most = 50)
    {
        var played = "";
        while (most-- > 0 && queue.Next(finished: true) is { } item) played += item.Path;
        return played;
    }

    [Fact]
    public void EntriesStayNumberedInTheOrderShown()
    {
        var queue = Queue("a", "b", "c", "d");

        queue.Remove([queue.Items[0]]);
        queue.Move(queue.Items[2], -1);

        Assert.Equal("bdc", Names(queue));
        Assert.Equal([1, 2, 3], queue.Items.Select(i => i.Number));
    }

    [Fact]
    public void PlaysInOrderAndStops()
    {
        Assert.Equal("abc", PlayThrough(Queue("a", "b", "c")));
    }

    [Fact]
    public void RepeatAllGoesRound()
    {
        var queue = Queue("a", "b");
        queue.Repeat = RepeatMode.All;

        Assert.Equal("ababa", PlayThrough(queue, 5));
        Assert.Equal("b", queue.Previous()!.Path);
    }

    [Fact]
    public void RepeatOneStaysUntilSkipped()
    {
        var queue = Queue("a", "b");
        queue.Repeat = RepeatMode.One;

        Assert.Equal("aaa", PlayThrough(queue, 3));
        Assert.Equal("b", queue.Next()!.Path);
    }

    [Fact]
    public void ShufflePlaysEachOnceAndKeepsTheList()
    {
        var queue = Queue("a", "b", "c", "d", "e");
        queue.Select(queue.Items[2]);

        queue.Shuffle = true;
        var rest = PlayThrough(queue);

        Assert.Equal("abde", string.Concat(rest.Order()));
        Assert.Equal("abcde", Names(queue));
    }

    [Fact]
    public void PickingOneWhileShuffledSkipsNone()
    {
        var queue = Queue("a", "b", "c", "d", "e");
        queue.Shuffle = true;
        var first = queue.Next()!;
        var chosen = queue.Items.Last(i => i != first);

        queue.Select(chosen);
        var rest = PlayThrough(queue);

        Assert.Equal("abcde", string.Concat((first.Path + chosen.Path + rest).Order()));
    }

    [Fact]
    public void AddedWhileShuffledStillGetsPlayed()
    {
        var queue = Queue("a", "b", "c");
        queue.Shuffle = true;
        var first = queue.Next()!;

        queue.Add([new QueueItem("d")]);

        Assert.Contains("d", PlayThrough(queue));
        Assert.NotNull(first);
    }

    [Fact]
    public void MovingChangesWhatComesNext()
    {
        var queue = Queue("a", "b", "c");
        queue.Next();

        queue.Move(queue.Items[2], -1);

        Assert.Equal("acb", Names(queue));
        Assert.Equal("c", queue.Next()!.Path);
    }

    [Fact]
    public void AnEmptiedQueueForgetsThePlaylistItCameFrom()
    {
        var queue = Queue("a");
        queue.Style = new M3uStyle(["#EXTM3U"], [], "\n", true, System.Text.Encoding.UTF8);

        queue.Remove([.. queue.Items]);

        Assert.Null(queue.Style);
    }

    [Fact]
    public void RemovingTheCurrentOnePassesToTheNextThatStays()
    {
        var queue = Queue("a", "b", "c", "d");
        queue.Next();

        Assert.True(queue.Remove([queue.Items[0], queue.Items[1]]));

        Assert.Equal("c", queue.Current!.Path);
        Assert.True(queue.Current.IsCurrent);
        Assert.False(queue.Remove([queue.Items[1]]));
    }
}
