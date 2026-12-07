using System.Runtime.InteropServices;
using ReconMediaPlayer.Core.Playback;
using ReconMediaPlayer.TestMedia;

namespace ReconMediaPlayer.Core.Tests;

public sealed class SubtitleTests : IDisposable
{
    private const string Srt = "1\n00:00:00,000 --> 00:00:30,000\nHELLO SUBTITLE\n";

    private readonly string _folder = Directory.CreateTempSubdirectory("rmp-test-").FullName;
    private readonly PlayerEngine _engine = new("--aout=dummy");

    public void Dispose()
    {
        _engine.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void FindsTheSubtitleFilesThatBelongToAVideo()
    {
        foreach (var name in new[]
                 {
                     "film.mp4", "film.srt", "FILM.en.srt", "film.pt-BR.forced.vtt", "film.ass",
                     "film.part2.srt", "film2.srt", "film.txt", "other.srt"
                 })
            Put(name, "");

        var found = SubtitleFiles.Beside(Path.Combine(_folder, "film.mp4")).Select(Path.GetFileName);

        Assert.Equal(["film.ass", "film.srt", "FILM.en.srt", "film.pt-BR.forced.vtt"], found);
    }

    [Theory]
    [InlineData("clip.srt", Srt)]
    [InlineData("clip.vtt", "WEBVTT\n\n00:00:00.000 --> 00:00:30.000\nHELLO SUBTITLE\n")]
    [InlineData("clip.ass", "[Script Info]\nScriptType: v4.00+\nPlayResX: 320\nPlayResY: 240\n\n[V4+ Styles]\n" +
                            "Format: Name, Fontname, Fontsize, PrimaryColour, Alignment\nStyle: Default,Arial,28,&H00FFFFFF,2\n\n" +
                            "[Events]\nFormat: Layer, Start, End, Style, Text\nDialogue: 0,0:00:00.00,0:00:30.00,Default,HELLO SUBTITLE\n")]
    public async Task AFileBesideTheVideoIsShown(string name, string content)
    {
        var video = Video("clip.avi");
        Put(name, content);

        _engine.Open(video);

        await Until(() => WhitePixels() > 50);
        Assert.Single(_engine.SubtitleTracks);
    }

    [Fact]
    public async Task AwkwardLettersInTheNameStillLoad()
    {
        const string name = "Épisode #1 (100% done)";
        var video = Video(name + ".avi");
        Put(name + ".srt", Srt);

        _engine.Open(video);

        await Until(() => WhitePixels() > 50);
    }

    [Fact]
    public async Task SubtitlesCanBeTurnedOff()
    {
        var video = Video("clip.avi");
        Put("clip.srt", Srt);
        _engine.Open(video);
        await Until(() => WhitePixels() > 50);

        _engine.SubtitleTrack = -1;

        await Until(() => WhitePixels() == 0);
    }

    [Fact]
    public async Task AFileChosenWhilePlayingIsShown()
    {
        _engine.Open(Video("clip.avi"));
        await Until(() => _engine.State == PlayerState.Playing && _engine.Position > TimeSpan.Zero);
        var elsewhere = Put("another name.srt", Srt);

        _engine.AddSubtitleFile(elsewhere);

        await Until(() => WhitePixels() > 50);
    }

    [Fact]
    public async Task LargerSubtitlesAreLargerAndTheTimeIsKept()
    {
        var video = Video("clip.avi");
        Put("clip.srt", Srt);
        _engine.Open(video);
        await Until(() => WhitePixels() > 50 && _engine.Position > TimeSpan.FromSeconds(1.5));
        var normal = WhitePixels();

        // Twice in quick succession: the second must not take the video back to the start.
        _engine.SubtitleStyle = new SubtitleStyle(Scale: 150);
        _engine.SubtitleStyle = new SubtitleStyle(Scale: 200);
        Assert.True(_engine.Position > TimeSpan.FromSeconds(1.4), $"Heading for {_engine.Position}");

        await Until(() => _engine.State == PlayerState.Playing && WhitePixels() > normal * 2);
        await Task.Delay(800);
        Assert.InRange(_engine.Position.TotalSeconds, 1.4, 8);
    }

    [Fact]
    public async Task AColourChosenWhilePausedAppearsOnPlay()
    {
        // An ordinary (not RGB) picture: on RGB video the engine swaps red and blue in subtitles.
        var video = Path.Combine(_folder, "blue.mp4");
        if (!Ffmpeg.TryMake(video, "-f lavfi -i color=blue:size=320x240:rate=25 -t 20 -pix_fmt yuv420p -c:v libx264")) return;
        Put("blue.srt", Srt);
        _engine.Open(video);
        await Until(() => WhitePixels() > 50, Seen);
        _engine.Pause();
        await Until(() => _engine.State == PlayerState.Paused);

        _engine.SubtitleStyle = new SubtitleStyle(Colour: 0xFFFF00);
        _engine.Play();

        await Until(() => Count((r, g, b) => r > 200 && g > 200 && b < 80) > 20, Seen);
    }

    [Fact]
    public async Task TracksInsideTheFileCanBeChosen()
    {
        var inside = Put("inside.srt", Srt);
        var path = Path.Combine(_folder, "multi.mkv");
        if (!Ffmpeg.TryMake(path,
                "-f lavfi -i sine=frequency=440 -f lavfi -i sine=frequency=880 -map 1 -map 2 -map 0 -t 20 " +
                "-c:a aac -c:s srt -metadata:s:a:0 language=eng -metadata:s:a:1 language=fra", inside))
            return;

        _engine.Open(path);
        await Until(() => _engine.SoundTracks.Count == 2 && _engine.SubtitleTracks.Count == 1);
        var second = _engine.SoundTracks[1];
        Assert.Contains("French", second.Name);

        _engine.SoundTrack = second.Id;
        await Until(() => _engine.SoundTrack == second.Id);

        // Starting the file again keeps the choice.
        _engine.Stop();
        _engine.Open(path);
        await Until(() => _engine.State == PlayerState.Playing && _engine.SoundTrack == second.Id);
    }

    private string Video(string name)
    {
        var path = Path.Combine(_folder, name);
        MediaFactory.WriteAvi(path, seconds: 20, width: 320, height: 240);
        return path;
    }

    private string Put(string name, string content)
    {
        var path = Path.Combine(_folder, name);
        File.WriteAllText(path, content);
        return path;
    }

    private int WhitePixels() => Count((r, g, b) => r > 200 && g > 200 && b > 200);

    private int Count(Func<int, int, int, bool> match)
    {
        var count = 0;
        var read = _engine.Video.TryRead((buffer, width, height) =>
        {
            for (var i = 0; i < width * height; i++)
            {
                var pixel = Marshal.ReadInt32(buffer, i * 4);
                if (match((pixel >> 16) & 255, (pixel >> 8) & 255, pixel & 255)) count++;
            }
        });
        return read ? count : -1;
    }

    // What the picture holds, to explain a failure on a system we can't look at.
    private string Seen()
    {
        var colours = new Dictionary<int, int>();
        var size = "no picture";
        _engine.Video.TryRead((buffer, width, height) =>
        {
            size = $"{width}x{height}";
            for (var i = 0; i < width * height; i++)
            {
                var colour = Marshal.ReadInt32(buffer, i * 4) & 0xE0E0E0;
                colours[colour] = colours.GetValueOrDefault(colour) + 1;
            }
        });
        var most = string.Join(", ", colours.OrderByDescending(c => c.Value).Take(6).Select(c => $"{c.Key:X6}:{c.Value}"));
        return $"{_engine.State} at {_engine.Position}, track {_engine.SubtitleTrack} of {_engine.SubtitleTracks.Count}, {size}, {most}";
    }

    private static async Task Until(Func<bool> condition, Func<string>? seen = null)
    {
        var end = DateTime.UtcNow.AddSeconds(20);
        while (!condition())
        {
            if (DateTime.UtcNow >= end) Assert.Fail($"Timed out. {seen?.Invoke()}");
            await Task.Delay(50);
        }
    }
}
