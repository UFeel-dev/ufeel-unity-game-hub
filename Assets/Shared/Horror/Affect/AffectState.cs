namespace GameHub.Horror
{
    public readonly struct AffectState
    {
        public AffectState(float arousal, float valence, float trend, float confidence, AffectMood mood, float? heartArousal, float? faceArousal, float faceWeight, float startle = 0f, bool startled = false)
        {
            Arousal = arousal;
            Valence = valence;
            Trend = trend;
            Confidence = confidence;
            Mood = mood;
            HeartArousal = heartArousal;
            FaceArousal = faceArousal;
            FaceWeight = faceWeight;
            Startle = startle;
            Startled = startled;
        }

        public float Arousal { get; }

        public float Valence { get; }

        public float Trend { get; }

        public float Confidence { get; }

        public AffectMood Mood { get; }

        public float? HeartArousal { get; }

        public float? FaceArousal { get; }

        public float FaceWeight { get; }

        public float Startle { get; }

        public bool Startled { get; }

        public float Fear => Arousal * (1f - AffectModel.Pleasure(Valence));
    }
}
