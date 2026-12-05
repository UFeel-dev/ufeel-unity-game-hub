using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace GameHub.Survivor
{
    public class SurvivorHit
    {
        private const float CriticalShake = 0.15f;

        public int Damage { get; set; }

        public float RepulseStrength { get; set; }

        public float ShakeStrength { get; set; }

        public IReadOnlyList<SurvivorStatus> Statuses { get; set; } = Array.Empty<SurvivorStatus>();

        public IReadOnlyList<SurvivorHitEffect> Effects { get; set; } = Array.Empty<SurvivorHitEffect>();

        public bool DealsDamage => Damage > 0 || Effects.Count > 0 || Statuses.Any(status => status?.DealsDamage == true);

        public string? ValidationError()
        {
            if (Damage < 0 || !SurvivorValidation.IsNonNegative(RepulseStrength) || !SurvivorValidation.IsNonNegative(ShakeStrength))
                return "hit damage, repulse strength, and shake strength must be non-negative";

            foreach (SurvivorStatus? status in Statuses)
            {
                string? error = status == null ? "hit contains an empty status" : status.ValidationError();
                if (error != null)
                    return error;
            }

            foreach (SurvivorHitEffect? effect in Effects)
            {
                string? error = effect == null ? "hit contains an empty effect" : effect.ValidationError();
                if (error != null)
                    return error;
            }

            return null;
        }

        public void Apply(SurvivorSpellContext context, SurvivorEnemyBase target, Vector2 origin)
        {
            int damageDealt = 0;
            if (Damage > 0)
            {
                (int damage, bool critical) = context.RollDamage(Damage);
                damageDealt = target.TakeDamage(damage, critical, context.ImpactSound ?? SurvivorSound.EnemyHit, context.SpellId, origin);
                if (critical)
                    context.Caster.Shake(CriticalShake);
            }

            if (RepulseStrength > 0f)
                target.RepulseFrom(origin, RepulseStrength);

            if (ShakeStrength > 0f)
                context.Caster.Shake(ShakeStrength);

            foreach (SurvivorStatus status in Statuses)
                target.ApplyStatus(status, context.EffectMultiplier, context.DamageMultiplier, context.SpellId);

            SurvivorHitInfo hit = new(context, target, damageDealt);
            foreach (SurvivorHitEffect effect in Effects)
                effect.Apply(hit);
        }
    }
}
