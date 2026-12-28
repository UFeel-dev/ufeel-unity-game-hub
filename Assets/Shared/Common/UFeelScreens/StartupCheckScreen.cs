using System;
using System.Collections.Generic;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class StartupCheckScreen
    {
        public const float DarkFrame = 0.22f;
        public const float BrightFrame = 0.85f;

        private const int Rows = 9;
        private const float ScrimOpacity = 0.9f;
        private const float Width = 860f;
        private const int ContinueAction = 1;
        private const int CameraRow = 0;
        private const int EyeTrackingRow = 5;
        private const int EmotionRow = 6;
        private const int HideRow = 7;
        private const int ContinueRow = 8;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Open", 0, HintKey.Confirm),
            new("Continue", ContinueAction, HintKey.Back),
        };

        private static readonly KeyHint[] HideHints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Toggle", 0, HintKey.Confirm),
            new("Continue", ContinueAction, HintKey.Back),
        };

        private readonly IHubUi ui;
        private readonly Action openCamera;
        private readonly Action calibrateEyeTracking;
        private readonly Action calibrateEmotions;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly IKeyBar keys;
        private readonly List<MenuEntry> entries = new();

        private bool startedSpeech;
        private string heard = string.Empty;
        private object? cursor;
        private bool showingHideHints;

        public StartupCheckScreen(IHubUi ui, Action openCamera, Action calibrateEyeTracking, Action calibrateEmotions)
        {
            this.ui = ui;
            this.openCamera = openCamera;
            this.calibrateEyeTracking = calibrateEyeTracking;
            this.calibrateEmotions = calibrateEmotions;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen("Startup check", Rows, Width);
            keys = ui.KeyBar();
            keys.SetHints(Hints);
            keys.SetVisible(false);
        }

        public bool IsVisible { get; private set; }

        public void Show()
        {
            if (IsVisible)
                return;

            IUFeel ufeel = HubServices.UFeel;
            IsVisible = true;
            heard = string.Empty;
            UiFocus.Capture(this);
            cursor = ui.CaptureCursor();
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetVisible(true);
            startedSpeech = ufeel.IsAvailable && !ufeel.IsSpeechRunning;
            if (startedSpeech)
                ufeel.StartSpeech();

            Build();
            screen.Show("Startup check", entries, ContinueRow);
            screen.SetFooter(ufeel.IsAvailable ? string.Empty : $"UFeel is unavailable: {ufeel.StartError ?? "not started"}");
        }

        public void Hide()
        {
            if (!IsVisible)
                return;

            IsVisible = false;
            if (startedSpeech)
                HubServices.UFeel.StopSpeech();

            UiFocus.Release(this);
            if (cursor != null)
                ui.RestoreCursor(cursor);
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
        }

        public void Tick(float deltaTime, IPointer mouse, bool keepOnTop)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            if (!IsVisible)
                return;

            if (keepOnTop)
                UiFocus.KeepOnTop(this);
            bool onTop = UiFocus.IsTop(this);
            screen.SetVisible(onTop);
            keys.SetVisible(onTop);
            Build();
            for (int i = 0; i < entries.Count; i++)
                screen.List.SetItem(i, entries[i]);

            bool onHideRow = screen.List.Selected == HideRow;
            if (onHideRow != showingHideHints)
            {
                showingHideHints = onHideRow;
                keys.SetHints(onHideRow ? HideHints : Hints);
            }

            if (!UiFocus.Has(this))
                return;

            if (keys.Clicked(mouse) == ContinueAction)
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                Hide();
                return;
            }

            switch (screen.List.HandleInput(deltaTime, mouse))
            {
                case MenuAction.Back:
                    Hide();
                    break;
                case MenuAction.Confirmed:
                    Confirm(screen.List.Selected);
                    break;
                case MenuAction.Decrease or MenuAction.Increase when onHideRow:
                    GameSettings.SetHideStartupCheck(!GameSettings.HideStartupCheck);
                    break;
            }
        }

        public static MenuEntry Camera(IUFeel ufeel)
        {
            if (!ufeel.IsAvailable)
                return new MenuEntry("Camera", "Off", "UFeel did not start");

            return ufeel.FrameStatus switch
            {
                UFeelStatus.Ok => new MenuEntry("Camera", "OK", ufeel.DemoVideo is null ? string.Empty : "Demo video"),
                UFeelStatus.CameraUnavailable => new MenuEntry("Camera", "Missing", "Plug it in, or close the app using it"),
                _ => new MenuEntry("Camera", "..."),
            };
        }

        public static MenuEntry Lighting(float brightness)
        {
            if (brightness < 0f)
                return new MenuEntry("Lighting", "...");
            if (brightness < DarkFrame)
                return new MenuEntry("Lighting", "Too dark", "Light your face from the front");
            if (brightness > BrightFrame)
                return new MenuEntry("Lighting", "Too bright", "Avoid lights facing the camera");
            return new MenuEntry("Lighting", "OK");
        }

        public static MenuEntry HeartRate(IUFeel ufeel)
        {
            uint bpm = ufeel.HeartRate;
            if (ufeel.Latest?.HeartRate.Status == HeartRateStatus.WrongPairingCode)
                return new MenuEntry("Heart rate", "Wrong code", $"Enter {ufeel.PairingCode} in the watch app");

            return bpm > 0
                ? new MenuEntry("Heart rate", $"{bpm} BPM")
                : new MenuEntry("Heart rate", "None", $"Optional: Bluetooth strap or watch, or watch app with code {ufeel.PairingCode}");
        }

        private void Confirm(int row)
        {
            switch (row)
            {
                case CameraRow:
                    openCamera();
                    break;
                case EyeTrackingRow:
                    calibrateEyeTracking();
                    break;
                case EmotionRow:
                    calibrateEmotions();
                    break;
                case HideRow:
                    GameSettings.SetHideStartupCheck(!GameSettings.HideStartupCheck);
                    break;
                case ContinueRow:
                    Hide();
                    break;
            }
        }

        private void Build()
        {
            IUFeel ufeel = HubServices.UFeel;
            entries.Clear();
            entries.Add(Camera(ufeel));
            entries.Add(ufeel.Emotions.FacePresent ? new MenuEntry("Face", "OK") : new MenuEntry("Face", "Not found", "Face the camera"));
            entries.Add(Lighting(ufeel.CameraBrightness));
            entries.Add(Microphone(ufeel));
            entries.Add(HeartRate(ufeel));
            entries.Add(new MenuEntry("Eye-tracking calibration", ufeel.IsEyeTrackingCalibrated ? "Done" : "To do"));
            entries.Add(new MenuEntry("Emotion calibration", ufeel.IsEmotionCalibrated ? "Done" : "To do"));
            entries.Add(new MenuEntry(
                "Hide at startup",
                caption: $"{HubServices.Keys.Label(KeyAction.StartupCheck)} opens it anytime",
                icon: GameSettings.HideStartupCheck ? ui.CheckedIcon : ui.UncheckedIcon));
            entries.Add(new MenuEntry("Continue"));
        }

        private MenuEntry Microphone(IUFeel ufeel)
        {
            string? current = ufeel.Speech;
            if (!string.IsNullOrEmpty(current))
                heard = current!;

            return heard.Length > 0
                ? new MenuEntry("Microphone", "OK", $"\"{heard}\"")
                : new MenuEntry("Microphone", "...", "Say something");
        }
    }
}
