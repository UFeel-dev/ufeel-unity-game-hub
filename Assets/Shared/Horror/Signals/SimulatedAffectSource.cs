using System;

namespace GameHub.Horror
{
    public sealed class SimulatedAffectSource : IAffectSource
    {
        public const float RestingBpm = 68f;
        public const float BpmRange = 55f;
        public const float StartleBpm = 15f;

        private const float BpmRiseTime = 3f;
        private const float BpmFallTime = 20f;
        private const float StressTime = 15f;
        private const float SurpriseFadeTime = 0.6f;

        private float bpm = RestingBpm;
        private float stress;
        private float surprise;
        private float tension;
        private float valence;

        public bool IsSimulated => true;

        public float Tension
        {
            get => tension;
            set => tension = HorrorMath.Clamp01(value);
        }

        public float Valence
        {
            get => valence;
            set => valence = Math.Clamp(value, -1f, 1f);
        }

        public bool HasHeart { get; set; } = true;

        public bool HasStress { get; set; } = true;

        public bool HasFace { get; set; } = true;

        public bool EyesClosed { get; set; }

        public void Startle()
        {
            surprise = 1f;
            bpm += StartleBpm;
        }

        public AffectSample Read(float deltaTime)
        {
            float targetBpm = RestingBpm + (tension * BpmRange);
            bpm = HorrorMath.Approach(bpm, targetBpm, targetBpm > bpm ? BpmRiseTime : BpmFallTime, deltaTime);
            stress = HorrorMath.Approach(stress, tension, StressTime, deltaTime);
            surprise = HorrorMath.Approach(surprise, 0f, SurpriseFadeTime, deltaTime);

            return new AffectSample(
                HasHeart ? MathF.Round(bpm) : null,
                HasHeart && HasStress ? stress : null,
                HasFace ? Face() : null,
                -1f,
                EyesClosed);
        }

        private FaceReading Face()
        {
            float rest = 1f - (surprise * 0.9f);
            float positive = MathF.Max(0f, valence) * 0.9f * rest;
            float negative = MathF.Max(0f, -valence) * 0.9f * rest;
            return new FaceReading(
                positive,
                surprise * 0.9f,
                negative * 0.55f,
                negative * 0.2f,
                negative * 0.15f,
                negative * 0.1f,
                positive - negative,
                MathF.Max(surprise, tension) * AffectModel.FaceArousalFull);
        }
    }
}
