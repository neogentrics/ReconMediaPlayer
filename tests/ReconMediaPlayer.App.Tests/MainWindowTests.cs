using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using ReconMediaPlayer.App.Views;
using ReconMediaPlayer.Core.Playback;
using ReconMediaPlayer.TestMedia;

[assembly: AvaloniaTestApplication(typeof(ReconMediaPlayer.App.Tests.TestApp))]

namespace ReconMediaPlayer.App.Tests;

public static class TestApp
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}

public sealed class MainWindowTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("rmp-test-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private static MainWindow Open()
    {
        var window = new MainWindow(new PlayerEngine("--aout=dummy"));
        window.Show();
        return window;
    }

    [AvaloniaFact]
    public void EveryControlHasAName()
    {
        var window = Open();

        var controls = window.GetLogicalDescendants()
            .Where(c => c is Button or Slider or ComboBox)
            .Cast<Control>()
            .ToList();

        Assert.NotEmpty(controls);
        Assert.All(controls, c => Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(c))));
        window.Close();
    }

    [AvaloniaFact]
    public async Task AFolderPlaysOneFileAfterAnother()
    {
        MediaFactory.WriteAvi(Path.Combine(_folder, "first.avi"), seconds: 1);
        MediaFactory.WriteWav(Path.Combine(_folder, "second.wav"), seconds: 6);
        var window = Open();

        window.Model.Open([_folder]);
        await Until(() => window.Model.HasPicture);
        Assert.Equal("first", window.Model.Title);

        await Until(() => window.Model.Title == "second" && window.Model.PositionSeconds > 0.5);
        Assert.False(window.Model.HasPicture);
        window.Close();
    }

    [AvaloniaFact]
    public async Task MovingThePositionSliderSeeks()
    {
        var path = Path.Combine(_folder, "tone.wav");
        MediaFactory.WriteWav(path, seconds: 8);
        var window = Open();
        window.Model.Open([path]);
        await Until(() => window.Model.IsPlaying && window.Model.DurationSeconds > 7);

        window.FindControl<Slider>("PositionSlider")!.Value = 5;

        await Until(() => window.Model.Engine.Position.TotalSeconds >= 5);
        window.Close();
    }

    [AvaloniaFact]
    public void FullScreenHidesTheTopBarAndComesBack()
    {
        var window = Open();
        var topBar = window.FindControl<Border>("TopBar")!;

        window.ToggleFullScreen();
        Assert.True(window.IsFullScreen);
        Assert.False(topBar.IsVisible);

        window.ToggleFullScreen();
        Assert.False(window.IsFullScreen);
        Assert.True(topBar.IsVisible);
        window.Close();
    }

    private static async Task Until(Func<bool> condition)
    {
        var end = DateTime.UtcNow.AddSeconds(20);
        while (!condition())
        {
            Assert.True(DateTime.UtcNow < end, "Timed out");
            await Task.Delay(20);
        }
    }
}
