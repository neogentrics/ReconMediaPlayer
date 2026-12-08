using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ReconMediaPlayer.Core.Theming;

namespace ReconMediaPlayer.Core.Tests;

public class ThemeTests
{
    [Fact]
    public void TheCopiedThemeFilesAreAsTheLockSays()
    {
        using var theLock = JsonDocument.Parse(ReconThemes.Text("theme.lock"));
        var files = theLock.RootElement.GetProperty("files").EnumerateObject().ToList();

        Assert.Equal(["theme.css", "themes.json"], files.Select(f => f.Name));
        foreach (var file in files)
        {
            var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(ReconThemes.Text(file.Name))));
            Assert.Equal(file.Value.GetString(), hash);
        }
    }

    [Fact]
    public void EveryListedThemeIsRead()
    {
        Assert.Equal(26, ReconThemes.All.Count);
        var paper = ReconThemes.Find("light")!;
        Assert.Equal("Paper", paper.Label);
        Assert.Equal(new Rgba(255, 255, 255), paper.Page.Colour("page"));
        Assert.Equal(new Rgba(0x2f, 0x4a, 0xc0), paper.Panel.Colour("accent")); // the bars have their own
        Assert.Equal("blue-orange", ReconThemes.Find("blueOrange")!.Id); // an older name
        Assert.Null(ReconThemes.Find("auto"));
    }

    /// <summary>
    /// The text the window shows, over every part of every surface it can sit on, in every
    /// theme and look. WCAG AA for normal text is 4.5.
    /// </summary>
    [Fact]
    public void TextCanBeReadInEveryThemeAndLook()
    {
        var failures = new List<string>();
        foreach (var theme in ReconThemes.All)
        foreach (var look in Enum.GetValues<Look>())
        {
            var skin = Skin.For(theme, look);
            var desks = Colours(skin.Desk ?? Fill.Solid(skin.Page));

            Check("stage", skin.Text, [skin.Page]);
            Check("stage soft", skin.SoftText, [skin.Page]);
            Check("chosen row", skin.Text, [skin.Selection.Over(skin.Page)]);
            Check("switched on", skin.BarOnAccent, [skin.BarAccent]);
            Check("main button", skin.OnAccent, [skin.Accent]);
            foreach (var (name, surface) in new[] { ("bar", skin.Bar), ("side", skin.Side) })
            {
                // Words sit away from the very edges, where the finish is strongest.
                var behind = (
                    from desk in desks
                    from own in Colours(surface.Base)
                    from at in new[] { .25, .4, .5, .6, .75 }
                    let painted = own.Over(desk)
                    select surface.Sheen?.At(at).Over(painted) ?? painted).ToList();
                Check(name, skin.BarText, behind);
                Check(name + " button", skin.BarText,
                    behind.SelectMany(b => new[] { .3, .5, .7 }.Select(at => skin.Button.At(at).Over(b))).ToList());
                Check(name + " chosen row", skin.BarText, behind.Select(b => skin.BarSelection.Over(b)).ToList());
            }

            void Check(string part, Rgba text, IReadOnlyList<Rgba> backgrounds)
            {
                var worst = backgrounds.Min(b => Rgba.Contrast(text.Over(b), b));
                if (worst < 4.5) failures.Add($"{theme.Id} {look} {part}: {worst:F2}");
            }
        }
        Assert.True(failures.Count == 0, $"{failures.Count} too faint:\n" + string.Join("\n", failures));
    }

    /// <summary>The finish on top of the theme must not make anything harder to see.</summary>
    [Fact]
    public void TheDepthKeepsWordsAndMarksVisible()
    {
        var failures = new List<string>();
        foreach (var theme in ReconThemes.All)
        foreach (var look in Enum.GetValues<Look>())
        {
            var skin = Skin.For(theme, look);
            var depth = Depth.For(theme, skin, look);
            var desks = Colours(skin.Desk ?? Fill.Solid(skin.Page)).Select(c => c.Over(skin.Page)).ToList();
            double[] inABar = [.2, .35, .49, .5, .65, .8];

            Check("bar", 4.5, skin.BarText, On(depth.Bar, inABar));
            Check("menu", 4.5, skin.BarText, On(depth.Menu, inABar));
            Check("playlist", 4.5, skin.BarText, On(depth.Side, [0, .2, .4, .6, .8, 1]));
            Check("button mark", 3, depth.Mark, On(depth.Plate, [.25, .45, .52, .75]));
            Check("picked row", 4.5, depth.PickedText, On(depth.Picked, [.2, .35, .5, .65, .8]));
            Check("orb mark", 3, depth.OrbMark, [depth.OrbMiddle]);
            Check("screen title", 4.5, depth.ScreenText, [depth.ScreenCentre, depth.ScreenMiddle, depth.ScreenEdge]);
            Check("screen details", 4.5, depth.ScreenSoft, [depth.ScreenCentre, depth.ScreenMiddle, depth.ScreenEdge]);
            Check("screen accent", 4.5, depth.ScreenAccent, [depth.ScreenCentre, depth.ScreenMiddle, depth.ScreenEdge]);

            IReadOnlyList<Rgba> On(Fill fill, double[] at) =>
                (from desk in desks from place in at select fill.At(place).Over(desk)).ToList();

            void Check(string part, double least, Rgba front, IReadOnlyList<Rgba> backgrounds)
            {
                var worst = backgrounds.Min(b => Rgba.Contrast(front.Over(b), b));
                if (worst < least) failures.Add($"{theme.Id} {look} {part}: {worst:F2}");
            }
        }
        Assert.True(failures.Count == 0, $"{failures.Count} too faint:\n" + string.Join("\n", failures));
    }

    [Fact]
    public void HighContrastStaysFlat()
    {
        var theme = ReconThemes.Find("contrast")!;

        Assert.All(Enum.GetValues<Look>(), look => Assert.True(Depth.For(theme, Skin.For(theme, look), look).Flat));
    }

    private static List<Rgba> Colours(Fill fill) =>
        new[] { 0.0, .25, .5, .75, 1.0 }.Select(fill.At).Concat(fill.Stops.Select(s => s.Colour)).Distinct().ToList();
}
