namespace ReconMediaPlayer.Core.Windows;

/// <summary>
/// The app was renamed from Recon Media Player to RT Media Player, with a new installer id, so
/// an old alpha stays installed beside this one and cannot update into it.
/// </summary>
public static class OldInstall
{
    /// <summary>The folder the old installer made, under the person's local app data.</summary>
    public const string Folder = "ReconTowers.ReconMediaPlayer";

    public const string Notice =
        "The old Recon Media Player is still installed. Uninstall it from Windows' list of installed apps; your queue and settings stay.";

    public static bool Remains(string localAppData) =>
        !string.IsNullOrEmpty(localAppData) && Directory.Exists(Path.Combine(localAppData, Folder));
}
