using System.Text;
using ReconMediaPlayer.Core.Queue;

namespace ReconMediaPlayer.Core.Tests;

public sealed class M3uTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("rmp-test-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string Put(string name, byte[] bytes)
    {
        var path = Path.Combine(_folder, name);
        File.WriteAllBytes(path, bytes);
        return path;
    }

    public static TheoryData<string> Lists => new()
    {
        "#EXTM3U\r\n#PLAYLIST:Mine\r\n#EXTINF:12,A band - A song\r\nmusic\\one.mp3\r\n\r\n#EXTINF:-1,Radio\r\nhttp://example.invalid/radio\r\n",
        "one.mp3\ntwo.mp3",
        "#EXTM3U\n#EXTINF:3,Café\n./café.flac\n# the end\n",
        "\uFEFF#EXTM3U\n../elsewhere/x.ogg\n\\\\server\\share\\y.mp3\nfile:///tmp/z%20z.mp3\n"
    };

    [Theory]
    [MemberData(nameof(Lists))]
    public void SavingAListAgainChangesNothing(string text)
    {
        var path = Put("list.m3u8", Encoding.UTF8.GetBytes(text));

        var list = M3u.Read(path);
        M3u.Write(path, list.Items, list.Style);

        Assert.Equal(Encoding.UTF8.GetBytes(text), File.ReadAllBytes(path));
        Assert.Equal(["list.m3u8"], Directory.GetFiles(_folder).Select(Path.GetFileName));
    }

    [Fact]
    public void AnOldWesternListIsReadAndKeptAsItWas()
    {
        // "café’s.mp3" in the Windows-1252 alphabet
        byte[] bytes = [.. "caf"u8, 0xE9, 0x92, .. "s.mp3\r\n"u8];
        var path = Put("old.m3u", bytes);

        var list = M3u.Read(path);
        M3u.Write(path, list.Items, list.Style);

        Assert.Equal("café’s", list.Items[0].Title);
        Assert.Equal(bytes, File.ReadAllBytes(path));
    }

    [Fact]
    public void TitlesAndPathsComeFromTheList()
    {
        var path = Put("list.m3u", "#EXTINF:12,A band - A song\nsub\\one.mp3\ntwo.mp3\n"u8.ToArray());

        var items = M3u.Read(path).Items;

        Assert.Equal(["A band - A song", "two"], items.Select(i => i.Title));
        Assert.Equal(Path.Combine(_folder, "sub", "one.mp3"), items[0].Path);
    }

    [Theory]
    [InlineData("http://example.invalid/a.mp3", QueueProblem.WebAddress)]
    [InlineData(@"\\somewhere\share\a.mp3", QueueProblem.OtherComputer)]
    [InlineData("//somewhere/share/a.mp3", QueueProblem.OtherComputer)]
    [InlineData("file://somewhere/share/a.mp3", QueueProblem.OtherComputer)]
    [InlineData("other.m3u", QueueProblem.ListInsideList)]
    [InlineData("a.mp3", QueueProblem.None)]
    public void SomeEntriesAreKeptButNotPlayed(string entry, QueueProblem problem)
    {
        var path = Put("list.m3u8", Encoding.UTF8.GetBytes(entry + "\n"));

        Assert.Equal(problem, M3u.Read(path).Items.Single().Problem);
    }

    [Theory]
    [InlineData(@"\\SERVER\music\a.mp3", "SERVER")]
    [InlineData("//server/music/a~1.mp3", "server")]
    [InlineData("file://server/music/a%20b.mp3", "server")]
    [InlineData(@"\\?\UNC\server\music\a.mp3", "server")]
    [InlineData(@"\\?\C:\music\a.mp3", null)]
    [InlineData(@"\\.\pipe\thing", null)]
    [InlineData(@"\??\UNC\server\music\a.mp3", null)]
    [InlineData(@"\\server\music\other.m3u", null)]
    public void OnlyARealComputerIsAskedAbout(string entry, string? computer)
    {
        var path = Put("list.m3u8", Encoding.UTF8.GetBytes(entry + "\n"));

        var item = M3u.Read(path).Items.Single();

        Assert.Equal(QueueProblem.OtherComputer, item.Problem);
        Assert.Equal(computer, item.Computer);
        item.Allow();
        Assert.Equal(computer is null ? QueueProblem.OtherComputer : QueueProblem.None, item.Problem);
    }

    [Fact]
    public void AnAllowedEntryIsStillSavedAsItWasWritten()
    {
        var text = "file://server/music/a%20b.mp3\n//server/music/c.mp3\n";
        var path = Put("list.m3u8", Encoding.UTF8.GetBytes(text));
        var list = M3u.Read(path);
        foreach (var item in list.Items) item.Allow();

        M3u.Write(path, list.Items, list.Style);

        Assert.Equal(text, File.ReadAllText(path));
        Assert.Equal("a b", list.Items[0].Title);
    }

    [Fact]
    public void SavedSomewhereElseItStillPointsAtTheSameFiles()
    {
        var path = Put("list.m3u8", "#EXTM3U\nsong.mp3\n"u8.ToArray());
        var elsewhere = Directory.CreateDirectory(Path.Combine(_folder, "lists")).FullName;
        var list = M3u.Read(path);

        var copy = Path.Combine(elsewhere, "copy.m3u8");
        M3u.Write(copy, list.Items, list.Style);

        Assert.Equal(list.Items[0].Path, M3u.Read(copy).Items[0].Path);
    }

    [Fact]
    public void ANewQueueIsSavedWithNamesAndShortPaths()
    {
        var items = new[] { new QueueItem(Path.Combine(_folder, "sub", "Ünïcode.mp3")) };

        var path = Path.Combine(_folder, "new.m3u8");
        M3u.Write(path, items);

        Assert.Equal(["#EXTM3U", "#EXTINF:-1,Ünïcode", Path.Combine("sub", "Ünïcode.mp3")], File.ReadAllLines(path));
    }

    [Fact]
    public void AHugeFileIsNotTakenForAPlaylist()
    {
        var path = Put("big.m3u", new byte[9 * 1024 * 1024]);

        var source = QueueSources.Load([path]);

        Assert.Empty(source.Items);
        Assert.Equal([path], source.Unreadable);
    }
}
