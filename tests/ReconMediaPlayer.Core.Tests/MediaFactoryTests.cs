using System.Diagnostics;
using ReconMediaPlayer.TestMedia;

namespace ReconMediaPlayer.Core.Tests;

public sealed class MediaFactoryTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("rmp-test-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void WavHasOneSecondOfSound()
    {
        var path = Path.Combine(_folder, "tone.wav");
        MediaFactory.WriteWav(path, seconds: 1);

        Assert.Equal(44 + MediaFactory.SampleRate * 2, new FileInfo(path).Length);
    }

    [Fact]
    public void AviSizeMatchesItsRiffHeader()
    {
        var path = Path.Combine(_folder, "clip.avi");
        MediaFactory.WriteAvi(path, seconds: 1);

        var bytes = File.ReadAllBytes(path);
        Assert.Equal("RIFF"u8.ToArray(), bytes[..4]);
        Assert.Equal(bytes.Length - 8, BitConverter.ToInt32(bytes, 4));
    }

    /// <summary>Checked by a second program where one is installed; skipped silently elsewhere.</summary>
    [Fact]
    public void FfprobeReadsTheAvi()
    {
        if (!File.Exists("/usr/bin/ffprobe")) return;

        var path = Path.Combine(_folder, "clip.avi");
        MediaFactory.WriteAvi(path, seconds: 2);

        var start = new ProcessStartInfo("/usr/bin/ffprobe") { RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var arg in new[] { "-v", "error", "-show_entries", "stream=codec_name:format=duration", "-of", "csv=p=0", path })
            start.ArgumentList.Add(arg);
        using var probe = Process.Start(start)!;
        var output = probe.StandardOutput.ReadToEnd();
        var errors = probe.StandardError.ReadToEnd();
        probe.WaitForExit();

        Assert.Equal("", errors);
        Assert.Equal(new[] { "rawvideo", "pcm_s16le", "2.000000" }, output.Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }
}
