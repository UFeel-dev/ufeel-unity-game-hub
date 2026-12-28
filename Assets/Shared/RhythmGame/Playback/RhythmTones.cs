using System;
using GameHub.Common.Synth;

namespace GameHub.RhythmGame
{
    public static class RhythmTones
    {
        private const float ClickSeconds = 0.03f;
        private const float FlatlineSeconds = 3f;
        private const float BeepSeconds = 0.5f;
        private const float BeepHold = 0.215f;
        private const float Attack = 0.01f;
        private const float Release = 0.3f;

        public static float[] Click() => Samples(ClickSeconds, time => 0.5f * MathF.Exp(-time * 160f) * ProceduralAudio.Sine(2000f, time));

        public static float[] Beep() => Samples(BeepSeconds, time =>
        {
            float fade = time < BeepHold ? 1f : MathF.Exp(-(time - BeepHold) * 60f) + (0.15f * MathF.Exp(-(time - BeepHold) * 11f));
            float end = ProceduralAudio.Clamp01((BeepSeconds - time) / 0.02f);
            return ProceduralAudio.Clamp01(time / 0.004f) * MathF.Min(1f, fade) * end
                * (ProceduralAudio.Sine(2050f, time) + (0.037f * ProceduralAudio.Sine(6150f, time)));
        });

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
