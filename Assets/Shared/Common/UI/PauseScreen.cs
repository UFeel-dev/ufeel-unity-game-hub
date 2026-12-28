using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class PauseScreen
    {
        private const float ScrimOpacity = 0.82f;
        private const int MaxRows = 4;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Confirm", 0, HintKey.Confirm),
            new("Resume", 0, HintKey.Back),
        };

        private readonly IHubUi ui;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly IKeyBar keys;
        private readonly SettingsPanel settings;
        private readonly List<MenuEntry> entries = new();
        private readonly List<PauseAction> actions = new();

        private bool paused;
        private object? cursor;
        private string? hintedScene;

        public PauseScreen(IHubUi ui)
        {
            this.ui = ui;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen("Pause", MaxRows);
            keys = ui.KeyBar();
            keys.SetHints(Hints);
            keys.SetVisible(false);
            settings = new SettingsPanel(ui);
        }

        private enum PauseAction
        {
            Resume,
            Settings,
            Lobby,
            Quit,
        }

        public void Tick(float deltaTime, IPointer mouse)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            settings.Tick(deltaTime, mouse);

            if (!paused)
            {
                if (UiFocus.IsFree && (MenuKeys.Pause() || MenuKeys.PauseGesture()))
                    Pause();
                else
                    ShowGestureHint();
                return;
            }

            bool onTop = UiFocus.IsTop(this);
            screen.SetVisible(onTop);
            keys.SetVisible(onTop);
            if (!UiFocus.Has(this))
                return;

            switch (screen.List.HandleInput(deltaTime, mouse))
            {
                case MenuAction.Back:
                    Resume();
                    break;
                case MenuAction.Confirmed:
                    Run(actions[screen.List.Selected]);
                    break;
            }
        }

        public void OnFocusLost()
        {
            if (!paused && UiFocus.IsFree)
                Pause();
        }

        /// <summary>Resumes the game without restoring the cursor, for a scene being unloaded.</summary>
        public void Close()
        {
            if (!paused)
                return;

            settings.Hide();
            HubServices.Clock.TimeScale = 1f;
            UiFocus.Release(this);
            paused = false;
        }

        private static string? GestureHint()
        {
            return (HandControl.CanPause, EyeControl.CanPause) switch
            {
                (true, true) => "Hold a fist or close your eyes for 1.5 s to pause",
                (true, false) => "Open your hand, then hold a fist to pause",
                (false, true) => "Close your eyes for 1.5 s to pause",
                _ => null,
            };
        }

        private void ShowGestureHint()
        {
            string scene = PlayerScene.Name;
            if (scene == SceneNames.Hub)
            {
                hintedScene = null;
                return;
            }

            if (scene == hintedScene || !UiFocus.IsFree || GestureHint() is not { } hint)
                return;

            hintedScene = scene;
            UFeelOverlay.ShowMessage(hint);
        }

        private void Resume()
        {
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
            HubServices.Clock.TimeScale = 1f;
            if (cursor != null)
                ui.RestoreCursor(cursor);
            UiFocus.Release(this);
            paused = false;
        }

        private void Pause()
        {
            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            cursor = ui.CaptureCursor();
            scrim.Show(true, Fader.DefaultSeconds);
            BuildEntries();
            screen.Show("Paused", entries, 0);
            keys.SetVisible(true);
            HubServices.Clock.TimeScale = 0f;
            UiFocus.Capture(this);
            paused = true;
        }

        private void BuildEntries()
        {
            entries.Clear();
            actions.Clear();
            Add("Resume", PauseAction.Resume);
            Add("Settings", PauseAction.Settings);
            if (!GameFlow.IsInHub)
                Add("Lobby", PauseAction.Lobby);
            Add("Exit", PauseAction.Quit);
        }

        private void Add(string label, PauseAction action)
        {
            entries.Add(new MenuEntry(label));
            actions.Add(action);
        }

        private void Run(PauseAction action)
        {
            switch (action)
            {
                case PauseAction.Resume:
                    Resume();
                    break;
                case PauseAction.Settings:
                    settings.Show();
                    break;
                case PauseAction.Lobby:
                    Resume();
                    GameFlow.ReturnToHub();
                    break;
                default:
                    GameFlow.Quit();
                    break;
            }
        }
    }
}
