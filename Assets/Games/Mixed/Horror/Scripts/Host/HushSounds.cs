using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Horror
{
    public sealed class HushSounds
    {
        public const string CueFolder = "HorrorAudio/Cues/";
        public const string MusicFolder = "HorrorAudio/Music/";

        private const float SpatialNear = 4f;
        private const float SpatialFar = 40f;

        private readonly Dictionary<string, AudioClip> cues = new();
        private readonly AudioSource flat;
        private readonly AudioSource spatial;

        public HushSounds(Transform owner)
        {
            foreach ((string name, _) in HorrorSynth.Sounds.Concat(HorrorSynth.Loops))
            {
                if (Resources.Load<AudioClip>(CueFolder + name) is AudioClip clip)
                    cues[name] = clip;
            }

            GameObject flatNode = new("Sounds");
            flatNode.transform.SetParent(owner, false);
            flat = flatNode.AddComponent<AudioSource>();
            flat.playOnAwake = false;
            GameAudio.Route(flat, AudioChannel.Effects);

            GameObject spatialNode = new("SpatialSounds");
            spatialNode.transform.SetParent(owner, false);
            spatial = Spatial(spatialNode, SpatialNear, SpatialFar);
        }

        public static AudioSource Spatial(GameObject node, float near, float far)
        {
            AudioSource source = node.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.minDistance = near;
            source.maxDistance = far;
            GameAudio.Route(source, AudioChannel.Effects);
            return source;
        }

        public AudioClip? Get(string name) => cues.GetValueOrDefault(name);

        public void Play(string name, float volume = 1f)
        {
            if (Get(name) is AudioClip clip)
                flat.PlayOneShot(clip, volume);
        }

        public void PlayAt(string name, Vector3 position, float volume = 1f)
        {
            if (Get(name) is not AudioClip clip)
                return;

            spatial.transform.position = position;
            spatial.PlayOneShot(clip, volume);
        }
    }
}
