namespace GameHub.Horror
{
    public readonly struct AffectSample
    {
        public AffectSample(float? bpm, float? stress, FaceReading? face, float cameraBrightness, bool eyesClosed)
        {
            Bpm = bpm;
            Stress = stress;
            Face = face;
            CameraBrightness = cameraBrightness;
            EyesClosed = eyesClosed;
        }

        public static AffectSample Empty => new(null, null, null, -1f, false);

        public float? Bpm { get; }

        public float? Stress { get; }

        public FaceReading? Face { get; }

        /// <summary>Gets the mean camera luminance (0..1), negative when unknown.</summary>
        public float CameraBrightness { get; }

        public bool EyesClosed { get; }
    }
}
