namespace GameHub.Horror
{
    public readonly struct FaceReading
    {
        public FaceReading(float happy, float surprised, float fearful, float sad, float disgusted, float angry, float? valence = null, float? arousal = null)
        {
            Happy = happy;
            Surprised = surprised;
            Fearful = fearful;
            Sad = sad;
            Disgusted = disgusted;
            Angry = angry;
            Valence = valence;
            Arousal = arousal;
        }

        public float Happy { get; }

        public float Surprised { get; }

        public float Fearful { get; }

        public float Sad { get; }

        public float Disgusted { get; }

        public float Angry { get; }

        public float? Valence { get; }

        public float? Arousal { get; }

        public float Negative => Fearful + Sad + Disgusted + Angry;
    }
}
