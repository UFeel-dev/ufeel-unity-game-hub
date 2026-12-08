namespace GameHub.Survivor
{
    public enum SurvivorSpawnPattern
    {
        Ring,
        Line,
        Cluster,
        Surround,
    }

    public class SurvivorScriptedSpawn
    {
        public float TimeSeconds { get; set; }

        public SurvivorEnemyDefinition? Enemy { get; set; }

        public int Count { get; set; } = 12;

        public SurvivorSpawnPattern Pattern { get; set; } = SurvivorSpawnPattern.Ring;

        public float Distance { get; set; } = 560f;

        public bool Elite { get; set; }

        public string? ValidationError()
        {
            if (!SurvivorValidation.IsNonNegative(TimeSeconds) || Count <= 0 || !SurvivorValidation.IsPositive(Distance))
                return "a scripted spawn needs a non-negative time, a positive count and a positive distance";

            return Enemy == null ? "a scripted spawn needs an enemy" : Enemy.ValidationError();
        }
    }
}
