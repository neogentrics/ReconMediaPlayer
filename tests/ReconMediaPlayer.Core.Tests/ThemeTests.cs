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

    private static List<Rgba> Colours(Fill fill) =>
        new[] { 0.0, .25, .5, .75, 1.0 }.Select(fill.At).Concat(fill.Stops.Select(s => s.Colour)).Distinct().ToList();
}
