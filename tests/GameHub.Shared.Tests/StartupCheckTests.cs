using GameHub.Common;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class StartupCheckTests : IDisposable
{
    private readonly FakeServices services = new();
    private FakeHubUi ui = new();
    private UFeelOverlay overlay;

    public StartupCheckTests()
    {
        UiFocus.Reset();
        UFeelOverlay.ResetSession();
        overlay = new UFeelOverlay(ui, new FakeUFeelViews());
        overlay.Start();
    }

    public void Dispose() => overlay.Stop();

    [Theory]
    [InlineData("Eye-tracking calibration")]
    [InlineData("Emotion calibration")]
    public void CancellingACalibrationStartedFromTheCheckReturnsToIt(string row)
    {
        FakeListScreen check = ui.Screens["Startup check"];
        Assert.True(check.IsVisible);

        Tick();
        check.Menu.Confirm(check.Row(row));
        Tick();
        Assert.False(check.IsVisible);
        Assert.True(services.UFeel.IsEyeTrackingCalibrating || services.UFeel.IsEmotionCalibrating);
        Assert.True(UFeelOverlay.IsShowingStartup);

        services.UFeel.CancelEyeTrackingCalibration();
        services.UFeel.CancelEmotionCalibration();
        Tick();
        Assert.True(check.IsVisible);
        Assert.True(UFeelOverlay.IsShowingStartup);

        Tick();
        check.Menu.Confirm(check.Row("Continue"));
        Tick();
        Assert.False(check.IsVisible);
        Assert.False(UFeelOverlay.IsShowingStartup);
    }

    [Fact]
    public void TheCameraPickerHidesTheCheckUntilItCloses()
    {
        FakeListScreen check = ui.Screens["Startup check"];
        FakeListScreen camera = ui.Screens["Camera"];

        Tick();
        check.Menu.Confirm(check.Row("Camera"));
        Tick();
        Assert.True(camera.IsVisible);
        Tick();
        Assert.False(check.IsVisible);

        Tick();
        camera.Menu.Back();
        Tick();
        Assert.False(camera.IsVisible);
        Assert.True(check.IsVisible);
    }

    [Fact]
    public void TheCheckOpensAtTheFirstStartOnly()
    {
        Assert.True(ui.Screens["Startup check"].IsVisible);
        Assert.Same(ui.CheckedIcon, ui.Screens["Startup check"].Icon("Hide at startup"));

        Restart();
        Tick();
        Assert.False(ui.Screens["Startup check"].IsVisible);
        Assert.False(UFeelOverlay.IsShowingStartup);
    }

    [Fact]
    public void UntickingHideAtStartupOpensTheCheckAtEveryStart()
    {
        FakeListScreen check = ui.Screens["Startup check"];
        Tick();
        check.Menu.Confirm(check.Row("Hide at startup"));
        Tick();
        Tick();
        Assert.Same(ui.UncheckedIcon, check.Icon("Hide at startup"));
        Assert.True(check.IsVisible);

        Restart();
        Assert.True(ui.Screens["Startup check"].IsVisible);
        Restart();
        Assert.True(ui.Screens["Startup check"].IsVisible);
    }

    [Theory]
    [InlineData(MenuAction.Decrease)]
    [InlineData(MenuAction.Increase)]
    public void LeftAndRightToggleHideAtStartup(MenuAction action)
    {
        FakeListScreen check = ui.Screens["Startup check"];
        Tick();
        check.Menu.Press(check.Row("Hide at startup"), action);
        Tick();
        Assert.False(GameSettings.HideStartupCheck);

        check.Menu.Press(check.Row("Hide at startup"), action);
        Tick();
        Assert.True(GameSettings.HideStartupCheck);
    }

    [Fact]
    public void TheSettingsOpenTheCheckHiddenAtStartup()
    {
        Restart();
        Assert.False(ui.Screens["Startup check"].IsVisible);

        UFeelOverlay.ShowStartupCheck();
        Tick();
        Assert.True(ui.Screens["Startup check"].IsVisible);
    }

    private void Restart()
    {
        overlay.Stop();
        UiFocus.Reset();
        UFeelOverlay.ResetSession();
        ui = new FakeHubUi();
        overlay = new UFeelOverlay(ui, new FakeUFeelViews());
        overlay.Start();
    }

    private void Tick()
    {
        services.Clock.Frame++;
        overlay.Tick(0.1f, new FakePointer());
    }
}
