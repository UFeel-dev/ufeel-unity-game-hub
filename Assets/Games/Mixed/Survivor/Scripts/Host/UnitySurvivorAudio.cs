using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;
using NumericsVector2 = System.Numerics.Vector2;

namespace GameHub.Survivor
{
    public sealed class UnitySurvivorAudio : MonoBehaviour, ISurvivorAudio
    {
        private const string CueFolder = "SurvivorAudio/Cues/";
        private const string MusicFolder = "SurvivorAudio/Music/";
        private const float MaxDistance = 1600f;
        private const float OpenCutoff = 20000f;
        private const double MusicStartDelay = 0.05;

        private readonly AudioSource[] positional = new AudioSource[SurvivorSounds.PositionalVoices];
        private readonly AudioSource[] flat = new AudioSource[SurvivorSounds.FlatVoices];
        private readonly AudioSource[] music = new AudioSource[SurvivorMusic.Layers.Length];
        private readonly AudioLowPassFilter[] muffles = new AudioLowPassFilter[SurvivorMusic.Layers.Length];
        private readonly Dictionary<string, AudioClip?> clips = new();
        private string song = string.Empty;

        public NumericsVector2 Listener { get; set; }

        public float ViewWidth { get; set; } = 1920f;

        public bool IsPlaying(int voice)
        {
            return voice < positional.Length ? positional[voice].isPlaying : flat[voice - positional.Length].isPlaying;
        }

        public void Play(int voice, string clip, float volumeDb, float pitch, SurvivorCueBus bus, NumericsVector2? position)
        {
            AudioClip? sound = Clip(clip);
            if (sound == null)
                return;

            AudioSource source = voice < positional.Length ? positional[voice] : flat[voice - positional.Length];
            float volume = Linear(volumeDb);
            source.panStereo = 0f;
            if (voice < positional.Length)
            {
                NumericsVector2 offset = (position ?? Listener) - Listener;
                float distance = offset.Length();
                if (distance >= MaxDistance)
                    return;

                volume *= 1f - (distance / MaxDistance);
                source.panStereo = Mathf.Clamp(2f * offset.X / Mathf.Max(1f, ViewWidth), -1f, 1f);
            }

            source.clip = sound;
            source.volume = volume;
            source.pitch = pitch;
            source.Play();
        }

        public void StopAll()
        {
            foreach (AudioSource source in positional)
                source.Stop();

            foreach (AudioSource source in flat)
                source.Stop();
        }

        public void PlayMusic(string name)
        {
            if (name != song)
            {
                for (int i = 0; i < music.Length; i++)
                    music[i].clip = Load(MusicFolder + name + SurvivorMusic.Layers[i].Stem);

                song = name;
            }

            SceneMusic.Muted = true;
            double start = AudioSettings.dspTime + MusicStartDelay;
            foreach (AudioSource source in music)
            {
                if (source.clip != null)
                    source.PlayScheduled(start);
            }
        }

        public void StopMusic()
        {
            SceneMusic.Muted = false;
            foreach (AudioSource source in music)
                source.Stop();
        }

        public void SetMusicLayer(int layer, float volumeDb)
        {
            music[layer].volume = Linear(volumeDb);
        }

        public void SetMusicCutoff(float hertz)
        {
            foreach (AudioLowPassFilter muffle in muffles)
                muffle.cutoffFrequency = hertz;
        }

        private static float Linear(float decibels) => decibels <= -80f ? 0f : Mathf.Pow(10f, decibels / 20f);

        private static AudioClip? Load(string path)
        {
            AudioClip? clip = Resources.Load<AudioClip>(path);
            if (clip == null)
                Debug.LogWarning($"Survivor sound {path} is missing.");

            return clip;
        }

        private void Awake()
        {
            for (int i = 0; i < positional.Length; i++)
                positional[i] = Source($"Positional{i}", AudioChannel.Effects);

            for (int i = 0; i < flat.Length; i++)
                flat[i] = Source($"Flat{i}", AudioChannel.Effects);

            for (int i = 0; i < music.Length; i++)
            {
                music[i] = Source(SurvivorMusic.Layers[i].Stem, AudioChannel.Music);
                music[i].loop = true;
                music[i].volume = 0f;
                muffles[i] = music[i].gameObject.AddComponent<AudioLowPassFilter>();
                muffles[i].cutoffFrequency = OpenCutoff;
            }
        }

        private void OnDestroy()
        {
            StopAll();
            StopMusic();
        }

        private AudioClip? Clip(string name)
        {
            if (!clips.TryGetValue(name, out AudioClip? clip))
            {
                clip = Load(CueFolder + name);
                clips[name] = clip;
            }

            return clip;
        }

        private AudioSource Source(string name, AudioChannel channel)
        {
            GameObject holder = new(name);
            holder.transform.SetParent(transform, false);
            AudioSource source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            GameAudio.Route(source, channel);
            return source;
        }
    }
}
