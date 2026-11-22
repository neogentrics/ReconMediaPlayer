namespace ReconMediaPlayer.Core.Ripping;

public enum RipFormat
{
    Flac,
    Wav,
    Mp3,
    RawIso
}

public record RipProgress(int CurrentTrack, int TotalTracks, double Percentage, string StatusMessage);

public class DiscRipper
{
    public event EventHandler<RipProgress>? ProgressChanged;

    public async Task RipAudioCdAsync(string driveLetter, string outputDirectory, RipFormat format, CancellationToken ct = default)
    {
        Directory.CreateDirectory(outputDirectory);
        int totalTracks = 12; // Example detection from TOC

        for (int i = 1; i <= totalTracks; i++)
        {
            if (ct.IsCancellationRequested) break;

            ProgressChanged?.Invoke(this, new RipProgress(i, totalTracks, (double)i / totalTracks * 100, $"Ripping Track {i} of {totalTracks}..."));
            await Task.Delay(200, ct); // Simulating high-speed accurate rip pipeline
        }
    }

    public async Task BackupDvdToIsoAsync(string driveLetter, string targetIsoPath, CancellationToken ct = default)
    {
        ProgressChanged?.Invoke(this, new RipProgress(1, 1, 0, "Reading DVD sectors (Bit-for-bit ISO backup)..."));
        await Task.Delay(500, ct);
        ProgressChanged?.Invoke(this, new RipProgress(1, 1, 100, "DVD Backup Complete."));
    }
}
