using System;
using System.Collections.Generic;

namespace GameHub.Horror
{
    public sealed class FaceBaseline
    {
        public const float SampleInterval = 0.5f;
        public const int MinSamples = 10;
        public const float MaxRest = 0.3f;

        private readonly List<float> valences = new();
        private readonly List<float> arousals = new();
        private float sinceSample = SampleInterval;

        public float RestingValence { get; private set; }

        public float RestingArousal { get; private set; }

        public void Observe(FaceReading? face, float deltaTime)
        {
            sinceSample += deltaTime;
            if (sinceSample < SampleInterval || face is not { Valence: float valence, Arousal: float arousal })
                return;

            sinceSample = 0f;
            valences.Add(valence);
            arousals.Add(arousal);
            if (valences.Count < MinSamples)
                return;

            RestingValence = Math.Clamp(HorrorMath.SettledMedian(valences), -MaxRest, MaxRest);
            RestingArousal = Math.Clamp(HorrorMath.SettledMedian(arousals), -MaxRest, MaxRest);
        }
    }
}
