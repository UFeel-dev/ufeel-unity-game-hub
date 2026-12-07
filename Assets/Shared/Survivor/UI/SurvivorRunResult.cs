using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed record SurvivorRunResult(
        SurvivorRunOutcome Outcome,
        string Stage,
        int Score,
        int Seconds,
        int Kills,
        int Level,
        int Essence,
        bool IsNewBest,
        IReadOnlyList<SurvivorSpellLine> Spells,
        IReadOnlyList<SurvivorEnemyTally> Enemies);
}
