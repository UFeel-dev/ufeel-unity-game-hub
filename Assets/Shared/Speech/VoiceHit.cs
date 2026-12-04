namespace GameHub.Speech
{
    public sealed class VoiceHit
    {
        public VoiceHit(VoicePhrase phrase, float confidence, float startSeconds, float endSeconds)
        {
            Phrase = phrase;
            Confidence = confidence;
            StartSeconds = startSeconds;
            EndSeconds = endSeconds;
        }

        public string CommandId => Phrase.CommandId;

        public VoicePhrase Phrase { get; }

        /// <summary>Gets the mean confidence of the phrase words.</summary>
        public float Confidence { get; }

        public float StartSeconds { get; }

        public float EndSeconds { get; }
    }
}
