using GameHub.Common;

namespace GameHub.RhythmGame
{
    public static class RhythmColors
    {
        public static readonly Rgba Red = new(0.96f, 0.33f, 0.38f);
        public static readonly Rgba Blue = new(0.46f, 0.68f, 1f);
        public static readonly Rgba Trace = new(0.45f, 0.88f, 0.6f);
        public static readonly Rgba Screen = new(0.012f, 0.02f, 0.02f);
        public static readonly Rgba Plain = new(0.055f, 0.06f, 0.07f);
        public static readonly Rgba Grid = new(0.45f, 0.88f, 0.6f, 0.06f);
        public static readonly Rgba Missed = new(0.45f, 0.5f, 0.5f, 0.35f);
        public static readonly Rgba Strip = new(0.03f, 0.055f, 0.05f);
        public static readonly Rgba PlainStrip = new(0.09f, 0.1f, 0.11f);

        private static readonly float[] LevelStops = { 1f, 4.5f, 8f, 12f, 16f };

        private static readonly Rgba[] LevelColors =
        {
            UiPalette.Accent,
            UiPalette.Warning,
            new(1f, 0.58f, 0.25f),
            new(1f, 0.3f, 0.38f),
            new(0.82f, 0.38f, 1f),
        };

        private static readonly Rgba[] JudgementColors =
        {
            new(0.62f, 0.95f, 1f),
            new(0.42f, 0.95f, 0.56f),
            new(0.98f, 0.85f, 0.35f),
            new(1f, 0.6f, 0.3f),
            UiPalette.Danger,
        };

        private static readonly Rgba[] GradeColors =
        {
            new(1f, 0.92f, 0.55f),
            new(1f, 0.8f, 0.38f),
            new(0.42f, 0.95f, 0.56f),
            new(0.42f, 0.8f, 1f),
            new(0.75f, 0.62f, 1f),
            new(1f, 0.58f, 0.42f),
            UiPalette.Danger,
        };

        private static readonly string[] JudgementLabels = { "Perfect", "Great", "Good", "Meh", "Miss" };

        public static Rgba Level(float level)
        {
            if (level <= LevelStops[0])
                return LevelColors[0];

            for (int i = 1; i < LevelStops.Length; i++)
            {
                if (level <= LevelStops[i])
                    return LevelColors[i - 1].Lerp(LevelColors[i], (level - LevelStops[i - 1]) / (LevelStops[i] - LevelStops[i - 1]));
            }

            return LevelColors[^1];
        }

        public static Rgba Lane(int lane) => lane is 0 or LaneMask.LaneCount - 1 ? Red : Blue;

        public static Rgba Judgement(Judgement judgement) => JudgementColors[(int)judgement];

        public static string JudgementLabel(Judgement judgement) => JudgementLabels[(int)judgement];

        public static Rgba Grade(Grade grade) => GradeColors[(int)grade];
    }
}
