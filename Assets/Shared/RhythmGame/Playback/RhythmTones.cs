using System;
using GameHub.Common.Synth;

namespace GameHub.RhythmGame
{
    public static class RhythmTones
    {
        private const float ClickSeconds = 0.03f;
        private const float FlatlineSeconds = 3f;
        private const float Attack = 0.01f;
        private const float Release = 0.3f;

        public static float[] Click() => Samples(ClickSeconds, time => 0.5f * MathF.Exp(-time * 160f) * ProceduralAudio.Sine(2000f, time));

        public static float[] Flatline() => Samples(
            FlatlineSeconds,
            time => 0.3f * MathF.Min(1f, time / Attack) * ProceduralAudio.Clamp01((FlatlineSeconds - time) / Release) * ProceduralAudio.Sine(1000f, time));

        private static float[] Samples(float seconds, Func<float, float> wave)
        {
            float[] samples = new float[ProceduralAudio.Count(seconds)];
            for (int i = 0; i < samples.Length; i++)
                samples[i] = wave(i / (float)ProceduralAudio.Rate);
            return samples;
        }
    }
}
