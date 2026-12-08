namespace GameHub.Survivor
{
    public class SurvivorScoreUpgradeEffect : SurvivorUpgradeEffect
    {
        public int Points { get; set; } = 100;

        public override string? ValidationError()
        {
            return Points > 0 ? null : "score bonus must be positive";
        }

        public override void Apply(SurvivorUpgradeContext context)
        {
            context.Score.AddBonus(Points);
        }
    }
}
