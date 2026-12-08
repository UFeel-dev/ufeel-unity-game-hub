namespace GameHub.Survivor
{
    public static class SurvivorVoiceDefaults
    {
        public static readonly SurvivorVoiceTuning Tuning = new SurvivorVoiceTuning
        {
            MinWordConfidence = 0.3f,
            MinMeanConfidence = 0.5f,
            MaxExtraWords = 1,
            MinPeakLevel = 0f,
            StablePartials = 0,
            ComboGraceSeconds = 0.8f,
            EndSilenceSeconds = 0.25f,
            CastBufferSeconds = 0.35f,
        };
    }
}
