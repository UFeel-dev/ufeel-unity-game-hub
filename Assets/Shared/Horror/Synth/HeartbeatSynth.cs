using System;
using GameHub.Common.Synth;

namespace GameHub.Horror
{
    public static class HeartbeatSynth
    {
        public const float Length = 0.6f;
        public const float DubDelay = 0.28f;

        public static float[] Beat() => ProceduralAudio.Wave(Length, 0.9f, Sample);

        private static float Sample(float t) => Thump(t, 1f, 58f) + Thump(t - DubDelay, 0.7f, 48f);

        private static float Thump(float t, float gain, float frequency)
        {
            if (t < 0f)
                return 0f;

            float envelope = MathF.Exp(-t * 22f) * ProceduralAudio.Clamp01(t * 300f);
            float pitch = frequency * (1f + (0.6f * MathF.Exp(-t * 30f)));
            return gain * envelope * ProceduralAudio.Sine(pitch, t);
        }
    }
}
