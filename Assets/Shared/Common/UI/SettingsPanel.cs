using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class SettingsPanel
    {
        private const float ScrimOpacity = 0.86f;
        private const float TabsHeight = 52f;
        private const int BackAction = 1;

        private static readonly KeyHint[] Hints =
        {
            new("Category", 0, HintKey.Tabs),
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Adjust", 0, KeyHint.Left, KeyHint.Right),
            new("Fine", 0, HintKey.Fine),
            new("Back", BackAction, HintKey.Back),
        };

        private static readonly string[] CategoryNames = { "Audio", "Display", "Controls", "Sensors" };

        private static readonly Row[][] Categories =
        {
            new[] { Row.MasterVolume, Row.MusicVolume, Row.EffectsVolume, Row.Microphone, Row.SpeechLanguage },
            new[] { Row.Fullscreen, Row.VSync, Row.PerformanceMode, Row.FieldOfView, Row.FlashlightIntensity },
            new[] { Row.LookSensitivity, Row.InvertLook, Row.EyeControl, Row.HandControl, Row.KeyBindings },
            new[] { Row.Camera, Row.EyeTrackingCalibration, Row.EmotionCalibration, Row.ResetEmotionCalibration, Row.Players, Row.StartupCheck, Row.Privacy, Row.WatchCode },
        };

        private readonly IHubUi ui;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly ITabStrip tabs;
        private readonly IKeyBar keys;
        private readonly List<MenuEntry> entries = new();
        private readonly ControlsPanel controls;

        private bool eyeTrackingCalibrated;
        private bool emotionCalibrated;
        private bool resetArmed;
        private bool shownForGamepad;
        private Task<bool>? languageSwitch;

        public SettingsPanel(IHubUi ui)
        {
            this.ui = ui;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen("Settings", RowCount, headerHeight: TabsHeight);
            tabs = ui.TabStrip(screen, TabsHeight, CategoryNames);
            keys = ui.KeyBar();
            keys.SetHints(Hints);
            keys.SetVisible(false);
            controls = new ControlsPanel(ui);
        }

        private enum Row
        {
            MasterVolume,
            MusicVolume,
            EffectsVolume,
            Microphone,
            SpeechLanguage,
            Fullscreen,
            VSync,
            PerformanceMode,
            FieldOfView,
            FlashlightIntensity,
            LookSensitivity,
            InvertLook,
            EyeControl,
            HandControl,
            KeyBindings,
            EyeTrackingCalibration,
            EmotionCalibration,
            ResetEmotionCalibration,
            Players,
            StartupCheck,
            Privacy,
            Camera,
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
            tabs.SelectTab(0);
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

        public void Tick(float deltaTime, IPointer mouse)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            tabs.Tick(deltaTime);
            controls.Tick(deltaTime, mouse);
            if (languageSwitch is { IsCompleted: true })
            {
                languageSwitch = null;
                if (IsVisible)
                    Refresh();
            }

            if (IsVisible && shownForGamepad != HubServices.Keys.UsesGamepad)
                Refresh();

            bool onTop = IsVisible && UiFocus.IsTop(this);
            screen.SetVisible(onTop);
            keys.SetVisible(onTop);
            if (!onTop || !UiFocus.Has(this))
                return;

            if (keys.Clicked(mouse) == BackAction)
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                Hide();
                return;
            }

            if (tabs.HandleInput(mouse))
            {
                resetArmed = false;
                ShowCategory();
                return;
            }

            if (HandControl.DragSteps != 0 && IsRange(Current))
                Adjust(HandControl.DragSteps);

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
            if (disarm || eyeTrackingCalibrated != HubServices.UFeel.IsEyeTrackingCalibrated || emotionCalibrated != HubServices.UFeel.IsEmotionCalibrated)
                Refresh();
        }

        private static bool IsRange(Row row)
        {
            return row is Row.MasterVolume or Row.MusicVolume or Row.EffectsVolume or Row.FieldOfView or Row.FlashlightIntensity or Row.LookSensitivity;
        }

        private void Confirm(Row row)
        {
            switch (row)
            {
                case Row.Microphone:
                    UFeelOverlay.ShowMicrophone();
                    break;
                case Row.KeyBindings:
                    controls.Show();
                    break;
                case Row.EyeTrackingCalibration:
                    UFeelOverlay.BeginEyeTrackingCalibration();
                    break;
                case Row.EmotionCalibration:
                    UFeelOverlay.BeginEmotionCalibration();
                    break;
                case Row.ResetEmotionCalibration:
                    ConfirmEmotionReset();
                    break;
                case Row.Players:
                    UFeelOverlay.ShowPlayers();
                    break;
                case Row.StartupCheck:
                    UFeelOverlay.ShowStartupCheck();
                    break;
                case Row.Camera:
                    UFeelOverlay.ShowCameraSource();
                    break;
                case Row.Privacy:
                    UFeelOverlay.ShowConsent();
                    break;
                case Row.WatchCode:
                    HubServices.UFeel.RenewPairingCode();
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
                UFeelOverlay.ResetEmotionCalibration();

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
                case Row.PerformanceMode:
                    GameSettings.TogglePerformance();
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
                case Row.EyeControl:
                    GameSettings.ToggleEyeControl();
                    break;
                case Row.HandControl:
                    GameSettings.ToggleHandControl();
                    break;
                case Row.SpeechLanguage:
                    SwitchSpeechLanguage();
                    break;
                default:
                    return;
            }

            Refresh();
        }

        private void SwitchSpeechLanguage()
        {
            if (languageSwitch != null)
                return;

            SpeechLanguage next = HubServices.UFeel.SpeechLanguage == SpeechLanguage.English ? SpeechLanguage.French : SpeechLanguage.English;
            languageSwitch = HubServices.UFeel.SetSpeechLanguageAsync(next);
        }

        private void ShowCategory()
        {
            Rebuild();
            screen.Show("Settings", entries, 0);
            tabs.Layout();
        }

        private static string ConfirmLabel()
        {
            IHubKeys keys = HubServices.Keys;
            return keys.UsesGamepad ? PadBindings.Label(PadBindings.Confirm, keys.PadStyle) : "Enter";
        }

        private void Refresh()
        {
            Rebuild();
            for (int i = 0; i < entries.Count; i++)
                screen.List.SetItem(i, entries[i]);
        }

        private void Rebuild()
        {
            shownForGamepad = HubServices.Keys.UsesGamepad;
            eyeTrackingCalibrated = HubServices.UFeel.IsEyeTrackingCalibrated;
            emotionCalibrated = HubServices.UFeel.IsEmotionCalibrated;

            entries.Clear();
            foreach (Row row in Categories[tabs.Selected])
                entries.Add(Entry(row));
        }

        private MenuEntry Entry(Row row)
        {
            return row switch
            {
                Row.MasterVolume => new MenuEntry("Master volume", Percent(GameSettings.MasterVolume)),
                Row.MusicVolume => new MenuEntry("Music volume", Percent(GameSettings.MusicVolume)),
                Row.EffectsVolume => new MenuEntry("Effects volume", Percent(GameSettings.EffectsVolume)),
                Row.Microphone => new MenuEntry("Microphone", icon: ui.ChevronIcon),
                Row.SpeechLanguage => new MenuEntry("Speech language", SpeechLanguageName()),
                Row.Fullscreen => new MenuEntry("Fullscreen", OnOff(GameSettings.Fullscreen)),
                Row.VSync => new MenuEntry("VSync", OnOff(GameSettings.VSync)),
                Row.PerformanceMode => PerformanceEntry(),
                Row.FieldOfView => new MenuEntry("Field of view", FormattableString.Invariant($"{GameSettings.FieldOfView}°")),
                Row.FlashlightIntensity => new MenuEntry("Flashlight intensity", Percent(GameSettings.FlashlightIntensity)),
                Row.LookSensitivity => new MenuEntry("Mouse sensitivity", Percent(GameSettings.LookSensitivity)),
                Row.InvertLook => new MenuEntry("Invert mouse Y", OnOff(GameSettings.InvertLook)),
                Row.EyeControl => new MenuEntry("Eye control", OnOff(GameSettings.EyeControl)),
                Row.HandControl => new MenuEntry("Hand control", OnOff(GameSettings.HandControl)),
                Row.KeyBindings => new MenuEntry("Key bindings", icon: ui.ChevronIcon),
                Row.EyeTrackingCalibration => new MenuEntry("Eye-tracking calibration", caption: eyeTrackingCalibrated ? "Calibrated" : "Not calibrated", icon: ui.PlayIcon),
                Row.EmotionCalibration => new MenuEntry("Emotion calibration", caption: emotionCalibrated ? "Personal profile" : "General model", icon: ui.PlayIcon),
                Row.Camera => new MenuEntry("Camera", icon: ui.ChevronIcon),
                Row.WatchCode => new MenuEntry("Watch code", HubServices.UFeel.PairingCode, $"{ConfirmLabel()}: new code"),
                Row.Players => new MenuEntry("Players", icon: ui.ChevronIcon),
                Row.StartupCheck => new MenuEntry("Startup check", icon: ui.ChevronIcon),
                Row.Privacy => new MenuEntry("Privacy", icon: ui.ChevronIcon),
                _ => new MenuEntry("Reset emotion calibration", caption: resetArmed ? "Press again to confirm" : "Back to the general model", icon: ui.ResetIcon, isEnabled: emotionCalibrated),
            };
        }

        private static MenuEntry PerformanceEntry()
        {
            return GameSettings.Performance == PerformanceMode.Light
                ? new MenuEntry("Performance mode", "Light", "Slower tracking, smoother game")
                : new MenuEntry("Performance mode", "Full", "Tracking at full speed");
        }

        private string SpeechLanguageName()
        {
            if (languageSwitch != null)
                return "Loading...";

            return HubServices.UFeel.SpeechLanguage == SpeechLanguage.English ? "English" : "Français";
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
