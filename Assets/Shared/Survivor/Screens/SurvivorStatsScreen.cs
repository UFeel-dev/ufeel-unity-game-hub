using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorStatsScreen : ISurvivorScreen
    {
        private const int BackAction = 1;
        private const float Padding = 40f;
        private const float TitleHeight = 60f;

        private readonly IUiLayer layer;
        private readonly SurvivorStatsView view;
        private readonly IKeyBar keyBar;

        public SurvivorStatsScreen(ISurvivorUiBackend layers, SurvivorStatsSnapshot snapshot)
        {
            layer = layers.Layer("SurvivorStatsMenu", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            UiRect frame = UiRect.Centered(viewport, new Vector2(MathF.Min(1500f, viewport.X * 0.94f), MathF.Min(snapshot.Spells.Count > 16 ? 960f : 860f, viewport.Y * 0.9f)));
            layer.Scrim(0.6f).Show(true);
            SurvivorSigil.Frame(layers, layer, frame, frame.Y + Padding + TitleHeight + 4f);
            IUiNode panel = layer.Group(frame);
            IUiText title = layer.Text(new UiRect(Padding + 12f, Padding, frame.Width - (2f * Padding), TitleHeight), UiType.Title, true, TextAlign.Left, UiPalette.Text, panel);
            title.Text = "Stats";

            const float top = Padding + TitleHeight + 12f;
            view = new SurvivorStatsView(layers, layer, new UiRect(Padding, top, frame.Width - (2f * Padding), frame.Height - top - Padding), snapshot, panel);
            keyBar = layer.KeyBar();
            keyBar.SetHints(new[] { new KeyHint(SurvivorLocalization.Text("Back", "Retour"), BackAction, HintKey.Back) });
        }

        public int? Tick(float deltaTime)
        {
            layer.Mouse.Tick();
            view.Tick(deltaTime, layer.Mouse);
            if (!UiFocus.IsFree)
                return null;

            return keyBar.Clicked(layer.Mouse) == BackAction || MenuKeys.Back() ? 0 : null;
        }

        public void Close() => layer.Close();
    }
}
