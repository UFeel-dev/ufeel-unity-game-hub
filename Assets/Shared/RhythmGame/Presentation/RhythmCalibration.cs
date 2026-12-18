using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmCalibration
    {
        private const float TitleTop = 80f;
        private const float HeartSize = 180f;
        private const float HeartY = -130f;
        private const float DotsY = 60f;
        private const float DotGap = 26f;
        private const float DotRadius = 6f;
        private const float LineY = 160f;
        private const float LineWidth = 720f;
        private const float TapHeight = 12f;

        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly IUiText result;
        private readonly List<float> taps = new();
        private readonly int tapCount;
        private readonly float range;
        private readonly Vector2 center;
        private float pulse;
        private float? median;

        public RhythmCalibration(IUiLayers layers, int tapCount, float rangeSeconds)
        {
            this.tapCount = tapCount;
            range = rangeSeconds;
            layer = layers.Layer("RhythmCalibration", UiLayerOrder.Screen);
            Vector2 size = layer.Size;
            center = size / 2f;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, size));
            IUiText title = layer.Text(new UiRect(UiType.Margin, TitleTop, 800f, 64f), UiType.Title, true, TextAlign.Left, UiPalette.Text);
            title.Text = "Audio offset";
            IUiText hint = layer.Text(new UiRect(UiType.Margin, TitleTop + 66f, 800f, 36f), UiType.Body, false, TextAlign.Left, UiPalette.TextDim);
            hint.Text = "Tap a lane key on every click";

            float left = center.X - (LineWidth / 2f);
            float labelY = center.Y + LineY + 22f;
            IUiText early = layer.Text(new UiRect(left, labelY, 200f, 30f), UiType.Small, false, TextAlign.Left, UiPalette.TextDim);
            early.Text = "Early";
            IUiText late = layer.Text(new UiRect(left + LineWidth - 200f, labelY, 200f, 30f), UiType.Small, false, TextAlign.Right, UiPalette.TextDim);
            late.Text = "Late";
            result = layer.Text(new UiRect(center.X - 300f, center.Y + LineY + 60f, 600f, 90f), UiType.Display, true, TextAlign.Center, UiPalette.Text);
        }

        public IUiPointer Mouse => layer.Mouse;

        public void SetBeat(float value) => pulse = value;

        public void Restart()
        {
            taps.Clear();
            median = null;
            result.Text = string.Empty;
        }

        public void AddTap(double errorSeconds) => taps.Add((float)errorSeconds);

        public void ShowResult(int milliseconds)
        {
            median = milliseconds / 1000f;
            result.Text = string.Format(CultureInfo.InvariantCulture, "{0:+0;-0;0} ms", milliseconds);
        }

        public void Tick()
        {
            layer.Mouse.Tick();
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            float size = HeartSize * (1f + (0.12f * pulse));
            RhythmShapes.HeartIcon(canvas, new Vector2(center.X, center.Y + HeartY), size, new Rgba(RhythmColors.Red, 0.3f + (0.7f * pulse)));

            float dotsLeft = center.X - ((tapCount - 1) * DotGap / 2f);
            for (int i = 0; i < tapCount; i++)
                canvas.Circle(new Vector2(dotsLeft + (i * DotGap), center.Y + DotsY), DotRadius, i < taps.Count ? UiPalette.Text : new Rgba(UiPalette.Text, 0.15f), true, -1f, true);

            float y = center.Y + LineY;
            float left = center.X - (LineWidth / 2f);
            canvas.Line(new Vector2(left, y), new Vector2(left + LineWidth, y), new Rgba(UiPalette.Text, 0.3f), 1f);
            canvas.Line(new Vector2(center.X, y - 18f), new Vector2(center.X, y + 18f), new Rgba(UiPalette.Text, 0.5f), 1f);
            for (int i = 0; i < taps.Count; i++)
            {
                float x = LineX(taps[i]);
                bool latest = i == taps.Count - 1 && median == null;
                canvas.Line(new Vector2(x, y - TapHeight), new Vector2(x, y + TapHeight), new Rgba(UiPalette.Text, latest ? 1f : 0.4f), 2f);
            }

            if (median.HasValue)
                canvas.Circle(new Vector2(LineX(median.Value), y), 9f, UiPalette.Text, true, -1f, true);

            canvas.End();
        }

        public void Close() => layer.Close();

        private float LineX(float error) => center.X + (LineWidth / 2f * Math.Clamp(error / range, -1f, 1f));
    }
}
