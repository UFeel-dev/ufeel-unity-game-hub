using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorScatterSpellEffect : SurvivorSpellEffect
    {
        public SurvivorStrikeSpellEffect? Strike { get; set; }
        public int Count { get; set; } = 6;
        public float Radius { get; set; } = 260f;
        public float Interval { get; set; } = 0.15f;

        public override bool DealsDamage => Strike?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (Strike == null)
                return "scatter effect needs a strike";

            if (Count <= 0 || !SurvivorValidation.IsPositive(Radius) || !SurvivorValidation.IsNonNegative(Interval))
                return "scatter effect needs a positive count and radius, and a non-negative interval";

            return Strike.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            Vector2 center = context.Caster.Position;
            for (int i = 0; i < Count; i++)
            {
                Vector2 direction = SurvivorMath.FromAngle(context.World.Random.Value() * SurvivorMath.Tau);
                float distance = Radius * MathF.Sqrt(context.World.Random.Value());
                Vector2 point = context.Caster.ScriptedPoints.Count > 0 ? context.Caster.ScriptedPoints.Dequeue() : center + (direction * distance);
                if (!Strike!.Spawn(context, point, direction, i * Interval))
                    return false;
            }

            return true;
        }
    }
}
