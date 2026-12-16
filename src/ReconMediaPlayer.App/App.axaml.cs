using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ReconMediaPlayer.App.Updates;
using ReconMediaPlayer.App.Views;
using ReconMediaPlayer.Core.Playback;
using ReconMediaPlayer.Core.Session;

namespace ReconMediaPlayer.App;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Files and folders given on the command line, as "Open with" does.
            var args = desktop.Args ?? [];
            var window = new MainWindow(new PlayerEngine(), SessionStore.Default(), restoreQueue: args.Length == 0,
                updater: LooseUpdater.ForThisCopy() ?? (IUpdater)new Updater(Program.TestFeed));
            if (args.Length > 0) window.Opened += (_, _) => window.Model.Open(args);
            desktop.MainWindow = window;
        }
        base.OnFrameworkInitializationCompleted();
    }
}
