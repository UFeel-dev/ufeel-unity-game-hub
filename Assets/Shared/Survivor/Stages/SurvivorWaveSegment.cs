using System;
using System.Collections.Generic;

namespace GameHub.Survivor
{
    public class SurvivorWaveSegment
    {
        public float StartSeconds { get; set; }

        public float EndSeconds { get; set; } = 60f;

        public IReadOnlyList<SurvivorEnemyDefinition> Enemies { get; set; } = Array.Empty<SurvivorEnemyDefinition>();

        public float SpawnIntervalStart { get; set; } = 2f;

        public float SpawnIntervalEnd { get; set; } = 2f;

        public float GroupSizeStart { get; set; } = 1f;

        public float GroupSizeEnd { get; set; } = 1f;

        public int EnemyLimit { get; set; } = 40;

        public float EliteChance { get; set; }

        public bool Contains(float seconds) => seconds >= StartSeconds && seconds < EndSeconds;

        public float SpawnInterval(float seconds) => SurvivorMath.Lerp(SpawnIntervalStart, SpawnIntervalEnd, Progress(seconds));

        public int GroupSize(float seconds) => Math.Max(1, SurvivorMath.FloorToInt(SurvivorMath.Lerp(GroupSizeStart, GroupSizeEnd, Progress(seconds))));

        public string? ValidationError()
        {
            if (!SurvivorValidation.IsNonNegative(StartSeconds) || !(EndSeconds > StartSeconds))
                return "a wave segment must end after it starts";

            if (!SurvivorValidation.IsPositive(SpawnIntervalStart) || !SurvivorValidation.IsPositive(SpawnIntervalEnd) ||
                GroupSizeStart < 1f || GroupSizeEnd < 1f || EnemyLimit <= 0 || EliteChance is < 0f or > 1f)
            {
                return "a wave segment needs positive spawn intervals, group sizes of at least 1 and a positive enemy limit";
            }

            if (Enemies.Count == 0)
                return "a wave segment needs at least one enemy";

            foreach (SurvivorEnemyDefinition? enemy in Enemies)
            {
                string? error = enemy == null ? "a wave segment lists an empty enemy" : enemy.ValidationError();
                if (error != null)
                    return error;
            }

            return null;
        }

        private float Progress(float seconds) => Math.Clamp((seconds - StartSeconds) / (EndSeconds - StartSeconds), 0f, 1f);
    }
}
