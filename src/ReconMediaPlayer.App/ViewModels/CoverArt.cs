using Avalonia.Media.Imaging;
using SkiaSharp;

namespace ReconMediaPlayer.App.ViewModels;

internal static class CoverArt
{
    private const long MaxPixels = 40_000_000;

    /// <summary>Null for anything that isn't a picture of a sensible size.</summary>
    public static Bitmap? Decode(byte[]? bytes)
    {
        if (bytes is null) return null;
        try
        {
            // A small file can claim an enormous picture, so look at its size before decoding it.
            using (var data = SKData.CreateCopy(bytes))
            using (var codec = SKCodec.Create(data))
            {
                if (codec is null || (long)codec.Info.Width * codec.Info.Height > MaxPixels) return null;
            }
            using var stream = new MemoryStream(bytes);
            return Bitmap.DecodeToWidth(stream, 512);
        }
        catch (Exception)
        {
            return null;
        }
    }
}
