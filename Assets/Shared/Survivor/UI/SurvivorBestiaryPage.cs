using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed record SurvivorBestiaryPage(string Title, IReadOnlyList<SurvivorBestiaryEntry> Entries);
}
