namespace ReconMediaPlayer.Core.Playback;

/// <summary>What a file says about itself. Any part may be missing.</summary>
/// <param name="Cover">The picture as stored in the file, not yet checked or decoded.</param>
public sealed record MediaTags(string? Title, string? Artist, string? Album, byte[]? Cover, TimeSpan Length = default)
{
    private const int MaxText = 300;
    private const int MaxCover = 16 * 1024 * 1024;

    public static MediaTags None { get; } = new(null, null, null, null);

    /// <summary>Never throws: a file with no tags, or broken ones, gives <see cref="None"/>.</summary>
    public static MediaTags Read(string path)
    {
        try
        {
            using var file = TagLib.File.Create(path, TagLib.ReadStyle.Average | TagLib.ReadStyle.PictureLazy);
            var tag = file.Tag;
            return new MediaTags(
                Text(tag.Title),
                Text(string.Join(", ", tag.Performers)) ?? Text(tag.FirstAlbumArtist),
                Text(tag.Album),
                Picture(tag.Pictures),
                file.Properties?.Duration ?? TimeSpan.Zero);
        }
        // The reader meets files from anywhere, and a bad one can fail in many ways.
        catch (Exception)
        {
            return None;
        }
    }

    private static string? Text(string? value)
    {
        var text = value?.ReplaceLineEndings(" ").Replace("\0", "").Trim();
        if (string.IsNullOrEmpty(text)) return null;
        return text.Length > MaxText ? text[..MaxText] : text;
    }

    private static byte[]? Picture(TagLib.IPicture[] pictures)
    {
        // The front cover if one is marked as that, otherwise the first picture.
        var picture = pictures.FirstOrDefault(p => p.Type == TagLib.PictureType.FrontCover)
            ?? pictures.FirstOrDefault(p => p.Type != TagLib.PictureType.NotAPicture);
        var data = picture?.Data?.Data;
        return data is { Length: > 0 and <= MaxCover } ? data : null;
    }
}
