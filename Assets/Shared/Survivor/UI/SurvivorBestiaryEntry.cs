using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed record SurvivorBestiaryEntry(
        string Name,
        bool Known,
        string Ability,
        string Counter,
        IReadOnlyList<(string Caption, string Value, Rgba Tint)> Tiles,
        Func<SurvivorEnemyBase>? Create,
        float PreviewScale,
        Rgba? Ring = null);
}
