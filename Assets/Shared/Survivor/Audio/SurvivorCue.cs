using System;
using System.Collections.Generic;

namespace GameHub.Survivor
{
    public enum SurvivorCueBus
    {
        World,
        Ui,
    }

    public class SurvivorCue
    {
        public string Id { get; set; } = string.Empty;

        public IReadOnlyList<string> Variants { get; set; } = Array.Empty<string>();

        public float VolumeDb { get; set; }

        public float PitchMin { get; set; } = 1f;

        public float PitchMax { get; set; } = 1f;

        public int MaxVoices { get; set; } = 2;

        public float MinInterval { get; set; }

        public int Priority { get; set; } = 1;

        public SurvivorCueBus Bus { get; set; } = SurvivorCueBus.World;

        public bool Positional { get; set; }

        public bool FollowTimeScale { get; set; }
    }
}
