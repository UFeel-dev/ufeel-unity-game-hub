namespace GameHub.Survivor
{
    public sealed class SurvivorShieldSpellEffect : SurvivorSpellEffect
    {
        public int AbsorbedDamage { get; set; } = 3;
        public float Duration { get; set; } = 8f;

        public override bool DealsDamage => false;

        public override string? ValidationError()
        {
            return AbsorbedDamage > 0 && SurvivorValidation.IsPositive(Duration)
                ? null
                : "shield effect needs positive absorbed damage and duration";
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            context.Caster.Buffs.GrantShield(SurvivorMath.RoundToInt(AbsorbedDamage * context.EffectMultiplier), Duration * context.EffectMultiplier);
            return true;
        }
    }
}
