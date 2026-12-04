namespace GameHub.Speech
{
    public sealed class VoiceMatchSettings
    {
        /// <summary>Gets or sets the lowest recognizer confidence a command word may have.</summary>
        public float MinWordConfidence { get; set; } = 0.3f;

        /// <summary>Gets or sets the lowest mean confidence of the words of a command.</summary>
        public float MinMeanConfidence { get; set; } = 0.5f;

        /// <summary>Gets or sets how many words outside any command an utterance may hold, articles excluded.</summary>
        public int MaxExtraWords { get; set; } = 1;

        /// <summary>Gets or sets the microphone RMS level an utterance must reach. 0 accepts any level.</summary>
        public float MinPeakLevel { get; set; }

        /// <summary>Gets or sets how many identical partials act before the final. 0 waits for the final.</summary>
        public int StablePartials { get; set; }

        /// <summary>Gets or sets how long the first command of a combo waits for the second one.</summary>
        public float ComboGraceSeconds { get; set; } = 0.8f;
    }
}
