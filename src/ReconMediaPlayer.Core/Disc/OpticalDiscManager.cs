using System.IO;

namespace ReconMediaPlayer.Core.Disc;

public enum DiscType
{
    None,
    AudioCd,
    DvdVideo,
    DataDisc,
    BluRay
}

public class OpticalDiscInfo
{
    public required string DriveLetter { get; init; }
    public required string VolumeLabel { get; init; }
    public DiscType DiscType { get; init; }
    public string PlaybackUri { get; init; } = string.Empty;
}

public class OpticalDiscManager
{
    public static List<OpticalDiscInfo> ScanOpticalDrives()
    {
        var discs = new List<OpticalDiscInfo>();
        var drives = DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.CDRom && d.IsReady);

        foreach (var drive in drives)
        {
            var root = drive.RootDirectory.FullName;
            var discType = DetectDiscType(root);
            var playbackUri = discType switch
            {
                DiscType.AudioCd => $"cdda://{drive.Name.TrimEnd('\\')}",
                DiscType.DvdVideo => $"dvdnav://{drive.Name.TrimEnd('\\')}",
                _ => root
            };

            discs.Add(new OpticalDiscInfo
            {
                DriveLetter = drive.Name,
                VolumeLabel = string.IsNullOrWhiteSpace(drive.VolumeLabel) ? "Optical Disc" : drive.VolumeLabel,
                DiscType = discType,
                PlaybackUri = playbackUri
            });
        }

        return discs;
    }

    private static DiscType DetectDiscType(string root)
    {
        if (Directory.Exists(Path.Combine(root, "VIDEO_TS")))
            return DiscType.DvdVideo;

        if (Directory.Exists(Path.Combine(root, "BDMV")))
            return DiscType.BluRay;

        // Check for Audio CD (standard filesystem typically empty or CDA tracks on Windows)
        var cdaFiles = Directory.GetFiles(root, "*.cda", SearchOption.TopDirectoryOnly);
        if (cdaFiles.Length > 0)
            return DiscType.AudioCd;

        return DiscType.DataDisc;
    }
}
