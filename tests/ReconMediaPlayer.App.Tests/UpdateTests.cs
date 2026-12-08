using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using ReconMediaPlayer.App.Updates;
using ReconMediaPlayer.App.Views;
using ReconMediaPlayer.Core.Playback;
using Velopack;
using Velopack.Logging;
using Velopack.Sources;

namespace ReconMediaPlayer.App.Tests;

public sealed class UpdateTests
{
    private sealed class FakeUpdater : IUpdater
    {
        public string? Version { get; set; } = "0.1.0-alpha.1";
        public string? Next { get; set; }
        public int Restarts, Quits;
        public Task<string?> FetchAsync() => Task.FromResult(Next);
        public void RestartAndInstall() => Restarts++;
        public void InstallAfterExit() => Quits++;
    }

    private static MainWindow Open(IUpdater updater)
    {
        var window = new MainWindow(new PlayerEngine("--aout=dummy"), updater: updater);
        window.Show();
        return window;
    }

    [AvaloniaFact]
    public async Task ACardOffersTheUpdateAndLaterPutsItAwayUntilANewerOne()
    {
        var updater = new FakeUpdater { Next = "1.0.0" };
        var window = Open(updater);
        var card = window.FindControl<Border>("UpdateCard")!;
        Assert.False(card.IsVisible);

        await window.Model.LookForUpdate(asked: false);

        Assert.True(card.IsVisible);
        Assert.Equal("Version 1.0.0 is ready to install.", window.Model.ReadyText);
        Assert.False(card.IsKeyboardFocusWithin); // it never takes the keyboard

        window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        Assert.False(card.IsVisible);
        Assert.True(window.Model.UpdatePutOff); // the dot on Help

        await window.Model.LookForUpdate(asked: false);
        Assert.False(card.IsVisible);

        updater.Next = "1.0.1";
        await window.Model.LookForUpdate(asked: false);
        Assert.True(card.IsVisible);
        window.Close();
    }

    [AvaloniaFact]
    public async Task ItInstallsWhenAskedOrOnClosing()
    {
        var updater = new FakeUpdater { Next = "1.0.0" };
        var window = Open(updater);
        await window.Model.LookForUpdate(asked: false);

        window.RestartToUpdate();
        Assert.Equal(1, updater.Restarts);

        window.Close();
        Assert.Equal(1, updater.Quits);
    }

    [AvaloniaFact]
    public async Task ACopyThatWasNotInstalledSaysSo()
    {
        var window = Open(new FakeUpdater { Version = null, Next = "1.0.0" });

        await window.Model.LookForUpdate(asked: true);

        Assert.False(window.Model.ShowUpdateCard);
        Assert.Equal("This copy doesn't update itself.", window.Model.Message);
        window.Close();
    }

    private sealed class Feed(params string[] versions) : IUpdateSource
    {
        public Task<VelopackAssetFeed> GetReleaseFeed(IVelopackLogger logger, string? appId, string channel,
            Guid? stagingId = null, VelopackAsset? latestLocalRelease = null) =>
            Task.FromResult(new VelopackAssetFeed
            {
                Assets = versions.Select(v => new VelopackAsset { Version = SemanticVersion.Parse(v) }).ToArray()
            });

        public Task DownloadReleaseEntry(IVelopackLogger logger, VelopackAsset releaseEntry, string localFile,
            Action<int> progress, CancellationToken cancelToken = default) => Task.CompletedTask;
    }

    [Theory]
    [InlineData(false, "1.0.0")]
    [InlineData(true, "0.1.0-alpha.2,1.0.0,1.1.0-alpha.1")]
    public async Task TestBuildsAreOfferedOnlyToTestBuilds(bool testBuild, string offered)
    {
        var source = new ForThisBuild(new Feed("0.1.0-alpha.2", "1.0.0", "1.1.0-alpha.1"), testBuild);

        var feed = await source.GetReleaseFeed(null!, "app", "win");

        Assert.Equal(offered, string.Join(",", feed.Assets.Select(a => a.Version.ToString())));
    }
}
