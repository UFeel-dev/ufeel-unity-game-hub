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
        private const float FogDensity = 0.04f;

        private static readonly int StrengthId = Shader.PropertyToID("_Strength");
        private static readonly int PulseId = Shader.PropertyToID("_Pulse");

        private readonly Light[] lights;
        private readonly float[] baseEnergy;
        private readonly Light? lantern;
        private readonly ColorAdjustments grading;
        private readonly Material vignette;
        private readonly AudioSource heartbeat;
        private readonly AudioSource dreadLoop;
        private readonly AudioSource[] stems;
        private readonly AtmosphereMotion motion;

        public AtmosphereRig(Transform owner, IReadOnlyList<Light> lights, Light? lantern, Volume volume, AudioClip? dread)
        {
            this.lights = new Light[lights.Count];
            baseEnergy = new float[lights.Count];
            motion = new AtmosphereMotion(lights.Count, new Random());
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
            for (int i = 0; i < stems.Length; i++)
            {
                string name = HorrorSynth.Stems[i].Name;
                stems[i] = Source(owner, name, AudioChannel.Music);
                stems[i].clip = Resources.Load<AudioClip>(HushSounds.MusicFolder + name);
                stems[i].loop = true;
                stems[i].volume = 0f;
                stems[i].Play();
            }
        }

        public float Pulse => motion.Pulse;

        public void Blackout(float seconds) => motion.Blackout(seconds);

        public void PowerOn() => motion.PowerOn();

        public void Apply(in HorrorAtmosphere atmosphere, float dread, float deltaTime)
        {
            bool beats = motion.Tick(atmosphere, dread, deltaTime);
            Color color = motion.Color.ToColor();
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].color = color;
                lights[i].intensity = baseEnergy[i] * motion.LightLevel(i);
            }

            if (lantern != null)
                lantern.range = motion.LanternRange;

            grading.saturation.Override(-100f * motion.Desaturation);
            RenderSettings.ambientLight = motion.AmbientColor.ToColor();
            RenderSettings.fogColor = motion.FogColor.ToColor();
            vignette.SetFloat(StrengthId, motion.Vignette);
            vignette.SetFloat(PulseId, motion.Pulse);

            if (beats)
            {
                heartbeat.volume = motion.HeartbeatVolume;
                heartbeat.Play();
            }

            for (int i = 0; i < stems.Length; i++)
                stems[i].volume = motion.StemVolume(i);

            dreadLoop.volume = dread;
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
    }
}
