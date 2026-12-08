using System.Text;
using ReconMediaPlayer.Core.Queue;
using ReconMediaPlayer.Core.Session;

namespace ReconMediaPlayer.Core.Tests;

public sealed class SessionTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("rmp-test-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void ALoadedPlaylistComesBackAndStillSavesUnchanged()
    {
        // The old Western alphabet, Windows line ends, a title and a file on another computer.
        byte[] bytes = [.. "#EXTM3U\r\n#EXTINF:3,Caf"u8, 0xE9, .. "\r\ncafe.mp3\r\n//server/share/x.mp3\r\n"u8];
        var path = Path.Combine(_folder, "list.m3u");
        File.WriteAllBytes(path, bytes);
        var list = M3u.Read(path);
        list.Items[1].Allow();
        var queue = new PlayQueue();
        queue.Replace(list.Items, list.Style);
        queue.Select(list.Items[1]);
        var store = new SessionStore(Path.Combine(_folder, "data"));

        store.Save(new Settings { Volume = 30, Queue = SavedQueue.From(queue, TimeSpan.FromSeconds(12.5), TimeSpan.FromMinutes(1)) });
        var settings = new SessionStore(Path.Combine(_folder, "data")).Load();
        var restored = new PlayQueue();
        settings.Queue!.RestoreTo(restored);

        Assert.Equal(30, settings.Volume);
        Assert.Equal(12.5, settings.Queue.Position);
        Assert.Equal(["Café", "x"], restored.Items.Select(i => i.Title));
        Assert.Same(restored.Items[1], restored.Current);
        Assert.Equal(QueueProblem.None, restored.Items[1].Problem); // the yes is remembered
        M3u.Write(path, restored.Items, restored.Style);
        Assert.Equal(bytes, File.ReadAllBytes(path));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("{\"Volume\":\"loud\"}")]
    public void ADamagedFileGivesAFreshStart(string content)
    {
        File.WriteAllText(Path.Combine(_folder, "settings.json"), content);

        var settings = new SessionStore(_folder).Load();

        Assert.Equal(80, settings.Volume);
        Assert.Null(settings.Queue);
    }

    [Fact]
    public void ValuesAnOlderFileLacksGetTheirDefaults()
    {
        File.WriteAllText(Path.Combine(_folder, "settings.json"), "{\"Muted\":true,\"SomethingNew\":1}", Encoding.UTF8);

        var settings = new SessionStore(_folder).Load();

        Assert.True(settings.Muted);
        Assert.Equal(1, settings.SubtitleSize);
    }
}
