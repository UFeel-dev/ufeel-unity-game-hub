using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorProjectileSpellEffect : SurvivorSpellEffect
    {
        public Func<SurvivorProjectile>? Projectile { get; set; }
        public float SpawnOffset { get; set; } = 26f;
        public float AutoAimRange { get; set; } = 700f;
        public float Speed { get; set; } = 620f;
        public float Lifetime { get; set; } = 1.8f;
        public int MaxHits { get; set; } = 1;
        public SurvivorHit? Hit { get; set; }

        public override bool DealsDamage => Hit?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (Projectile == null || Hit == null)
                return "projectile effect needs a projectile scene and a hit";

            if (!SurvivorValidation.IsNonNegative(SpawnOffset) ||
                !SurvivorValidation.IsNonNegative(AutoAimRange) ||
                !SurvivorValidation.IsPositive(Speed) ||
                !SurvivorValidation.IsPositive(Lifetime) ||
                MaxHits <= 0)
            {
                return "projectile effect needs a non-negative spawn offset and auto-aim range, and a positive speed, lifetime, and hit count";
            }

            return Hit.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorProjectile projectile = Projectile!();

            Vector2 direction = context.AimDirection(AutoAimRange);
            projectile.Initialize(
                context,
                Hit!,
                direction,
                Speed * context.ProjectileSpeedMultiplier,
                Lifetime,
                MaxHits + context.ProjectilePiercingBonus);
            context.Spawn(projectile, context.Caster.Position + (direction * SpawnOffset));
            return true;
        }
    }
}
