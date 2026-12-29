using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class UFeelScreenTests : IDisposable
{
    private readonly FakeServices services = new();
    private readonly FakeHubUi ui = new();
    private readonly FakeUFeelViews views = new();
    private readonly FakePointer mouse = new();
    private UFeelOverlay overlay;

    public UFeelScreenTests()
    {
        UiFocus.Reset();
        PlayerScene.Reset();
        UFeelOverlay.ResetSession();
        GameSettings.SetHideStartupCheck(true);
        overlay = new UFeelOverlay(ui, views);
    }

    private FakeListScreen Microphone => ui.Screens["Microphone"];

    private FakeListScreen Camera => ui.Screens["Camera"];

    private FakeListScreen Check => ui.Screens["Startup check"];

    private FakeListScreen Consent => ui.Screens["Privacy"];

    public void Dispose()
    {
        overlay.Stop();
        UiFocus.Reset();
        PlayerScene.Reset();
    }

    [Fact]
    public void NothingStartsBeforeThePlayerAccepts()
    {
        services.UFeel.HasConsent = false;
        services.Preferences.Delete("GameHub.Settings.HideStartupCheck");
        Start();
        Assert.True(Consent.IsVisible);
        Assert.Equal(ConsentScreen.Notice, Consent.Header);
        Assert.True(UFeelOverlay.IsShowingStartup);

        UFeelOverlay.ShowStartupCheck();
        UFeelOverlay.BeginEmotionCalibration();
        UFeelOverlay.BeginEyeTrackingCalibration();
        Press(KeyAction.Microphone);
        Assert.False(Check.IsVisible || Microphone.IsVisible || services.UFeel.IsEmotionCalibrating || services.UFeel.IsEyeTrackingCalibrating);

        Confirm(Consent, "Accept");
        Assert.True(services.UFeel.HasConsent);
        Assert.False(Consent.IsVisible);
        Assert.True(Check.IsVisible);
        Assert.True(GameSettings.HideStartupCheck);
    }

    [Fact]
    public void AnAutomatedRunSkipsThePrivacyScreenAndTheStartupCheck()
    {
        services.UFeel.HasConsent = false;
        services.Preferences.Delete("GameHub.Settings.HideStartupCheck");
        AutomatedRun.IsOn = true;
        try
        {
            Start();
            Assert.False(UFeelOverlay.IsShowingStartup);
            Assert.False(services.UFeel.HasConsent);
        }
        finally
        {
            AutomatedRun.IsOn = false;
        }
    }

    [Fact]
    public void DecliningQuits()
    {
        services.UFeel.HasConsent = false;
        Start();
        Confirm(Consent, "Decline and quit");
        Assert.True(services.Flow.HasQuit);
        Assert.False(services.UFeel.HasConsent);
        Assert.True(Consent.IsVisible);
    }

    [Fact]
    public void ThePrivacyScreenReplacesTheStartupCheck()
    {
        Start();
        UFeelOverlay.ShowStartupCheck();
        Tick();
        UFeelOverlay.ShowConsent();
        UFeelOverlay.ShowConsent();
        Assert.False(Check.IsVisible);
        Assert.True(Consent.IsVisible);
        Confirm(Consent, "Accept");
        Assert.False(Check.IsVisible);
    }

    [Fact]
    public void KeysToggleTheScreens()
    {
        Start();
        Press(KeyAction.CameraPanel);
        Assert.True(views.Camera.IsVisible);
        Assert.True(services.UFeel.IsCapturingCamera);
        Press(KeyAction.CameraPanel);
        Assert.False(services.UFeel.IsCapturingCamera);

        Press(KeyAction.Microphone);
        Assert.True(Microphone.IsVisible);
        Press(KeyAction.Microphone);
        Assert.False(Microphone.IsVisible);

        Press(KeyAction.StartupCheck);
        Assert.True(Check.IsVisible);
        Press(KeyAction.StartupCheck);
        Assert.False(Check.IsVisible);

        Press(KeyAction.EmotionCalibration);
        Assert.True(services.UFeel.IsEmotionCalibrating);
        Press(KeyAction.EmotionCalibration);
        Press(KeyAction.Microphone);
        Assert.False(Microphone.IsVisible);
        services.UFeel.CancelEmotionCalibration();
        Press(KeyAction.EyeTrackingCalibration);
        Assert.True(services.UFeel.IsEyeTrackingCalibrating);
        services.UFeel.CancelEyeTrackingCalibration();
    }

    [Fact]
    public void ACalibrationWithoutUFeelSaysSo()
    {
        services.UFeel.IsAvailable = false;
        Start();
        foreach (Action begin in new Action[] { UFeelOverlay.BeginEmotionCalibration, UFeelOverlay.BeginEyeTrackingCalibration, UFeelOverlay.ResetEmotionCalibration })
        {
            UFeelOverlay.ShowMessage(string.Empty);
            begin();
            Assert.Equal(CalibrationToast.Unavailable, views.Message.Text);
        }
    }

    [Fact]
    public void CalibrationResultsAreReported()
    {
        Start();
        UFeelOverlay.BeginEmotionCalibration();
        services.UFeel.FinishEmotionCalibration(EmotionCalibrationResult.Success(true, true, new EmotionCalibrationDiagnostics(), null));
        Assert.StartsWith("Emotions calibrated", views.Message.Text, StringComparison.Ordinal);
        UFeelOverlay.BeginEmotionCalibration();
        services.UFeel.FinishEmotionCalibration(EmotionCalibrationResult.Failure(new EmotionCalibrationDiagnostics()));
        Assert.DoesNotContain("calibrated and", views.Message.Text!, StringComparison.Ordinal);

        UFeelOverlay.BeginEyeTrackingCalibration();
        services.UFeel.FinishEyeTrackingCalibration(EyeTrackingCalibrationResult.Success(true, true));
        Assert.StartsWith("Eye tracking calibrated", views.Message.Text, StringComparison.Ordinal);
        UFeelOverlay.BeginEyeTrackingCalibration();
        services.UFeel.FinishEyeTrackingCalibration(EyeTrackingCalibrationResult.Failure(new EyeTrackingCalibrationDiagnostics()));
        Assert.DoesNotContain("and profile saved", views.Message.Text!, StringComparison.Ordinal);

        services.UFeel.EmotionResetWorks = false;
        UFeelOverlay.ResetEmotionCalibration();
        Assert.Contains("could not be deleted", views.Message.Text!, StringComparison.Ordinal);
    }

    [Fact]
    public void AnUncalibratedPlayerIsToldWhichKeyToPress()
    {
        services.UFeel.IsEmotionInUse = true;
        Start();
        Tick();
        Assert.Contains(nameof(KeyAction.EmotionCalibration), views.Message.Text!, StringComparison.Ordinal);

        services.UFeel.IsEmotionInUse = false;
        services.UFeel.IsEyeTrackingInUse = true;
        Tick(7f);
        Assert.Contains(nameof(KeyAction.EyeTrackingCalibration), views.Message.Text!, StringComparison.Ordinal);
        services.UFeel.IsEyeTrackingCalibrated = true;
        Tick();
        Assert.Null(views.Message.Text);
    }

    [Fact]
    public void AMicrophoneIsPickedFromTheList()
    {
        services.UFeel.Microphones = () => Task.FromResult<IReadOnlyList<MicrophoneDevice>>(new MicrophoneDevice[] { new("usb", "Headset", false), new("pci", "Built-in", true) });
        Start();
        UFeelOverlay.ShowMicrophone();
        UFeelOverlay.ShowMicrophone();
        Assert.Equal(1, Microphone.Menu.Selected);
        Confirm(Microphone, "Headset");
        Assert.Equal("usb", services.UFeel.SelectedMicrophoneId);
        Assert.Equal(DeviceRows.InUse, Microphone.Entry("Headset").Detail);

        services.UFeel.Selection = () => Task.FromResult(false);
        Confirm(Microphone, "Built-in");
        Assert.Equal("\"Built-in\" is unavailable", Microphone.Footer);
        services.UFeel.Selection = () => Task.FromException<bool>(new InvalidOperationException("Busy"));
        Confirm(Microphone, "Built-in");
        Assert.Equal("Busy", Microphone.Footer);
        services.UFeel.Selection = () => Task.FromCanceled<bool>(new CancellationToken(true));
        Confirm(Microphone, "Built-in");
        Assert.Empty(Microphone.Footer);
        Assert.Equal("usb", services.UFeel.SelectedMicrophoneId);
    }

    [Fact]
    public void ThePickerRefreshesFromTheKeyTheBarAndThePlug()
    {
        int loads = 0;
        services.UFeel.Microphones = () =>
        {
            loads++;
            return Task.FromResult<IReadOnlyList<MicrophoneDevice>>(Array.Empty<MicrophoneDevice>());
        };
        Start();
        services.UFeel.RaiseMicrophonesChanged();
        Assert.Equal(0, loads);
        UFeelOverlay.ShowMicrophone();
        Assert.Equal("No microphone found", Microphone.Footer);
        Tick();
        services.Keys.Letters.Add('r');
        Tick();
        services.Keys.Letters.Clear();
        ui.Click("Refresh");
        Tick();
        services.UFeel.RaiseMicrophonesChanged();
        Assert.Equal(4, loads);
        Microphone.Menu.Confirm(0);
        Tick();
        ui.Click("Close");
        Tick();
        Assert.False(Microphone.IsVisible);
    }

    [Fact]
    public void AnOldListNeverReplacesANewOne()
    {
        TaskCompletionSource<IReadOnlyList<MicrophoneDevice>> slow = new();
        services.UFeel.Microphones = () => slow.Task;
        Start();
        UFeelOverlay.ShowMicrophone();
        Assert.Equal("Loading...", Microphone.Footer);
        services.UFeel.Microphones = () => Task.FromResult<IReadOnlyList<MicrophoneDevice>>(new MicrophoneDevice[] { new("pci", "Built-in", true) });
        services.UFeel.RaiseMicrophonesChanged();
        slow.SetResult(Array.Empty<MicrophoneDevice>());
        Assert.Equal(0, Microphone.Row("Built-in"));
        Assert.Empty(Microphone.Footer);
    }

    [Fact]
    public void AFailedListSaysWhy()
    {
        services.UFeel.Microphones = () => Task.FromException<IReadOnlyList<MicrophoneDevice>>(new InvalidOperationException("No audio server"));
        Start();
        UFeelOverlay.ShowMicrophone();
        Assert.Equal("No audio server", Microphone.Footer);
        services.UFeel.Microphones = () => Task.FromCanceled<IReadOnlyList<MicrophoneDevice>>(new CancellationToken(true));
        services.UFeel.RaiseMicrophonesChanged();
        Assert.Empty(Microphone.Footer);
        services.UFeel.IsAvailable = false;
        services.UFeel.RaiseMicrophonesChanged();
        Assert.Equal("UFeel is unavailable", Microphone.Footer);
    }

    [Fact]
    public void ACameraIsPickedWithItsResolution()
    {
        services.UFeel.Cameras = () => Task.FromResult<IReadOnlyList<CameraDevice>>(new CameraDevice[] { new("cam", "Webcam", false, true), new("ir", "IR", true, true), new("two", "Second", false) });
        Start();
        UFeelOverlay.ShowCameraSource();
        Assert.Equal("Default", Camera.Entry("Resolution").Detail);
        Assert.Equal("Default, infrared", Camera.Entry("IR").Caption);
        services.UFeel.CameraFrameSize = (640, 480);
        Tick();
        Tick();
        Assert.Equal("Default (640x480)", Camera.Entry("Resolution").Detail);

        Confirm(Camera, "Resolution");
        Assert.True(services.UFeel.IsHighResolution);
        Assert.StartsWith("High", Camera.Entry("Resolution").Detail, StringComparison.Ordinal);
        Confirm(Camera, "Second");
        Assert.Equal(("two", true), (services.UFeel.SelectedCameraId, services.UFeel.IsHighResolution));
        services.UFeel.DemoVideo = "demo.mp4";
        services.UFeel.CameraFrameSize = null;
        Tick();
        Assert.StartsWith("Demo video", Camera.Footer, StringComparison.Ordinal);
    }

    [Fact]
    public void WithoutACameraTheListSaysSo()
    {
        Start();
        UFeelOverlay.ShowCameraSource();
        Assert.Equal("No camera found", Camera.Footer);
    }

    [Fact]
    public void TheCheckReportsEachSensor()
    {
        services.UFeel.IsAvailable = false;
        Start();
        UFeelOverlay.ShowStartupCheck();
        Assert.Contains("not started", Check.Footer, StringComparison.Ordinal);
        Assert.False(services.UFeel.IsSpeechRunning);
        ui.Click("Continue");
        Tick();
        Assert.False(Check.IsVisible);
        services.UFeel.StartError = "No model";
        UFeelOverlay.ShowStartupCheck();
        Assert.Contains("No model", Check.Footer, StringComparison.Ordinal);
        Tick();
        Check.Menu.Back();
        Tick();

        services.UFeel.IsAvailable = true;
        services.UFeel.FrameStatus = UFeelStatus.Ok;
        services.UFeel.HeartRate = 71;
        services.UFeel.Speech = "hello";
        services.UFeel.IsEyeTrackingCalibrated = true;
        services.UFeel.IsEmotionCalibrated = true;
        Dictionary<string, float> scores = new() { ["happy"] = 0.7f };
        services.UFeel.Emotions = new EmotionResult(EmotionStatus.Valid, scores, scores);
        UFeelOverlay.ShowStartupCheck();
        Assert.True(services.UFeel.IsSpeechRunning);
        Tick();
        services.UFeel.Speech = null;
        Tick();
        Assert.Equal(("OK", "OK", "71 BPM", "Done", "Done"), (Check.Entry("Camera").Detail, Check.Entry("Face").Detail, Check.Entry("Heart rate").Detail, Check.Entry("Eye-tracking calibration").Detail, Check.Entry("Emotion calibration").Detail));
        Assert.Equal("\"hello\"", Check.Entry("Microphone").Caption);
        Check.Menu.Press(Check.Row("Face"), MenuAction.Confirmed);
        Tick();
        Assert.True(Check.IsVisible);
        Confirm(Check, "Continue");
        Assert.False(services.UFeel.IsSpeechRunning);
    }

    [Fact]
    public void TheCheckLeavesSpeechStartedByARoomRunning()
    {
        services.UFeel.IsSpeechRunning = true;
        Start();
        UFeelOverlay.ShowStartupCheck();
        Confirm(Check, "Continue");
        Assert.True(services.UFeel.IsSpeechRunning);
    }

    [Fact]
    public void WithoutAnOverlayNothingHappens()
    {
        overlay.Stop();
        UFeelOverlay.ShowMessage("Lost");
        UFeelOverlay.ShowMicrophone();
        UFeelOverlay.ShowCameraSource();
        UFeelOverlay.ShowPlayers();
        UFeelOverlay.ShowStartupCheck();
        UFeelOverlay.ShowConsent();
        UFeelOverlay.BeginEmotionCalibration();
        UFeelOverlay.BeginEyeTrackingCalibration();
        UFeelOverlay.ResetEmotionCalibration();
        Assert.False(UFeelOverlay.IsShowingStartup);
        Assert.False(UiFocus.IsCaptured);
        Assert.Null(views.Message.Text);
    }

    [Fact]
    public void StoppingReleasesEveryScreen()
    {
        services.UFeel.HasConsent = false;
        Start();
        overlay.Stop();
        Assert.False(UiFocus.IsCaptured);

        services.UFeel.HasConsent = true;
        overlay = new UFeelOverlay(ui, views);
        Start();
        UFeelOverlay.BeginEmotionCalibration();
        services.UFeel.EmotionPresenter!.Show();
        Tick();
        Assert.Equal(0f, services.Clock.TimeScale);
        overlay.Stop();
        Assert.Equal(1f, services.Clock.TimeScale);
        Assert.False(UiFocus.IsCaptured);
        Assert.False(services.UFeel.IsEmotionCalibrating);
    }

    [Fact]
    public void TheGazeMarkerFollowsTheEyesInMenus()
    {
        GameSettings.ToggleEyeControl();
        Start();
        services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0.5f, 0.5f, 0.5f, 0.5f, 1f, EyeTrackingDirection.None, 0f, 0f, 1f, 1f, EyeState.Tracked);
        for (int i = 0; i < 40; i++)
        {
            EyeControl.Listen();
            Tick(0.03f);
        }

        Assert.NotNull(views.Eyes.Gaze.Point);
    }

    [Theory]
    [InlineData(HandFeedback.TooClose, "Move back")]
    [InlineData(HandFeedback.TooFar, "Come closer")]
    [InlineData(HandFeedback.None, "Open your hand")]
    public void TheHandViewSaysWhatToDo(HandFeedback feedback, string instruction)
    {
        GameSettings.ToggleHandControl();
        Start();
        ShowHands(3, TestHands.Hand(feedback: feedback));
        Assert.Contains(instruction, views.Hands.Texts);
        ShowHands(3);
        Assert.Contains("Show an open hand", views.Hands.Texts);
        services.UFeel.FrameStatus = UFeelStatus.CameraUnavailable;
        ShowHands(1);
        Assert.Contains("No camera", views.Hands.Texts);
    }

    [Fact]
    public void AnAwakeHandShowsItsRing()
    {
        GameSettings.ToggleHandControl();
        Start();
        ShowHands(6, TestHands.Hand(gesture: HandGesture.OpenPalm));
        int waking = views.Hands.Triangles;
        ShowHands(40, TestHands.Hand(gesture: HandGesture.OpenPalm), TestHands.Hand(2));
        Assert.True(HandControl.IsAwake);
        Assert.True(waking > 0 && views.Hands.Triangles > waking);
        ShowHands(10);
        Assert.Contains("Show your hand", views.Hands.Texts);
        ShowHands(3, TestHands.Hand(pinch: 1f, pinching: true, pinches: 1));
        Assert.True(HandControl.Held);
        ShowHands(20, TestHands.Hand(gesture: HandGesture.Fist));
        Assert.True(HandControl.Current.BackProgress > 0f);
    }

    [Fact]
    public void TheReadoutNamesHandsGesturesAndPlayers()
    {
        Assert.Equal("Both", CameraReadout.Hands(TestHands.Of(TestHands.Hand(), TestHands.Hand(2))));
        Assert.Equal("Right", CameraReadout.Hands(TestHands.Of(TestHands.Hand())));
        Assert.Equal("Right, pinch", CameraReadout.Hands(TestHands.Of(TestHands.Hand(pinching: true))));
        string[] gestures = Enum.GetValues<HandGesture>().Where(gesture => gesture != HandGesture.None).Select(gesture => CameraReadout.Hands(TestHands.Of(TestHands.Hand(gesture: gesture)))).ToArray();
        Assert.Equal(gestures.Length, gestures.Distinct().Count());
        Assert.All(gestures, gesture => Assert.StartsWith("Right, ", gesture, StringComparison.Ordinal));
        Assert.Equal("Arms 90 and 45 degrees", CameraReadout.Body(TestBodies.Of(90f, 45f)));

        Assert.Equal("Checking", CameraReadout.Player(Player(FaceRecognitionStatus.Checking)));
        Assert.Equal("Remembering, 50%", CameraReadout.Player(Player(FaceRecognitionStatus.Remembering)));
        Assert.Equal("None", CameraReadout.Player(Player(FaceRecognitionStatus.FaceUnavailable)));
        Dictionary<string, float> scores = new() { ["sad"] = 0.7f };
        Assert.Equal("Sad", CameraReadout.Emotion(new EmotionResult(EmotionStatus.Valid, scores)));
    }

    [Fact]
    public void TheReadoutShowsTheEndOfTheSpeechAndTheStatus()
    {
        Assert.Equal("Off", CameraReadout.Speech(services.UFeel));
        services.UFeel.IsSpeechRunning = true;
        Assert.Equal("...", CameraReadout.Speech(services.UFeel));
        services.UFeel.Speech = "open the small red door please";
        Assert.Equal("... red door please", CameraReadout.Speech(services.UFeel));

        Assert.Empty(CameraReadout.Status(services.UFeel));
        services.UFeel.DemoVideo = Path.Combine("videos", "demo.mp4");
        Assert.Equal("Demo video: demo.mp4", CameraReadout.Status(services.UFeel));
        services.UFeel.StatusMessage = "Slow";
        Assert.Equal("Slow", CameraReadout.Status(services.UFeel));
        services.UFeel.IsAvailable = false;
        Assert.Equal("UFeel is unavailable: no consent", CameraReadout.Status(services.UFeel));
        services.UFeel.StartError = "No model";
        Assert.Equal("UFeel is unavailable: No model", CameraReadout.Status(services.UFeel));
    }

    private static FaceRecognitionResult Player(FaceRecognitionStatus status) => new(status, 1, 0.8f, 0.5f, default);

    private void ShowHands(int frames, params Hand[] hands)
    {
        services.UFeel.HandTracking = TestHands.Of(hands);
        for (int i = 0; i < frames; i++)
        {
            HandControl.Listen();
            Tick(0.033f);
        }
    }

    [Theory]
    [InlineData(KeyAction.Microphone)]
    [InlineData(KeyAction.StartupCheck)]
    public void AnOpenPanelStopsTheGame(KeyAction panel)
    {
        PlayerScene.Active = "Car";
        services.Clock.TimeScale = 0.5f;
        Start();
        Press(panel);
        Assert.Equal(0f, services.Clock.TimeScale);

        Press(panel);
        Assert.Equal(0.5f, services.Clock.TimeScale);
    }

    [Fact]
    public void TheGameStaysStoppedFromTheStartupCheckToTheCalibrationAndBack()
    {
        PlayerScene.Active = "Car";
        Start();
        Press(KeyAction.StartupCheck);
        UFeelOverlay.BeginEyeTrackingCalibration();
        Tick();
        Tick();
        Assert.Equal(0f, services.Clock.TimeScale);

        services.UFeel.CancelEyeTrackingCalibration();
        Tick();
        Tick(5f);
        Assert.True(Check.IsVisible);
        Assert.Equal(0f, services.Clock.TimeScale);

        Press(KeyAction.StartupCheck);
        Assert.Equal(1f, services.Clock.TimeScale);
    }

    [Fact]
    public void APanelDoesNotStopTheHub()
    {
        PlayerScene.Active = SceneNames.Hub;
        Start();
        Press(KeyAction.Microphone);
        Assert.True(Microphone.IsVisible);
        Assert.Equal(1f, services.Clock.TimeScale);
    }

    [Fact]
    public void ClosingTheOverlayRestartsTheGame()
    {
        PlayerScene.Active = "Car";
        Start();
        Press(KeyAction.Microphone);
        overlay.Stop();
        Assert.Equal(1f, services.Clock.TimeScale);
    }

    [Fact]
    public void AGameKeepsTheCameraPictureWhileNoPanelShowsIt()
    {
        object game = new();
        CameraCapture.Set(game, true);
        Start();
        Press(KeyAction.CameraPanel);
        Press(KeyAction.CameraPanel);
        Assert.True(services.UFeel.IsCapturingCamera);

        CameraCapture.Set(game, false);
        Assert.False(services.UFeel.IsCapturingCamera);
    }

    private void Start()
    {
        overlay.Start();
        Tick();
    }

    private void Confirm(FakeListScreen screen, string row)
    {
        Tick();
        Assert.True(screen.Row(row) >= 0, $"No row {row}");
        screen.Menu.Confirm(screen.Row(row));
        Tick();
    }

    private void Press(KeyAction action)
    {
        services.Keys.Actions.Add(action);
        Tick();
        services.Keys.Actions.Clear();
    }

    private void Tick(float seconds = 0.1f)
    {
        services.Clock.Frame++;
        services.Clock.UnscaledTime += seconds;
        overlay.Tick(seconds, mouse);
    }
}
