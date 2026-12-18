namespace GameHub.Horror
{
    public readonly struct AffectState
    {
        public AffectState(float arousal, float valence, float trend, float confidence, AffectMood mood, float? heartArousal, float? faceArousal, float faceWeight)
        {
            Arousal = arousal;
            Valence = valence;
            Trend = trend;
            Confidence = confidence;
            Mood = mood;
            HeartArousal = heartArousal;
            FaceArousal = faceArousal;
            FaceWeight = faceWeight;
        }

        public float Arousal { get; }

        public float Valence { get; }

        public float Trend { get; }

        public float Confidence { get; }

        public AffectMood Mood { get; }

        public float? HeartArousal { get; }

        public float? FaceArousal { get; }

        public float FaceWeight { get; }
    }
}
