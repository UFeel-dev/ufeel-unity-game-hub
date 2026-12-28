using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorMendSpellEffect : SurvivorSpellEffect
    {
        public int Health { get; set; } = 1;
        public SurvivorStrikeSpellEffect? Pulse { get; set; }

        public override bool DealsDamage => false;

        public override string? ValidationError()
        {
            return Health > 0 ? Pulse?.ValidationError() : "mend effect needs positive health";
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorHealth health = context.PlayerHealth;
            if (health.CurrentHealth <= 0 || health.CurrentHealth >= health.MaxHealth)
                return false;

            health.Heal(Math.Max(1, SurvivorMath.RoundToInt(Health * context.EffectMultiplier)));
            Pulse?.Cast(context);
            return true;
        }
    }
}
