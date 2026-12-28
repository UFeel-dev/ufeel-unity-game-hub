namespace GameHub.Horror
{
    public sealed class MeditationSession
    {
        public const float CalmArousal = 0.3f;
        public const float CalmingTrend = -0.003f;
        public const float RisingTrend = 0.004f;
        public const float AlarmArousal = 0.7f;
        public const float EyesClosedBonus = 1.5f;
        public const float ExposeTime = 8f;
        public const float StartleExposure = 0.25f;

        private readonly float requiredTime;
        private readonly bool canBeExposed;

        public MeditationSession(float requiredTime, bool canBeExposed)
        {
            this.requiredTime = requiredTime;
            this.canBeExposed = canBeExposed;
        }

        public BreathingGuide Guide { get; } = new();

        public float Progress { get; private set; }

        public float Exposure { get; private set; }

        public bool IsSettling { get; private set; }

        public bool IsComplete => Progress >= 1f;

        public bool IsExposed => Exposure >= 1f;

        public void Update(in AffectState affect, bool eyesClosed, float deltaTime)
        {
            if (IsComplete || IsExposed)
                return;

            Guide.Tick(deltaTime);
            IsSettling = affect.Arousal <= CalmArousal || affect.Trend <= CalmingTrend;
            if (IsSettling)
                Progress = HorrorMath.Clamp01(Progress + ((eyesClosed ? EyesClosedBonus : 1f) * deltaTime / requiredTime));

            if (!canBeExposed)
                return;

            bool alarmed = affect.Trend >= RisingTrend || affect.Arousal >= AlarmArousal;
            float change = alarmed ? deltaTime / ExposeTime : -deltaTime / (ExposeTime * 2f);
            Exposure = HorrorMath.Clamp01(Exposure + change + (affect.Startled ? StartleExposure : 0f));
        }
    }
}
