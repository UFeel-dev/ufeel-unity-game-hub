namespace GameHub.Survivor
{
    public class SurvivorVitalityUpgradeEffect : SurvivorUpgradeEffect
    {
        public int HealthIncrease { get; set; } = 1;

        public override string? ValidationError()
        {
            return HealthIncrease > 0 ? null : "health increase must be positive";
        }

        public override void Apply(SurvivorUpgradeContext context)
        {
            context.Health.IncreaseMaxHealth(HealthIncrease);
        }
    }
}
