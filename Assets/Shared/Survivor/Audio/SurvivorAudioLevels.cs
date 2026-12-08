using System;

namespace GameHub.Survivor
{
    public static class SurvivorAudioLevels
    {
        public const float SilentDecibels = -80f;

        public static float Decibels(float volume)
        {
            return volume <= 0.0001f ? SilentDecibels : Math.Max(SilentDecibels, 20f * MathF.Log10(volume));
        }
    }
}
