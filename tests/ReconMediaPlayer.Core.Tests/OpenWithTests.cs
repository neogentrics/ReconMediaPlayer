using Microsoft.Win32;
using ReconMediaPlayer.Core.Windows;

namespace ReconMediaPlayer.Core.Tests;

public class OpenWithTests
{
    private const string Exe = @"C:\Apps\RT Media Player\RTMediaPlayer.exe";

    [Fact]
    public void ItOffersItselfAndTakesOverNothing()
    {
        var entries = OpenWith.Entries(Exe);

        foreach (var type in new[] { ".mp3", ".mkv", ".m3u8" })
        {
            Assert.Contains(entries, e => e.Key == $@"Classes\{type}\OpenWithProgids");
            // Writing to the type's own key is what would make it the default.
            Assert.DoesNotContain(entries, e => e.Key == $@"Classes\{type}");
        }
        Assert.DoesNotContain(entries, e => e.Key.Contains("UserChoice"));
        Assert.Contains(entries, e => e.Key == @"Classes\RTMediaPlayer.Audio\shell\open\command"
                                      && e.Value == $"\"{Exe}\" \"%1\"");
        Assert.Contains(entries, e => e.Key == @"Classes\Applications\RTMediaPlayer.exe\SupportedTypes");
    }

    [Fact]
    public void OnWindowsItGoesInAndComesOutLeavingOthersAlone()
    {
        if (!OperatingSystem.IsWindows()) return;
        // A made-up "Software" key, so the real settings of this computer are not touched.
        var name = $@"Software\RTMediaPlayerTest-{Guid.NewGuid():N}";
        using var software = Registry.CurrentUser.CreateSubKey(name);
        try
        {
            using (var other = software.CreateSubKey(@"Classes\.mp3")) other.SetValue("", "Other.Player");
            using (var other = software.CreateSubKey(@"Classes\.mp3\OpenWithProgids")) other.SetValue("Other.Player", "");

            OpenWith.Register(software, Exe);

            using (var type = software.OpenSubKey(@"Classes\.mp3")!)
                Assert.Equal("Other.Player", type.GetValue(""));
            using (var offers = software.OpenSubKey(@"Classes\.mp3\OpenWithProgids")!)
                Assert.Contains("RTMediaPlayer.Audio", offers.GetValueNames());

            OpenWith.Unregister(software, Exe);

            using (var offers = software.OpenSubKey(@"Classes\.mp3\OpenWithProgids")!)
                Assert.Equal(["Other.Player"], offers.GetValueNames());
            Assert.Null(software.OpenSubKey(@"Classes\RTMediaPlayer.Audio"));
            Assert.Null(software.OpenSubKey(@"Classes\Applications\RTMediaPlayer.exe"));
        }
        finally
        {
            Registry.CurrentUser.DeleteSubKeyTree(name, throwOnMissingSubKey: false);
        }
    }
}
