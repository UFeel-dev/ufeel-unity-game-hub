using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed record SurvivorSpellbookEntry(
        string Id,
        string Name,
        string Role,
        bool Known,
        bool IsEvolution,
        Rgba Color,
        string Phrase,
        string Description,
        IReadOnlyList<(string Value, string Unit)> Figures,
        IReadOnlyList<(string Value, string Unit)> Record,
        SurvivorSpellbookLink? Link,
        Func<SurvivorSpellPreview>? Preview);
}
