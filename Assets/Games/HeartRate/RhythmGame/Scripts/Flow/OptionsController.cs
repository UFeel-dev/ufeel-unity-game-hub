using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class OptionsController
    {
        public const float TabsHeight = 52f;

        private const int BackAction = 1;

        private static readonly KeyHint[] Hints =
        {
            new("Category", 0, HintKey.Tabs),
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Adjust", 0, KeyHint.Left, KeyHint.Right),
            new("Fine", 0, HintKey.Fine),
            new("Open", 0, HintKey.Confirm),
            new("Back", BackAction, HintKey.Back),
        };

        private static readonly string[] CategoryNames = { "Gameplay", "Timing", "Display", "Heart rate" };

        private static readonly Row[][] Categories =
        {
            new[] { Row.Keys, Row.ScrollSpeed, Row.NoteStyle, Row.ShowKeys, Row.ResetDefaults },
            new[] { Row.AudioOffset, Row.CalibrateOffset, Row.ResetDefaults },
            new[] { Row.HudLayout, Row.HeartFlash, Row.ResetDefaults },
            new[] { Row.SpeedAtRest, Row.SpeedAtPeak, Row.RestingHeartRate, Row.ResetDefaults },
        };

        private readonly SessionContext context;
        private readonly TabStrip tabs;
        private readonly List<MenuEntry> entries = new();
        private int selection;
        private bool resetArmed;

        public OptionsController(SessionContext context)
        {
            this.context = context;
            tabs = new TabStrip(UiKit.Shared, Screen.Header, TabsHeight, CategoryNames) { PlaysSounds = false };
        }

        private enum Row
        {
            Keys,
            ScrollSpeed,
            NoteStyle,
            ShowKeys,
            AudioOffset,
            CalibrateOffset,
            HudLayout,
            HeartFlash,
            SpeedAtRest,
            SpeedAtPeak,
            RestingHeartRate,
            ResetDefaults,
        }

        public static int RowCount
        {
            get
            {
                int count = 0;
                foreach (Row[] category in Categories)
                    count = Math.Max(count, category.Length);
                return count;
            }
        }

        private ListScreen Screen => context.Stage.Options;

        private Row Current => Categories[tabs.Selected][Screen.List.Selected];

        public void Enter()
        {
            resetArmed = false;
            Rebuild();
            Screen.Show("Options", entries, selection);
            tabs.Layout();
            context.Stage.ShowScrim(true);
            context.Stage.KeyBar.Set(Hints);
            PointerInput.ShowCursor(true);
        }

        public void Leave()
        {
            context.Resting.Save();
            selection = Screen.List.Selected;
            Screen.Hide();
            context.Stage.ShowScrim(false);
        }

        public Navigation Tick(float deltaTime)
        {
            tabs.Tick(deltaTime);
            if (context.Stage.KeyBar.Clicked(context.Mouse) == BackAction)
                return Back();
            if (SettingsHotkeys.Handle(context.Stage.Overlay))
                Refresh();

            if (tabs.HandleInput(context.Mouse))
            {
                context.Sounds.Move();
                resetArmed = false;
                Rebuild();
                Screen.Show("Options", entries, 0);
                tabs.Layout();
                return Navigation.None;
            }

            Navigation navigation = HandleList(deltaTime);
            if (resetArmed && Current != Row.ResetDefaults)
            {
                resetArmed = false;
                Refresh();
            }

            return navigation;
        }

        private Navigation HandleList(float deltaTime)
        {
            switch (Screen.List.HandleInput(deltaTime, context.Mouse))
            {
                case MenuAction.Moved:
                    context.Sounds.Move();
                    return Navigation.None;
                case MenuAction.Back:
                    return Back();
                case MenuAction.Decrease:
                    Adjust(-1);
                    return Navigation.None;
                case MenuAction.Increase:
                    Adjust(1);
                    return Navigation.None;
                case MenuAction.Confirmed:
                    return Open(Current);
                default:
                    return Navigation.None;
            }
        }

        private Navigation Back()
        {
            context.Sounds.Back();
            return Navigation.Back;
        }

        private Navigation Open(Row row)
        {
            switch (row)
            {
                case Row.Keys:
                    context.Sounds.Confirm();
                    return Navigation.Keys;
                case Row.CalibrateOffset:
                    context.Sounds.Confirm();
                    return Navigation.OffsetCalibration;
                case Row.HudLayout:
                    context.Sounds.Confirm();
                    return Navigation.HudLayout;
                case Row.ResetDefaults:
                    ConfirmReset();
                    return Navigation.None;
                default:
                    Adjust(1);
                    return Navigation.None;
            }
        }

        private void ConfirmReset()
        {
            context.Sounds.Confirm();
            if (resetArmed)
            {
                RhythmSettings.ResetDefaults();
                TempoSettings.ResetDefaults();
                context.Resting.Reset();
                context.Stage.Overlay.Toast("Options reset to defaults");
            }

            resetArmed = !resetArmed;
            Refresh();
        }

        private void Adjust(int direction)
        {
            bool fine = MenuKeys.Fine();
            switch (Current)
            {
                case Row.ScrollSpeed:
                    RhythmSettings.AdjustScroll(direction, fine);
                    break;
                case Row.AudioOffset:
                    RhythmSettings.AdjustOffset(direction, fine);
                    break;
                case Row.NoteStyle:
                    RhythmSettings.ToggleNoteStyle();
                    break;
                case Row.ShowKeys:
                    RhythmSettings.ToggleShowKeys();
                    break;
                case Row.HeartFlash:
                    RhythmSettings.AdjustFlash(direction, fine);
                    break;
                case Row.SpeedAtRest:
                    TempoSettings.AdjustRest(direction, fine);
                    break;
                case Row.SpeedAtPeak:
                    TempoSettings.AdjustPeak(direction, fine);
                    break;
                case Row.RestingHeartRate:
                    context.Resting.Adjust(direction, fine);
                    break;
                default:
                    return;
            }

            context.Sounds.Move();
            Refresh();
        }

        private void Refresh()
        {
            Rebuild();
            for (int i = 0; i < entries.Count; i++)
                Screen.List.SetItem(i, entries[i]);
        }

        private void Rebuild()
        {
            entries.Clear();
            foreach (Row row in Categories[tabs.Selected])
                entries.Add(Entry(row));
        }

        private MenuEntry Entry(Row row)
        {
            SpriteLibrary sprites = UiKit.Shared.Sprites;
            return row switch
            {
                Row.Keys => new MenuEntry("Keys", string.Join("  ", KeyBindings.PrimaryLabels()), icon: sprites.Chevron),
                Row.ScrollSpeed => new MenuEntry("Scroll speed", FormattableString.Invariant($"{RhythmSettings.ScrollTimeMs} ms")),
                Row.NoteStyle => new MenuEntry("Note style", RhythmSettings.NoteStyle == NoteStyle.Arrows ? "Arrows" : "Circles"),
                Row.ShowKeys => new MenuEntry("Show keys", RhythmSettings.ShowKeys ? "On" : "Off"),
                Row.AudioOffset => new MenuEntry("Audio offset", FormattableString.Invariant($"{RhythmSettings.AudioOffsetMs:+0;-0;0} ms")),
                Row.CalibrateOffset => new MenuEntry("Calibrate offset", icon: sprites.Play),
                Row.HudLayout => new MenuEntry("HUD layout", icon: sprites.Chevron),
                Row.HeartFlash => new MenuEntry("Heart flash", FormattableString.Invariant($"{RhythmSettings.FlashPercent}%")),
                Row.SpeedAtRest => new MenuEntry("Speed at rest", FormattableString.Invariant($"{TempoSettings.RestPercent}%")),
                Row.SpeedAtPeak => new MenuEntry("Speed at peak", FormattableString.Invariant($"{TempoSettings.PeakPercent}%")),
                Row.RestingHeartRate => new MenuEntry("Resting heart rate", FormattableString.Invariant($"{context.Resting.Bpm:0} BPM")),
                _ => new MenuEntry("Reset to defaults", caption: resetArmed ? "Press again to confirm" : "Keeps the keys and HUD layout", icon: sprites.Reset),
            };
        }
    }
}
