using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed record SurvivorStatsSnapshot(
        int Health,
        int MaxHealth,
        int Level,
        int Kills,
        int Seconds,
        int Score,
        IReadOnlyList<(SurvivorStat Stat, float Bonus)> Stats,
        IReadOnlyList<SurvivorSpellLine> Spells);
}
