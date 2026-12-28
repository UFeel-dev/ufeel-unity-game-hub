using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushTimelineChart
    {
        public const int MaxColumns = 160;

        private const float LabelHeight = 28f;
        private const int LabelRows = 2;
        private const float AxisHeight = 34f;
        private const float AxisGap = 14f;
        private const float Thickness = 4.5f;
        private const float Step = 2.2f;
        private const float PeakSize = 16f;
        private const float BpmPadding = 6f;
        private const float DashLength = 8f;
        private const float DashGap = 8f;
        private const float RestLabelWidth = 52f;

        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly UiSkin skin = UiSkin.Hush;
        private readonly List<IUiNode> parts = new();

        public HushTimelineChart(IUiLayer layer, UiRect rect)
        {
            this.layer = layer;
            root = layer.Group(rect);
        }

        public UiRect Rect
        {
            get => root.Rect;
            set => root.Rect = value;
        }

        public bool Visible
        {
            get => root.Visible;
            set => root.Visible = value;
        }

        public static IReadOnlyList<(float Time, float Bpm, AffectMood Mood)> Columns(AffectTimeline timeline, int maxColumns)
        {
            List<(float Time, float Bpm, AffectMood Mood)> columns = new();
            int step = Math.Max(1, (int)MathF.Ceiling(timeline.Points.Count / (float)maxColumns));
            for (int start = 0; start < timeline.Points.Count; start += step)
            {
                float total = 0f;
                int readings = 0;
                int end = Math.Min(timeline.Points.Count, start + step);
                for (int i = start; i < end; i++)
                {
                    if (timeline.Points[i].Bpm is float bpm)
                    {
                        total += bpm;
                        readings++;
                    }
                }

                if (readings > 0)
                    columns.Add((timeline.Points[start].Time, total / readings, timeline.Points[end - 1].Mood));
            }

            return columns;
        }

        public void Show(AffectTimeline timeline, float restingBpm, float duration, string scariest)
        {
            foreach (IUiNode part in parts)
                part.Remove();
            parts.Clear();

            Vector2 size = root.Rect.Size;
            const float top = LabelRows * LabelHeight;
            float width = size.X - RestLabelWidth;
            float height = size.Y - top - AxisHeight - AxisGap;
            duration = MathF.Max(1f, duration);
            IReadOnlyList<(float Time, float Bpm, AffectMood Mood)> columns = Columns(timeline, MaxColumns);

            float lowest = restingBpm;
            float highest = restingBpm + 1f;
            foreach ((_, float bpm, _) in columns)
            {
                lowest = MathF.Min(lowest, bpm);
                highest = MathF.Max(highest, bpm);
            }

            lowest -= BpmPadding;
            highest += BpmPadding;
            float ToY(float bpm) => top + height - ((bpm - lowest) / (highest - lowest) * height);
            float ToX(float time) => RestLabelWidth + (time / duration * width);

            int row = 0;
            foreach (TimelineEvent marked in timeline.Events)
            {
                float x = ToX(marked.Time);
                bool worst = marked.Label == scariest;
                float labelTop = row * LabelHeight;
                Add(layer.Solid(new UiRect(x, labelTop + 6f, 1f, top + height - labelTop - 6f), new Rgba(skin.InkDim, worst ? 0.45f : 0.2f), root));
                Text(new UiRect(x + 8f, labelTop, 220f, LabelHeight), worst ? 22f : 20f, worst, TextAlign.Left, worst ? skin.Ink : skin.InkDim, marked.Label);
                row = (row + 1) % LabelRows;
            }

            if (columns.Count == 0)
            {
                Text(new UiRect(0f, top, size.X, height), 26f, false, TextAlign.Center, skin.InkDim, "No heart rate");
                return;
            }

            float restY = ToY(restingBpm);
            for (float x = RestLabelWidth; x < RestLabelWidth + width; x += DashLength + DashGap)
                Add(layer.Solid(new UiRect(x, restY - 1f, MathF.Min(DashLength, RestLabelWidth + width - x), 2f), new Rgba(skin.InkDim, 0.35f), root));

            Text(new UiRect(0f, restY - 14f, RestLabelWidth - 12f, 28f), 20f, false, TextAlign.Right, skin.InkDim, Whole(restingBpm));

            for (int i = 0; i < columns.Count; i++)
            {
                (float time, float bpm, AffectMood mood) = columns[i];
                Vector2 from = new(ToX(time), ToY(bpm));
                Vector2 to = i + 1 < columns.Count ? new Vector2(ToX(columns[i + 1].Time), ToY(columns[i + 1].Bpm)) : from;
                Rgba color = HushColors.Heat(mood);
                int dots = Math.Max(1, (int)MathF.Ceiling(Vector2.Distance(from, to) / Step));
                for (int d = 0; d < dots; d++)
                {
                    Vector2 at = Vector2.Lerp(from, to, d / (float)dots);
                    Add(layer.Rounded(new UiRect(at.X - (Thickness / 2f), at.Y - (Thickness / 2f), Thickness, Thickness), color, Thickness / 2f, root));
                }
            }

            int peak = 0;
            for (int i = 1; i < columns.Count; i++)
            {
                if (columns[i].Bpm > columns[peak].Bpm)
                    peak = i;
            }

            Vector2 peakAt = new(ToX(columns[peak].Time), ToY(columns[peak].Bpm));
            Add(layer.Rounded(new UiRect(peakAt.X - (PeakSize / 2f), peakAt.Y - (PeakSize / 2f), PeakSize, PeakSize), UiPalette.Danger, PeakSize / 2f, root));
            Text(new UiRect(peakAt.X + 16f, peakAt.Y - 18f, 200f, 36f), 26f, true, TextAlign.Left, skin.Ink, $"{Whole(columns[peak].Bpm)} bpm");

            float axisTop = top + height + AxisGap;
            Text(new UiRect(RestLabelWidth, axisTop, 120f, AxisHeight), 20f, false, TextAlign.Left, skin.InkDim, Clock(0f));
            Text(new UiRect(size.X - 120f, axisTop, 120f, AxisHeight), 20f, false, TextAlign.Right, skin.InkDim, Clock(duration));
        }

        private static string Whole(float value) => MathF.Round(value).ToString("0", CultureInfo.InvariantCulture);

        private static string Clock(float seconds)
        {
            int whole = (int)MathF.Floor(seconds);
            return string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}", whole / 60, whole % 60);
        }

        private void Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, string text)
        {
            IUiText label = layer.Text(rect, size, bold, align, color, root);
            label.Text = text;
            Add(label);
        }

        private void Add(IUiNode part) => parts.Add(part);
    }
}
