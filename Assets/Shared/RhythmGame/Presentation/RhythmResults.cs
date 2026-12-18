using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class RhythmResults
    {
        private const int ContinueAction = 1;
        private const int RetryAction = 2;
        private const float Margin = 72f;
        private const float PaperTop = 250f;
        private const float PaperHeight = 500f;
        private const float LegendGap = 36f;
        private const float PaperPad = 64f;
        private const float FineGrid = 20f;
        private const float MinBpmRange = 10f;
        private const float CountGap = 44f;

        private readonly IUiLayer layer;
        private readonly IKeyBar keyBar;
        private float peakLevel;

        public RhythmResults(IUiLayers layers, RunResult result, bool isNewBest, RhythmSkin skin)
        {
            layer = layers.Layer("RhythmResults", UiLayerOrder.Screen);
            Vector2 size = layer.Size;
            float width = size.X - (2f * Margin);
            layer.Solid(new UiRect(Vector2.Zero, size), new Rgba(skin == RhythmSkin.Monitor ? RhythmColors.Screen : RhythmColors.Plain, 0.94f));
            IUiDrawing drawing = layer.Drawing(new UiRect(Vector2.Zero, size));

            Text(new UiRect(Margin, 96f, 900f, 60f), UiType.Title, true, TextAlign.Left, UiPalette.Text, result.SongTitle);
            Text(new UiRect(Margin, 156f, 900f, 34f), UiType.Body, false, TextAlign.Left, UiPalette.TextDim, string.Format(CultureInfo.InvariantCulture, "Base {0:0.0}     Scaling {1:0.0}", result.BaseLevel, result.Scaling));

            float right = size.X - Margin;
            IUiText grade = Text(new UiRect(right - 140f, 70f, 140f, 140f), 120f, true, TextAlign.Right, RhythmColors.Grade(result.Grade), GradeCalculator.Label(result.Grade));
            float gradeWidth = grade.Measure(grade.Text).X;
            float figures = right - gradeWidth - 40f;
            Text(new UiRect(figures - 400f, 92f, 400f, 60f), 52f, true, TextAlign.Right, UiPalette.Text, (result.Accuracy * 100d).ToString("0.00", CultureInfo.InvariantCulture) + "%");
            Text(new UiRect(figures - 400f, 152f, 400f, 34f), UiType.Body, false, TextAlign.Right, UiPalette.TextDim, result.Score.ToString("N0", CultureInfo.InvariantCulture));
            if (isNewBest)
                Text(new UiRect(right - 300f, 200f, 300f, 30f), UiType.Small, true, TextAlign.Right, UiPalette.Accent, "New best");

            UiRect paper = new(Margin, PaperTop, width, PaperHeight);
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            DrawPaper(canvas, paper, skin);
            DrawTraces(canvas, paper, result, skin);
            canvas.End();

            float legend = paper.X + 16f;
            legend = Legend(legend, paper.Y + 10f, skin == RhythmSkin.Monitor ? RhythmColors.Trace : UiPalette.Text, result.HasHeartRate ? "Heart rate" : "Heart rate - no reading");
            legend = Legend(legend, paper.Y + 10f, RhythmColors.Level(peakLevel), string.Format(CultureInfo.InvariantCulture, "Level up to {0:0.0}", peakLevel));
            if (result.MissTimes.Count > 0)
                Legend(legend, paper.Y + 10f, UiPalette.Danger, "Miss");
            string summary = result.HasHeartRate
                ? string.Format(CultureInfo.InvariantCulture, "Resting {0:0}     Average {1:0}     Peak {2:0}", result.RestingBpm, result.AverageBpm, result.PeakBpm)
                : string.Format(CultureInfo.InvariantCulture, "Resting {0:0}", result.RestingBpm);
            Text(new UiRect(paper.X + paper.Width - 616f, paper.Y + 10f, 600f, 28f), UiType.Small, false, TextAlign.Right, UiPalette.TextDim, summary);

            float x = Margin;
            float countsY = paper.Y + paper.Height + 40f;
            for (int i = 0; i < 5; i++)
            {
                Judgement judgement = (Judgement)i;
                IUiText value = Text(new UiRect(x, countsY, 200f, 48f), UiType.Title, true, TextAlign.Left, RhythmColors.Judgement(judgement), result.Count(judgement).ToString(CultureInfo.InvariantCulture));
                x += value.Measure(value.Text).X + 10f;
                IUiText name = Text(new UiRect(x, countsY + 14f, 200f, 30f), UiType.Body, false, TextAlign.Left, UiPalette.TextDim, RhythmColors.JudgementLabel(judgement));
                x += name.Measure(name.Text).X + CountGap;
            }

            Text(new UiRect(right - 400f, countsY + 10f, 400f, 34f), UiType.Body, false, TextAlign.Right, UiPalette.TextDim, string.Format(CultureInfo.InvariantCulture, "Best combo {0}", result.MaxCombo));

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint("Continue", ContinueAction, HintKey.Confirm),
                new KeyHint("Retry", RetryAction, HintKey.Reset),
            });
        }

        public RhythmChoice Tick()
        {
            layer.Mouse.Tick();
            if (!UiFocus.IsFree)
                return RhythmChoice.None;

            int clicked = keyBar.Clicked(layer.Mouse);
            if (clicked == RetryAction || MenuKeys.Reset())
                return RhythmChoice.Retry;

            return clicked == ContinueAction || MenuKeys.Confirm() || MenuKeys.Back() ? RhythmChoice.Continue : RhythmChoice.None;
        }

        public void Close() => layer.Close();

        private static void DrawPaper(UiMeshCanvas canvas, UiRect paper, RhythmSkin skin)
        {
            canvas.Rect(paper, skin == RhythmSkin.Monitor ? RhythmColors.Strip : RhythmColors.PlainStrip);
            if (skin != RhythmSkin.Monitor)
                return;

            int columns = (int)(paper.Width / FineGrid);
            for (int i = 1; i < columns; i++)
            {
                float x = paper.X + (i * FineGrid);
                canvas.Line(new Vector2(x, paper.Y), new Vector2(x, paper.Y + paper.Height), new Rgba(RhythmColors.Trace, i % 5 == 0 ? 0.12f : 0.045f), 1f);
            }

            int rows = (int)(paper.Height / FineGrid);
            for (int i = 1; i < rows; i++)
            {
                float y = paper.Y + (i * FineGrid);
                canvas.Line(new Vector2(paper.X, y), new Vector2(paper.X + paper.Width, y), new Rgba(RhythmColors.Trace, i % 5 == 0 ? 0.12f : 0.045f), 1f);
            }
        }

        private void DrawTraces(UiMeshCanvas canvas, UiRect paper, RunResult result, RhythmSkin skin)
        {
            UiRect plot = new(paper.X + 70f, paper.Y + PaperPad, paper.Width - 100f, paper.Height - (2f * PaperPad) - 20f);
            IReadOnlyList<float> levels = result.LevelSeries;
            IReadOnlyList<float> bpms = result.BpmSeries;
            int count = Math.Max(2, Math.Max(levels.Count, bpms.Count));
            peakLevel = DifficultySettings.MinLevel;
            foreach (float level in levels)
                peakLevel = Math.Max(peakLevel, level);

            Rgba levelColor = RhythmColors.Level(peakLevel);
            List<Vector2> points = new(count);
            for (int i = 0; i < levels.Count; i++)
                points.Add(new Vector2(plot.X + (plot.Width * i / (count - 1)), plot.Y + plot.Height - (plot.Height * (levels[i] - DifficultySettings.MinLevel) / (DifficultySettings.MaxLevel - DifficultySettings.MinLevel))));

            Stroke(canvas, points, new Rgba(levelColor, 0.7f), 3f);

            DrawMisses(canvas, paper, plot, result);
            Rgba ink = skin == RhythmSkin.Monitor ? RhythmColors.Trace : UiPalette.Text;
            if (!result.HasHeartRate)
                return;

            float low = result.RestingBpm;
            int peakIndex = -1;
            for (int i = 0; i < bpms.Count; i++)
            {
                if (float.IsNaN(bpms[i]))
                    continue;

                low = Math.Min(low, bpms[i]);
                if (peakIndex < 0 || bpms[i] > bpms[peakIndex])
                    peakIndex = i;
            }

            float high = Math.Max(result.PeakBpm, low + MinBpmRange);
            points.Clear();
            Vector2 peak = default;
            for (int i = 0; i < bpms.Count; i++)
            {
                if (float.IsNaN(bpms[i]))
                {
                    Stroke(canvas, points, ink, 2.5f);
                    points.Clear();
                    continue;
                }

                Vector2 point = new(plot.X + (plot.Width * i / (count - 1)), plot.Y + plot.Height - (plot.Height * Math.Clamp((bpms[i] - low) / (high - low), 0f, 1f)));
                points.Add(point);
                if (i == peakIndex)
                    peak = point;
            }

            Stroke(canvas, points, ink, 2.5f);
            Text(new UiRect(paper.X + 8f, plot.Y - 14f, 54f, 28f), UiType.Small, false, TextAlign.Right, UiPalette.TextDim, high.ToString("0", CultureInfo.InvariantCulture));
            Text(new UiRect(paper.X + 8f, plot.Y + plot.Height - 14f, 54f, 28f), UiType.Small, false, TextAlign.Right, UiPalette.TextDim, low.ToString("0", CultureInfo.InvariantCulture));
            if (peakIndex < 0)
                return;

            canvas.Circle(peak, 5f, ink);
        }

        private static void DrawMisses(UiMeshCanvas canvas, UiRect paper, UiRect plot, RunResult result)
        {
            if (result.Duration <= 0f || result.MissTimes.Count == 0)
                return;

            float bottom = paper.Y + paper.Height;
            foreach (float time in result.MissTimes)
            {
                float x = plot.X + (plot.Width * Math.Clamp(time / result.Duration, 0f, 1f));
                canvas.Line(new Vector2(x, bottom - 26f), new Vector2(x, bottom), new Rgba(UiPalette.Danger, 0.9f), 2f);
            }
        }

        private static void Stroke(UiMeshCanvas canvas, List<Vector2> points, Rgba color, float width)
        {
            if (points.Count < 2)
                return;

            Span<Vector2> line = points.Count <= 512 ? stackalloc Vector2[points.Count] : new Vector2[points.Count];
            for (int i = 0; i < points.Count; i++)
                line[i] = points[i];

            canvas.Polyline(line, color, width, true);
        }

        private float Legend(float x, float y, Rgba color, string label)
        {
            IUiText text = Text(new UiRect(x, y, 400f, 28f), UiType.Small, true, TextAlign.Left, color, label);
            return x + text.Measure(label).X + LegendGap;
        }

        private IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, string value)
        {
            IUiText text = layer.Text(rect, size, bold, align, color);
            text.Text = value;
            return text;
        }
    }
}
