using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushBreathingView
    {
        private const float Diameter = 200f;
        private const float SmallestScale = 0.35f;
        private const float FadeTime = 0.8f;
        private const float CircleBottom = 230f;
        private const float CueBottom = 380f;
        private const float CueHeight = 60f;

        private static readonly Rgba CircleColor = new(AtmosphereMapper.Warm, 0.22f);

        private readonly IUiLayer layer;
        private readonly IUiBox circle;
        private readonly IUiText cue;
        private Vector2 laidOut;
        private float opacity;

        public HushBreathingView(IUiLayers layers)
        {
            layer = layers.Layer("HushBreathing", UiLayerOrder.Hud);
            circle = layer.Rounded(default, CircleColor, Diameter / 2f);
            cue = layer.Text(default, UiType.Heading, false, TextAlign.Center, UiPalette.Text);
            Show(false);
        }

        public void Update(bool shown, BreathingGuide guide, float deltaTime)
        {
            opacity = HorrorMath.Approach(opacity, shown ? 1f : 0f, FadeTime, deltaTime);
            Show(opacity > 0.01f);
            if (opacity <= 0.01f)
                return;

            Layout();
            circle.Alpha = opacity;
            cue.Alpha = opacity;
            circle.Scale = HorrorMath.Lerp(SmallestScale, 1f, guide.Fill);
            cue.Text = guide.IsInhaling ? "Breathe in" : "Breathe out";
        }

        public void Close() => layer.Close();

        private void Show(bool visible)
        {
            circle.Visible = visible;
            cue.Visible = visible;
        }

        private void Layout()
        {
            Vector2 size = layer.Size;
            if (size == laidOut)
                return;

            laidOut = size;
            circle.Rect = new UiRect((size.X - Diameter) / 2f, size.Y - CircleBottom - (Diameter / 2f), Diameter, Diameter);
            cue.Rect = new UiRect(0f, size.Y - CueBottom - (CueHeight / 2f), size.X, CueHeight);
        }
    }
}
