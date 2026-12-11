using System;

namespace GameHub.Horror
{
    public sealed class AffectModel
    {
        public const float HeartRange = 35f;
        public const float StressWeight = 0.35f;
        public const float FaceMaxWeight = 0.3f;
        public const float StartleGain = 0.9f;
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
        public const float BoredDelay = 40f;
        public const float MoodDwell = 0.6f;

        private readonly HeartBaseline baseline;

        private float arousal;
        private float slowArousal;
        private float valence;
        private float confidence;
        private float heartAge;
        private float quietTime;
        private AffectMood pendingMood;
        private float pendingTime;

        public AffectModel(HeartBaseline baseline)
        {
            this.baseline = baseline;
        }

        public AffectState State { get; private set; }

        public float? Bpm { get; private set; }

        public float? Stress { get; private set; }

        public static float Lighting(float cameraBrightness)
        {
            return cameraBrightness < 0f ? 1f : HorrorMath.InverseLerp(DarkBrightness, LitBrightness, cameraBrightness);
        }

        public AffectState Update(in AffectSample sample, float deltaTime)
        {
            HoldHeart(sample, deltaTime);
            float? heart = HeartArousal();
            float lighting = Lighting(sample.CameraBrightness);
            float faceWeight = sample.Face.HasValue ? FaceMaxWeight * lighting : 0f;
            float? faceArousal = sample.Face is FaceReading reading ? HorrorMath.Clamp01(reading.Fearful + reading.Surprised) : null;

            float target = arousal;
            if (heart is float fromHeart)
                target = fromHeart + (faceWeight * MathF.Max(0f, (faceArousal ?? 0f) - fromHeart));
            else if (faceArousal is float fromFace)
                target = fromFace;

            if (sample.Face is FaceReading face)
            {
                target = MathF.Max(target, face.Surprised * StartleGain * lighting);
                valence = HorrorMath.Approach(valence, Math.Clamp(face.Happy - face.Negative, -1f, 1f), ValenceTime, deltaTime);
            }
            else
            {
                valence = HorrorMath.Approach(valence, 0f, ValenceFadeTime, deltaTime);
            }

            arousal = HorrorMath.Approach(arousal, target, target > arousal ? RiseTime : FallTime, deltaTime);
            slowArousal = HorrorMath.Approach(slowArousal, arousal, TrendWindow, deltaTime);
            float confidenceTarget = (heart.HasValue ? 0.7f : 0f) + (faceWeight / FaceMaxWeight * 0.3f);
            confidence = HorrorMath.Approach(confidence, confidenceTarget, ConfidenceTime, deltaTime);

            State = new AffectState(arousal, valence, (arousal - slowArousal) / TrendWindow, confidence, NextMood(deltaTime), heart, faceArousal, faceWeight);
            return State;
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

        private AffectMood NextMood(float deltaTime)
        {
            quietTime = arousal < UneasyLevel ? quietTime + deltaTime : 0f;
            AffectMood candidate = Classify();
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

        private AffectMood Classify()
        {
            if (arousal >= PanicLevel)
                return AffectMood.Panicked;
            if (arousal >= UneasyLevel && valence >= AmusedValence)
                return AffectMood.Amused;
            if (arousal >= AfraidLevel)
                return AffectMood.Afraid;
            if (arousal >= UneasyLevel)
                return AffectMood.Uneasy;
            return quietTime >= BoredDelay ? AffectMood.Bored : AffectMood.Calm;
        }
    }
}
