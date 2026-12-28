using System;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class AtmosphereMotion
    {
        private const float PoweredBoost = 1.6f;
        private const float ColorTime = 0.6f;
        private const float MusicTime = 1.5f;
        private const float DipsPerSecond = 5f;
        private const float ShortestDip = 0.04f;
        private const float LongestDip = 0.18f;
        private const float DipLevel = 0.08f;
        private const float PulseDecay = 7f;
        private const float DubPulse = 0.6f;
        private const float AmbientShare = 0.12f;
        private const float FogShare = 0.05f;
        private const float BlackoutAmbient = 0.2f;
        private const float DreadDucking = 0.8f;
        private const float DreadHeartbeat = 0.9f;

        private readonly Random random;
        private readonly float[] dips;
        private readonly float[] stemGains = new float[HorrorSynth.Stems.Count];
        private float level = 1f;
        private float power = 1f;
        private float blackout;
        private float beatPhase;
        private float sinceBeat = HeartbeatSynth.Length;
        private float dread;

        public AtmosphereMotion(int lightCount, Random random)
        {
            dips = new float[lightCount];
            this.random = random;
        }

        public Rgba Color { get; private set; } = AtmosphereMapper.Warm;

        public Rgba AmbientColor => Scaled(AmbientShare);

        public Rgba FogColor => Scaled(FogShare);

        public float LanternRange { get; private set; } = AtmosphereMapper.WideLantern;

        public float Vignette { get; private set; }

        public float Desaturation { get; private set; }

        public float Pulse { get; private set; }

        public float HeartbeatVolume { get; private set; }

        public void Blackout(float seconds) => blackout = MathF.Max(blackout, seconds);

        public void PowerOn() => power = PoweredBoost;

        public float LightLevel(int light) => blackout > 0f ? 0f : power * level * (dips[light] > 0f ? DipLevel : 1f);

        public float StemVolume(int stem) => stemGains[stem] * (1f - (DreadDucking * dread));

        public bool Tick(in HorrorAtmosphere atmosphere, float dreadLevel, float deltaTime)
        {
            dread = dreadLevel;
            Color = Color.Lerp(atmosphere.LightColor, 1f - MathF.Exp(-deltaTime / ColorTime));
            level = HorrorMath.Approach(level, atmosphere.LightLevel, ColorTime, deltaTime);
            LanternRange = HorrorMath.Approach(LanternRange, atmosphere.LanternRange, ColorTime, deltaTime);
            Vignette = HorrorMath.Approach(Vignette, atmosphere.Vignette, ColorTime, deltaTime);
            Desaturation = HorrorMath.Approach(Desaturation, atmosphere.Desaturation, ColorTime, deltaTime);
            blackout = MathF.Max(0f, blackout - deltaTime);

            for (int i = 0; i < dips.Length; i++)
            {
                dips[i] -= deltaTime;
                if (dips[i] <= 0f && random.NextDouble() < atmosphere.Flicker * DipsPerSecond * deltaTime)
                    dips[i] = HorrorMath.Lerp(ShortestDip, LongestDip, (float)random.NextDouble());
            }

            for (int i = 0; i < stemGains.Length; i++)
                stemGains[i] = HorrorMath.Approach(stemGains[i], StemGain(atmosphere, HorrorSynth.Stems[i].Name), MusicTime, deltaTime);

            return Beat(atmosphere, deltaTime);
        }

        private static float StemGain(in HorrorAtmosphere atmosphere, string stem) => stem switch
        {
            "Drone" => atmosphere.DroneGain,
            "Pulse" => atmosphere.PulseGain,
            "Strings" => atmosphere.StringsGain,
            _ => atmosphere.DrumsGain,
        };

        private bool Beat(in HorrorAtmosphere atmosphere, float deltaTime)
        {
            sinceBeat += deltaTime;
            beatPhase += deltaTime * atmosphere.Bpm / 60f;
            bool beats = beatPhase >= 1f;
            if (beats)
            {
                beatPhase %= 1f;
                sinceBeat = 0f;
                HeartbeatVolume = MathF.Max(atmosphere.HeartbeatGain, DreadHeartbeat * dread);
            }

            float dub = sinceBeat - HeartbeatSynth.DubDelay;
            Pulse = MathF.Exp(-sinceBeat * PulseDecay) + (dub > 0f ? DubPulse * MathF.Exp(-dub * PulseDecay) : 0f);
            return beats;
        }

        private Rgba Scaled(float share)
        {
            float light = share * (blackout > 0f ? BlackoutAmbient : level);
            return new Rgba(Color.R * light, Color.G * light, Color.B * light);
        }
    }
}
