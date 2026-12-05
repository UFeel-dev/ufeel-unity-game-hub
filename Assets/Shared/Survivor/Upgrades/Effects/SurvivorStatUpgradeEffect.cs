using System;

namespace GameHub.Survivor
{
    public class SurvivorStatUpgradeEffect : SurvivorUpgradeEffect
    {
        public SurvivorStat Stat { get; set; }
        public float Amount { get; set; } = 0.1f;

        public override bool CanApply(SurvivorUpgradeContext context)
        {
            return context.Stats.CanIncrease(Stat, Amount);
        }

        public override string? ValidationError()
        {
            if (!SurvivorValidation.IsPositive(Amount))
                return "stat increase must be finite and positive";

            return SurvivorRunStats.IsWhole(Stat) && Amount != MathF.Round(Amount)
                ? $"{Stat} increases by whole steps"
                : null;
        }

        public override void Apply(SurvivorUpgradeContext context)
        {
            context.Stats.Increase(Stat, Amount);
        }
    }
}
