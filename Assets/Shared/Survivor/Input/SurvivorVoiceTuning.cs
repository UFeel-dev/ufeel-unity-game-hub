using GameHub.Speech;
using UFeel;

namespace GameHub.Survivor
{
    public class SurvivorVoiceTuning
    {
        public float MinWordConfidence { get; set; } = 0.3f;

        public float MinMeanConfidence { get; set; } = 0.5f;

        public int MaxExtraWords { get; set; } = 1;

        public float MinPeakLevel { get; set; }

        public int StablePartials { get; set; }

        public float ComboGraceSeconds { get; set; } = 0.8f;

        public float EndSilenceSeconds { get; set; } = 0.25f;

        public float CastBufferSeconds { get; set; } = 0.35f;

        public SpeechEndpointer Endpointer => new(SpeechEndpointerMode.Fast, EndSilenceSeconds);

        public void ApplyTo(VoiceMatchSettings settings)
        {
            settings.MinWordConfidence = MinWordConfidence;
            settings.MinMeanConfidence = MinMeanConfidence;
            settings.MaxExtraWords = MaxExtraWords;
            settings.MinPeakLevel = MinPeakLevel;
            settings.StablePartials = StablePartials;
            settings.ComboGraceSeconds = ComboGraceSeconds;
        }

        public void CopyFrom(SurvivorVoiceTuning other)
        {
            MinWordConfidence = other.MinWordConfidence;
            MinMeanConfidence = other.MinMeanConfidence;
            MaxExtraWords = other.MaxExtraWords;
            MinPeakLevel = other.MinPeakLevel;
            StablePartials = other.StablePartials;
            ComboGraceSeconds = other.ComboGraceSeconds;
            EndSilenceSeconds = other.EndSilenceSeconds;
            CastBufferSeconds = other.CastBufferSeconds;
        }
    }
}
