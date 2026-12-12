using System;
using System.Collections.Generic;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class OptionsController
    {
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

        private static readonly Row[][] Categories =
        {
            new[] { Row.Keys, Row.ScrollSpeed, Row.NoteStyle, Row.ShowKeys, Row.ResetDefaults },
            new[] { Row.AudioOffset, Row.CalibrateOffset, Row.ResetDefaults },
            new[] { Row.Skin, Row.HudLayout, Row.HeartFlash, Row.ResetDefaults },
            new[] { Row.RestingHeartRate, Row.SpeedAtRest, Row.SpeedAtPeak, Row.ResetDefaults },
        };

        private readonly SessionContext context;
        private readonly List<MenuEntry> entries = new();
        private RhythmOptions? view;
        private int tab;
        private int selection;
        private bool resetArmed;

        public OptionsController(SessionContext context)
        {
            this.context = context;
        }

        private enum Row
        {
            Keys,
            ScrollSpeed,
            NoteStyle,
            ShowKeys,
            AudioOffset,
            CalibrateOffset,
            Skin,
            HudLayout,
            HeartFlash,
            SpeedAtRest,
            SpeedAtPeak,
            RestingHeartRate,
            ResetDefaults,
        }

        private RhythmOptions View => view!;

        private Row Current => Categories[tab][View.Selected];

        public void Enter()
        {
            resetArmed = false;
            view = new RhythmOptions(context.Stage.Layers);
            Rebuild();
            View.ShowTab(tab, entries, selection);
            RefreshPreview();
            context.Stage.KeyBar.Set(Hints);
            PointerInput.ShowCursor(true);
        }

        public void Leave()
        {
            context.Resting.Save();
            if (view == null)
                return;

            selection = view.Selected;
            view.Close();
            view = null;
        }

        public Navigation Tick(float deltaTime)
        {
            View.Tick(deltaTime);
            if (context.Stage.KeyBar.Clicked(context.Mouse) == BackAction)
                return Back();
            if (SettingsHotkeys.Handle(context.Stage.Overlay))
                Refresh();

            int? next = View.PressedTab() ?? KeyTab();
            if (next.HasValue && next.Value != tab)
            {
                context.Sounds.Move();
                resetArmed = false;
                tab = next.Value;
                Rebuild();
                View.ShowTab(tab, entries, 0);
                RefreshPreview();
                return Navigation.None;
            }

            RhythmSkin? skin = View.PressedSkin();
            if (skin.HasValue && skin.Value != RhythmSettings.Skin)
                Adjust(Row.Skin, 1);

            if (tab == RhythmOptions.HeartRateTab)
                RefreshHeart();

            Navigation navigation = HandleList(deltaTime);
            if (resetArmed && Current != Row.ResetDefaults)
            {
                resetArmed = false;
                Refresh();
            }

            return navigation;
        }

        private int? KeyTab()
        {
            if (!HubServices.Keys.Down(MenuKey.Tab))
                return null;

            int step = MenuKeys.Fine() ? -1 : 1;
            return (tab + step + Categories.Length) % Categories.Length;
        }

        private Navigation HandleList(float deltaTime)
        {
            switch (View.HandleList(deltaTime))
            {
                case MenuAction.Moved:
                    context.Sounds.Move();
                    return Navigation.None;
                case MenuAction.Back:
                    return Back();
                case MenuAction.Decrease:
                    Adjust(Current, -1);
                    return Navigation.None;
                case MenuAction.Increase:
                    Adjust(Current, 1);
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
                    Adjust(row, 1);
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
                context.Stage.ApplySettings();
                context.Stage.Overlay.Toast("Options reset to defaults");
            }

            resetArmed = !resetArmed;
            Refresh();
        }

        private void Adjust(Row row, int direction)
        {
            bool fine = MenuKeys.Fine();
            switch (row)
            {
                case Row.ScrollSpeed:
                    RhythmSettings.AdjustScroll(direction, fine);
                    break;
                case Row.AudioOffset:
                    RhythmSettings.AdjustOffset(direction, fine);
                    break;
                case Row.NoteStyle:
                    RhythmSettings.StepNoteStyle(direction);
                    break;
                case Row.ShowKeys:
                    RhythmSettings.ToggleShowKeys();
                    break;
                case Row.Skin:
                    RhythmSettings.ToggleSkin();
                    context.Stage.ApplySettings();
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
                View.SetItem(i, entries[i]);
            RefreshPreview();
        }

        private void RefreshPreview()
        {
            View.SetGameplay(RhythmSettings.NoteStyle, RhythmSettings.ScrollTimeMs, KeyBindings.LaneLabels(), RhythmSettings.ShowKeys);
            View.SetOffset(RhythmSettings.AudioOffsetMs);
            View.SetDisplay(RhythmSettings.Skin, RhythmSettings.FlashPercent);
            RefreshHeart();
        }

        private void RefreshHeart()
        {
            float resting = context.Resting.Bpm;
            View.SetHeartRate(TempoSettings.RestPercent, TempoSettings.PeakPercent, resting, context.Monitor.Exertion(resting), context.Monitor.HasReading);
        }

        private void Rebuild()
        {
            entries.Clear();
            foreach (Row row in Categories[tab])
                entries.Add(Entry(row));
        }

        private MenuEntry Entry(Row row)
        {
            SpriteLibrary sprites = UiKit.Shared.Sprites;
            return row switch
            {
                Row.Keys => new MenuEntry("Keys", string.Join("  ", KeyBindings.PrimaryLabels()), icon: sprites.Chevron),
                Row.ScrollSpeed => new MenuEntry("Scroll speed", FormattableString.Invariant($"{RhythmSettings.ScrollTimeMs} ms")),
                Row.NoteStyle => new MenuEntry("Note style", RhythmSettings.NoteStyle.ToString()),
                Row.ShowKeys => new MenuEntry("Show keys", RhythmSettings.ShowKeys ? "On" : "Off"),
                Row.AudioOffset => new MenuEntry("Audio offset", FormattableString.Invariant($"{RhythmSettings.AudioOffsetMs:+0;-0;0} ms")),
                Row.CalibrateOffset => new MenuEntry("Calibrate offset", icon: sprites.Play),
                Row.Skin => new MenuEntry("Skin", RhythmSettings.Skin.ToString()),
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
