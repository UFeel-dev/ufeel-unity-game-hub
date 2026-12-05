using System;
namespace GameHub.Survivor
{
    public sealed class SurvivorDecoySpellEffect : SurvivorSpellEffect
    {
        public Func<SurvivorDecoy>? Decoy { get; set; }
        public float Duration { get; set; } = 5f;
        public int Health { get; set; } = 5;
        public float AttractRadius { get; set; } = 450f;
        public SurvivorStrikeSpellEffect? Explosion { get; set; }

        public override bool DealsDamage => Explosion?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (Decoy == null)
                return "decoy effect needs a decoy scene";

            if (!SurvivorValidation.IsPositive(Duration) || Health <= 0 || !SurvivorValidation.IsPositive(AttractRadius))
                return "decoy effect needs a positive duration, health, and attraction radius";

            return Explosion?.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorDecoy decoy = Decoy!();

            decoy.Initialize(context, Duration, Health, AttractRadius, Explosion);
            context.Spawn(decoy, context.Caster.Position);
            return true;
        }
    }
}
