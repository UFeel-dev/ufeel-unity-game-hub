using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorCastSpellEffect : SurvivorSpellEffect
    {
        public SurvivorSpellDefinition? Spell { get; set; }
        public float DamageMultiplier { get; set; } = 1f;
        public float AreaMultiplier { get; set; } = 1f;

        public override bool DealsDamage => Spell?.Effect?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (Spell?.Effect == null || !SurvivorValidation.IsPositive(DamageMultiplier) || !SurvivorValidation.IsPositive(AreaMultiplier))
                return "cast spell effect needs a spell with an effect and positive multipliers";

            return Spell.Effect.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorSound? impact = Enum.TryParse(Spell!.ImpactCue, out SurvivorSound sound) ? sound : null;
            return Spell.Effect!.Cast(context.Scaled(DamageMultiplier, AreaMultiplier, impact));
        }
    }
}
