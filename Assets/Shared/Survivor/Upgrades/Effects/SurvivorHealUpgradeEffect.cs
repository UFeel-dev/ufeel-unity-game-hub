namespace GameHub.Survivor
{
    public class SurvivorHealUpgradeEffect : SurvivorUpgradeEffect
    {
        public int Healing { get; set; } = 2;

        public override string? ValidationError()
        {
            return Healing > 0 ? null : "healing must be positive";
        }

        public override void Apply(SurvivorUpgradeContext context)
        {
            context.Health.Heal(Healing);
        }
    }
}
