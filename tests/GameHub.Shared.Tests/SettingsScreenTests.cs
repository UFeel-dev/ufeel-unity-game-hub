using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class SettingsScreenTests : IDisposable
{
    private const int Audio = 0;
    private const int Display = 1;
    private const int Controls = 2;
    private const int Sensors = 3;

    private readonly FakeServices services = new();
    private readonly FakeHubUi ui = new();
    private readonly FakeUFeelViews views = new();
    private readonly UFeelOverlay overlay;
    private readonly PauseScreen pause;
    private readonly FakePointer mouse = new();

    public SettingsScreenTests()
    {
        UiFocus.Reset();
        PlayerScene.Reset();
        PlayerScene.Active = "Maze";
        EyeControl.Reset();
        UFeelOverlay.ResetSession();
        GameSettings.SetHideStartupCheck(true);
        services.UFeel.SpeechLanguage = SpeechLanguage.English;
        overlay = new UFeelOverlay(ui, views);
        overlay.Start();
        pause = new PauseScreen(ui);
        Tick();
    }

    private FakeListScreen Pause => ui.Screens["Pause"];

    private FakeListScreen Settings => ui.Screens["Settings"];

    private FakeListScreen Bindings => ui.Screens["KeyBindings"];

    public void Dispose()
    {
        pause.Close();
        overlay.Stop();
        PlayerScene.Reset();
        UiFocus.Reset();
        EyeControl.Reset();
    }

    [Fact]
    public void PausingStopsTheGameUntilItResumes()
    {
        Press(MenuKey.Pause);
        Assert.True(Pause.IsVisible);
        Assert.True(ui.CursorCaptured);
        Assert.Equal(0f, services.Clock.TimeScale);
        Assert.Contains(SoundCue.MenuConfirm, services.Sounds.Played);

        Confirm(Pause, "Resume");
        Assert.False(Pause.IsVisible);
        Assert.False(ui.CursorCaptured);
        Assert.Equal(1f, services.Clock.TimeScale);

        services.Clock.Frame++;
        pause.OnFocusLost();
        pause.OnFocusLost();
        Tick();
        Assert.True(Pause.IsVisible);
        Pause.Menu.Back();
        Tick();
        Assert.False(Pause.IsVisible);
    }

    [Fact]
    public void TheLobbyIsOfferedOnlyInARoom()
    {
        int loads = 0;
        services.Flow.HubLoading = () => loads++;
        Press(MenuKey.Pause);
        Confirm(Pause, "Lobby");
        Assert.Equal(1, loads);
        Assert.Equal(1f, services.Clock.TimeScale);

        PlayerScene.Active = SceneNames.Hub;
        Tick();
        Press(MenuKey.Pause);
        Assert.Equal(-1, Pause.Row("Lobby"));
        Confirm(Pause, "Exit");
        Assert.True(services.Flow.HasQuit);
    }

    [Fact]
    public void ClosingAPausedRoomLetsTheNextOneRun()
    {
        pause.Close();
        Press(MenuKey.Pause);
        Confirm(Pause, "Settings");
        Tick();
        Assert.True(Settings.IsVisible);
        Assert.False(Pause.IsVisible);
        pause.Close();
        Assert.False(Settings.IsVisible);
        Assert.Equal(1f, services.Clock.TimeScale);
        services.Clock.Frame++;
        Assert.True(UiFocus.IsFree);
    }

    [Theory]
    [InlineData(true, false, "hand")]
    [InlineData(false, true, "eyes")]
    [InlineData(true, true, "fist or close your eyes")]
    [InlineData(false, false, null)]
    public void ARoomSaysOnceHowToPauseWithoutTheKeyboard(bool hand, bool eyes, string? expected)
    {
        if (hand)
            GameSettings.ToggleHandControl();
        if (eyes)
            GameSettings.ToggleEyeControl();
        for (int i = 0; i < 80; i++)
            Tick();
        if (expected == null)
        {
            Assert.Null(views.Message.Text);
            return;
        }

        Assert.Contains(expected, views.Message.Text!, StringComparison.Ordinal);
        UFeelOverlay.ShowMessage("Other");
        Tick();
        Assert.Equal("Other", views.Message.Text);
        PlayerScene.Active = SceneNames.Hub;
        Tick();
        PlayerScene.Active = "Maze";
        Tick();
        Tick();
        Assert.Contains(expected, views.Message.Text!, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(Audio, "Master volume", "100%", "95%")]
    [InlineData(Audio, "Music volume", "100%", "95%")]
    [InlineData(Audio, "Effects volume", "100%", "95%")]
    [InlineData(Audio, "Speech language", "English", "Français")]
    [InlineData(Display, "Fullscreen", "Off", "On")]
    [InlineData(Display, "VSync", "On", "Off")]
    [InlineData(Display, "Field of view", "60°", "55°")]
    [InlineData(Display, "Flashlight intensity", "100%", "90%")]
    [InlineData(Controls, "Mouse sensitivity", "100%", "95%")]
    [InlineData(Controls, "Invert mouse Y", "Off", "On")]
    [InlineData(Controls, "Eye control", "Off", "On")]
    [InlineData(Controls, "Hand control", "Off", "On")]
    public void LeftAndRightChangeASettingAndBack(int tab, string row, string before, string after)
    {
        OpenSettings(tab);
        Assert.Equal(before, Settings.Entry(row).Detail);
        Adjust(row, MenuAction.Decrease);
        Tick();
        Assert.Equal(after, Settings.Entry(row).Detail);
        Adjust(row, MenuAction.Increase);
        Tick();
        Assert.Equal(before, Settings.Entry(row).Detail);
    }

    [Fact]
    public void ShiftMakesFineSteps()
    {
        OpenSettings(Audio);
        services.Keys.Down.Add(MenuKey.Shift);
        Adjust("Music volume", MenuAction.Decrease);
        Assert.Equal("99%", Settings.Entry("Music volume").Detail);
        Adjust("Microphone", MenuAction.Decrease);
        Assert.Equal(99, GameSettings.MusicVolume);
    }

    [Fact]
    public void AHeldPinchDragsOnlyTheRanges()
    {
        GameSettings.ToggleHandControl();
        OpenSettings(Audio);
        Settings.Menu.Select(Settings.Row("Master volume"));
        Drag();
        Assert.True(GameSettings.MasterVolume < 100);

        Settings.Menu.Select(Settings.Row("Speech language"));
        Drag();
        Assert.Equal(SpeechLanguage.English, services.UFeel.SpeechLanguage);
    }

    [Fact]
    public void ALoadingLanguageIsNotSwitchedAgain()
    {
        TaskCompletionSource<bool> loading = new();
        services.UFeel.LanguageLoading = loading.Task;
        OpenSettings(Audio);
        Confirm(Settings, "Speech language");
        Assert.Equal("Loading...", Settings.Entry("Speech language").Detail);
        Confirm(Settings, "Speech language");
        Assert.Equal(SpeechLanguage.French, services.UFeel.SpeechLanguage);
        loading.SetResult(true);
        Tick();
        Assert.Equal("Français", Settings.Entry("Speech language").Detail);
    }

    [Fact]
    public void ALanguageLoadedAfterClosingIsShownTheNextTime()
    {
        TaskCompletionSource<bool> loading = new();
        services.UFeel.LanguageLoading = loading.Task;
        OpenSettings(Audio);
        Confirm(Settings, "Speech language");
        ui.Click("Back");
        Tick();
        Assert.False(Settings.IsVisible);
        loading.SetResult(true);
        Tick();
        Confirm(Pause, "Settings");
        Assert.Equal("Français", Settings.Entry("Speech language").Detail);
    }

    [Theory]
    [InlineData(Audio, "Microphone", "Microphone")]
    [InlineData(Controls, "Key bindings", "KeyBindings")]
    [InlineData(Sensors, "Camera", "Camera")]
    [InlineData(Sensors, "Players", "Players")]
    [InlineData(Sensors, "Startup check", "Startup check")]
    [InlineData(Sensors, "Privacy", "Privacy")]
    public void ASettingOpensItsScreenOnTop(int tab, string row, string screen)
    {
        OpenSettings(tab);
        Confirm(Settings, row);
        Tick();
        Assert.True(ui.Screens[screen].IsVisible);
        Assert.False(Settings.IsVisible);
        if (screen == "Privacy")
            Confirm(ui.Screens[screen], "Accept");
        else
            ui.Screens[screen].Menu.Back();
        Tick();
        Tick();
        Assert.True(Settings.IsVisible);
    }

    [Theory]
    [InlineData("Eye-tracking calibration")]
    [InlineData("Emotion calibration")]
    public void ACalibrationHidesTheMenusUntilItEnds(string row)
    {
        OpenSettings(Sensors);
        Confirm(Settings, row);
        bool eyes = services.UFeel.IsEyeTrackingCalibrating;
        FakeCalibrationView view = eyes ? views.EyeCalibration : views.EmotionView;
        if (eyes)
        {
            IEyeTrackingCalibrationPresenter presenter = services.UFeel.EyeTrackingPresenter!;
            presenter.Show();
            presenter.ShowTarget(0.25f, 0.75f);
            presenter.ShowInstruction("Look");
            presenter.ShowStatus("1/9");
        }
        else
        {
            IEmotionCalibrationPresenter presenter = services.UFeel.EmotionPresenter!;
            presenter.Show();
            presenter.ShowEmotion(EmotionType.Happy);
            presenter.ShowProgress(1.5f);
            presenter.ShowInstruction("Act");
            presenter.ShowStatus("1/7");
        }

        Tick();
        Tick();
        Assert.True(view.IsVisible);
        Assert.Equal(eyes ? "0.25 0.75 Look 1/9" : "Happy Act 1/7 1", view.Drawn);
        Assert.False(Settings.IsVisible);
        Assert.Equal(!eyes, services.UFeel.IsCapturingCamera);

        UFeelOverlay.ShowConsent();
        UFeelOverlay.ShowCameraSource();
        UFeelOverlay.ShowPlayers();
        UFeelOverlay.ShowStartupCheck();
        UFeelOverlay.BeginEmotionCalibration();
        UFeelOverlay.BeginEyeTrackingCalibration();
        Assert.False(ui.Screens["Camera"].IsVisible || ui.Screens["Players"].IsVisible || ui.Screens["Startup check"].IsVisible || ui.Screens["Privacy"].IsVisible);

        Press(MenuKey.Back);
        Assert.Contains("cancelled", views.Message.Text!, StringComparison.Ordinal);
        if (eyes)
            services.UFeel.EyeTrackingPresenter!.Hide();
        else
            services.UFeel.EmotionPresenter!.Hide();
        Tick();
        Tick();
        Assert.False(view.IsVisible);
        Assert.True(Settings.IsVisible);
        Assert.Equal(0f, services.Clock.TimeScale);
    }

    [Fact]
    public void ResettingTheEmotionsAsksTwiceAndOnlyWhenCalibrated()
    {
        const string Reset = "Reset emotion calibration";
        OpenSettings(Sensors);
        Assert.False(Settings.Entry(Reset).IsEnabled);
        Confirm(Settings, Reset);
        Assert.Null(views.Message.Text);

        services.UFeel.IsEmotionCalibrated = true;
        services.UFeel.IsEyeTrackingCalibrated = true;
        Tick();
        Assert.Equal("Personal profile", Settings.Entry("Emotion calibration").Caption);
        Assert.Equal("Calibrated", Settings.Entry("Eye-tracking calibration").Caption);
        Confirm(Settings, Reset);
        Assert.Equal("Press again to confirm", Settings.Entry(Reset).Caption);
        Settings.Menu.Select(0);
        Tick();
        Assert.Equal("Back to the general model", Settings.Entry(Reset).Caption);

        Confirm(Settings, Reset);
        Confirm(Settings, Reset);
        Assert.False(services.UFeel.IsEmotionCalibrated);
        Assert.StartsWith("Emotion calibration reset", views.Message.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void TheWatchCodeIsRenewedWithTheKeyOfTheDeviceInUse()
    {
        OpenSettings(Sensors);
        Assert.Equal("Enter: new code", Settings.Entry("Watch code").Caption);
        services.Keys.UsesGamepad = true;
        Tick();
        Assert.Equal("A: new code", Settings.Entry("Watch code").Caption);
        Confirm(Settings, "Watch code");
        Assert.Equal("9035", Settings.Entry("Watch code").Detail);
    }

    [Fact]
    public void AKeyIsRebound()
    {
        OpenBindings();
        services.Keys.PadLabels[KeyAction.Interact] = "A";
        Confirm(Bindings, "Interact");
        Assert.True(services.Keys.IsCapturing);
        Assert.Equal("Press a key", Bindings.Entry("Interact").Detail);
        Tick();
        Assert.True(services.Keys.IsCapturing);

        services.Keys.NextBinding = new KeyBindResult("Esc", true, null);
        Tick();
        Assert.Equal("Esc is reserved", Bindings.Footer);
        services.Keys.NextBinding = new KeyBindResult("E", false, KeyAction.Flashlight);
        Tick();
        Assert.False(services.Keys.IsCapturing);
        Assert.Equal("Flashlight moved to Flashlight", Bindings.Footer);
        Assert.Equal("Interact   A", Bindings.Entry("Interact").Detail);

        Confirm(Bindings, "Interact");
        services.Keys.NextBinding = new KeyBindResult("P", false, null);
        Tick();
        Assert.Empty(Bindings.Footer);
    }

    [Fact]
    public void RebindingIsCancelledWithTheKeyOrTheBar()
    {
        OpenBindings();
        Confirm(Bindings, "Interact");
        Press(MenuKey.Back);
        Assert.False(services.Keys.IsCapturing);
        Confirm(Bindings, "Interact");
        ui.Click("Cancel");
        Tick();
        Assert.False(services.Keys.IsCapturing);
        Assert.True(Bindings.IsVisible);
    }

    [Fact]
    public void BindingsAreGroupedByRoomAndResetTogether()
    {
        OpenBindings();
        ui.Tabs.Press(3);
        Tick();
        Assert.Equal(0, Bindings.Row("Level select"));
        Assert.Equal(-1, Bindings.Row("Interact"));
        Confirm(Bindings, "Reset to defaults");
        Assert.Equal(1, services.Keys.Resets);
        Assert.Equal("Default keys restored", Bindings.Footer);
        ui.Click("Back");
        Tick();
        Assert.False(Bindings.IsVisible);
    }

    [Fact]
    public void ClosingTheSettingsClosesTheBindingsAndStopsListening()
    {
        OpenBindings();
        Confirm(Bindings, "Interact");
        pause.Close();
        Assert.False(services.Keys.IsCapturing);
        Assert.False(Bindings.IsVisible);
    }

    [Fact]
    public void EveryBoundActionHasANameAndACategory()
    {
        KeyAction[] listed = KeyActionNames.Categories.SelectMany(category => category.Actions).ToArray();
        Assert.Equal(Enum.GetValues<KeyAction>().Order(), listed.Order());
        Assert.Equal(KeyActionNames.Count, listed.Select(KeyActionNames.Of).Distinct().Count());
    }

    private void OpenSettings(int tab)
    {
        Press(MenuKey.Pause);
        Confirm(Pause, "Settings");
        Tick();
        ui.Tabs.Press(tab);
        Tick();
        Assert.Equal(tab, ui.Tabs.Selected);
    }

    private void OpenBindings()
    {
        OpenSettings(Controls);
        Confirm(Settings, "Key bindings");
        Tick();
        Assert.True(Bindings.IsVisible);
    }

    private void Drag()
    {
        for (int i = 0; i < 60; i++)
            Hold(TestHands.Hand(gesture: HandGesture.OpenPalm));
        Hold(TestHands.Hand(pinch: 1f, pinching: true, pinches: 1));
        for (int i = 0; i < 40; i++)
            Hold(TestHands.Hand(x: 0.5f - (0.005f * i), pinch: 1f, pinching: true, pinches: 1));
        services.UFeel.HandTracking = TestHands.None;
    }

    private void Hold(Hand hand)
    {
        services.UFeel.HandTracking = TestHands.Of(hand);
        HandControl.Listen();
        Tick();
    }

    private void Adjust(string row, MenuAction action)
    {
        Settings.Menu.Press(Settings.Row(row), action);
        Tick();
    }

    private void Confirm(FakeListScreen screen, string row)
    {
        Assert.True(screen.Row(row) >= 0, $"No row {row}");
        Tick();
        screen.Menu.Confirm(screen.Row(row));
        Tick();
    }

    private void Press(MenuKey key)
    {
        services.Keys.Down.Add(key);
        Tick();
        services.Keys.Down.Remove(key);
    }

    private void Tick()
    {
        services.Clock.Frame++;
        services.Clock.UnscaledTime += 0.033f;
        overlay.Tick(0.033f, mouse);
        pause.Tick(0.033f, mouse);
    }
}
