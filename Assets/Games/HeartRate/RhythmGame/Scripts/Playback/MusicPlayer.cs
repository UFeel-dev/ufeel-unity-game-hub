using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class MusicPlayer : ISongAudio
    {
        private readonly AudioSource source;
        private readonly IReadOnlyDictionary<SongInfo, AudioClip> clips;
        private readonly DspClock clock = new();

        public MusicPlayer(AudioSource source, IReadOnlyDictionary<SongInfo, AudioClip> clips)
        {
            this.source = source;
            this.clips = clips;
        }

        public double Now => clock.Now;

        public double? Position => source.clip != null && source.isPlaying ? (double)source.timeSamples / source.clip.frequency : null;

        public void Load(SongInfo song) => source.clip = clips[song];

        public void PlayAt(double time, double position)
        {
            source.timeSamples = Math.Min((int)(position * source.clip.frequency), source.clip.samples - 1);
            source.PlayScheduled(time);
        }

        public void SetPitch(float pitch) => source.pitch = pitch;

        public void SetVolume(float volume) => source.volume = volume;

        public void Silence() => source.Stop();

        public void Tick()
        {
        }
    }
}
