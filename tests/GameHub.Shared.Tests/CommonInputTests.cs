using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class CommonInputTests : IDisposable
{
    private readonly FakeServices services = new();

    public CommonInputTests()
    {
        EyeControl.Reset();
        PlayerScene.Reset();
    }

    public void Dispose()
    {
        PlayerScene.Reset();
        GameFlow.WayBack = null;
    }

    [Fact]
    public void ThePlayerIsInTheHubWhileADoorIsOpen()
    {
        PlayerScene.Active = "Maze";
        PlayerScene.Pinned = SceneNames.Hub;
        Assert.True(GameFlow.IsInHub);

        PlayerScene.Pinned = null;
        Assert.False(GameFlow.IsInHub);
    }

    [Fact]
    public void ADwellFiresThenRepeatsMoreSlowly()
    {
        GazeDwell dwell = new();
        Assert.Equal(0, dwell.Tick(0, 1f));
        Assert.Equal(0f, dwell.Progress);
        Assert.Equal(0, dwell.Tick(1, 0.2f));
        Assert.Equal(0.5f, dwell.Progress, 3);
        Assert.Equal(1, dwell.Tick(1, 0.2f));
        Assert.Equal(0, dwell.Tick(1, 0.9f));
        Assert.Equal(1, dwell.Tick(1, 0.2f));
        Assert.Equal(0, dwell.Tick(-1, 0.3f));
        Assert.Equal(-1, dwell.Direction);
        dwell.Reset();
        Assert.Equal((0, 0f), (dwell.Direction, dwell.Progress));
    }

    [Theory]
    [InlineData(EyeTrackingDirection.None, 0, 0)]
    [InlineData(EyeTrackingDirection.Left, -1, 0)]
    [InlineData(EyeTrackingDirection.Right | EyeTrackingDirection.Up, 1, 1)]
    [InlineData(EyeTrackingDirection.Down, 0, -1)]
    public void TheGazeGivesAnAxis(EyeTrackingDirection directions, int horizontal, int vertical)
    {
        services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, directions, 0f, 0f, 1f, 1f, EyeState.Tracked);
        Assert.Equal((horizontal, vertical), (GazeInput.HorizontalDirection(), GazeInput.VerticalDirection()));
    }

    [Fact]
    public void EveryPadButtonHasALabelForItsPad()
    {
        foreach (PadStyle style in Enum.GetValues<PadStyle>())
        {
            string[] labels = Enum.GetValues<PadButton>().Select(button => PadBindings.Label(button, style)).ToArray();
            Assert.Equal(labels.Length, labels.Distinct().Count());
            Assert.All(labels, label => Assert.InRange(label.Length, 1, 6));
        }

        Assert.Equal(("ZL", "LT"), (PadBindings.Label(PadButton.LeftTrigger, PadStyle.Nintendo), PadBindings.Label(PadButton.LeftTrigger, PadStyle.Xbox)));
    }

    [Fact]
    public void TheRhythmLanesAreFourDifferentButtonsInTheSamePlaceOnEveryPad()
    {
        foreach (PadStyle style in Enum.GetValues<PadStyle>())
            Assert.Equal(4, Enumerable.Range(0, 4).Select(lane => PadBindings.Lane(lane, style)).Distinct().Count());
        Assert.Equal((PadButton.X, PadButton.B), (PadBindings.Lane(2, PadStyle.Xbox), PadBindings.Lane(3, PadStyle.Xbox)));
        Assert.Equal((PadButton.Y, PadButton.A), (PadBindings.Lane(2, PadStyle.Nintendo), PadBindings.Lane(3, PadStyle.Nintendo)));
    }

    [Fact]
    public void ActionsOfOneRoomNeverShareAPadButton()
    {
        Assert.Null(PadBindings.Of(KeyAction.EmotionCalibration));
        foreach ((string name, KeyAction[] actions) in KeyActionNames.Categories)
        {
            List<PadButton> bound = actions.Select(PadBindings.Of).OfType<PadButton>().ToList();
            Assert.True(bound.Count == bound.Distinct().Count(), $"{name}: {string.Join(", ", bound)}");
        }
    }

    [Fact]
    public void AKeyBarShowsKeysOrPadButtonsForTheDeviceInUse()
    {
        KeyHint tabs = new("Tabs", 0, HintKey.Tabs, HintKey.Of(KeyAction.Jump), HintKey.Of(KeyAction.EmotionCalibration), "0-9");
        Assert.Equal(new[] { "Tab", "Jump", "EmotionCalibration", "0-9" }, Caps(tabs).Select(cap => cap.Text));
        services.Keys.UsesGamepad = true;
        Assert.Equal(new[] { "LB", "RB", "B", "EmotionCalibration", "0-9" }, Caps(tabs).Select(cap => cap.Text));
    }

    [Fact]
    public void ArrowKeysBecomeOneStickOnAPad()
    {
        KeyHint move = new("Move", 0, HintKey.Confirm, KeyHint.Up, KeyHint.Down, KeyHint.Left, KeyHint.Right);
        Assert.Equal(new[] { CapShape.Key, CapShape.Arrow, CapShape.Arrow, CapShape.Arrow, CapShape.Arrow }, Caps(move).Select(cap => cap.Shape));
        services.Keys.UsesGamepad = true;
        List<HintCap> caps = Caps(move);
        Assert.Equal(new[] { CapShape.FaceButton, CapShape.Stick }, caps.Select(cap => cap.Shape));
        Assert.Equal(CapDirections.Up | CapDirections.Down | CapDirections.Left | CapDirections.Right, caps[1].Directions);
    }

    [Fact]
    public void TheLanesShowTheDpadAndTwoButtonsOnAPad()
    {
        KeyHint lanes = new("Play", 0, HintKey.Lanes);
        Assert.Equal("Lane keys", Assert.Single(Caps(lanes)).Text);
        services.Keys.UsesGamepad = true;
        Assert.Equal(new[] { "", "X", "B" }, Caps(lanes).Select(cap => cap.Text));
    }

    [Theory]
    [InlineData(PadButton.A, CapShape.FaceButton)]
    [InlineData(PadButton.Start, CapShape.SmallButton)]
    [InlineData(PadButton.Select, CapShape.SmallButton)]
    [InlineData(PadButton.LeftShoulder, CapShape.Shoulder)]
    [InlineData(PadButton.RightTrigger, CapShape.Trigger)]
    [InlineData(PadButton.Left, CapShape.Dpad)]
    public void EveryButtonHasItsShape(PadButton button, CapShape shape)
    {
        HintCap cap = HintCap.OfButton(button, PadStyle.Xbox);
        Assert.Equal(shape, cap.Shape);
        Assert.Equal(shape == CapShape.Dpad, cap.Directions != CapDirections.None);
    }

    [Fact]
    public void EveryMenuHintHasAPadButton()
    {
        services.Keys.UsesGamepad = true;
        foreach (HintKey key in new[] { HintKey.Confirm, HintKey.Back, HintKey.Pause, HintKey.Fine, HintKey.NextTab, HintKey.Reset, HintKey.Of("O", PadButton.Y) })
        {
            List<HintCap> caps = new();
            key.AddCaps(services.Keys, caps);
            Assert.NotEqual(CapShape.Key, Assert.Single(caps).Shape);
        }
    }

    [Fact]
    public void MenusReadTheArrowsAndTheMoveKeys()
    {
        (MenuKey Key, KeyAction Action, Func<bool, bool> Read)[] directions =
        {
            (MenuKey.Up, KeyAction.MoveForward, MenuKeys.Up), (MenuKey.Down, KeyAction.MoveBack, MenuKeys.Down),
            (MenuKey.Left, KeyAction.MoveLeft, MenuKeys.Left), (MenuKey.Right, KeyAction.MoveRight, MenuKeys.Right),
        };
        foreach ((MenuKey key, KeyAction action, Func<bool, bool> read) in directions)
        {
            Assert.False(read(false) || read(true));
            services.Keys.Down.Add(key);
            Assert.True(read(false) && read(true));
            services.Keys.Down.Clear();
            services.Keys.Actions.Add(action);
            services.Keys.HeldActions.Add(action);
            Assert.True(read(false) && read(true));
            services.Keys.Actions.Clear();
            services.Keys.HeldActions.Clear();
        }

        services.Keys.Down.Add(MenuKey.Reset);
        Assert.True(MenuKeys.Reset());
        Assert.False(MenuKeys.GestureBack());
    }

    [Fact]
    public void SettingsStayInTheirRange()
    {
        GameSettings.AdjustMusicVolume(-1, false);
        GameSettings.AdjustEffectsVolume(-200, true);
        GameSettings.AdjustFieldOfView(1, false);
        GameSettings.AdjustFieldOfView(1, true);
        GameSettings.AdjustFlashlightIntensity(-3, false);
        GameSettings.AdjustLookSensitivity(1, true);
        GameSettings.ToggleInvertLook();
        GameSettings.ToggleFullscreen();
        GameSettings.ToggleVSync();
        GameSettings.ToggleVSync();

        Assert.Equal((95, 0, 66, 70, 101), (GameSettings.MusicVolume, GameSettings.EffectsVolume, GameSettings.FieldOfView, GameSettings.FlashlightIntensity, GameSettings.LookSensitivity));
        Assert.Equal((0.7f, 1.01f), (GameSettings.FlashlightMultiplier, GameSettings.LookMultiplier));
        Assert.True(GameSettings.InvertLook);
        Assert.Equal((true, true), services.Display.Applied);
        GameSettings.ToggleFullscreen();
        services.Display.IsFullscreen = true;
        Assert.False(GameSettings.Fullscreen);

        services.Preferences.SetInt("GameHub.Settings.FieldOfView", 500);
        Assert.Equal(90, GameSettings.FieldOfView);
    }

    [Theory]
    [InlineData(0u, false, 0u)]
    [InlineData(40u, true, 60u)]
    [InlineData(90u, true, 90u)]
    [InlineData(230u, true, 180u)]
    public void TheHeartRateTempoIsClamped(uint heartRate, bool known, uint expected)
    {
        services.UFeel.HeartRate = heartRate;
        Assert.Equal(known, HeartRateTempo.TryGetBpm(out uint bpm));
        Assert.Equal(expected, bpm);
    }

    [Fact]
    public void ReturningToTheHubLoadsItOnlyFromARoom()
    {
        int loads = 0;
        services.Flow.HubLoading = () => loads++;
        PlayerScene.Active = SceneNames.Hub;
        services.UFeel.IsSpeechRunning = true;
        GameFlow.ReturnToHub();
        Assert.Equal(0, loads);
        Assert.False(services.UFeel.IsSpeechRunning);

        PlayerScene.Active = "Maze";
        PlayerScene.Pinned = "Car";
        Assert.Equal(("Maze", "Car"), (PlayerScene.ActiveName, PlayerScene.Name));
        GameFlow.ReturnToHub();
        Assert.Equal(1, loads);
        Assert.Equal(string.Empty, PlayerScene.Name);
        GameFlow.Quit();
        Assert.True(services.Flow.HasQuit);
    }

    [Fact]
    public void TheWayBackOpensOnlyInARoom()
    {
        PlayerScene.Active = "Maze";
        Assert.False(GameFlow.OpenWayBack());
        GameFlow.WayBack = new Door();
        Assert.True(GameFlow.OpenWayBack());
        PlayerScene.Active = SceneNames.Hub;
        Assert.False(GameFlow.OpenWayBack());
    }

    [Fact]
    public void PreferencesReturnTheFallbackForAnotherType()
    {
        MemoryPreferences preferences = new();
        preferences.SetInt("int", 1);
        preferences.SetLong("long", 2L);
        preferences.SetFloat("float", 3f);
        preferences.SetString("string", "4");
        preferences.Save();
        Assert.Equal((1, 2L, 3f, "4"), (preferences.GetInt("int", 0), preferences.GetLong("long", 0L), preferences.GetFloat("float", 0f), preferences.GetString("string", string.Empty)));
        Assert.Equal((9, 9L, 9f, "9"), (preferences.GetInt("string", 9), preferences.GetLong("int", 9L), preferences.GetFloat("none", 9f), preferences.GetString("int", "9")));
        preferences.Delete("int");
        Assert.False(preferences.Has("int"));
    }

    [Fact]
    public async Task WithoutAnEngineEverythingIsOff()
    {
        StoppedUFeel ufeel = new();
        ufeel.PlayerChanged += _ => { };
        ufeel.MicrophonesChanged += () => { };
        ufeel.SpeechLanguageChanged += () => { };
        ufeel.StartSpeech();
        ufeel.GiveConsent();
        Assert.False(ufeel.IsAvailable || ufeel.HasConsent || ufeel.IsSpeechRunning || ufeel.IsEmotionCalibrated || ufeel.IsEyeTrackingCalibrated || ufeel.IsRememberingPlayer);
        Assert.Equal((0u, 0u, EmotionStatus.FrameUnavailable), (ufeel.HeartRate, ufeel.PlayerId, ufeel.Emotions.Status));
        Assert.Empty(ufeel.HandTracking.Hands);
        Assert.Null(ufeel.BodyTracking.Body);
        Assert.False(ufeel.TryDequeueSpeechUtterance(out _));
        Assert.Empty(await ufeel.GetMicrophonesAsync());
        Assert.Empty(await ufeel.GetCamerasAsync());

        NoKeys keys = new();
        Assert.False(keys.Down(KeyAction.Jump) || keys.Held(KeyAction.Jump) || keys.Down(MenuKey.Back) || keys.Held(MenuKey.Back) || keys.LetterDown('a') || keys.UsesGamepad || keys.IsCapturing);
        Assert.Equal(string.Empty, keys.Label(KeyAction.Jump) + keys.KeyLabel(KeyAction.Jump) + keys.PadLabel(KeyAction.Jump) + keys.TypedText);
        Assert.Null(keys.BindPressedKey(KeyAction.Jump));
        keys.ResetBindings();
        new SilentSounds().Play(SoundCue.Win);
        new SilentSounds().SetVolumes(1f, 1f, 1f);
        new NoDisplay().Apply(true, true);
        Assert.False(new NoDisplay().IsFullscreen);
        new NoFlow().LoadHub();
        new NoFlow().Quit();
        Assert.Empty(new NoFlow().LoadedScene);
        StopwatchClock clock = new() { TimeScale = 0f };
        Assert.True(clock.UnscaledTime >= 0f && clock.ScaledTime >= 0f && clock.Frame == 0);
    }

    [Fact]
    public async Task WithoutAnEngineUFeelRefusesEverything()
    {
        StoppedUFeel ufeel = new();
        Assert.Null(ufeel.StartError ?? ufeel.DemoVideo ?? ufeel.StatusMessage ?? ufeel.Speech ?? ufeel.SelectedMicrophoneId ?? ufeel.SelectedCameraId ?? ufeel.PlayerName(1));
        Assert.Null(ufeel.Latest);
        Assert.Null(ufeel.HeartRateVariability ?? ufeel.HeartRateStress);
        Assert.Null(ufeel.CameraFrameSize);
        Assert.False(ufeel.IsEmotionCalibrating || ufeel.IsEmotionInUse || ufeel.IsEyeTrackingCalibrating || ufeel.IsEyeTrackingInUse || ufeel.IsPlayerRecognitionSupported || ufeel.IsHighResolution);
        Assert.False(ufeel.EyeTracking.IsTracked);
        Assert.Equal((UFeelStatus.InvalidFrame, SpeechLanguage.French, -1f), (ufeel.FrameStatus, ufeel.SpeechLanguage, ufeel.CameraBrightness));
        Assert.Equal(UFeelSnapshot.Initial.FaceRecognition.Status, ufeel.PlayerRecognition.Status);
        Assert.Empty(ufeel.Players);
        Assert.Empty(ufeel.PairingCode + ufeel.RenewPairingCode());
        Assert.Equal(default, ufeel.Timing(DetectionType.Emotions));

        await Assert.ThrowsAsync<InvalidOperationException>(() => ufeel.CalibrateEyeTrackingAsync(null!));
        await Assert.ThrowsAsync<InvalidOperationException>(() => ufeel.CalibrateEmotionsAsync(null!));
        Assert.Equal(0u, await ufeel.RememberPlayerAsync());
        Assert.False(ufeel.RenamePlayer(1, "Sam"));
        Assert.All(
            new[]
            {
                await ufeel.ResetEmotionCalibrationAsync(),
                await ufeel.ForgetPlayerAsync(1),
                await ufeel.ForgetEveryPlayerAsync(),
                await ufeel.SelectMicrophoneAsync(null),
                await ufeel.SetSpeechLanguageAsync(SpeechLanguage.English),
                await ufeel.IsSpeechWordKnownAsync("nova"),
                await ufeel.SelectCameraAsync(null, true),
            },
            Assert.False);
        Assert.Equal(PadStyle.Xbox, new NoKeys().PadStyle);
    }

    private List<HintCap> Caps(KeyHint hint)
    {
        List<HintCap> caps = new();
        hint.AddCaps(services.Keys, caps);
        return caps;
    }

    private sealed class Door : IWayBack
    {
        public bool Open() => true;
    }
}
