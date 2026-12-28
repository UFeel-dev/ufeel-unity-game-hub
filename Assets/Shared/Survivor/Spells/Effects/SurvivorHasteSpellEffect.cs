namespace GameHub.Survivor
{
    public sealed class SurvivorHasteSpellEffect : SurvivorSpellEffect
    {
        public float Duration { get; set; } = 5f;
        public float MoveSpeedMultiplier { get; set; } = 1.5f;
        public float CooldownRateMultiplier { get; set; } = 1.5f;

        public override bool DealsDamage => false;

        public override string? ValidationError()
        {
            bool valid = SurvivorValidation.IsPositive(Duration) &&
                         float.IsFinite(MoveSpeedMultiplier) && MoveSpeedMultiplier >= 1f &&
                         float.IsFinite(CooldownRateMultiplier) && CooldownRateMultiplier >= 1f;
            return valid
                ? null
                : "haste effect needs a positive duration and multipliers of at least one";
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            context.Caster.Buffs.GrantHaste(Duration * context.EffectMultiplier, MoveSpeedMultiplier, CooldownRateMultiplier);
            return true;
        }
    }
}
