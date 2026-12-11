using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushAffectPlane
    {
        private const float TrailInterval = 0.1f;
        private const int TrailLength = 40;
        private const float DotSize = 14f;
        private const float TrailSize = 5f;

        private static readonly float[] Levels = { AffectModel.UneasyLevel, AffectModel.AfraidLevel, AffectModel.PanicLevel };

        private readonly Vector2 size;
        private readonly IUiBox dot;
        private readonly IUiBox[] trail = new IUiBox[TrailLength];
        private readonly Queue<(Vector2 Point, Rgba Color)> history = new();
        private float sinceTrail;

        public HushAffectPlane(IUiLayer layer, UiRect rect, IUiNode parent)
        {
            size = rect.Size;
            IUiNode root = layer.Group(rect, false, parent);
            layer.Solid(new UiRect(Vector2.Zero, size), new Rgba(UiPalette.Backdrop, 0.6f), root);
            foreach (float level in Levels)
                layer.Solid(new UiRect(0f, (1f - level) * size.Y, size.X, 1f), UiPalette.Line, root);
            layer.Solid(new UiRect(size.X / 2f, 0f, 1f, size.Y), UiPalette.Line, root);

            IUiText arousal = layer.Text(new UiRect(6f, 2f, 200f, 20f), UiType.Tiny, false, TextAlign.TopLeft, UiPalette.TextFaint, root);
            arousal.Text = "arousal";
            IUiText valence = layer.Text(new UiRect(6f, size.Y - 22f, 200f, 20f), UiType.Tiny, false, TextAlign.TopLeft, UiPalette.TextFaint, root);
            valence.Text = "- valence +";

            for (int i = 0; i < TrailLength; i++)
            {
                trail[i] = layer.Rounded(default, UiPalette.Accent, TrailSize / 2f, root);
                trail[i].Visible = false;
            }

            dot = layer.Rounded(default, UiPalette.Accent, DotSize / 2f, root);
        }

        public void Push(in AffectState state, float deltaTime)
        {
            Vector2 point = new(state.Valence, state.Arousal);
            Rgba color = HushColors.Mood(state.Mood);
            dot.Rect = Around(point, DotSize);
            dot.Color = color;
            sinceTrail += deltaTime;
            if (sinceTrail < TrailInterval)
                return;

            sinceTrail = 0f;
            history.Enqueue((point, color));
            if (history.Count > TrailLength)
                history.Dequeue();

            int index = 0;
            foreach ((Vector2 past, Rgba pastColor) in history)
            {
                IUiBox mark = trail[index++];
                mark.Visible = true;
                mark.Rect = Around(past, TrailSize);
                mark.Color = new Rgba(pastColor, 0.6f * index / history.Count);
            }
        }

        private UiRect Around(Vector2 affect, float diameter)
        {
            Vector2 center = new((affect.X + 1f) / 2f * size.X, (1f - affect.Y) * size.Y);
            return new UiRect(center - new Vector2(diameter / 2f), new Vector2(diameter));
        }
    }
}
