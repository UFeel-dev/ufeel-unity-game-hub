using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmOverlay
    {
        private const float ToastHold = 1.6f;
        private const float ToastFade = 0.4f;

        private readonly IUiLayer layer;
        private readonly IUiBox flash;
        private readonly IUiText headline;
        private readonly IUiText toast;
        private Vector2 laidOut;
        private float flashDuration;
        private float flashAge = float.MaxValue;
        private Rgba flashColor;
        private float toastAge = float.MaxValue;

        public RhythmOverlay(IUiLayers layers)
        {
            layer = layers.Layer("RhythmOverlay", UiLayerOrder.Overlay, false);
            flash = layer.Solid(default, Rgba.Transparent);
            headline = layer.Text(default, 160f, true, TextAlign.Center, UiPalette.Text);
            toast = layer.Text(default, UiType.Body, false, TextAlign.Center, UiPalette.Text);
            toast.Alpha = 0f;
            Arrange();
        }

        public void Toast(string text)
        {
            toast.Text = text;
            toastAge = 0f;
        }

        public void Flash(Rgba color, float duration)
        {
            flashColor = color;
            flashDuration = duration;
            flashAge = 0f;
        }

        public void SetHeadline(string text, Rgba color)
        {
            headline.Text = text;
            headline.Color = color;
        }

        public void Tick(float deltaTime)
        {
            if (layer.Size != laidOut)
                Arrange();

            flashAge += deltaTime;
            float flashAlpha = flashDuration > 0f ? 1f - Math.Clamp(flashAge / flashDuration, 0f, 1f) : 0f;
            flash.Color = new Rgba(flashColor, flashColor.A * flashAlpha);
            toastAge += deltaTime;
            toast.Alpha = 1f - Math.Clamp((toastAge - ToastHold) / ToastFade, 0f, 1f);
        }

        private void Arrange()
        {
            laidOut = layer.Size;
            flash.Rect = new UiRect(Vector2.Zero, laidOut);
            headline.Rect = UiRect.Centered(laidOut, new Vector2(1400f, 220f));
            toast.Rect = new UiRect((laidOut.X / 2f) - 600f, laidOut.Y - 110f, 1200f, 40f);
        }
    }
}
