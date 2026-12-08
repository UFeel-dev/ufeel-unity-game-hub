namespace GameHub.Survivor
{
    public sealed record SurvivorEnemyScaling(float Health, float Damage, float Speed)
    {
        public static SurvivorEnemyScaling None { get; } = new(1f, 1f, 1f);
    }
}
