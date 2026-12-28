namespace GameHub.Horror
{
    public readonly struct TimelinePoint
    {
        public TimelinePoint(float time, float? bpm, float arousal, float valence, AffectMood mood)
        {
            Time = time;
            Bpm = bpm;
            Arousal = arousal;
            Valence = valence;
            Mood = mood;
        }

        public float Time { get; }

        public float? Bpm { get; }

        public float Arousal { get; }

        public float Valence { get; }

        public AffectMood Mood { get; }
    }
}
