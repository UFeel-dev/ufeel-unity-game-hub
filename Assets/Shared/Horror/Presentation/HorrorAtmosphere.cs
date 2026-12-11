using GameHub.Common;

namespace GameHub.Horror
{
    public readonly struct HorrorAtmosphere
    {
        public Rgba LightColor { get; init; }

        public float LightLevel { get; init; }

        public float Flicker { get; init; }

        public float LanternRange { get; init; }

        public float Vignette { get; init; }

        public float Desaturation { get; init; }

        public float DroneGain { get; init; }

        public float PulseGain { get; init; }

        public float StringsGain { get; init; }

        public float DrumsGain { get; init; }

        public float HeartbeatGain { get; init; }

        public float HearingRadius { get; init; }

        public float Bpm { get; init; }
    }
}
