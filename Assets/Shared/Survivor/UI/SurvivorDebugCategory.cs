using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed record SurvivorDebugCategory(
        string Name,
        IReadOnlyList<SurvivorDebugRow> Rows,
        IReadOnlyList<ChipSection>? Grid = null,
        Func<int, string>? Pick = null);
}
