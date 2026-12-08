using ReconMediaPlayer.Core.Playback;
using ReconMediaPlayer.TestMedia;

namespace ReconMediaPlayer.Core.Tests;

public sealed class MediaTagsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("rmp-test-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Theory]
    [InlineData("song.mp3", "-c:a libmp3lame -id3v2_version 3")]
    [InlineData("song.flac", "-c:a flac")]
    [InlineData("song.m4a", "-c:a aac")]
    public void ReadsTitleArtistAlbumAndCover(string name, string sound)
    {
        var cover = Path.Combine(_folder, "cover.png");
        if (!Ffmpeg.TryMake(cover, "-f lavfi -i color=red:size=64x64 -frames:v 1")) return;
        var tone = Path.Combine(_folder, "tone.wav");
        MediaFactory.WriteWav(tone, seconds: 1);
        var path = Path.Combine(_folder, name);
        if (!Ffmpeg.TryMake(path,
                $"-map 0:a -map 1:v {sound} -c:v copy -disposition:v attached_pic " +
                "-metadata title=Tïtle -metadata artist=Artist -metadata album=Album", tone, cover))
            return;

        var tags = MediaTags.Read(path);

        Assert.Equal(("Tïtle", "Artist", "Album"), (tags.Title, tags.Artist, tags.Album));
        Assert.Equal(File.ReadAllBytes(cover), tags.Cover);
    }

    [Fact]
    public void AFileWithoutTagsGivesNothing()
    {
        var path = Path.Combine(_folder, "plain.wav");
        MediaFactory.WriteWav(path, seconds: 1);

        var tags = MediaTags.Read(path);

        Assert.Equal((null, null, null, null), (tags.Title, tags.Artist, tags.Album, tags.Cover));
        Assert.Equal(1, tags.Length.TotalSeconds, tolerance: 0.1);
    }

    [Theory]
    [InlineData("broken.mp3")]
    [InlineData("broken.flac")]
    [InlineData("broken.mp4")]
    [InlineData("broken.mkv")]
    [InlineData("unknown.thing")]
    public void ABrokenFileGivesNothing(string name)
    {
        var path = Path.Combine(_folder, name);
        File.WriteAllBytes(path, [0x49, 0x44, 0x33, 4, 0, 0, 0x7F, 0x7F, 0x7F, 0x7F, 1, 2, 3]);

        var tags = MediaTags.Read(path);

        Assert.Null(tags.Title);
        Assert.Null(tags.Cover);
    }
}
