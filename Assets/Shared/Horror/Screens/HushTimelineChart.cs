using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushTimelineChart
    {
        public const int MaxColumns = 160;

        private const float Margin = 8f;
        private const float LineThickness = 4f;
        private const float LabelHeight = 20f;
        private const float LabelWidth = 160f;
        private const int LabelRows = 3;
        private const float RestThickness = 2f;
        private const float BpmPadding = 5f;

        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly List<IUiNode> parts = new();

        public HushTimelineChart(IUiLayer layer, UiRect rect)
        {
            this.layer = layer;
            root = layer.Group(rect);
            layer.Solid(new UiRect(Vector2.Zero, rect.Size), new Rgba(UiPalette.Backdrop, 0.6f), root);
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

        public void Show(AffectTimeline timeline, float restingBpm, float duration)
        {
            foreach (IUiNode part in parts)
                part.Remove();
            parts.Clear();

            Vector2 size = root.Rect.Size;
            float width = size.X - (2f * Margin);
            float height = size.Y - (2f * Margin) - (LabelRows * LabelHeight);
            const float top = Margin + (LabelRows * LabelHeight);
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
            float ToX(float time) => Margin + (time / duration * width);

            Add(layer.Solid(new UiRect(Margin, ToY(restingBpm) - (RestThickness / 2f), width, RestThickness), new Rgba(UiPalette.TextFaint, 0.6f), root));

            int row = 0;
            foreach (TimelineEvent marked in timeline.Events)
            {
                float x = ToX(marked.Time);
                Add(layer.Solid(new UiRect(x, Margin + (row * LabelHeight), 1f, size.Y - (2f * Margin) - (row * LabelHeight)), UiPalette.Line, root));
                IUiText label = layer.Text(new UiRect(x + 4f, Margin + (row * LabelHeight), LabelWidth, LabelHeight), UiType.Tiny, false, TextAlign.TopLeft, UiPalette.TextDim, root);
                label.Text = marked.Label;
                Add(label);
                row = (row + 1) % LabelRows;
            }

            for (int i = 0; i < columns.Count; i++)
            {
                (float time, float bpm, AffectMood mood) = columns[i];
                float x = ToX(time);
                float next = i + 1 < columns.Count ? ToX(columns[i + 1].Time) : Margin + width;
                Add(layer.Solid(new UiRect(x, ToY(bpm) - (LineThickness / 2f), MathF.Max(2f, next - x), LineThickness), HushColors.Mood(mood), root));
            }
        }

        private void Add(IUiNode part) => parts.Add(part);
    }
}
