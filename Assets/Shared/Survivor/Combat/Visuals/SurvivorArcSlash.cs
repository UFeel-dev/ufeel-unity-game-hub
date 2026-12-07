using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorArcSlash : SurvivorShape
    {
        private const int Segments = 24;
        private const float MinimumSpan = 0.05f;

        private readonly Vector2[] crescent = new Vector2[(Segments + 1) * 2];

        public float OuterRadius { get; set; } = 150f;

        public float InnerRadius { get; set; } = 60f;

        public float ArcDegrees { get; set; } = 160f;

        public Rgba Color { get; set; } = new(1f, 1f, 1f, 0.5f);

        public Rgba EdgeColor { get; set; } = Rgba.White;

        public override SurvivorShape Clone() => new SurvivorArcSlash
        {
            OuterRadius = OuterRadius,
            InnerRadius = InnerRadius,
            ArcDegrees = ArcDegrees,
            Color = Color,
            EdgeColor = EdgeColor,
        };

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner)
        {
            if (owner is not SurvivorStrike strike)
                return;

            float progress = 1f - MathF.Pow(1f - strike.ActiveProgress, 3f);
            if (progress <= 0f)
                return;

            float half = Math.Min(SurvivorMath.DegToRad(ArcDegrees), SurvivorMath.Tau - MinimumSpan) / 2f;
            float end = -half + (2f * half * progress);
            Vector2 edge = SurvivorMath.FromAngle(end);
            if (end + half < MinimumSpan)
            {
                canvas.Line(edge * InnerRadius, edge * OuterRadius, EdgeColor, 4f, true);
                return;
            }

            for (int i = 0; i <= Segments; i++)
            {
                float angle = SurvivorMath.Lerp(-half, end, (float)i / Segments);
                float taper = SurvivorMath.Lerp(0.55f, 1f, (float)i / Segments);
                crescent[i] = SurvivorMath.FromAngle(angle) * OuterRadius;
                crescent[crescent.Length - 1 - i] = SurvivorMath.FromAngle(angle) * SurvivorMath.Lerp(OuterRadius, InnerRadius, taper);
            }

            canvas.Polygon(crescent, Color);
            canvas.Line(edge * InnerRadius, edge * OuterRadius, EdgeColor, 4f, true);
            canvas.Arc(Vector2.Zero, OuterRadius, -half, end, Segments, EdgeColor, 3f, true);
        }
    }
}
