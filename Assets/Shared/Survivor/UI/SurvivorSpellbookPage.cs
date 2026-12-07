using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed record SurvivorSpellbookPage(string Title, IReadOnlyList<SurvivorSpellbookEntry> Entries);
}
