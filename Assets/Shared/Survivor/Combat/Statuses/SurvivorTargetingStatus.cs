namespace GameHub.Survivor
{
    public sealed class SurvivorTargetingStatus : SurvivorStatus
    {
        public SurvivorEnemyTarget Target { get; set; } = SurvivorEnemyTarget.NearestEnemy;

        public override SurvivorEnemyTarget? TargetOverride => Target;
    }
}
