namespace ReconMediaPlayer.Core.Theming;

/// <summary>
/// The finish that gives the player depth: chrome bars with a hard line of light across them, a
/// recessed glass screen, a sunken dock for the transport buttons, raised round buttons and a
/// glossy orb to play with. All of it is worked out from the theme, and each layer is weakened
/// where it would make words or marks hard to see. A theme that asks to be flat (High Contrast)
/// gets plain solid shapes with clear edges.
/// </summary>
public sealed record Depth(
    bool Flat,
    double Grain,
    Fill Bar,
    Fill Menu,
    Fill Side,
    Fill Dock,
    Fill Plate,
    Rgba Rim,
    Rgba Mark,
    Rgba OrbLight,
    Rgba OrbMiddle,
    Rgba OrbDark,
    Rgba OrbMark,
    Rgba Ring,
    Fill Picked,
    Rgba PickedText,
    Rgba ScreenCentre,
    Rgba ScreenMiddle,
    Rgba ScreenEdge,
    Rgba ScreenText,
    Rgba ScreenSoft,
    Rgba ScreenAccent,
    Rgba Groove)
{
    /// <summary>How far out from the orb's light its own colour is reached, from 0 to 1.</summary>
    public const double OrbMiddleAt = 0.5;

    private static readonly Rgba Black = new(0, 0, 0);

    // Words sit between these heights of a bar; its very top and bottom edges are only light.
    private static readonly double[] WhereWordsSit = [0.2, 0.35, 0.49, 0.5, 0.65, 0.8];

    public static Depth For(Theme theme, Skin skin, Look look)
    {
        // What shows through a see-through bar.
        var behind = skin.Desk is { } desk
            ? new[] { 0.0, .25, .5, .75, 1 }.Select(desk.At).Concat(desk.Stops.Select(s => s.Colour))
                .Select(c => c.Over(skin.Page)).ToList()
            : [skin.Page];
        // The bar's own colour made solid, over whichever part of the backdrop its words like best.
        Rgba Solidly(Fill own) => behind.Select(b => own.At(0.5).Over(b))
            .MaxBy(c => Rgba.Contrast(skin.BarText.Over(c), c));
        var chrome = Solidly(skin.Bar.Base);
        var side = Solidly(skin.Side.Base);
        var words = skin.BarText.Over(chrome);
        var accent = skin.BarAccent.Over(chrome);
        var flat = theme.Flat;
        var dark = skin.PanelDark;

        var orbMark = Rgba.Contrast(skin.BarOnAccent, accent) >= 3 ? skin.BarOnAccent
            : Rgba.Contrast(Rgba.White, accent) >= Rgba.Contrast(Black, accent) ? Rgba.White
            : Black;

        // A picked row is the accent, deepened (or paled) until its words read on all of it.
        var pickedText = Rgba.Contrast(Rgba.White, accent) >= Rgba.Contrast(Black, accent) ? Rgba.White : Black;
        var picked = accent;
        for (var step = 0; step < 20 && Rgba.Contrast(pickedText, picked) < 5.5; step++)
            picked = (pickedText == Rgba.White ? Black : Rgba.White).WithAlpha(0.08).Over(picked);

        // The screen is dark glass in every theme, tinted by the accent.
        var night = new Rgba(8, 6, 12);
        var centre = accent.WithAlpha(0.34).Over(new Rgba(20, 14, 30));
        var middle = accent.WithAlpha(0.12).Over(new Rgba(17, 11, 26));
        var screenText = new Rgba(244, 240, 246);
        var screenSoft = new Rgba(198, 190, 208);
        for (var step = 0; step < 20 && Rgba.Contrast(screenSoft, centre) < 4.5; step++) centre = Black.WithAlpha(0.15).Over(centre);
        var gold = theme.Panel.Colour("accent-2", "accent").Over(night);
        for (var step = 0; step < 20 && Rgba.Contrast(gold, centre) < 4.5; step++) gold = Rgba.White.WithAlpha(0.15).Over(gold);

        if (flat)
        {
            var plain = Fill.Solid(chrome);
            return new Depth(true, 0, plain, plain, Fill.Solid(side), plain, plain, words, words,
                accent, accent, accent, orbMark, words, Fill.Solid(accent), orbMark,
                Black, Black, Black, Rgba.White, Rgba.White, Rgba.White, words.WithAlpha(0.45));
        }

        var shine = look == Look.Metallic ? 1.3 : 1.0;
        var glass = look == Look.Glass ? 0.86 : 1.0;

        var bar = Fit(strength => dark
            ? Down((Light(chrome, .38 * shine * strength), 0), (Light(chrome, .17 * shine * strength), .08),
                   (Light(chrome, .08 * strength), .49), (Shaded(chrome, .38 * strength), .5),
                   (Shaded(chrome, .18 * strength), .82), (Light(chrome, .09 * strength), 1))
            : Down((Light(chrome, .95 * strength), 0), (Light(chrome, .70 * strength), .08),
                   (Light(chrome, .35 * strength), .49), (Shaded(chrome, .09 * strength), .5),
                   (Shaded(chrome, .03 * strength), .82), (Light(chrome, .45 * strength), 1)), words, glass, behind);
        var menu = Fit(strength => dark
            ? Down((Light(chrome, .13 * shine * strength), 0), (Shaded(chrome, .12 * strength), 1))
            : Down((Light(chrome, .80 * strength), 0), (Shaded(chrome, .07 * strength), 1)), words, glass, behind);
        var panel = Fit(strength => dark
            ? Down((Light(side, .12 * shine * strength), 0), (Shaded(side, .20 * strength), .4), (Shaded(side, .40 * strength), 1))
            : Down((Light(side, .70 * strength), 0), (side, .4), (Shaded(side, .08 * strength), 1)),
            skin.BarText.Over(side), glass, behind, [0, .2, .4, .6, .8, 1]);
        var dock = dark
            ? Down((Shaded(chrome, .60), 0), (Shaded(chrome, .18), 1))
            : Down((Shaded(chrome, .22), 0), (Shaded(chrome, .05), 1));

        // The button face: lit from above, with the same hard line as the bars.
        var mark = words;
        var plate = Fill.Solid(chrome);
        foreach (var strength in new[] { 1, 0.75, 0.5, 0.25 })
        {
            var candidate = dark
                ? Down((Light(chrome, .46 * strength), 0), (Light(chrome, .20 * strength), .45),
                       (Shaded(chrome, .12 * strength), .52), (Light(chrome, .10 * strength), 1))
                : Down((Rgba.White, 0), (Light(chrome, .60 * strength), .45),
                       (Shaded(chrome, .12 * strength), .52), (Light(chrome, .35 * strength), 1));
            if (new[] { .25, .45, .52, .75 }.Any(at => Rgba.Contrast(mark, candidate.At(at)) < 3)) continue;
            plate = candidate;
            break;
        }

        var pickedFill = Down((Light(picked, .14), 0), (picked, .49), (Shaded(picked, .24), .5), (Shaded(picked, .06), 1));
        if (new[] { .2, .35, .49, .5, .65, .8 }.Any(at => Rgba.Contrast(pickedText, pickedFill.At(at)) < 4.5)) pickedFill = Fill.Solid(picked);

        return new Depth(
            false,
            look == Look.Glass ? 0 : look == Look.Metallic ? 0.09 : 0.05,
            bar,
            menu,
            panel,
            dock,
            plate,
            Black.WithAlpha(dark ? 0.75 : 0.35),
            mark,
            Light(accent, orbMark == Rgba.White ? 0.28 : 0.45),
            accent,
            Shaded(accent, orbMark == Rgba.White ? 0.62 : 0.35),
            orbMark,
            dark ? Light(chrome, .55) : Shaded(chrome, .30),
            pickedFill,
            pickedText,
            centre,
            middle,
            night,
            screenText,
            screenSoft,
            gold,
            dark ? Shaded(chrome, .70) : Shaded(chrome, .28));
    }

    private static Rgba Light(Rgba colour, double amount) => Rgba.White.WithAlpha(Math.Clamp(amount, 0, 1)).Over(colour);

    private static Rgba Shaded(Rgba colour, double amount) => Black.WithAlpha(Math.Clamp(amount, 0, 1)).Over(colour);

    private static Fill Down(params (Rgba Colour, double At)[] stops) =>
        new(180, stops.Select(s => new Stop(s.Colour, s.At)).ToList());

    // The strongest version whose words still read, a little see-through for Glass if they still
    // do with what shows through; solid otherwise.
    private static Fill Fit(Func<double, Fill> make, Rgba words, double opacity, IReadOnlyList<Rgba> behind, double[]? places = null)
    {
        foreach (var through in new[] { opacity, 1 })
        foreach (var strength in new[] { 1, 0.75, 0.5, 0.25, 0 })
        {
            var made = make(strength);
            var candidate = made with { Stops = made.Stops.Select(s => s with { Colour = s.Colour.WithAlpha(through) }).ToList() };
            if (behind.All(b => (places ?? WhereWordsSit).All(at => Rgba.Contrast(words, candidate.At(at).Over(b)) >= 4.5)))
                return candidate;
        }
        return make(0);
    }
}
