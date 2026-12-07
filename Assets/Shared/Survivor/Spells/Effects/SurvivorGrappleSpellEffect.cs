using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorGrappleSpellEffect : SurvivorSpellEffect
    {
        public SurvivorGrappleMode Mode { get; set; } = SurvivorGrappleMode.PullCaster;
        public float Range { get; set; } = 420f;
        public float StopDistance { get; set; } = 40f;
        public float PullDuration { get; set; } = 0.25f;
        public SurvivorHit? Hit { get; set; }
        public Rgba RopeColor { get; set; } = new(0.85f, 0.75f, 0.55f, 1f);

        public override bool DealsDamage => Hit?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (!SurvivorValidation.IsPositive(Range) ||
                !SurvivorValidation.IsNonNegative(StopDistance) ||
                !SurvivorValidation.IsPositive(PullDuration))
            {
                return "grapple effect needs a positive range and pull duration, and a non-negative stop distance";
            }

            return Hit?.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            Vector2 origin = context.Caster.Position;
            SurvivorEnemyBase? target = context.FindNearestEnemy(Range * context.EffectMultiplier);
            if (target == null)
                return false;

            Vector2 toTarget = target.Position - origin;
            float pullDistance = toTarget.Length() - StopDistance;
            if (pullDistance > 0f && !Pull(context, target, toTarget, pullDistance))
                return false;

            SurvivorBeam.Spawn(context, new[] { origin, target.Position }, RopeColor, jagged: false);
            Hit?.Apply(context, target, origin);
            return true;
        }

        private bool Pull(SurvivorSpellContext context, SurvivorEnemyBase target, Vector2 toTarget, float pullDistance)
        {
            if (Mode == SurvivorGrappleMode.PullCaster)
                return SurvivorDashMotion.TryStart(context, toTarget.Normalized() * pullDistance, PullDuration, RopeColor);

            target.LaunchToward(target.Position - (toTarget.Normalized() * pullDistance));
            return true;
        }
    }
}
