namespace GameHub.Speech
{
    public sealed class VoiceMatchSettings
    {
        public float MinWordConfidence { get; set; } = 0.3f;

        public float MinMeanConfidence { get; set; } = 0.5f;

        public int MaxExtraWords { get; set; } = 1;

        public float MinPeakLevel { get; set; }

        public int StablePartials { get; set; }

        public float ComboGraceSeconds { get; set; } = 0.8f;
    }
}
