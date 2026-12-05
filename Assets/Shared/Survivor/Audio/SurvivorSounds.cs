using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorSounds
    {
        public const int PositionalVoices = 24;
        public const int FlatVoices = 16;

        private const float SlowMotionPitch = 0.75f;
        private const float PickupChainWindow = 0.6f;
        private const int PickupChainSteps = 24;

        private static readonly SurvivorSound[] All = (SurvivorSound[])Enum.GetValues(typeof(SurvivorSound));

        private readonly SurvivorWorld world;
        private readonly SurvivorRandom random = new();
        private readonly CueState?[] cues = new CueState?[All.Length];
        private readonly Voice[] voices = new Voice[PositionalVoices + FlatVoices];
        private float lastPickupTime = float.NegativeInfinity;
        private int pickupChain;

        public SurvivorSounds(SurvivorWorld world, ISurvivorAudio output, IEnumerable<SurvivorCue> library)
        {
            this.world = world;
            Output = output;
            for (int i = 0; i < voices.Length; i++)
                voices[i] = new Voice(i);

            foreach (SurvivorCue cue in library)
            {
                if (!Enum.TryParse(cue.Id, out SurvivorSound sound) || cue.Variants.Count == 0)
                {
                    HubServices.Log.Failure($"Survivor cue '{cue.Id}' has no matching sound or no variant.");
                    continue;
                }

                cues[(int)sound] = new CueState(cue);
            }
        }

        public static IReadOnlyList<SurvivorSound> AllSounds => All;

        public ISurvivorAudio Output { get; }

        public void Play(SurvivorSound sound, float volume = 1f, float pitch = 1f)
        {
            Play(sound, null, volume, pitch);
        }

        public void PlayAt(SurvivorSound sound, Vector2 position, float volume = 1f, float pitch = 1f)
        {
            Play(sound, position, volume, pitch);
        }

        public void Pickup()
        {
            float now = HubServices.Clock.UnscaledTime;
            pickupChain = now - lastPickupTime < PickupChainWindow ? Math.Min(pickupChain + 1, PickupChainSteps) : 0;
            lastPickupTime = now;
            Play(SurvivorSound.Pickup, 1f, MathF.Pow(2f, pickupChain / 24f));
        }

        public void Denied()
        {
            Play(SurvivorSound.Denied);
        }

        public void StopAll()
        {
            Output.StopAll();
        }

        private void Play(SurvivorSound sound, Vector2? position, float volume, float pitch)
        {
            CueState? cue = cues[(int)sound];
            if (cue == null || volume <= 0f)
                return;

            SurvivorCue settings = cue.Settings;
            ulong frame = world.Frame;
            float now = HubServices.Clock.UnscaledTime;
            if (cue.LastFrame == frame || now - cue.LastTime < settings.MinInterval)
                return;

            bool spatial = settings.Positional && position.HasValue;
            Voice? voice = Pick(spatial ? 0 : PositionalVoices, spatial ? PositionalVoices : FlatVoices, (int)sound, settings);
            if (voice == null)
                return;

            cue.LastFrame = frame;
            cue.LastTime = now;
            float timePitch = settings.FollowTimeScale
                ? SurvivorMath.Lerp(SlowMotionPitch, 1f, Math.Clamp(HubServices.Clock.TimeScale, 0f, 1f))
                : 1f;
            voice.Cue = (int)sound;
            voice.Priority = settings.Priority;
            voice.Started = now;
            Output.Play(
                voice.Index,
                cue.NextVariant(random),
                settings.VolumeDb + SurvivorAudioLevels.Decibels(volume),
                Math.Max(0.01f, random.Range(settings.PitchMin, settings.PitchMax) * pitch * timePitch),
                settings.Bus,
                spatial ? position : null);
        }

        private Voice? Pick(int start, int count, int cueIndex, SurvivorCue settings)
        {
            int sameCount = 0;
            Voice? oldestSame = null;
            Voice? free = null;
            Voice? steal = null;
            for (int i = start; i < start + count; i++)
            {
                Voice voice = voices[i];
                if (!Output.IsPlaying(voice.Index))
                {
                    free ??= voice;
                    continue;
                }

                if (voice.Cue == cueIndex)
                {
                    sameCount++;
                    if (oldestSame == null || voice.Started < oldestSame.Started)
                        oldestSame = voice;
                }

                if (voice.Priority <= settings.Priority &&
                    (steal == null || voice.Priority < steal.Priority ||
                     (voice.Priority == steal.Priority && voice.Started < steal.Started)))
                {
                    steal = voice;
                }
            }

            if (sameCount >= settings.MaxVoices)
                return oldestSame;

            return free ?? steal;
        }

        private sealed class CueState
        {
            private int lastVariant = -1;

            public CueState(SurvivorCue settings)
            {
                Settings = settings;
            }

            public SurvivorCue Settings { get; }

            public ulong LastFrame { get; set; } = ulong.MaxValue;

            public float LastTime { get; set; } = float.NegativeInfinity;

            public string NextVariant(SurvivorRandom random)
            {
                int count = Settings.Variants.Count;
                int variant = count == 1 ? 0 : random.Range(0, count - 2);
                if (count > 1 && variant >= lastVariant && lastVariant >= 0)
                    variant++;

                lastVariant = variant;
                return Settings.Variants[variant];
            }
        }

        private sealed class Voice
        {
            public Voice(int index)
            {
                Index = index;
            }

            public int Index { get; }

            public int Cue { get; set; } = -1;

            public int Priority { get; set; }

            public float Started { get; set; }
        }
    }
}
