using System;
using System.Collections.Generic;
using GameHub.Common;
using GameHub.Common.Synth;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Random = System.Random;

namespace GameHub.Horror
{
    public sealed class AtmosphereRig
    {
        private const string VignetteShader = "Hidden/GameHub/HorrorVignette";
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
        private const float FogDensity = 0.04f;
        private const float DreadDucking = 0.8f;
        private const float DreadHeartbeat = 0.9f;

        private static readonly int StrengthId = Shader.PropertyToID("_Strength");
        private static readonly int PulseId = Shader.PropertyToID("_Pulse");

        private readonly Light[] lights;
        private readonly float[] baseEnergy;
        private readonly float[] dips;
        private readonly Light? lantern;
        private readonly ColorAdjustments grading;
        private readonly Material vignette;
        private readonly AudioSource heartbeat;
        private readonly AudioSource dreadLoop;
        private readonly AudioSource[] stems;
        private readonly string[] stemNames;
        private readonly float[] stemGains;
        private readonly Random random = new();

        private Color color = AtmosphereMapper.Warm.ToColor();
        private float level = 1f;
        private float lanternRange = AtmosphereMapper.WideLantern;
        private float vignetteStrength;
        private float desaturation;
        private float beatPhase;
        private float sinceBeat = HeartbeatSynth.Length;
        private float blackout;
        private float power = 1f;

        public AtmosphereRig(Transform owner, IReadOnlyList<Light> lights, Light? lantern, Volume volume, AudioClip? dread)
        {
            this.lights = new Light[lights.Count];
            baseEnergy = new float[lights.Count];
            dips = new float[lights.Count];
            for (int i = 0; i < lights.Count; i++)
            {
                this.lights[i] = lights[i];
                baseEnergy[i] = lights[i].intensity;
            }

            this.lantern = lantern;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = FogDensity;

            volume.profile.TryGet(out ColorAdjustments adjustments);
            grading = adjustments;

            RectTransform overlay = UiCanvas.Create("HorrorVignette", owner, UiCanvas.GameOrder - 1);
            vignette = new Material(Shader.Find(VignetteShader));
            RawImage shade = UiKit.NewRect("Vignette", overlay).gameObject.AddComponent<RawImage>();
            shade.material = vignette;
            shade.raycastTarget = false;
            UiLayout.Stretch(shade.rectTransform);

            heartbeat = Source(owner, "Heartbeat", AudioChannel.Effects);
            heartbeat.clip = ToClip("Heartbeat", HeartbeatSynth.Beat());

            dreadLoop = Source(owner, "Dread", AudioChannel.Effects);
            dreadLoop.clip = dread;
            dreadLoop.loop = true;
            dreadLoop.volume = 0f;
            if (dread != null)
                dreadLoop.Play();

            stems = new AudioSource[HorrorSynth.Stems.Count];
            stemNames = new string[HorrorSynth.Stems.Count];
            stemGains = new float[HorrorSynth.Stems.Count];
            for (int i = 0; i < stems.Length; i++)
            {
                stemNames[i] = HorrorSynth.Stems[i].Name;
                stems[i] = Source(owner, stemNames[i], AudioChannel.Music);
                stems[i].clip = Resources.Load<AudioClip>(HushSounds.MusicFolder + stemNames[i]);
                stems[i].loop = true;
                stems[i].volume = 0f;
                stems[i].Play();
            }
        }

        public float Pulse { get; private set; }

        public void Blackout(float seconds) => blackout = MathF.Max(blackout, seconds);

        public void PowerOn() => power = PoweredBoost;

        public void Apply(in HorrorAtmosphere atmosphere, float dread, float deltaTime)
        {
            color = Color.Lerp(color, atmosphere.LightColor.ToColor(), 1f - MathF.Exp(-deltaTime / ColorTime));
            level = HorrorMath.Approach(level, atmosphere.LightLevel, ColorTime, deltaTime);
            lanternRange = HorrorMath.Approach(lanternRange, atmosphere.LanternRange, ColorTime, deltaTime);
            vignetteStrength = HorrorMath.Approach(vignetteStrength, atmosphere.Vignette, ColorTime, deltaTime);
            desaturation = HorrorMath.Approach(desaturation, atmosphere.Desaturation, ColorTime, deltaTime);
            blackout = MathF.Max(0f, blackout - deltaTime);

            ApplyLights(atmosphere.Flicker, deltaTime);
            if (lantern != null)
                lantern.range = lanternRange;

            float ambient = blackout > 0f ? 0.2f : level;
            grading.saturation.Override(-100f * desaturation);
            RenderSettings.ambientLight = color * (AmbientShare * ambient);
            RenderSettings.fogColor = color * (FogShare * ambient);

            Beat(atmosphere, dread, deltaTime);
            vignette.SetFloat(StrengthId, vignetteStrength);
            vignette.SetFloat(PulseId, Pulse);

            for (int i = 0; i < stems.Length; i++)
            {
                stemGains[i] = HorrorMath.Approach(stemGains[i], StemGain(atmosphere, stemNames[i]), MusicTime, deltaTime);
                stems[i].volume = stemGains[i] * (1f - (DreadDucking * dread));
            }

            dreadLoop.volume = dread;
        }

        private static float StemGain(in HorrorAtmosphere atmosphere, string stem)
        {
            return stem switch
            {
                "Drone" => atmosphere.DroneGain,
                "Pulse" => atmosphere.PulseGain,
                "Strings" => atmosphere.StringsGain,
                "Drums" => atmosphere.DrumsGain,
                _ => 0f,
            };
        }

        private static AudioSource Source(Transform owner, string name, AudioChannel channel)
        {
            GameObject node = new(name);
            node.transform.SetParent(owner, false);
            AudioSource source = node.AddComponent<AudioSource>();
            source.playOnAwake = false;
            GameAudio.Route(source, channel);
            return source;
        }

        private static AudioClip ToClip(string name, float[] samples)
        {
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, ProceduralAudio.Rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void ApplyLights(float flicker, float deltaTime)
        {
            for (int i = 0; i < lights.Length; i++)
            {
                dips[i] -= deltaTime;
                if (dips[i] <= 0f && random.NextDouble() < flicker * DipsPerSecond * deltaTime)
                    dips[i] = HorrorMath.Lerp(ShortestDip, LongestDip, (float)random.NextDouble());

                float dip = dips[i] > 0f ? DipLevel : 1f;
                lights[i].color = color;
                lights[i].intensity = blackout > 0f ? 0f : baseEnergy[i] * power * level * dip;
            }
        }

        private void Beat(in HorrorAtmosphere atmosphere, float dread, float deltaTime)
        {
            sinceBeat += deltaTime;
            beatPhase += deltaTime * atmosphere.Bpm / 60f;
            if (beatPhase >= 1f)
            {
                beatPhase %= 1f;
                sinceBeat = 0f;
                heartbeat.volume = MathF.Max(atmosphere.HeartbeatGain, DreadHeartbeat * dread);
                heartbeat.Play();
            }

            float dub = sinceBeat - HeartbeatSynth.DubDelay;
            Pulse = MathF.Exp(-sinceBeat * PulseDecay) + (dub > 0f ? DubPulse * MathF.Exp(-dub * PulseDecay) : 0f);
        }
    }
}
