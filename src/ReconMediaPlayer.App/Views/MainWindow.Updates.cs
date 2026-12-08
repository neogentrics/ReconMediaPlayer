using Avalonia.Threading;

namespace ReconMediaPlayer.App.Views;

public partial class MainWindow
{
    // Shortly after starting, then twice a day for a window left open.
    private readonly DispatcherTimer _updates = new() { Interval = TimeSpan.FromSeconds(8) };

    private void SetUpUpdates()
    {
        RestartButton.Click += (_, _) => RestartToUpdate();
        var help = (Avalonia.Controls.Flyout)HelpButton.Flyout!;
        var items = ((Avalonia.Controls.Panel)help.Content!).Children;
        foreach (var button in items.OfType<Avalonia.Controls.Button>())
        {
            if (button.Name == "CheckNowButton") button.Click += async (_, _) => { help.Hide(); await Model.LookForUpdate(asked: true); };
            if (button.Name == "HelpRestartButton") button.Click += (_, _) => RestartToUpdate();
        }
        _updates.Tick += async (_, _) =>
        {
            _updates.Interval = TimeSpan.FromHours(12);
            if (Model.CheckUpdates) await Model.LookForUpdate(asked: false);
        };
        Opened += (_, _) =>
        {
            if (Model.Updater?.Version is not null) _updates.Start();
        };
        Closed += (_, _) =>
        {
            _updates.Stop();
            if (Model.ReadyVersion is not null) Model.Updater?.InstallAfterExit();
        };
    }

    public void RestartToUpdate()
    {
        // The restart doesn't close the window the usual way, so the place is noted here.
        if (_store is not null) Keep();
        Model.Updater?.RestartAndInstall();
    }

    // Not over a picture filling the screen: it waits until that is left.
    private void PlaceUpdateCard() => UpdateCard.IsVisible = Model.ShowUpdateCard && !IsFullScreen;
}
