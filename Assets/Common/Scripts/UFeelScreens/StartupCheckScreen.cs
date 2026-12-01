using System.Collections.Generic;
using UFeel;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class StartupCheckScreen
    {
        private const int Rows = 8;
        private const float ScrimOpacity = 0.9f;
        private const float Width = 860f;
        private const float DarkFrame = 0.22f;
        private const float BrightFrame = 0.85f;
        private const int ContinueAction = 1;
        private const int CameraRow = 0;
        private const int EyeTrackingRow = 5;
        private const int EmotionRow = 6;
        private const int ContinueRow = 7;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Fix", 0, "Enter"),
            new("Continue", ContinueAction, "Esc"),
        };

        private readonly Scrim scrim;
        private readonly ListScreen screen;
        private readonly KeyBar keys;
        private readonly List<MenuEntry> entries = new();

        private bool startedSpeech;
        private string heard = string.Empty;
        private CursorLockMode previousLockState;
        private bool previousCursorVisible;

        public StartupCheckScreen(UiKit kit, Transform parent)
        {
            scrim = new Scrim(kit, parent, ScrimOpacity);
            screen = new ListScreen(kit, parent, "Startup check", Rows, new Vector2(0.5f, 0.5f), Vector2.zero, Width, ListScreen.DefaultRowHeight);
            keys = new KeyBar(kit, parent);
            keys.Set(Hints);
            keys.SetVisible(false);
        }

        public bool IsVisible { get; private set; }

        public void Show()
        {
            if (IsVisible)
                return;

            IsVisible = true;
            heard = string.Empty;
            UiFocus.Capture(this);
            previousLockState = Cursor.lockState;
            previousCursorVisible = Cursor.visible;
            PointerInput.ShowCursor(true);
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetVisible(true);
            startedSpeech = UFeelAPI.IsAvailable && !UFeelAPI.SpeechToText.IsRunning;
            if (startedSpeech)
                UFeelAPI.SpeechToText.StartDetection();

            Build();
            screen.Show("Startup check", entries, ContinueRow);
            screen.SetFooter(UFeelAPI.IsAvailable ? string.Empty : $"UFeel is unavailable: {UFeelAPI.StartError ?? "not started"}");
        }

        public void Hide()
        {
            if (!IsVisible)
                return;

            IsVisible = false;
            if (startedSpeech)
                UFeelAPI.SpeechToText.StopDetection();

            UiFocus.Release(this);
            Cursor.lockState = previousLockState;
            Cursor.visible = previousCursorVisible;
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
        }

        public void Tick(float deltaTime, PointerInput mouse, bool keepOnTop)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            if (!IsVisible)
                return;

            if (keepOnTop)
                UiFocus.KeepOnTop(this);
            Build();
            for (int i = 0; i < entries.Count; i++)
                screen.List.SetItem(i, entries[i]);

            if (!UiFocus.Has(this))
                return;

            if (keys.Clicked(mouse) == ContinueAction)
            {
                GameSounds.Play(SoundCue.MenuBack);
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
            }
        }

        private void Confirm(int row)
        {
            switch (row)
            {
                case CameraRow:
                    UFeelScreens.ShowCameraSource();
                    break;
                case EyeTrackingRow:
                    Hide();
                    UFeelScreens.BeginEyeTrackingCalibration();
                    break;
                case EmotionRow:
                    Hide();
                    UFeelScreens.BeginEmotionCalibration();
                    break;
                case ContinueRow:
                    Hide();
                    break;
            }
        }

        private void Build()
        {
            entries.Clear();
            entries.Add(Camera());
            entries.Add(Face());
            entries.Add(Lighting());
            entries.Add(Microphone());
            entries.Add(HeartRate());
            entries.Add(Calibration("Eye-tracking calibration", UFeelAPI.EyeTracking.IsCalibrated, KeyAction.EyeTrackingCalibration));
            entries.Add(Calibration("Emotion calibration", UFeelAPI.Emotion.IsCalibrated, KeyAction.EmotionCalibration));
            entries.Add(new MenuEntry("Continue"));
        }

        private static MenuEntry Camera()
        {
            if (!UFeelAPI.IsAvailable)
                return new MenuEntry("Camera", "Off", "UFeel did not start");

            return UFeelAPI.FrameStatus switch
            {
                UFeelStatus.Ok => new MenuEntry("Camera", "OK", UFeelAPI.DemoVideo is null ? "Enter to pick another camera" : "Demo video"),
                UFeelStatus.CameraUnavailable => new MenuEntry("Camera", "Missing", "Plug in a camera or close the app using it, or Enter to pick one"),
                _ => new MenuEntry("Camera", "...", "Waiting for the first frame, Enter to pick a camera"),
            };
        }

        private static MenuEntry Face()
        {
            return UFeelAPI.Emotion.Current.FacePresent
                ? new MenuEntry("Face", "OK")
                : new MenuEntry("Face", "Not found", "Sit facing the camera, about 60 cm away");
        }

        private static MenuEntry Lighting()
        {
            float brightness = UFeelAPI.CameraFeed.Brightness;
            if (brightness < 0f)
                return new MenuEntry("Lighting", "...");
            if (brightness < DarkFrame)
                return new MenuEntry("Lighting", "Too dark", "Light your face from the front");
            if (brightness > BrightFrame)
                return new MenuEntry("Lighting", "Too bright", "Move away from a lamp or window facing the camera");
            return new MenuEntry("Lighting", "OK");
        }

        private MenuEntry Microphone()
        {
            string? current = UFeelAPI.SpeechToText.Current;
            if (!string.IsNullOrEmpty(current))
                heard = current;

            if (heard.Length > 0)
                return new MenuEntry("Microphone", "OK", $"Heard \"{heard}\"");

            string change = $"Say something. Nothing heard? Pick a microphone with {KeyBinds.Label(KeyAction.Microphone)}";
            return new MenuEntry("Microphone", "...", change);
        }

        private static MenuEntry HeartRate()
        {
            uint bpm = UFeelAPI.HeartRate.Current;
            return bpm > 0
                ? new MenuEntry("Heart rate", $"{bpm} BPM")
                : new MenuEntry("Heart rate", "None", $"Optional: wear a paired Bluetooth strap, or start the watch app with code {UFeelAPI.HeartRate.PairingCode}");
        }

        private static MenuEntry Calibration(string label, bool calibrated, KeyAction key)
        {
            return calibrated
                ? new MenuEntry(label, "Done", $"Enter or {KeyBinds.Label(key)} to redo it")
                : new MenuEntry(label, "To do", $"Enter or {KeyBinds.Label(key)}");
        }
    }
}
