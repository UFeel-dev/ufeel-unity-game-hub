using GameHub.Common;
using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class StageView
    {
        private readonly BackdropView backdrop;

        public StageView(Transform owner, UiKit kit)
        {
            Transform back = UiCanvas.Create("RhythmBackdrop", owner, UiCanvas.GameOrder - 2);
            backdrop = new BackdropView(back, kit.Sprites);
            Shared = new RhythmStage(new UnityUiLayers(kit, owner, gammaBlend: true));
            SongSelect = new RhythmSongSelect(Shared.Layers);
            Transform parent = UiCanvas.Create("RhythmStage", owner, UiCanvas.FullScreenGameOrder);
            KeyBar = new KeyBar(kit, parent);
            ApplySettings();
        }

        public RhythmStage Shared { get; }

        public RhythmPlayfield Playfield => Shared.Playfield;

        public RhythmHud Hud => Shared.Hud;

        public RhythmOverlay Overlay => Shared.Overlay;

        public IUiLayers Layers => Shared.Layers;

        public RhythmSongSelect SongSelect { get; }

        public KeyBar KeyBar { get; }

        public void ApplySettings()
        {
            Shared.ApplySettings();
            backdrop.Skin = Shared.Skin;
            SongSelect.Skin = Shared.Skin;
        }

        public void ShowGameplay(bool visible)
        {
            Shared.ShowGameplay(visible);
            backdrop.SetPlaying(visible);
        }

        public void HideScreens()
        {
            SongSelect.SetVisible(false);
        }

        public void Tick(float deltaTime, Color tint, float pulse, float flashIntensity)
        {
            backdrop.Tick(deltaTime, tint, pulse, flashIntensity);
            Shared.Tick(deltaTime);
        }
    }
}
