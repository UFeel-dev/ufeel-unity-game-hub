using System;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class RhythmFail
    {
        private const int RetryAction = 1;
        private const int SongListAction = 2;
        private const float FadeSeconds = 0.6f;
        private const float SweepSeconds = 2.4f;
        private const float BeatSpacing = 300f;
        private const float FlatShare = 0.55f;
        private const float TraceHeight = 260f;
        private const float Amplitude = 0.42f;
        private const int Samples = 1600;

        private readonly IUiLayer layer;
        private readonly IUiBox screen;
        private readonly IUiDrawing drawing;
        private readonly Vector2 size;
        private readonly float traceY;
        private IKeyBar? keyBar;
        private float elapsed;

        public RhythmFail(IUiLayers layers, RhythmSkin skin)
        {
            layer = layers.Layer("RhythmFail", UiLayerOrder.Screen);
            size = layer.Size;
            traceY = (size.Y / 2f) - 80f;
            screen = layer.Solid(new UiRect(Vector2.Zero, size), new Rgba(skin == RhythmSkin.Monitor ? RhythmColors.Screen : RhythmColors.Plain, 0f));
            drawing = layer.Drawing(new UiRect(Vector2.Zero, size));
        }

        public bool Finished => elapsed >= SweepSeconds;

        public void Tick(float deltaTime)
        {
            elapsed += deltaTime;
            screen.Alpha = 1f;
            Rgba color = screen.Color;
            screen.Color = new Rgba(color, 0.94f * Math.Clamp(elapsed / FadeSeconds, 0f, 1f));
            Draw(Math.Clamp(elapsed / SweepSeconds, 0f, 1f));
        }

        public void ShowSummary(RunResult result)
        {
            float middle = size.X / 2f;
            float top = traceY + (TraceHeight / 2f) + 60f;
            Text(new UiRect(middle - 500f, top, 1000f, 64f), UiType.Title, true, UiPalette.Danger, "Failed");
            Text(new UiRect(middle - 500f, top + 66f, 1000f, 36f), UiType.Body, false, UiPalette.Text, string.Format(CultureInfo.InvariantCulture, "{0:0}% of {1}", result.Progress * 100f, result.SongTitle));
            string figures = string.Format(CultureInfo.InvariantCulture, "{0:0.00}%     {1:N0}     Best combo {2}", result.Accuracy * 100d, result.Score, result.MaxCombo);
            Text(new UiRect(middle - 500f, top + 112f, 1000f, 30f), UiType.Small, false, UiPalette.TextDim, figures);
            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint("Retry", RetryAction, HintKey.Confirm),
                new KeyHint("Song list", SongListAction, HintKey.Back),
            });
        }

        public RhythmChoice Choice()
        {
            layer.Mouse.Tick();
            if (keyBar == null || !UiFocus.IsFree)
                return RhythmChoice.None;

            int clicked = keyBar.Clicked(layer.Mouse);
            if (clicked == RetryAction || MenuKeys.Confirm() || MenuKeys.Reset())
                return RhythmChoice.Retry;

            return clicked == SongListAction || MenuKeys.Back() ? RhythmChoice.SongList : RhythmChoice.None;
        }

        public void Close() => layer.Close();

        private void Draw(float reveal)
        {
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            int shown = Math.Max(2, (int)(Samples * reveal));
            Span<Vector2> points = stackalloc Vector2[shown];
            float flatX = MathF.Ceiling(size.X * FlatShare / BeatSpacing) * BeatSpacing;
            for (int i = 0; i < shown; i++)
            {
                float x = size.X * i / (Samples - 1);
                float beat = x / BeatSpacing;
                float value = x >= flatX ? 0f : EcgSweep.Waveform(beat - MathF.Floor(beat));
                points[i] = new Vector2(x, traceY - (value * Amplitude * TraceHeight));
            }

            canvas.Polyline(points, UiPalette.Danger, 3f, true);
            canvas.End();
        }

        private void Text(UiRect rect, float fontSize, bool bold, Rgba color, string value)
        {
            IUiText text = layer.Text(rect, fontSize, bold, TextAlign.Center, color);
            text.Text = value;
        }
    }
}
