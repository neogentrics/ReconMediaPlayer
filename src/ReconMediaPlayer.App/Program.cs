using Avalonia;
using ReconMediaPlayer.Core.Windows;
using System;

namespace ReconMediaPlayer.App;

internal class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Adds the app to Windows' "Open with" list, or takes it out, and does nothing else.
        if (args is ["--register-open-with" or "--unregister-open-with"])
        {
            if (OperatingSystem.IsWindows())
                OpenWith.Apply(args[0] == "--register-open-with", Environment.ProcessPath!);
            return;
        }
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
