using System;
using GameHub.Common;

namespace GameHub.Horror
{
    public static class AtmosphereMapper
    {
        public const float MinHearing = 2f;
        public const float MaxHearing = 16f;
        public const float WideLantern = 12f;
        public const float NarrowLantern = 4f;
        public const float AmusedTint = 0.6f;
        public const float UneasyValence = -0.1f;
        public const float DistressedValence = -0.5f;
        public const float DistressChill = 0.5f;
        public const float DistressStrings = 0.6f;
        public const float CalibrationDrone = 0.15f;

        public static readonly Rgba Warm = new(1f, 0.72f, 0.45f);
        public static readonly Rgba Cold = new(0.5f, 0.65f, 1f);
        public static readonly Rgba Blood = new(1f, 0.12f, 0.08f);

        public static HorrorAtmosphere Calibration(float bpm)
        {
            return new HorrorAtmosphere
            {
                LightColor = Warm,
                LightLevel = 1f,
                LanternRange = WideLantern,
                DroneGain = CalibrationDrone,
                HearingRadius = MinHearing,
                Bpm = bpm,
            };
        }

        public static HorrorAtmosphere Compose(in AffectState affect, float aggression, float bpm)
        {
            float arousal = affect.Arousal;
            float taunt = affect.Mood == AffectMood.Amused ? AmusedTint : 0f;
            float distress = HorrorMath.InverseLerp(UneasyValence, DistressedValence, affect.Valence);
            Rgba calm = Warm.Lerp(Cold, distress * DistressChill);
            Rgba fear = arousal < 0.5f ? calm.Lerp(Cold, arousal / 0.5f) : Cold.Lerp(Blood, (arousal - 0.5f) / 0.5f);
            return new HorrorAtmosphere
            {
                LightColor = fear.Lerp(Blood, taunt),
                LightLevel = HorrorMath.Lerp(1f, 0.45f, arousal),
                Flicker = MathF.Max(MathF.Max(HorrorMath.InverseLerp(0.3f, 1f, arousal), taunt), affect.Startle),
                LanternRange = HorrorMath.Lerp(WideLantern, NarrowLantern, arousal),
                Vignette = HorrorMath.Lerp(0.15f, 0.85f, arousal),
                Desaturation = MathF.Max(HorrorMath.InverseLerp(0.45f, 1f, arousal) * 0.75f, distress * DistressChill),
                DroneGain = HorrorMath.Lerp(0.5f, 1f, arousal),
                PulseGain = HorrorMath.InverseLerp(0.15f, 0.45f, arousal),
                StringsGain = MathF.Max(HorrorMath.InverseLerp(0.4f, 0.7f, arousal), distress * DistressStrings),
                DrumsGain = HorrorMath.InverseLerp(0.7f, 0.95f, arousal),
                HeartbeatGain = MathF.Max(HorrorMath.Lerp(0.15f, 1f, HorrorMath.InverseLerp(0.05f, 0.8f, arousal)), affect.Startle),
                HearingRadius = HorrorMath.Lerp(MinHearing, MaxHearing, MathF.Pow(HorrorMath.Clamp01(aggression), 1.5f)),
                Bpm = bpm,
            };
        }
    }
}
