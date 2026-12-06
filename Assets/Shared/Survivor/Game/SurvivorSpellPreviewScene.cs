using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellPreviewScene
    {
        public float Duration { get; set; } = 5f;

        public Vector2 Caster { get; set; }

        public float Zoom { get; set; } = 0.9f;

        public Vector2 Center { get; set; }

        public bool PlayerTakesHits { get; set; }

        public bool Seamless { get; set; }

        public IReadOnlyList<SurvivorPreviewGroup> Groups { get; set; } = Array.Empty<SurvivorPreviewGroup>();

        public IReadOnlyList<SurvivorPreviewCast> Casts { get; set; } = Array.Empty<SurvivorPreviewCast>();

        public IReadOnlyList<SurvivorPreviewMove> Moves { get; set; } = Array.Empty<SurvivorPreviewMove>();
    }
}
