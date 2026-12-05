namespace GameHub.Survivor
{
    public enum SurvivorWaveEvent
    {
        None,
        Magnet,
        Treasure,
        DoubleExperience,
    }

    public static class SurvivorWaves
    {
        public const float CycleSeconds = 45f;
        public const float BreakSeconds = 5f;

        private const int FirstEventWave = 2;

        public static int Number(float survivalTime) => SurvivorMath.FloorToInt(survivalTime / CycleSeconds) + 1;

        public static bool IsBreak(float survivalTime) =>
            survivalTime > 0f && survivalTime % CycleSeconds < BreakSeconds;

        public static SurvivorWaveEvent EventFor(int wave)
        {
            if (wave < FirstEventWave)
                return SurvivorWaveEvent.None;

            return ((wave - FirstEventWave) % 3) switch
            {
                0 => SurvivorWaveEvent.Magnet,
                1 => SurvivorWaveEvent.Treasure,
                _ => SurvivorWaveEvent.DoubleExperience,
            };
        }
    }
}
