using System.IO;
using System.Text;
using ReconMediaPlayer.Core.Playback;

namespace ReconMediaPlayer.Library;

public class PlaylistManager
{
    public static List<MediaTrack> LoadM3U(string filePath)
    {
        var tracks = new List<MediaTrack>();
        foreach (var line in File.ReadAllLines(filePath))
        {
            var trimmed = line.Trim();
            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#")) continue;

            tracks.Add(new MediaTrack
            {
                PathOrUri = trimmed,
                Title = Path.GetFileNameWithoutExtension(trimmed)
            });
        }
        return tracks;
    }

    public static void SaveM3U(string filePath, IEnumerable<MediaTrack> tracks)
    {
        var sb = new StringBuilder();
        sb.AppendLine("#EXTM3U");
        foreach (var t in tracks)
        {
            sb.AppendLine($"#EXTINF:{(int)t.Duration.TotalSeconds},{t.Artist} - {t.Title}");
            sb.AppendLine(t.PathOrUri);
        }
        File.WriteAllText(filePath, sb.ToString());
    }
}
