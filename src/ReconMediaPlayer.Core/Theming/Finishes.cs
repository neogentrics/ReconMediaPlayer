namespace ReconMediaPlayer.Core.Theming;

/// <summary>A fine repeating pattern laid over a bar, which a fill can't describe.</summary>
public enum Texture { None, Scanlines, Weave }

/// <summary>
/// One of recon-theme v0.6.0's looks on one kind of surface (light text or dark): a tint over the
/// theme's own fill, then a wash or a texture, with its own edge and shadows.
/// </summary>
public sealed record LookLayer(
    Rgba Tint, Fill? Wash, Texture Texture, Rgba TextureA, Rgba TextureB,
    Rgba Edge, string BarShadow, string SideShadow, string ButtonShadow)
{
    /// <summary>Every colour the layer can put over the tinted fill, clear included.</summary>
    public IReadOnlyList<Rgba> Over() =>
        new[] { Rgba.Clear, TextureA, TextureB }
            .Concat(Wash is { } w ? new[] { 0.0, .25, .5, .75, 1 }.Select(w.At).Concat(w.Stops.Select(s => s.Colour)) : [])
            .Distinct().ToList();

    /// <summary>The same layer at a share of its strength. The edge stays.</summary>
    public LookLayer At(double strength) => this with
    {
        Tint = Tint.WithAlpha(Tint.A * strength),
        TextureA = TextureA.WithAlpha(TextureA.A * strength),
        TextureB = TextureB.WithAlpha(TextureB.A * strength),
        Wash = Wash is { } w ? w with { Stops = w.Stops.Select(s => s with { Colour = s.Colour.WithAlpha(s.Colour.A * strength) }).ToList() } : null
    };
}

/// <summary>
/// Neon Glow, Matte, Retro CRT, Holographic and Carbon. recon-theme has these as CSS only, so they
/// are ported here by hand: every lightness, chroma, hue turn and alpha below is the one in the
/// file of the same name at v0.6.0 (theme/neon.css and the rest). Change them there first.
/// </summary>
public static class Finishes
{
    public static bool Has(Look look) => look is Look.Neon or Look.Matte or Look.Retro or Look.Holographic or Look.Carbon;

    public static LookLayer For(Theme theme, Look look, bool dark)
    {
        // --k-base: the accent, or the desk for Matte and Carbon; Obsidian's buttons start from its accent.
        var basis = theme.Page.Colour(look is Look.Matte or Look.Carbon && theme.Id != "obsidian" ? "desk" : "accent", "accent");
        var h = basis.Hue();
        // light-dark(oklch(from base L C h / a), oklch(from base L C h / a))
        Rgba Of(double l1, double c1, double a1, double l2, double c2, double a2, double turn = 0) =>
            Rgba.FromOklch(dark ? l2 : l1, dark ? c2 : c1, (h + turn + 360) % 360).WithAlpha(dark ? a2 : a1);
        Rgba Rgb(Rgba light, Rgba night) => dark ? night : light;
        static string Hex(Rgba c) => $"#{(byte)Math.Round(c.A * 255):X2}{c.R:X2}{c.G:X2}{c.B:X2}";
        static Rgba W(double a) => Rgba.White.WithAlpha(a);
        static Rgba K(double a) => Rgba.Black.WithAlpha(a);

        switch (look)
        {
            case Look.Neon:
            {
                var edge = Of(.56, .22, 1, .78, .22, 1);
                var bloom = Of(.62, .22, .28, .74, .25, .45);
                var soft = Of(.62, .2, .1, .74, .23, .14);
                return new(Of(.97, .02, .6, .13, .035, .6),
                    new Fill(180, [new Stop(soft, 0), new Stop(soft.WithAlpha(0), .45), new Stop(soft.WithAlpha(0), 1)]),
                    Texture.None, Rgba.Clear, Rgba.Clear, edge,
                    $"inset 0 -1 0 0 {Hex(edge)}, 0 0 14 0 {Hex(bloom)}", $"inset 0 -1 0 0 {Hex(edge)}",
                    $"0 0 9 0 {Hex(bloom)}, inset 0 1 0 0 #40FFFFFF");
            }
            case Look.Matte:
            {
                var edge = Of(.8, .025, 1, .36, .03, 1);
                var lip = Rgb(K(.14), K(.42));
                return new(Of(.96, .015, .7, .2, .02, .7), null, Texture.None, Rgba.Clear, Rgba.Clear, edge,
                    $"inset 0 -1 0 0 {Hex(edge)}, 0 1 0 0 {Hex(lip)}", $"inset 0 -1 0 0 {Hex(edge)}",
                    $"0 2 0 0 {Hex(lip)}");
            }
            case Look.Retro:
            {
                var edge = Of(.48, .16, 1, .8, .18, 1);
                var glow = Of(.55, .16, .16, .78, .2, .24);
                return new(Of(.95, .03, .6, .13, .035, .6), null,
                    Texture.Scanlines, Rgb(K(.035), K(.24)), Rgba.Clear, edge,
                    $"inset 0 0 10 0 {Hex(glow)}, 0 1 0 0 {Hex(edge)}", $"inset 0 0 10 0 {Hex(glow)}",
                    $"2 2 0 0 {Hex(edge.WithAlpha(.6))}");
            }
            case Look.Holographic:
            {
                var edge = Of(.65, .16, .65, .8, .16, .6, 40);
                var shine = $"inset 0 1 0 0 #59FFFFFF, inset 0 -1 0 0 {Hex(edge)}";
                return new(Of(.96, .03, .5, .17, .05, .5),
                    new Fill(125,
                    [
                        new Stop(Of(.88, .14, .24, .42, .18, .24, -55), 0),
                        new Stop(Of(.88, .14, .22, .42, .18, .24, 65), .48),
                        new Stop(Of(.9, .12, .2, .45, .14, .22, 170), 1)
                    ]),
                    Texture.None, Rgba.Clear, Rgba.Clear, edge,
                    $"{shine}, 0 2 10 0 {Hex(edge.WithAlpha(edge.A * .4))}", shine,
                    $"0 2 8 0 {Hex(edge)}, inset 0 1 0 0 #73FFFFFF");
            }
            case Look.Carbon:
            {
                var edge = Of(.65, .02, 1, .42, .02, 1);
                var metal = $"inset 0 1 0 0 #24FFFFFF, inset 0 -1 0 0 {Hex(edge)}";
                return new(Of(.9, .012, .5, .15, .012, .65), null,
                    Texture.Weave, Rgb(K(.04), W(.045)), Rgb(W(.16), K(.28)), edge,
                    $"{metal}, 0 2 6 0 #4D000000", metal,
                    "inset 0 1 0 0 #4DFFFFFF, 0 1 3 0 #73000000");
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(look));
        }
    }
}
