using System;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushDebugMeter
    {
        public const float Height = 30f;

        private const float LabelWidth = 150f;
        private const float TrackHeight = 10f;
        private const float MarkerWidth = 3f;
        private const float ValueGap = 14f;

        private readonly IUiBox fill;
        private readonly IUiBox marker;
        private readonly IUiText value;
        private readonly float trackX;
        private readonly float trackY;
        private readonly float trackWidth;
        private readonly bool centered;

        public HushDebugMeter(IUiLayer layer, IUiNode parent, float x, float y, float trackWidth, string label, bool centered = false)
        {
            this.trackWidth = trackWidth;
            this.centered = centered;
            trackX = x + LabelWidth;
            trackY = y + ((Height - TrackHeight) / 2f);
            IUiText name = layer.Text(new UiRect(x, y, LabelWidth - 8f, Height), UiType.Small, false, TextAlign.Left, UiPalette.TextDim, parent);
            name.Text = label;
            layer.Solid(new UiRect(trackX, trackY, trackWidth, TrackHeight), UiPalette.Line, parent);
            if (centered)
                layer.Solid(new UiRect(trackX + (trackWidth / 2f), trackY - 3f, 1f, TrackHeight + 6f), UiPalette.TextFaint, parent);
            fill = layer.Solid(new UiRect(trackX, trackY, 0f, TrackHeight), UiPalette.Accent, parent);
            marker = layer.Solid(new UiRect(trackX, trackY - 4f, MarkerWidth, TrackHeight + 8f), UiPalette.Text, parent);
            marker.Visible = false;
            value = layer.Text(new UiRect(trackX + trackWidth + ValueGap, y, 260f, Height), UiType.Small, false, TextAlign.Left, UiPalette.Text, parent);
        }

        public static float Width(float trackWidth) => LabelWidth + trackWidth + ValueGap + 260f;

        public void Set(float? amount, string text, Rgba color, float? markerAt = null)
        {
            value.Text = text;
            fill.Visible = amount.HasValue;
            if (amount is float level)
            {
                fill.Color = color;
                if (centered)
                {
                    float middle = trackX + (trackWidth / 2f);
                    float end = middle + (Math.Clamp(level, -1f, 1f) * trackWidth / 2f);
                    fill.Rect = new UiRect(MathF.Min(middle, end), trackY, MathF.Abs(end - middle), TrackHeight);
                }
                else
                {
                    fill.Rect = new UiRect(trackX, trackY, HorrorMath.Clamp01(level) * trackWidth, TrackHeight);
                }
            }

            marker.Visible = markerAt.HasValue;
            if (markerAt is float at)
                marker.Rect = new UiRect(trackX + (HorrorMath.Clamp01(at) * trackWidth) - (MarkerWidth / 2f), trackY - 4f, MarkerWidth, TrackHeight + 8f);
        }
    }
}
