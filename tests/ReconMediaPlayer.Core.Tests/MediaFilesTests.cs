using ReconMediaPlayer.Core.Playback;

namespace ReconMediaPlayer.Core.Tests;

public sealed class MediaFilesTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("rmp-test-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void AFolderGivesItsMediaFilesInNameOrder()
    {
        Directory.CreateDirectory(Path.Combine(_folder, "more"));
        foreach (var name in new[] { "b.MP3", "a.mp4", "notes.txt", Path.Combine("more", "c.flac") })
            File.WriteAllText(Path.Combine(_folder, name), "");

        var found = MediaFiles.Expand([_folder]).Select(f => Path.GetRelativePath(_folder, f));

        Assert.Equal(["a.mp4", "b.MP3", Path.Combine("more", "c.flac")], found);
    }

    [Fact]
    public void AChosenFileIsKeptAndAMissingOneIsNot()
    {
        var odd = Path.Combine(_folder, "recording.xyz");
        File.WriteAllText(odd, "");

        Assert.Equal([odd], MediaFiles.Expand([odd, Path.Combine(_folder, "gone.mp3")]));
    }
}
