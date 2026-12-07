using System.Diagnostics;

namespace ReconMediaPlayer.Core.Tests;

/// <summary>
/// Makes test files the built-in writer can't. Without ffmpeg the tests that need it do nothing,
/// unless RMP_REQUIRE_FFMPEG is set (as it is in CI).
/// </summary>
internal static class Ffmpeg
{
    /// <param name="arguments">Split at spaces.</param>
    /// <param name="inputs">Files to read first; their paths may hold spaces.</param>
    public static bool TryMake(string path, string arguments, params string[] inputs)
    {
        var start = new ProcessStartInfo("ffmpeg") { RedirectStandardError = true };
        foreach (var arg in new[] { "-hide_banner", "-loglevel", "error", "-y" })
            start.ArgumentList.Add(arg);
        foreach (var input in inputs)
        {
            start.ArgumentList.Add("-i");
            start.ArgumentList.Add(input);
        }
        foreach (var arg in arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            start.ArgumentList.Add(arg);
        start.ArgumentList.Add(path);
        try
        {
            using var ffmpeg = Process.Start(start)!;
            var errors = ffmpeg.StandardError.ReadToEnd();
            ffmpeg.WaitForExit();
            // The Mac's ffmpeg is built without some encoders, so it can't make those files.
            if (OperatingSystem.IsMacOS() && errors.Contains("Unknown encoder")) return false;
            Assert.True(ffmpeg.ExitCode == 0, errors);
            return true;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            Assert.True(Environment.GetEnvironmentVariable("RMP_REQUIRE_FFMPEG") is null, "ffmpeg is needed");
            return false;
        }
    }
}
