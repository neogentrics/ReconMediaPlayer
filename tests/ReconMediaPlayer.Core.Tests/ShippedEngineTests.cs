namespace ReconMediaPlayer.Core.Tests;

/// <summary>
/// Guards the trimmed Windows engine (docs/player-engine.md). Every VLC file carries its licence
/// as text, so a GPL one can be recognised. Does nothing on Mac and Linux, which ship no engine yet.
/// </summary>
public class ShippedEngineTests
{
    [Fact]
    public void NoShippedEngineFileIsGpl()
    {
        if (!OperatingSystem.IsWindows()) return;

        var folder = Path.Combine(AppContext.BaseDirectory, "libvlc", "win-x64");
        var files = Directory.GetFiles(folder, "*.dll", SearchOption.AllDirectories);
        Assert.True(files.Length > 100, $"Only {files.Length} engine files in {folder}");

        var gpl = files.Where(f => File.ReadAllBytes(f).AsSpan().IndexOf("GNU General Public License, version"u8) >= 0);
        Assert.Empty(gpl.Select(Path.GetFileName));
    }
}
