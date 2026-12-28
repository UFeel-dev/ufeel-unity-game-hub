using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SharedScreenTests
{
    private readonly FakeServices services = new();

    [Theory]
    [InlineData(-1f, "...")]
    [InlineData(0.1f, "Too dark")]
    [InlineData(0.5f, "OK")]
    [InlineData(0.9f, "Too bright")]
    public void LightingFollowsTheFrameBrightness(float brightness, string detail)
    {
        Assert.Equal(detail, StartupCheckScreen.Lighting(brightness).Detail);
    }

    [Fact]
    public void TheCameraRowExplainsAMissingCamera()
    {
        services.UFeel.FrameStatus = UFeelStatus.CameraUnavailable;
        Assert.Equal("Missing", StartupCheckScreen.Camera(services.UFeel).Detail);

        services.UFeel.FrameStatus = UFeelStatus.Ok;
        services.UFeel.DemoVideo = "demo.mp4";
        Assert.Equal("Demo video", StartupCheckScreen.Camera(services.UFeel).Caption);

        services.UFeel.IsAvailable = false;
        Assert.Equal("Off", StartupCheckScreen.Camera(services.UFeel).Detail);
    }

    [Fact]
    public void WithoutHeartRateThePairingCodeIsShown()
    {
        Assert.Contains("4821", StartupCheckScreen.HeartRate(services.UFeel).Caption, StringComparison.Ordinal);
        Assert.Equal("Not connected", ValueOf("Heart rate"));
        Assert.Equal("4821", ValueOf("Pairing code"));

        services.UFeel.HeartRate = 72;
        Assert.Equal("72 BPM", ValueOf("Heart rate"));
        Assert.Null(ValueOf("Pairing code"));
    }

    [Fact]
    public void AWatchWithTheWrongCodeIsReported()
    {
        services.UFeel.Latest = new UFeelSnapshot(1, false, null, default, default, default, new HeartRateResult(HeartRateStatus.WrongPairingCode, 0));

        MenuEntry entry = StartupCheckScreen.HeartRate(services.UFeel);

        Assert.Equal("Wrong code", entry.Detail);
        Assert.Contains("4821", entry.Caption, StringComparison.Ordinal);
    }

    [Fact]
    public void TheReadoutListsTheProcessingTimesAndTheVariability()
    {
        Assert.Null(ValueOf("Emotion processing"));
        Assert.Null(ValueOf("Heart rate variability"));

        services.UFeel.Timings[DetectionType.Emotions] = new FeatureTiming(1, TimeSpan.FromMilliseconds(12));
        services.UFeel.HeartRateVariability = 41.6f;

        Assert.Equal("12 ms", ValueOf("Emotion processing"));
        Assert.Null(ValueOf("Eye processing"));
        Assert.Equal("42 ms", ValueOf("Heart rate variability"));
    }

    [Fact]
    public void TheEmotionReadoutShowsTheDominantProbability()
    {
        Dictionary<string, float> scores = new() { ["happy"] = 0.7f };
        services.UFeel.Emotions = new EmotionResult(EmotionStatus.Valid, scores, scores);

        Assert.Equal("None", CameraReadout.Emotion(EmotionResult.Unavailable(EmotionStatus.FaceUnavailable)));
        Assert.StartsWith("Happy 70", CameraReadout.Emotion(services.UFeel.Emotions), StringComparison.Ordinal);
    }

    [Fact]
    public void SettingsAreClampedSavedAndApplied()
    {
        GameSettings.AdjustMasterVolume(-3, false);
        GameSettings.AdjustMasterVolume(-1, true);
        GameSettings.AdjustLookSensitivity(-100, false);
        GameSettings.ToggleVSync();

        Assert.Equal(84, GameSettings.MasterVolume);
        Assert.Equal(25, GameSettings.LookSensitivity);
        Assert.Equal((0.84f, 1f, 1f), services.Sounds.Volumes);
        Assert.Equal((false, false), services.Display.Applied);
    }

    [Fact]
    public void ThePerformanceModeIsChosenInTheDisplaySettingsAndAppliedAtTheNextLaunch()
    {
        FakeHubUi ui = new();
        SettingsPanel panel = new(ui);
        FakeListScreen screen = ui.Screens["Settings"];
        panel.Show();
        ui.Tabs.Press(1);
        services.Clock.Frame++;
        panel.Tick(0.1f, new FakePointer());
        Assert.Equal("Full", screen.Entry("Performance mode").Detail);

        screen.Menu.Confirm(screen.Row("Performance mode"));
        panel.Tick(0.1f, new FakePointer());
        Assert.Equal("Light", screen.Entry("Performance mode").Detail);
        Assert.Equal(PerformanceMode.Light, services.UFeel.Performance);
        panel.Hide();

        services.UFeel.Performance = PerformanceMode.Full;
        GameSettings.Apply();
        Assert.Equal(PerformanceMode.Light, services.UFeel.Performance);

        GameSettings.TogglePerformance();
        Assert.Equal(PerformanceMode.Full, services.UFeel.Performance);
    }

    [Fact]
    public void BackIsReadOncePerFrame()
    {
        services.Keys.Down.Add(MenuKey.Back);

        Assert.True(MenuKeys.Back());
        Assert.False(MenuKeys.Back());

        services.Clock.Frame++;
        Assert.True(MenuKeys.Back());
    }

    private string? ValueOf(string label)
    {
        List<(string Label, string Value)> rows = new();
        CameraReadout.Rows(services.UFeel, rows);
        foreach ((string Label, string Value) row in rows)
        {
            if (row.Label == label)
                return row.Value;
        }

        return null;
    }
}
