using System;
using System.Collections.Generic;
using GameHub.Sessions;
using UFeel;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class SettingsPanel
    {
        private const float ScrimOpacity = 0.86f;
        private const float TabsHeight = 52f;
        private const int BackAction = 1;

        private static readonly KeyHint[] Hints =
        {
            new("Category", 0, "Tab"),
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Adjust", 0, KeyHint.Left, KeyHint.Right),
            new("Fine", 0, "Shift"),
            new("Back", BackAction, "Esc"),
        };

        private static readonly string[] CategoryNames = { "Audio", "Display", "Controls", "Sensors" };

        private static readonly Row[][] Categories =
        {
            new[] { Row.MasterVolume, Row.MusicVolume, Row.EffectsVolume, Row.Microphone },
            new[] { Row.Fullscreen, Row.VSync, Row.FieldOfView, Row.FlashlightIntensity },
            new[] { Row.LookSensitivity, Row.InvertLook, Row.KeyBindings },
            new[] { Row.Camera, Row.EyeTrackingCalibration, Row.EmotionCalibration, Row.ResetEmotionCalibration, Row.StartupCheck, Row.Privacy, Row.RecordSessions, Row.WatchCode },
        };

        private readonly UiKit kit;
        private readonly Scrim scrim;
        private readonly ListScreen screen;
        private readonly TabStrip tabs;
        private readonly KeyBar keys;
        private readonly List<MenuEntry> entries = new();
        private readonly ControlsPanel controls;

        private bool eyeTrackingCalibrated;
        private bool emotionCalibrated;
        private bool resetArmed;

        public SettingsPanel(UiKit kit, Transform parent)
        {
            this.kit = kit;
            scrim = new Scrim(kit, parent, ScrimOpacity);
            screen = new ListScreen(kit, parent, "Settings", RowCount, new Vector2(0.5f, 0.5f), Vector2.zero, ListScreen.DefaultWidth, ListScreen.DefaultRowHeight, TabsHeight);
            tabs = new TabStrip(kit, screen.Header, TabsHeight, CategoryNames);
            keys = new KeyBar(kit, parent);
            keys.Set(Hints);
            keys.SetVisible(false);
            controls = new ControlsPanel(kit, parent);
        }

        private enum Row
        {
            MasterVolume,
            MusicVolume,
            EffectsVolume,
            Microphone,
            Fullscreen,
            VSync,
            FieldOfView,
            FlashlightIntensity,
            LookSensitivity,
            InvertLook,
            KeyBindings,
            EyeTrackingCalibration,
            EmotionCalibration,
            ResetEmotionCalibration,
            StartupCheck,
            Privacy,
            Camera,
            RecordSessions,
            WatchCode,
        }

        private static int RowCount
        {
            get
            {
                int count = 0;
                foreach (Row[] category in Categories)
                    count = Math.Max(count, category.Length);
                return count;
            }
        }

        public bool IsVisible { get; private set; }

        private Row Current => Categories[tabs.Selected][screen.List.Selected];

        public void Show()
        {
            if (IsVisible)
                return;

            IsVisible = true;
            resetArmed = false;
            UiFocus.Capture(this);
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetVisible(true);
            tabs.Select(0);
            ShowCategory();
        }

        public void Hide()
        {
            if (!IsVisible)
                return;

            controls.Hide();
            IsVisible = false;
            GameSettings.Save();
            UiFocus.Release(this);
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
        }

        public void Tick(float deltaTime, PointerInput mouse)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            tabs.Tick(deltaTime);
            controls.Tick(deltaTime, mouse);
            bool onTop = IsVisible && UiFocus.IsTop(this);
            screen.SetVisible(onTop);
            keys.SetVisible(onTop);
            if (!onTop || !UiFocus.Has(this))
                return;

            if (keys.Clicked(mouse) == BackAction)
            {
                GameSounds.Play(SoundCue.MenuBack);
                Hide();
                return;
            }

            if (tabs.HandleInput(mouse))
            {
                resetArmed = false;
                ShowCategory();
                return;
            }

            switch (screen.List.HandleInput(deltaTime, mouse))
            {
                case MenuAction.Back:
                    Hide();
                    break;
                case MenuAction.Decrease:
                    Adjust(-1);
                    break;
                case MenuAction.Increase:
                    Adjust(1);
                    break;
                case MenuAction.Confirmed:
                    Confirm(Current);
                    break;
            }

            if (!IsVisible)
                return;

            bool disarm = resetArmed && Current != Row.ResetEmotionCalibration;
            if (disarm)
                resetArmed = false;
            if (disarm || eyeTrackingCalibrated != UFeelAPI.EyeTracking.IsCalibrated || emotionCalibrated != UFeelAPI.Emotion.IsCalibrated)
                Refresh();
        }

        private void Confirm(Row row)
        {
            switch (row)
            {
                case Row.Microphone:
                    UFeelScreens.ShowMicrophone();
                    break;
                case Row.KeyBindings:
                    controls.Show();
                    break;
                case Row.EyeTrackingCalibration:
                    UFeelScreens.BeginEyeTrackingCalibration();
                    break;
                case Row.EmotionCalibration:
                    UFeelScreens.BeginEmotionCalibration();
                    break;
                case Row.ResetEmotionCalibration:
                    ConfirmEmotionReset();
                    break;
                case Row.StartupCheck:
                    UFeelScreens.ShowStartupCheck();
                    break;
                case Row.Camera:
                    UFeelScreens.ShowCameraSource();
                    break;
                case Row.Privacy:
                    UFeelScreens.ShowConsent();
                    break;
                case Row.WatchCode:
                    UFeelAPI.HeartRate.RenewPairingCode();
                    Refresh();
                    break;
                default:
                    Adjust(1);
                    break;
            }
        }

        private void ConfirmEmotionReset()
        {
            if (!emotionCalibrated)
                return;

            if (resetArmed)
                UFeelScreens.ResetEmotionCalibration();

            resetArmed = !resetArmed;
            Refresh();
        }

        private void Adjust(int direction)
        {
            bool fine = MenuKeys.Fine();
            switch (Current)
            {
                case Row.MasterVolume:
                    GameSettings.AdjustMasterVolume(direction, fine);
                    break;
                case Row.MusicVolume:
                    GameSettings.AdjustMusicVolume(direction, fine);
                    break;
                case Row.EffectsVolume:
                    GameSettings.AdjustEffectsVolume(direction, fine);
                    break;
                case Row.Fullscreen:
                    GameSettings.ToggleFullscreen();
                    break;
                case Row.VSync:
                    GameSettings.ToggleVSync();
                    break;
                case Row.FieldOfView:
                    GameSettings.AdjustFieldOfView(direction, fine);
                    break;
                case Row.FlashlightIntensity:
                    GameSettings.AdjustFlashlightIntensity(direction, fine);
                    break;
                case Row.LookSensitivity:
                    GameSettings.AdjustLookSensitivity(direction, fine);
                    break;
                case Row.InvertLook:
                    GameSettings.ToggleInvertLook();
                    break;
                case Row.RecordSessions:
                    SessionRecorder.IsEnabled = !SessionRecorder.IsEnabled;
                    break;
                default:
                    return;
            }

            Refresh();
        }

        private void ShowCategory()
        {
            Rebuild();
            screen.Show("Settings", entries, 0);
            tabs.Layout();
        }

        private void Refresh()
        {
            Rebuild();
            for (int i = 0; i < entries.Count; i++)
                screen.List.SetItem(i, entries[i]);
        }

        private void Rebuild()
        {
            eyeTrackingCalibrated = UFeelAPI.EyeTracking.IsCalibrated;
            emotionCalibrated = UFeelAPI.Emotion.IsCalibrated;

            entries.Clear();
            foreach (Row row in Categories[tabs.Selected])
                entries.Add(Entry(row));
        }

        private MenuEntry Entry(Row row)
        {
            SpriteLibrary sprites = kit.Sprites;
            return row switch
            {
                Row.MasterVolume => new MenuEntry("Master volume", Percent(GameSettings.MasterVolume)),
                Row.MusicVolume => new MenuEntry("Music volume", Percent(GameSettings.MusicVolume)),
                Row.EffectsVolume => new MenuEntry("Effects volume", Percent(GameSettings.EffectsVolume)),
                Row.Microphone => new MenuEntry("Microphone", icon: sprites.Chevron),
                Row.Fullscreen => new MenuEntry("Fullscreen", OnOff(GameSettings.Fullscreen)),
                Row.VSync => new MenuEntry("VSync", OnOff(GameSettings.VSync)),
                Row.FieldOfView => new MenuEntry("Field of view", FormattableString.Invariant($"{GameSettings.FieldOfView}°")),
                Row.FlashlightIntensity => new MenuEntry("Flashlight intensity", Percent(GameSettings.FlashlightIntensity)),
                Row.LookSensitivity => new MenuEntry("Mouse sensitivity", Percent(GameSettings.LookSensitivity)),
                Row.InvertLook => new MenuEntry("Invert mouse Y", OnOff(GameSettings.InvertLook)),
                Row.KeyBindings => new MenuEntry("Key bindings", icon: sprites.Chevron),
                Row.EyeTrackingCalibration => new MenuEntry("Eye-tracking calibration", caption: eyeTrackingCalibrated ? "Calibrated" : "Not calibrated", icon: sprites.Play),
                Row.EmotionCalibration => new MenuEntry("Emotion calibration", caption: emotionCalibrated ? "Personal profile" : "General model", icon: sprites.Play),
                Row.Camera => new MenuEntry("Camera", icon: sprites.Chevron),
                Row.RecordSessions => new MenuEntry("Record sessions", OnOff(SessionRecorder.IsEnabled)),
                Row.WatchCode => new MenuEntry("Watch code", UFeelAPI.HeartRate.PairingCode, "Enter: new code"),
                Row.StartupCheck => new MenuEntry("Startup check", icon: sprites.Chevron),
                Row.Privacy => new MenuEntry("Privacy", icon: sprites.Chevron),
                _ => new MenuEntry("Reset emotion calibration", caption: resetArmed ? "Press again to confirm" : "Back to the general model", icon: sprites.Reset, isEnabled: emotionCalibrated),
            };
        }

        private static string Percent(int value)
        {
            return FormattableString.Invariant($"{value}%");
        }

        private static string OnOff(bool value)
        {
            return value ? "On" : "Off";
        }
    }
}
