using System.Globalization;

namespace ReconMediaPlayer.Core.Theming;

/// <summary>A colour with its see-through amount, as CSS writes them.</summary>
public readonly record struct Rgba(byte R, byte G, byte B, double A = 1)
{
    public static Rgba White { get; } = new(255, 255, 255);

    public static Rgba Black { get; } = new(0, 0, 0);

    /// <summary>The near-black the finishes shade with.</summary>
    public static Rgba Shade { get; } = new(11, 11, 11);

    public static Rgba Clear { get; } = new(0, 0, 0, 0);

    public Rgba WithAlpha(double alpha) => this with { A = Math.Clamp(alpha, 0, 1) };

    /// <summary>What is seen with this painted over a solid colour.</summary>
    public Rgba Over(Rgba below) => new(
        Mix(R, below.R, A), Mix(G, below.G, A), Mix(B, below.B, A));

    private static byte Mix(byte top, byte bottom, double alpha) =>
        (byte)Math.Round(top * alpha + bottom * (1 - alpha));

    /// <summary>The WCAG contrast of two solid colours, 1 to 21.</summary>
    public static double Contrast(Rgba a, Rgba b)
    {
        var (high, low) = (a.Luminance(), b.Luminance());
        if (high < low) (high, low) = (low, high);
        return (high + 0.05) / (low + 0.05);
    }

    private double Luminance() => 0.2126 * Linear(R) + 0.7152 * Linear(G) + 0.0722 * Linear(B);

    private static double Linear(byte value)
    {
        var c = value / 255.0;
        return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
    }

    /// <summary>How light the colour looks, 0 to 1 (the L of OKLab).</summary>
    public double Lightness()
    {
        var (r, g, b) = (Linear(R), Linear(G), Linear(B));
        var l = Math.Cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b);
        var m = Math.Cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b);
        var s = Math.Cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);
        return 0.2104542553 * l + 0.7936177850 * m - 0.0040720468 * s;
    }

    // The a and b of OKLab.
    private (double A, double B) Opponent()
    {
        var (r, g, b) = (Linear(R), Linear(G), Linear(B));
        var l = Math.Cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b);
        var m = Math.Cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b);
        var s = Math.Cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);
        return (1.9779984951 * l - 2.428592205 * m + 0.4505937099 * s, 0.0259040371 * l + 0.7827717662 * m - 0.808675766 * s);
    }

    /// <summary>How strong the colour is in OKLCH.</summary>
    public double Chroma() => Opponent() is var (a, b) ? Math.Sqrt(a * a + b * b) : 0;

    /// <summary>The hue of the colour in OKLCH, in degrees; 0 for a grey.</summary>
    public double Hue() =>
        Opponent() is var (a, b) && Math.Sqrt(a * a + b * b) >= 0.0005 ? (Math.Atan2(b, a) * 180 / Math.PI + 360) % 360 : 0;

    /// <summary>
    /// A colour from OKLCH, as recon-theme's scripts/crystal-values.mjs works it: the chroma is
    /// brought down until a screen can show it.
    /// </summary>
    public static Rgba FromOklch(double lightness, double chroma, double hue)
    {
        for (var c = chroma; ; c -= 0.002)
        {
            var radians = hue * Math.PI / 180;
            var a = Math.Max(0, c) * Math.Cos(radians);
            var b = Math.Max(0, c) * Math.Sin(radians);
            var l = Math.Pow(lightness + 0.3963377774 * a + 0.2158037573 * b, 3);
            var m = Math.Pow(lightness - 0.1055613458 * a - 0.0638541728 * b, 3);
            var s = Math.Pow(lightness - 0.0894841775 * a - 1.291485548 * b, 3);
            double[] rgb =
            [
                4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s,
                -1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s,
                -0.0041960863 * l - 0.7034186147 * m + 1.707614701 * s
            ];
            if (c <= 0 || rgb.All(v => v is >= -0.0005 and <= 1.0005))
                return new Rgba(Channel(rgb[0]), Channel(rgb[1]), Channel(rgb[2]));
        }

        static byte Channel(double v)
        {
            v = Math.Clamp(v, 0, 1);
            return (byte)Math.Round(255 * (v <= 0.0031308 ? 12.92 * v : 1.055 * Math.Pow(v, 1 / 2.4) - 0.055));
        }
    }

    /// <summary>This colour mixed with another, in sRGB, as CSS color-mix does: <paramref name="share"/> of this one.</summary>
    public Rgba Mix(double share, Rgba other) => new(
        (byte)Math.Round(R * share + other.R * (1 - share)),
        (byte)Math.Round(G * share + other.G * (1 - share)),
        (byte)Math.Round(B * share + other.B * (1 - share)));

    /// <summary>#rgb, #rrggbb, #rrggbbaa, rgb(), rgba(), white, black or transparent.</summary>
    public static bool TryParse(string text, out Rgba colour)
    {
        colour = Clear;
        text = text.Trim();
        if (text == "transparent") return true;
        if (text is "white" or "black")
        {
            colour = text == "white" ? White : new Rgba(0, 0, 0);
            return true;
        }
        if (text.StartsWith('#'))
        {
            var hex = text[1..];
            if (hex.Length == 3) hex = string.Concat(hex.Select(c => new string(c, 2)));
            if (hex.Length is not (6 or 8) || !hex.All(Uri.IsHexDigit)) return false;
            colour = new Rgba(Byte(0), Byte(2), Byte(4), hex.Length == 8 ? Byte(6) / 255.0 : 1);
            return true;

            byte Byte(int at) => byte.Parse(hex.AsSpan(at, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }
        if (!text.StartsWith("rgb", StringComparison.Ordinal) || !text.EndsWith(')')) return false;
        var parts = text[(text.IndexOf('(') + 1)..^1].Split(',', StringSplitOptions.TrimEntries);
        var values = new double[4] { 0, 0, 0, 1 };
        if (parts.Length is not (3 or 4)) return false;
        for (var i = 0; i < parts.Length; i++)
            if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]))
                return false;
        colour = new Rgba((byte)values[0], (byte)values[1], (byte)values[2], values[3]);
        return true;
    }
}

public sealed record Stop(Rgba Colour, double Offset);

/// <summary>A flat colour (one stop) or a straight gradient, with the CSS meaning of the angle.</summary>
public sealed record Fill(double Angle, IReadOnlyList<Stop> Stops)
{
    public static Fill Solid(Rgba colour) => new(180, [new Stop(colour, 0)]);

    /// <summary>The colour part way along, from 0 to 1.</summary>
    public Rgba At(double offset)
    {
        var next = Stops.FirstOrDefault(s => s.Offset >= offset);
        if (next is null) return Stops[^1].Colour;
        var before = Stops.LastOrDefault(s => s.Offset <= offset);
        if (before is null || next.Offset <= before.Offset) return next.Colour;
        var part = (offset - before.Offset) / (next.Offset - before.Offset);
        var (a, b) = (before.Colour, next.Colour);
        return new Rgba(
            (byte)Math.Round(a.R + (b.R - a.R) * part),
            (byte)Math.Round(a.G + (b.G - a.G) * part),
            (byte)Math.Round(a.B + (b.B - a.B) * part),
            a.A + (b.A - a.A) * part);
    }
}
