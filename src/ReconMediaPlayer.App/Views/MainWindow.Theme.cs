using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using ReconMediaPlayer.Core.Theming;

namespace ReconMediaPlayer.App.Views;

// Dresses the window in a shared Recon theme and look. The bars and the queue take the theme's
// panel colours; the stage, the command list and the window itself take its page colours.
public partial class MainWindow
{
    private Skin? _skin;

    public Skin Skin => _skin!;

    /// <summary>The theme in force: the chosen one, or what Auto stands for just now.</summary>
    public Theme CurrentTheme { get; private set; } = ReconThemes.All[0];

    private void SetUpTheme()
    {
        if (PlatformSettings is { } platform) platform.ColorValuesChanged += (_, _) => ApplyTheme();
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        var system = PlatformSettings?.GetColorValues();
        var strong = system?.ContrastPreference == ColorContrastPreference.High;
        var chosen = ReconThemes.Find(Model.SelectedTheme.Id);
        CurrentTheme = chosen ?? ReconThemes.Find(
            strong ? "contrast" : system?.ThemeVariant == PlatformThemeVariant.Light ? "light" : "dark")!;
        // Someone who asked their computer for more contrast gets no finish.
        var skin = _skin = Skin.For(CurrentTheme, strong ? Look.Solid : (Look)Model.LookIndex);

        RequestedThemeVariant = Variant(skin.PageDark);
        Background = skin.Desk is { } desk ? Brush(desk) : Brush(skin.Page);
        Foreground = Brush(skin.Text);
        Dress(Resources, skin.Text, skin.Accent, skin.OnAccent, skin.Selection, skin.Border,
            Brush(skin.Page), Brush(skin.Selection), Brush(skin.Selection));

        Paint(TopBar, TopSheen, skin.Bar);
        Paint(Controls, ControlsSheen, skin.Bar);
        Paint(QueuePanel, QueueSheen, skin.Side);
        // Pop-ups opened from a bar need a solid background of the bar's kind.
        var solid = Brush(skin.Bar.Base.At(0).Over(skin.Page).Over(skin.Page));
        foreach (var panel in new[] { TopBar, Controls, QueuePanel })
        {
            Dress(panel.Resources, skin.BarText, skin.BarAccent, skin.BarOnAccent, skin.BarSelection, skin.ButtonBorder,
                solid, Brush(skin.Button), Brush(skin.ButtonHover));
            TextElement.SetForeground(panel, Brush(skin.BarText));
        }
        Controls.BorderBrush = TopBar.BorderBrush = QueuePanel.BorderBrush = Brush(skin.BarBorder);

        // The update card is always solid, in the page's colours, with edges that show.
        UpdateCard.Background = Brush(skin.Page);
        UpdateCard.BorderBrush = Brush(skin.SoftText);
        TextElement.SetForeground(UpdateCard, Brush(skin.Text));
        Dress(LaterButton.Resources, skin.Text, skin.Accent, skin.OnAccent, skin.Selection, skin.SoftText,
            Brush(skin.Page), Brush(skin.Page), Brush(skin.Selection));
        Dress(RestartButton.Resources, skin.OnAccent, skin.Accent, skin.OnAccent, skin.Selection, skin.SoftText,
            Brush(skin.Page), Brush(skin.Accent), Brush(skin.Accent));

        Palette.Background = Brush(skin.Page);
        Palette.BorderBrush = Brush(skin.Border);
        PaintStage();
    }

    // Black behind a picture; the theme's page behind the cover and title.
    private void PaintStage()
    {
        if (_skin is null) return;
        Stage.Background = Model.HasPicture ? Brushes.Black : Brush(_skin.Page);
        TitleText.Foreground = Brush(_skin.Text);
        DetailsText.Foreground = Brush(_skin.SoftText);
    }

    private static void Paint(Border panel, Border sheen, Surface surface)
    {
        panel.Background = Brush(surface.Base);
        sheen.Background = surface.Sheen is { } finish ? Brush(finish) : null;
    }

    private static ThemeVariant Variant(bool dark) => dark ? ThemeVariant.Dark : ThemeVariant.Light;

    // The names are the ones Avalonia's own control styles look up.
    private static void Dress(
        IResourceDictionary resources, Rgba text, Rgba accent, Rgba onAccent, Rgba selection, Rgba border,
        IBrush popup, IBrush button, IBrush hover)
    {
        var words = Brush(text);
        var filled = Brush(accent);
        var onFilled = Brush(onAccent);
        var chosen = Brush(selection);
        var line = Brush(border);
        var track = Brush(text.WithAlpha(.35));

        void Set(IBrush brush, params string[] keys)
        {
            foreach (var key in keys) resources[key] = brush;
        }

        Set(button, "ButtonBackground", "ToggleButtonBackground", "ComboBoxBackground", "ButtonBackgroundDisabled",
            "TextControlBackground", "TextControlBackgroundFocused");
        Set(hover, "ButtonBackgroundPointerOver", "ButtonBackgroundPressed", "ToggleButtonBackgroundPointerOver",
            "ToggleButtonBackgroundPressed", "ComboBoxBackgroundPointerOver", "ComboBoxBackgroundPressed",
            "TextControlBackgroundPointerOver", "SystemControlHighlightListLowBrush", "ComboBoxItemBackgroundPointerOver");
        Set(words, "ButtonForeground", "ButtonForegroundPointerOver", "ButtonForegroundPressed", "ToggleButtonForeground",
            "ToggleButtonForegroundPointerOver", "ToggleButtonForegroundPressed", "ComboBoxForeground",
            "ComboBoxForegroundFocused", "ComboBoxForegroundFocusedPressed", "ComboBoxDropDownGlyphForeground",
            "ComboBoxPlaceHolderForeground", "ComboBoxItemForeground", "ComboBoxItemForegroundPointerOver",
            "ComboBoxItemForegroundSelected", "ComboBoxItemForegroundSelectedPointerOver", "TextControlForeground",
            "TextControlForegroundPointerOver", "TextControlForegroundFocused", "TextControlPlaceholderForeground",
            "TextControlPlaceholderForegroundPointerOver", "TextControlPlaceholderForegroundFocused",
            "SystemControlForegroundBaseHighBrush", "SystemControlHighlightAltBaseHighBrush", "ToolTipForeground",
            "FlyoutPresenterForeground", "CheckBoxForegroundUnchecked", "CheckBoxForegroundUncheckedPointerOver",
            "CheckBoxForegroundChecked", "CheckBoxForegroundCheckedPointerOver", "CheckBoxForegroundCheckedPressed",
            "CheckBoxForegroundUncheckedPressed");
        Set(line, "ButtonBorderBrush", "ButtonBorderBrushPointerOver", "ButtonBorderBrushPressed", "ToggleButtonBorderBrush",
            "ToggleButtonBorderBrushPointerOver", "ComboBoxBorderBrush", "ComboBoxBorderBrushPointerOver",
            "ComboBoxDropDownBorderBrush", "TextControlBorderBrush", "TextControlBorderBrushPointerOver",
            "FlyoutBorderThemeBrush", "ToolTipBorderBrush");
        Set(filled, "ToggleButtonBackgroundChecked", "ToggleButtonBackgroundCheckedPointerOver",
            "ToggleButtonBackgroundCheckedPressed", "ToggleButtonBorderBrushChecked", "SliderTrackValueFill",
            "SliderTrackValueFillPointerOver", "SliderTrackValueFillPressed", "SliderThumbBackground",
            "SliderThumbBackgroundPointerOver", "SliderThumbBackgroundPressed", "TextControlBorderBrushFocused");
        Set(onFilled, "ToggleButtonForegroundChecked", "ToggleButtonForegroundCheckedPointerOver",
            "ToggleButtonForegroundCheckedPressed");
        Set(chosen, "SystemControlHighlightListAccentLowBrush", "SystemControlHighlightListAccentMediumBrush",
            "SystemControlHighlightListAccentHighBrush", "ComboBoxItemBackgroundSelected",
            "ComboBoxItemBackgroundSelectedPointerOver", "ComboBoxItemBackgroundSelectedPressed");
        Set(track, "SliderTrackFill", "SliderTrackFillPointerOver", "SliderTrackFillPressed");
        Set(popup, "FlyoutPresenterBackground", "ComboBoxDropDownBackground", "ToolTipBackground");
        resources["SystemAccentColor"] = Colour(accent);
    }

    private static Color Colour(Rgba c) => Color.FromArgb((byte)Math.Round(c.A * 255), c.R, c.G, c.B);

    private static IBrush Brush(Rgba colour) => new SolidColorBrush(Colour(colour));

    private static IBrush Brush(Fill fill)
    {
        if (fill.Stops.Count == 1) return Brush(fill.Stops[0].Colour);
        // CSS measures the angle clockwise from "upwards"; the line crosses the whole box.
        var radians = fill.Angle * Math.PI / 180;
        var (x, y) = (Math.Sin(radians), -Math.Cos(radians));
        var half = (Math.Abs(x) + Math.Abs(y)) / 2;
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(.5 - x * half, .5 - y * half, RelativeUnit.Relative),
            EndPoint = new RelativePoint(.5 + x * half, .5 + y * half, RelativeUnit.Relative)
        };
        foreach (var stop in fill.Stops) brush.GradientStops.Add(new GradientStop(Colour(stop.Colour), stop.Offset));
        return brush;
    }
}
