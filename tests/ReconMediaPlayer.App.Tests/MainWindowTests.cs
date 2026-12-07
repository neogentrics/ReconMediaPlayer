using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using ReconMediaPlayer.App.Views;

[assembly: AvaloniaTestApplication(typeof(ReconMediaPlayer.App.Tests.TestApp))]

namespace ReconMediaPlayer.App.Tests;

public static class TestApp
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}

public class MainWindowTests
{
    [AvaloniaFact]
    public void EveryButtonAndSliderHasAName()
    {
        var window = new MainWindow();
        window.Show();

        var controls = window.GetLogicalDescendants()
            .Where(c => c is Button or Slider)
            .Cast<Control>()
            .ToList();

        Assert.NotEmpty(controls);
        Assert.All(controls, c => Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(c))));
        window.Close();
    }
}
