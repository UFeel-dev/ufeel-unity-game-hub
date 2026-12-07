using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorTeleportSpellEffect : SurvivorSpellEffect
    {
        public float MaxDistance { get; set; } = 320f;
        public float EnemyStopDistance { get; set; } = 48f;
        public SurvivorStrikeSpellEffect? Flash { get; set; }

        public override bool DealsDamage => Flash?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (!SurvivorValidation.IsPositive(MaxDistance) || !SurvivorValidation.IsNonNegative(EnemyStopDistance))
                return "teleport effect needs a positive maximum distance and a non-negative enemy stop distance";

            return Flash?.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorPlayerController caster = context.Caster;
            if (caster.IsMovementOverridden)
                return false;

            Vector2? destination = FindDestination(context);
            if (destination == null)
                return false;

            Flash?.Spawn(context, caster.Position, caster.LookDirection, 0f);
            caster.Teleport(destination.Value);
            Flash?.Spawn(context, caster.Position, caster.LookDirection, 0f);
            return true;
        }

        private Vector2? FindDestination(SurvivorSpellContext context)
        {
            Vector2 origin = context.Caster.Position;
            float reach = MaxDistance * context.EffectMultiplier;
            if (context.Caster.AimPoint is Vector2 aimPoint)
                return origin + (aimPoint - origin).LimitLength(reach);

            SurvivorEnemyBase? enemy = context.FindNearestEnemy(reach + EnemyStopDistance);
            if (enemy == null)
                return null;

            Vector2 toEnemy = enemy.Position - origin;
            return origin + toEnemy.LimitLength(Math.Max(0f, toEnemy.Length() - EnemyStopDistance));
        }
    }
}
