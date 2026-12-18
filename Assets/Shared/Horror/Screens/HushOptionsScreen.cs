using System;
using System.Collections.Generic;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Horror
{
    public sealed class HushOptionsScreen
    {
        private const float ScrimOpacity = 0.75f;
        private const int VisibleRows = 10;
        private const int CloseAction = 1;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Change", 0, HintKey.Confirm),
            new("Close", CloseAction, HintKey.Back),
        };

        private static readonly Row[] Rows =
        {
            Row.Keys, Row.Unseen, Row.Freeze, Row.Source, Row.Mood, Row.Eyes, Row.Heart, Row.Face,
            Row.Skip, Row.Noise, Row.Lights, Row.Apparition, Row.Chase, Row.Bindings, Row.Close,
        };

        private readonly IHubUi ui;
        private readonly IUiLayer layer;
        private readonly HushDebugTools tools;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly IKeyBar keys;
        private readonly ControlsPanel controls;
        private readonly List<MenuEntry> entries = new();

        private object? cursor;
        private float lastTime;

        public HushOptionsScreen(IUiLayers layers, HushDebugTools tools)
        {
            this.tools = tools;
            layer = layers.Layer("HushOptions", UiLayerOrder.Screen, false);
            ui = layer.Hub;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen("HushOptions", VisibleRows);
            keys = ui.KeyBar();
            keys.SetHints(Hints);
            keys.SetVisible(false);
            controls = new ControlsPanel(ui);
        }

        private enum Row
        {
            Keys,
            Unseen,
            Freeze,
            Source,
            Mood,
            Eyes,
            Heart,
            Face,
            Skip,
            Noise,
            Lights,
            Apparition,
            Chase,
            Bindings,
            Close,
        }

        public bool IsOpen { get; private set; }

        public void Show()
        {
            if (IsOpen)
                return;

            IsOpen = true;
            lastTime = HubServices.Clock.UnscaledTime;
            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            cursor = ui.CaptureCursor();
            HubServices.Clock.TimeScale = 0f;
            UiFocus.Capture(this);
            scrim.Show(true, Fader.DefaultSeconds);
            Rebuild();
            screen.Show("Debug options", entries, 0);
            keys.SetVisible(true);
        }

        public void Hide()
        {
            if (!IsOpen)
                return;

            IsOpen = false;
            controls.Hide();
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
            HubServices.Clock.TimeScale = 1f;
            if (cursor != null)
                ui.RestoreCursor(cursor);
            UiFocus.Release(this);
        }

        public void Tick()
        {
            float now = HubServices.Clock.UnscaledTime;
            float deltaTime = MathF.Min(now - lastTime, 0.1f);
            lastTime = now;
            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            controls.Tick(deltaTime, mouse);
            if (!IsOpen)
                return;

            bool onTop = UiFocus.IsTop(this);
            screen.SetVisible(onTop);
            keys.SetVisible(onTop);
            if (!UiFocus.Has(this))
                return;

            if (keys.Clicked(mouse) == CloseAction)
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
                case MenuAction.Increase:
                    Change(Rows[screen.List.Selected], 1);
                    break;
                case MenuAction.Decrease:
                    Change(Rows[screen.List.Selected], -1);
                    break;
            }
        }

        public void Close()
        {
            Hide();
            controls.Hide();
        }

        private static string OnOff(bool value) => value ? "On" : "Off";

        private void Change(Row row, int step)
        {
            HushGame game = tools.Game;
            SimulatedAffectSource simulated = tools.Simulated;
            switch (row)
            {
                case Row.Keys:
                    tools.KeysEnabled = !tools.KeysEnabled;
                    break;
                case Row.Unseen:
                    game.Unseen = !game.Unseen;
                    break;
                case Row.Freeze:
                    game.MonsterFrozen = !game.MonsterFrozen;
                    break;
                case Row.Source:
                    tools.ToggleSource();
                    break;
                case Row.Mood:
                    tools.SetMood(tools.Mood + step);
                    break;
                case Row.Eyes:
                    simulated.EyesClosed = !simulated.EyesClosed;
                    break;
                case Row.Heart:
                    simulated.HasHeart = !simulated.HasHeart;
                    break;
                case Row.Face:
                    simulated.HasFace = !simulated.HasFace;
                    break;
                case Row.Bindings:
                    controls.Show();
                    return;
                case Row.Close:
                    Hide();
                    return;
                default:
                    Hide();
                    Run(row);
                    return;
            }

            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            Refresh();
        }

        private void Run(Row row)
        {
            HushGame game = tools.Game;
            switch (row)
            {
                case Row.Skip:
                    game.Skip();
                    break;
                case Row.Noise:
                    game.Session.ForceScare(ScareKind.Sound);
                    break;
                case Row.Lights:
                    game.Session.ForceScare(ScareKind.Lights);
                    break;
                case Row.Apparition:
                    game.Session.ForceScare(ScareKind.Apparition);
                    break;
                default:
                    game.Session.ForceScare(ScareKind.Chase);
                    break;
            }
        }

        private void Refresh()
        {
            Rebuild();
            for (int i = 0; i < entries.Count; i++)
                screen.List.SetItem(i, entries[i]);
        }

        private void Rebuild()
        {
            HushGame game = tools.Game;
            SimulatedAffectSource simulated = tools.Simulated;
            entries.Clear();
            foreach (Row row in Rows)
            {
                entries.Add(row switch
                {
                    Row.Keys => new MenuEntry("Debug keys", OnOff(tools.KeysEnabled)),
                    Row.Unseen => new MenuEntry("Unseen", OnOff(game.Unseen), "The monster never notices or catches you"),
                    Row.Freeze => new MenuEntry("Freeze monster", OnOff(game.MonsterFrozen)),
                    Row.Source => new MenuEntry("Signals", tools.IsSimulated ? "Simulated" : "Live"),
                    Row.Mood => new MenuEntry("Simulated mood", tools.MoodName),
                    Row.Eyes => new MenuEntry("Simulated eyes", simulated.EyesClosed ? "Closed" : "Open"),
                    Row.Heart => new MenuEntry("Simulated heart", OnOff(simulated.HasHeart)),
                    Row.Face => new MenuEntry("Simulated face", OnOff(simulated.HasFace)),
                    Row.Skip => new MenuEntry("Next step"),
                    Row.Noise => new MenuEntry("Scare: noise"),
                    Row.Lights => new MenuEntry("Scare: lights out"),
                    Row.Apparition => new MenuEntry("Scare: apparition"),
                    Row.Chase => new MenuEntry("Scare: chase"),
                    Row.Bindings => new MenuEntry("Key bindings", icon: ui.ChevronIcon),
                    _ => new MenuEntry("Close"),
                });
            }
        }
    }
}
