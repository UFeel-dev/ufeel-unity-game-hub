using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorEchoSpellEffect : SurvivorSpellEffect
    {
        public float DamageMultiplier { get; set; } = 0.5f;
        public Rgba BurstColor { get; set; } = new(0.8f, 0.7f, 1f);

        public override string? ValidationError()
        {
            return SurvivorValidation.IsPositive(DamageMultiplier) ? null : "echo effect needs a positive damage multiplier";
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            if (!context.EchoLastSpell(DamageMultiplier))
                return false;

            SurvivorBurst.Spawn(context.World, context.Caster.Position, 90f, BurstColor);
            return true;
        }
    }
}
