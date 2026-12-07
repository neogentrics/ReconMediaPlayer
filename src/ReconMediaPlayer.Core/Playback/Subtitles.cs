using System.Text.RegularExpressions;

namespace ReconMediaPlayer.Core.Playback;

/// <summary>A sound or subtitle track, with the engine's number and name for it.</summary>
public sealed record TrackInfo(int Id, string Name);

/// <summary>
/// How plain subtitles are drawn. A styled .ass file keeps its own look.
/// </summary>
/// <param name="Scale">Percent of normal size.</param>
/// <param name="Colour">As 0xRRGGBB.</param>
public sealed record SubtitleStyle(int Scale = 100, int Colour = 0xFFFFFF);

public static partial class SubtitleFiles
{
    private const int Most = 20;

    public static IReadOnlyList<string> Extensions { get; } = [".srt", ".vtt", ".ass", ".ssa"];

    public static bool IsSubtitle(string path) =>
        Extensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The subtitle files that belong to a video: the same name, or the same name with a language
    /// or the like in between ("film.srt", "film.en.srt", "film.pt-BR.forced.vtt").
    /// "film.part2.srt" belongs to "film.part2", not to "film".
    /// </summary>
    public static IReadOnlyList<string> Beside(string video)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(video));
        var name = Path.GetFileNameWithoutExtension(video);
        if (folder is null || !Directory.Exists(folder)) return [];

        try
        {
            return Directory.EnumerateFiles(folder)
                .Where(f => IsSubtitle(f) && Belongs(Path.GetFileNameWithoutExtension(f), name))
                .OrderBy(f => Path.GetFileNameWithoutExtension(f).Length != name.Length) // the exact name first
                .ThenBy(f => f, StringComparer.OrdinalIgnoreCase)
                .Take(Most)
                .ToList();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    private static bool Belongs(string subtitle, string video)
    {
        if (subtitle.Equals(video, StringComparison.OrdinalIgnoreCase)) return true;
        return subtitle.StartsWith(video + ".", StringComparison.OrdinalIgnoreCase)
            && Tags().IsMatch(subtitle[(video.Length + 1)..]);
    }

    [GeneratedRegex(@"^[\p{L}-]{2,12}(\.[\p{L}-]{2,12})?$")]
    private static partial Regex Tags();

    /// <summary>The address form of a local path, which the engine wants for subtitle files.</summary>
    internal static string Address(string path)
    {
        var parts = Path.GetFullPath(path).Replace(Path.DirectorySeparatorChar, '/').Split('/');
        var escaped = string.Join('/', parts.Select(p => p.EndsWith(':') ? p : Uri.EscapeDataString(p)));
        // "\\server\share" starts with two slashes, "C:" with none and "/home" with one.
        if (escaped.StartsWith("//", StringComparison.Ordinal)) return "file:" + escaped;
        return escaped.StartsWith('/') ? "file://" + escaped : "file:///" + escaped;
    }
}
