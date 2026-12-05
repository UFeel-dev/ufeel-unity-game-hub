using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorStrikeSpellEffect : SurvivorSpellEffect
    {
        public Func<SurvivorStrike>? Strike { get; set; }
        public bool FollowCaster { get; set; }
        public float AutoAimRange { get; set; }
        public float Windup { get; set; }
        public float ActiveDuration { get; set; } = 0.15f;
        public float StartScale { get; set; } = 1f;
        public SurvivorHit? Hit { get; set; }

        public override bool DealsDamage => Hit?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (Strike == null)
                return "strike effect needs a strike scene";

            if (!SurvivorValidation.IsNonNegative(AutoAimRange) ||
                !SurvivorValidation.IsNonNegative(Windup) ||
                !float.IsFinite(ActiveDuration) || ActiveDuration < SurvivorStrike.MinimumActiveDuration ||
                !SurvivorValidation.IsPositive(StartScale) || StartScale > 1f)
            {
                return $"strike effect needs a non-negative auto-aim range and windup, an active duration of at least {SurvivorStrike.MinimumActiveDuration}s, and a start scale in (0, 1]";
            }

            return Hit?.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            return Spawn(context, context.Caster.Position, context.AimDirection(AutoAimRange), 0f);
        }

        public bool Spawn(SurvivorSpellContext context, Vector2 globalPosition, Vector2 direction, float delay)
        {
            SurvivorStrike strike = Strike!();

            strike.Initialize(context, Hit, direction, delay + Windup, ActiveDuration, StartScale, FollowCaster);
            context.Spawn(strike, globalPosition);
            return true;
        }
    }
}
