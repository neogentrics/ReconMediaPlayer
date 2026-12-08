using Avalonia;
using ReconMediaPlayer.App.Updates;
using ReconMediaPlayer.Core.Windows;
using System;
using Velopack;

namespace ReconMediaPlayer.App;

internal class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Must come first: the installer and updater start the app to do their own jobs.
        // Installing by itself at start-up is off, because that would close another window
        // that is playing; updates go in on request or when the app is closed.
        var installer = VelopackApp.Build().SetAutoApplyOnStartup(false);
        if (OperatingSystem.IsWindows())
        {
            installer
                .OnAfterInstallFastCallback(_ => Offer(true))
                .OnAfterUpdateFastCallback(_ => Offer(true))
                .OnBeforeUninstallFastCallback(_ => Offer(false));
        }
        installer.Run();

        // Updates an installed copy now and closes, without a window.
        if (args is ["--update"])
        {
            var updater = new Updater(TestFeed);
            if (updater.FetchAsync().GetAwaiter().GetResult() is not null) updater.InstallAfterExit();
            return;
        }
        // Adds the app to Windows' "Open with" list, or takes it out, and does nothing else.
        if (args is ["--register-open-with" or "--unregister-open-with"])
        {
            Offer(args[0] == "--register-open-with");
            return;
        }
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // In or out of Windows' "Open with" list.
    private static void Offer(bool add)
    {
        if (OperatingSystem.IsWindows()) OpenWith.Apply(add, Environment.ProcessPath!);
    }

    /// <summary>For proving updates work: a folder of test builds to update from.</summary>
    public static string? TestFeed => Environment.GetEnvironmentVariable("RMP_UPDATE_FEED");

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
