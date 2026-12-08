using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReconMediaPlayer.App.Updates;

namespace ReconMediaPlayer.App.ViewModels;

// The suite's one update notice: a card when a version is ready, "Later" puts it away until the
// next start or a newer one, and a dot and a Help entry stay.
public partial class MainViewModel
{
    private string? _later;
    private bool _looking;

    public IUpdater? Updater { get; set; }

    public string VersionText => Updater?.Version is { } version
        ? $"Version {version}"
        : "This copy doesn't update itself.";

    [ObservableProperty] private bool _checkUpdates = true;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ReadyText), nameof(RestartText))]
    private string? _readyVersion;
    [ObservableProperty] private bool _showUpdateCard;
    [ObservableProperty] private bool _updatePutOff;

    public string ReadyText => $"Version {ReadyVersion} is ready to install.";

    public string RestartText => $"Restart to update ({ReadyVersion})";

    /// <param name="asked">The person chose "Check for updates", so say what came of it.</param>
    public async Task LookForUpdate(bool asked)
    {
        if (Updater?.Version is null)
        {
            if (asked) Message = "This copy doesn't update itself.";
            return;
        }
        if (_looking) return;
        _looking = true;
        try
        {
            var ready = await Updater.FetchAsync();
            if (asked) _later = null;
            ReadyVersion = ready;
            UpdateNotice();
            if (asked && ready is null) Message = "You have the newest version.";
        }
        catch (Exception)
        {
            // No connection, or nothing released yet. Only worth saying to someone who asked.
            if (asked) Message = "Couldn't check for updates.";
        }
        finally
        {
            _looking = false;
        }
    }

    [RelayCommand]
    private void Later()
    {
        _later = ReadyVersion;
        UpdateNotice();
    }

    private void UpdateNotice()
    {
        ShowUpdateCard = ReadyVersion is not null && ReadyVersion != _later;
        UpdatePutOff = ReadyVersion is not null && ReadyVersion == _later;
    }
}
