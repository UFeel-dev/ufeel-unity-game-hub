using System;
using System.Collections.Generic;
using System.Linq;

namespace GameHub.Survivor
{
    public sealed class SurvivorCompositeSpellEffect : SurvivorSpellEffect
    {
        public IReadOnlyList<SurvivorSpellEffect> Effects { get; set; } = Array.Empty<SurvivorSpellEffect>();

        public override bool DealsDamage => Effects.Any(effect => effect?.DealsDamage == true);

        public override string? ValidationError()
        {
            if (Effects.Count == 0)
                return "composite effect needs at least one effect";

            foreach (SurvivorSpellEffect? effect in Effects)
            {
                string? error = effect == null ? "composite effect lists an empty effect" : effect.ValidationError();
                if (error != null)
                    return error;
            }

            return null;
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            bool cast = false;
            foreach (SurvivorSpellEffect effect in Effects)
                cast |= effect.Cast(context);

            return cast;
        }
    }
}
