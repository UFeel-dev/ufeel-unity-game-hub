namespace GameHub.Survivor
{
    public enum SurvivorStatusKind
    {
        Damage,
        Slow,
        Stun,
        Control,
        Debuff,
    }

    public static class SurvivorStatusResistance
    {
        public static float For(SurvivorEnemyTier tier, SurvivorStatusKind kind)
        {
            return (tier, kind) switch
            {
                (SurvivorEnemyTier.Elite, SurvivorStatusKind.Slow or SurvivorStatusKind.Stun or SurvivorStatusKind.Control) => 0.5f,
                (SurvivorEnemyTier.Boss, SurvivorStatusKind.Slow) => 0.5f,
                (SurvivorEnemyTier.Boss, SurvivorStatusKind.Stun) => 0.25f,
                (SurvivorEnemyTier.Boss, SurvivorStatusKind.Control) => 0f,
                _ => 1f,
            };
        }
    }
}
