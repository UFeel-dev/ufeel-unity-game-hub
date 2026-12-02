using GameHub.Common;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class StartupCheckTests : IDisposable
{
    private readonly FakeServices services = new();
    private readonly FakeHubUi ui = new();
    private readonly UFeelOverlay overlay;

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

    private void Tick()
    {
        services.Clock.Frame++;
        overlay.Tick(0.1f, new FakePointer());
    }
}
