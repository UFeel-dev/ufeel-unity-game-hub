using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorFallingMeteor : SurvivorShape
    {
        private static readonly Vector2 FallOffset = new(-140f, -460f);
        private static readonly Rgba RockColor = new(0.35f, 0.2f, 0.15f);
        private static readonly Rgba FlameColor = new(1f, 0.55f, 0.15f, 0.85f);
        private static readonly Rgba CoreColor = new(1f, 0.9f, 0.45f);

        public float RockRadius { get; set; } = 18f;

        public override SurvivorShape Clone() => new SurvivorFallingMeteor { RockRadius = RockRadius };

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner)
        {
            if (owner is not SurvivorStrike strike || strike.WindupProgress >= 1f)
                return;

            float progress = strike.WindupProgress;
            Vector2 rotatedOffset = FallOffset.Rotated(-owner.Rotation);
            Vector2 position = rotatedOffset * (1f - (progress * progress));
            Vector2 trailDirection = rotatedOffset.Normalized();
            canvas.Line(position, position + (trailDirection * RockRadius * 4f), new Rgba(FlameColor, 0.4f), RockRadius * 1.4f, true);
            canvas.Circle(position, RockRadius * 1.35f, FlameColor);
            canvas.Circle(position, RockRadius, RockColor);
            canvas.Circle(position - (trailDirection * RockRadius * 0.3f), RockRadius * 0.45f, CoreColor);
        }
    }
}
