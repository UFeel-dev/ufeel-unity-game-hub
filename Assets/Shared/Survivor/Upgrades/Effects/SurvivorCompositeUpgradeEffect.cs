using System;
using System.Collections.Generic;

namespace GameHub.Survivor
{
    public class SurvivorCompositeUpgradeEffect : SurvivorUpgradeEffect
    {
        public IReadOnlyList<SurvivorUpgradeEffect> Effects { get; set; } = Array.Empty<SurvivorUpgradeEffect>();

        public override bool CanApply(SurvivorUpgradeContext context)
        {
            if (Effects.Count == 0)
                return false;

            foreach (SurvivorUpgradeEffect? effect in Effects)
            {
                if (effect == null || !effect.CanApply(context))
                    return false;
            }

            return true;
        }

        public override string? ValidationError()
        {
            if (Effects.Count == 0)
                return "composite effect needs at least one child effect";

            foreach (SurvivorUpgradeEffect? effect in Effects)
            {
                if (effect == null)
                    return "composite effect contains an empty child effect";

                string? error = effect.ValidationError();
                if (error != null)
                    return error;
            }

            return null;
        }

        public override void Apply(SurvivorUpgradeContext context)
        {
            foreach (SurvivorUpgradeEffect effect in Effects)
                effect.Apply(context);
        }
    }
}
