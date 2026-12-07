using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorPreviewGroup
    {
        public float Time { get; set; }

        public IReadOnlyList<Vector2> Positions { get; set; } = Array.Empty<Vector2>();

        public float Speed { get; set; } = 0.2f;

        public float Health { get; set; } = 2f;

        public SurvivorEliteModifier? Elite { get; set; }
    }
}
