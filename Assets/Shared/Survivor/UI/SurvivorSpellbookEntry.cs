using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed record SurvivorSpellbookEntry(
        string Name,
        bool Known,
        Rgba Color,
        string Phrase,
        string Description,
        string Effects,
        string Pair,
        IReadOnlyList<(string Caption, string Value, Rgba Tint)> Tiles,
        Func<SurvivorSpellPreview>? Preview);
}
