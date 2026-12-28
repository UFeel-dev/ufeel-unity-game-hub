using System;

namespace GameHub.Horror
{
    public sealed class AffectModel
    {
        public const float HeartRange = 35f;
        public const float StressWeight = 0.35f;
        public const float FaceMaxWeight = 0.3f;
        public const float FaceArousalNoise = 0.1f;
        public const float FaceArousalFull = 0.6f;
        public const float PleasantValence = 0.1f;
        public const float SmilingValence = 0.5f;
        public const float StartleGain = 0.9f;
        public const float StartleNoise = 0.15f;
        public const float StartleFull = 0.7f;
        public const float StartleLevel = 0.6f;
        public const float StartleRearmLevel = 0.2f;
        public const float StartleInterval = 4f;
        public const float StartleRiseTime = 0.35f;
        public const float FaceHabitTime = 8f;
        public const float FaceGapTime = 2f;
        public const float HeartHoldTime = 8f;
        public const float RiseTime = 1f;
        public const float FallTime = 8f;
        public const float TrendWindow = 6f;
        public const float ValenceTime = 1.5f;
        public const float ValenceFadeTime = 10f;
        public const float ConfidenceTime = 1f;
        public const float DarkBrightness = 0.08f;
        public const float LitBrightness = 0.25f;
        public const float UneasyLevel = 0.3f;
        public const float AfraidLevel = 0.55f;
        public const float PanicLevel = 0.85f;
        public const float AmusedValence = 0.3f;
        public const float AmusedLevel = 0.2f;
        public const float BoredDelay = 40f;
        public const float MoodDwell = 0.6f;

        private readonly HeartBaseline baseline;
        private readonly FaceBaseline faceBaseline;

        private float arousal;
        private float slowArousal;
        private float valence;
        private float confidence;
        private float heartAge;
        private float habitualFace;
        private float faceAge = float.PositiveInfinity;
        private bool startleArmed = true;
        private float sinceStartle = StartleInterval;
        private float quietTime;
        private AffectMood pendingMood;
        private float pendingTime;

        public AffectModel(HeartBaseline baseline, FaceBaseline? faceBaseline = null)
        {
            this.baseline = baseline;
            this.faceBaseline = faceBaseline ?? new FaceBaseline();
        }

        public AffectState State { get; private set; }

        public float? Bpm { get; private set; }

        public float? Stress { get; private set; }

        public static float Lighting(float cameraBrightness)
        {
            return cameraBrightness < 0f ? 1f : HorrorMath.InverseLerp(DarkBrightness, LitBrightness, cameraBrightness);
        }

        public static float Pleasure(float valence) => HorrorMath.InverseLerp(PleasantValence, SmilingValence, valence);

        public AffectState Update(in AffectSample sample, float deltaTime)
        {
            HoldHeart(sample, deltaTime);
            float? heart = HeartArousal();
            float lighting = Lighting(sample.CameraBrightness);
            float faceWeight = sample.Face.HasValue ? FaceMaxWeight * lighting : 0f;
            float? faceArousal = sample.Face is FaceReading reading ? FaceArousal(reading) : null;
            float faceValence = sample.Face is FaceReading face ? FaceValence(face) : 0f;
            float surge = Surge(faceArousal, deltaTime) * lighting;

            float target = arousal;
            if (heart is float fromHeart)
                target = fromHeart + (faceWeight * MathF.Max(0f, (faceArousal ?? 0f) - fromHeart));
            else if (faceArousal is float fromFace)
                target = fromFace;

            target = MathF.Max(target, surge * StartleGain);
            valence = HorrorMath.Approach(valence, faceValence, sample.Face.HasValue ? ValenceTime : ValenceFadeTime, deltaTime);
            float startle = surge * (1f - Pleasure(faceValence));
            sinceStartle += deltaTime;
            bool startled = startleArmed && startle >= StartleLevel && sinceStartle >= StartleInterval;
            if (startled)
                sinceStartle = 0f;
            startleArmed = !startled && (startleArmed || startle <= StartleRearmLevel);

            float riseTime = HorrorMath.Lerp(RiseTime, StartleRiseTime, surge);
            arousal = HorrorMath.Approach(arousal, target, target > arousal ? riseTime : FallTime, deltaTime);
            slowArousal = HorrorMath.Approach(slowArousal, arousal, TrendWindow, deltaTime);
            float confidenceTarget = (heart.HasValue ? 0.7f : 0f) + (faceWeight / FaceMaxWeight * 0.3f);
            confidence = HorrorMath.Approach(confidence, confidenceTarget, ConfidenceTime, deltaTime);

            State = new AffectState(arousal, valence, (arousal - slowArousal) / TrendWindow, confidence, NextMood(heart, deltaTime), heart, faceArousal, faceWeight, startle, startled);
            return State;
        }

        private float FaceArousal(in FaceReading face)
        {
            return face.Arousal is float read
                ? HorrorMath.InverseLerp(FaceArousalNoise, FaceArousalFull, read - faceBaseline.RestingArousal)
                : HorrorMath.Clamp01(face.Fearful + face.Surprised);
        }

        private float FaceValence(in FaceReading face)
        {
            return Math.Clamp(face.Valence is float read ? read - faceBaseline.RestingValence : face.Happy - face.Negative, -1f, 1f);
        }

        private float Surge(float? faceArousal, float deltaTime)
        {
            faceAge += deltaTime;
            if (faceArousal is not float current)
                return 0f;

            habitualFace = faceAge > FaceGapTime ? current : HorrorMath.Approach(habitualFace, current, FaceHabitTime, deltaTime);
            faceAge = 0f;
            return HorrorMath.InverseLerp(StartleNoise, StartleFull, current - habitualFace);
        }

        private void HoldHeart(in AffectSample sample, float deltaTime)
        {
            if (sample.Bpm is float bpm && bpm > 0f)
            {
                Bpm = bpm;
                Stress = sample.Stress ?? Stress;
                heartAge = 0f;
                return;
            }

            heartAge += deltaTime;
            if (heartAge > HeartHoldTime)
            {
                Bpm = null;
                Stress = null;
            }
        }

        private float? HeartArousal()
        {
            if (Bpm is not float bpm)
                return null;

            float fromRate = HorrorMath.InverseLerp(0f, HeartRange, bpm - baseline.RestingBpm);
            return Stress is float stress ? HorrorMath.Lerp(fromRate, stress, StressWeight) : fromRate;
        }

        private AffectMood NextMood(float? heart, float deltaTime)
        {
            quietTime = arousal < UneasyLevel ? quietTime + deltaTime : 0f;
            AffectMood candidate = Classify(heart);
            if (candidate == State.Mood || candidate == AffectMood.Panicked)
            {
                pendingTime = 0f;
                return candidate;
            }

            if (candidate != pendingMood)
            {
                pendingMood = candidate;
                pendingTime = 0f;
            }

            pendingTime += deltaTime;
            return pendingTime >= MoodDwell ? candidate : State.Mood;
        }

        private AffectMood Classify(float? heart)
        {
            float fear = arousal * (1f - Pleasure(valence));
            if (fear >= PanicLevel || (arousal >= PanicLevel && heart >= PanicLevel))
                return AffectMood.Panicked;
            if (arousal >= AmusedLevel && valence >= AmusedValence)
                return AffectMood.Amused;
            if (fear >= AfraidLevel)
                return AffectMood.Afraid;
            if (arousal >= UneasyLevel)
                return AffectMood.Uneasy;
            return quietTime >= BoredDelay ? AffectMood.Bored : AffectMood.Calm;
        }
    }
}
