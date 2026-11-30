using GameHub.Common;
using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class StageView
    {
        public const int OffsetCalibrationTaps = 16;

        private const float ScrimAlpha = 0.82f;

        private readonly BackdropView backdrop;
        private readonly Scrim scrim;

        public StageView(Transform owner, UiKit kit)
        {
            Transform parent = UiCanvas.Create("RhythmStage", owner, UiCanvas.FullScreenGameOrder);
            backdrop = new BackdropView(parent, kit.Sprites);
            Playfield = new PlayfieldView(kit, parent);
            Hud = new HudView(kit, parent);
            scrim = new Scrim(kit, parent, ScrimAlpha);
            SongSelect = new SongSelectView(kit, parent);
            Results = new ResultsView(kit, parent);
            Options = new ListScreen(kit, parent, "Options", OptionsController.RowCount, new Vector2(0.5f, 0.5f), Vector2.zero, ListScreen.DefaultWidth, ListScreen.DefaultRowHeight, OptionsController.TabsHeight);
            Options.List.PlaysSounds = false;
            Keys = new KeyBindingView(kit, parent);
            OffsetCalibration = new OffsetCalibrationView(kit, parent, OffsetCalibrationTaps);
            Pause = new ListScreen(kit, parent, "Pause", 3);
            Pause.List.PlaysSounds = false;
            HudLayout = new HudLayoutView(kit, parent);
            KeyBar = new KeyBar(kit, parent);
            Overlay = new OverlayView(kit, parent);
        }

        public PlayfieldView Playfield { get; }

        public HudView Hud { get; }

        public SongSelectView SongSelect { get; }

        public ResultsView Results { get; }

        public ListScreen Options { get; }

        public KeyBindingView Keys { get; }

        public OffsetCalibrationView OffsetCalibration { get; }

        public ListScreen Pause { get; }

        public HudLayoutView HudLayout { get; }

        public KeyBar KeyBar { get; }

        public OverlayView Overlay { get; }

        public void ShowGameplay(bool visible)
        {
            Playfield.SetVisible(visible);
            Hud.SetVisible(visible);
            backdrop.SetPlaying(visible);
            if (!visible)
                Playfield.Clear();
        }

        public void ShowScrim(bool visible)
        {
            scrim.Show(visible);
        }

        public void HideScreens()
        {
            SongSelect.SetVisible(false);
            Results.SetVisible(false);
            Options.Hide();
            Keys.SetVisible(false);
            OffsetCalibration.SetVisible(false);
            Pause.Hide();
            HudLayout.SetVisible(false);
            ShowScrim(false);
        }

        public void Tick(float deltaTime, Color tint, float pulse, float flashIntensity)
        {
            backdrop.Tick(deltaTime, tint, pulse, flashIntensity);
            Options.Tick(deltaTime);
            Pause.Tick(deltaTime);
            Keys.Tick(deltaTime);
            Overlay.Tick(deltaTime);
        }
    }
}
