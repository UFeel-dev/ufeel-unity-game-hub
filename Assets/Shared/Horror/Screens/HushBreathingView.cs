using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushBreathingView
    {
        private const float Radius = 120f;
        private const float SmallestScale = 0.3f;
        private const float FadeTime = 0.8f;
        private const float CenterBottom = 430f;
        private const float CueGap = 24f;
        private const float CueHeight = 44f;
        private const int Dots = 140;
        private const float DotSize = 3.5f;

        private readonly IUiLayer layer;
        private readonly IUiIcon glow;
        private readonly IUiBox[] target = new IUiBox[Dots];
        private readonly IUiBox[] ring = new IUiBox[Dots];
        private readonly IUiText cue;
        private Vector2 center;
        private Vector2 laidOut;
        private float shownRadius = -1f;
        private float opacity;

        public HushBreathingView(IUiLayers layers)
        {
            layer = layers.Layer("HushBreathing", UiLayerOrder.Hud);
            UiSkin skin = UiSkin.Hush;
            glow = layer.Icon(default, UiIcon.Glow, new Rgba(skin.Accent, 0.1f));
            for (int i = 0; i < Dots; i++)
                target[i] = layer.Rounded(default, new Rgba(skin.Accent, 0.2f), DotSize / 2f);

            for (int i = 0; i < Dots; i++)
                ring[i] = layer.Rounded(default, new Rgba(skin.Accent, 0.9f), DotSize / 2f);

            cue = layer.Text(default, 30f, false, TextAlign.Center, skin.Ink);
            Show(false);
        }

        public void Update(bool shown, BreathingGuide guide, float deltaTime)
        {
            opacity = HorrorMath.Approach(opacity, shown ? 1f : 0f, FadeTime, deltaTime);
            Show(opacity > 0.01f);
            if (opacity <= 0.01f)
                return;

            Layout();
            float radius = Radius * HorrorMath.Lerp(SmallestScale, 1f, guide.Fill);
            if (MathF.Abs(radius - shownRadius) > 0.2f)
            {
                shownRadius = radius;
                Place(ring, radius);
            }

            glow.Alpha = opacity;
            glow.Scale = radius / Radius;
            foreach (IUiBox dot in target)
                dot.Alpha = opacity;
            foreach (IUiBox dot in ring)
                dot.Alpha = opacity;
            cue.Alpha = opacity;
            cue.Text = guide.IsInhaling ? "Breathe in" : "Breathe out";
        }

        public void Close() => layer.Close();

        private void Place(IUiBox[] dots, float radius)
        {
            for (int i = 0; i < Dots; i++)
            {
                float angle = i * MathF.PI * 2f / Dots;
                Vector2 at = center + (radius * new Vector2(MathF.Cos(angle), MathF.Sin(angle)));
                dots[i].Rect = new UiRect(at.X - (DotSize / 2f), at.Y - (DotSize / 2f), DotSize, DotSize);
            }
        }

        private void Show(bool visible)
        {
            glow.Visible = visible;
            foreach (IUiBox dot in target)
                dot.Visible = visible;
            foreach (IUiBox dot in ring)
                dot.Visible = visible;
            cue.Visible = visible;
        }

        private void Layout()
        {
            Vector2 size = layer.Size;
            if (size == laidOut)
                return;

            laidOut = size;
            center = new Vector2(size.X / 2f, size.Y - CenterBottom);
            glow.Rect = new UiRect(center.X - Radius, center.Y - Radius, 2f * Radius, 2f * Radius);
            Place(target, Radius);
            shownRadius = -1f;
            cue.Rect = new UiRect(0f, center.Y + Radius + CueGap, size.X, CueHeight);
        }
    }
}
