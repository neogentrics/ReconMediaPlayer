using System.Text.Json;

namespace ReconMediaPlayer.Core.Theming;

/// <summary>One layer of Crystal in one theme: the colours its facets, cut, edges and glow are made of.</summary>
public sealed record CrystalLayer(
    Rgba Tint, Rgba FacetCyan, Rgba FacetViolet, Rgba FacetWhite,
    Rgba CutHigh, Rgba CutMiddle, Rgba CutShade, Rgba CutLow,
    Rgba Edge, Rgba UnderEdge, Rgba Glow, Rgba Rim, Rgba Well);

/// <summary>The button colour of a theme, with the seven colours of a round button's rim.</summary>
public sealed record ButtonColour(Rgba Fill, Rgba Ink, IReadOnlyList<Rgba> Rim);

/// <summary>
/// What recon-theme v0.5.0 works out for one theme and one kind of surface (light text or dark),
/// read from its crystal-colors.json: the Crystal layers, and the colour buttons now take in
/// every look. A theme that asks to be flat has none.
/// </summary>
public sealed record CrystalSet(CrystalLayer Bars, CrystalLayer Tabs, CrystalLayer Side, CrystalLayer Panels, ButtonColour Button, ButtonColour? Selected = null);

/// <summary>Crystal's shapes, from recon-theme's crystal.json.</summary>
public static class Crystal
{
    /// <summary>How wide a round button's rim is, in pixels.</summary>
    public const double RimWidth = 4;

    /// <summary>How much of its alpha a dialog or pop-up takes of a layer's tint, over the page.</summary>
    public const double PanelStrength = 0.55;

    /// <summary>Where the conic rims start, in degrees.</summary>
    public const double RoundFrom = 30;
    public const double PlayFrom = 10;

    /// <summary>The bright edge round play button wears.</summary>
    public static Rgba PlayEdge { get; } = new(0xe9, 0xfb, 0xff);

    private static readonly Lazy<JsonElement> Colours = new(() => JsonDocument.Parse(ReconThemes.Text("crystal-colors.json")).RootElement);
    private static readonly Lazy<JsonElement> Shapes = new(() => JsonDocument.Parse(ReconThemes.Text("crystal.json")).RootElement);

    /// <summary>The theme's colours for a surface with light text (dark) or dark text; null for a flat theme.</summary>
    public static CrystalSet? For(Theme theme, bool dark, bool sapphire = false)
    {
        // Sapphire is blue over every theme, with orange buttons; a flat theme has neither.
        if (!Colours.Value.GetProperty("themes").TryGetProperty(theme.Id, out var themed)) return null;
        if (sapphire) themed = Colours.Value.GetProperty("sapphire");
        var kind = themed.GetProperty(dark ? "dark" : "light");
        var selected = sapphire && themed.TryGetProperty("selected", out var chosen)
            ? new ButtonColour(Hex(chosen.GetProperty("fill").GetString()!), Hex(chosen.GetProperty("ink").GetString()!), [])
            : null;
        return new CrystalSet(Layer(kind, "bars"), Layer(kind, "tabs"), Layer(kind, "side"), Layer(kind, "panels"), Button(kind.GetProperty("button")), selected);
    }

    private static Rgba Hex(string text) => Rgba.TryParse(text, out var c) ? c : Rgba.Clear;

    /// <summary>The slanted facets of light, over the cut, the cut, and so on, as one fill.</summary>
    public static Fill Facets(CrystalLayer layer) => Stops("facets", layer);

    /// <summary>The bar's cut: lit above, split sharply across the middle.</summary>
    public static Fill Cut(CrystalLayer layer) => Stops("cut", layer);

    /// <summary>
    /// What the play button is made of, in the accent: its centre, the words on it and the
    /// seven colours of its rim, which is mixed from the accent.
    /// </summary>
    public static (Rgba Centre, Rgba Ink, IReadOnlyList<Rgba> Rim) Play(Rgba accent, bool dark)
    {
        var hue = accent.Hue();
        var chroma = accent.Chroma();
        var centre = Rgba.FromOklch(dark ? 0.86 : 0.45, chroma, hue);
        var ink = dark ? Rgba.FromOklch(0.2, 0.04, hue) : Rgba.White;
        var rim = Shapes.Value.GetProperty("playButton").GetProperty("rim").EnumerateArray().Select(entry =>
        {
            var share = entry[0].GetDouble();
            var other = Rgba.TryParse(entry[1].GetString()!, out var c) ? c : Rgba.White;
            return share == 0 ? other : accent.Mix(share / 100, other);
        }).ToList();
        return (centre, ink, rim);
    }

    private static CrystalLayer Layer(JsonElement kind, string name)
    {
        var layer = kind.GetProperty(name);
        Rgba Of(string key) => Rgba.TryParse(layer.GetProperty(key).GetString()!, out var c) ? c : Rgba.Clear;
        return new CrystalLayer(Of("tint"), Of("facet-cyan"), Of("facet-violet"), Of("facet-white"),
            Of("cut-high"), Of("cut-middle"), Of("cut-shade"), Of("cut-low"),
            Of("edge"), Of("under-edge"), Of("glow"), Of("rim"), Of("well"));
    }

    private static ButtonColour Button(JsonElement button)
    {
        Rgba Of(string text) => Rgba.TryParse(text, out var c) ? c : Rgba.Clear;
        return new ButtonColour(
            Of(button.GetProperty("fill").GetString()!),
            Of(button.GetProperty("ink").GetString()!),
            button.GetProperty("rim").EnumerateArray().Select(e => Of(e.GetString()!)).ToList());
    }

    private static Fill Stops(string name, CrystalLayer layer)
    {
        var spec = Shapes.Value.GetProperty(name);
        Rgba Named(string? key) => key switch
        {
            null => Rgba.Clear,
            "facet-cyan" => layer.FacetCyan,
            "facet-violet" => layer.FacetViolet,
            "facet-white" => layer.FacetWhite,
            "cut-high" => layer.CutHigh,
            "cut-middle" => layer.CutMiddle,
            "cut-shade" => layer.CutShade,
            "cut-low" => layer.CutLow,
            _ => throw new InvalidDataException($"Crystal has no colour {key}.")
        };
        return new Fill(
            spec.GetProperty("angle").GetDouble(),
            spec.GetProperty("stops").EnumerateArray()
                .Select(s => new Stop(Named(s[1].ValueKind == JsonValueKind.Null ? null : s[1].GetString()), s[0].GetDouble() / 100))
                .ToList());
    }
}
