using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ReconMediaPlayer.App.Views;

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
            var window = new MainWindow();
            // Files and folders given on the command line, as "Open with" does.
            if (desktop.Args is { Length: > 0 } args) window.Opened += (_, _) => window.Model.Open(args);
            desktop.MainWindow = window;
        }
        base.OnFrameworkInitializationCompleted();
    }
}
