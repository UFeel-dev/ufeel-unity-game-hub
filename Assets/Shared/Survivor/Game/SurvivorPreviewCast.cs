using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorPreviewCast
    {
        public SurvivorPreviewCast(float time, SurvivorSpellDefinition? spell = null)
        {
            Time = time;
            Spell = spell;
        }

        public float Time { get; }

        public SurvivorSpellDefinition? Spell { get; }

        public SurvivorPreviewAim Aim { get; set; }

        public Vector2 Point { get; set; }

        public IReadOnlyList<Vector2> Impacts { get; set; } = Array.Empty<Vector2>();
    }
}
