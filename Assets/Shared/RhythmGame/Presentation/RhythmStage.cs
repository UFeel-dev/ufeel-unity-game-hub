using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmStage
    {
        private readonly RhythmBackdrop backdrop;

        public RhythmStage(IUiLayers layers)
        {
            Layers = layers;
            backdrop = new RhythmBackdrop(layers);
            IUiLayer play = layers.Layer("RhythmPlay", UiLayerOrder.Hud);
            Playfield = new RhythmPlayfield(play);
            Hud = new RhythmHud(play);
            Overlay = new RhythmOverlay(layers);
            ApplySettings();
            ShowGameplay(false);
        }

        public IUiLayers Layers { get; }

        public RhythmPlayfield Playfield { get; }

        public RhythmHud Hud { get; }

        public RhythmOverlay Overlay { get; }

        public RhythmSkin Skin { get; private set; }

        public void ApplySettings()
        {
            Skin = RhythmSettings.Skin;
            Playfield.Skin = Skin;
            Playfield.Style = RhythmSettings.NoteStyle;
            Hud.Skin = Skin;
            backdrop.SetSkin(Skin);
        }

        public void ShowGameplay(bool visible)
        {
            Playfield.SetVisible(visible);
            Hud.SetVisible(visible);
            if (!visible)
                Playfield.Clear();
        }

        public void Tick(float deltaTime)
        {
            backdrop.SetSkin(Skin);
            Playfield.Fit();
            Hud.Fit();
            Overlay.Tick(deltaTime);
        }
    }
}
