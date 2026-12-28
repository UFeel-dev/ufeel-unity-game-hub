using System.Collections.Generic;
using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class PreviewPlayer : IPreviewAudio
    {
        private readonly AudioSource source;
        private readonly IReadOnlyDictionary<SongInfo, AudioClip> clips;

        public PreviewPlayer(AudioSource source, IReadOnlyDictionary<SongInfo, AudioClip> clips)
        {
            this.source = source;
            this.clips = clips;
        }

        public bool IsPlaying => source.isPlaying;

        public double Position => source.time;

        public bool TryPlay(SongInfo song, float position)
        {
            AudioClip clip = clips[song];
            if (clip.loadState == AudioDataLoadState.Unloaded)
                clip.LoadAudioData();
            if (clip.loadState != AudioDataLoadState.Loaded)
                return false;

            source.clip = clip;
            source.time = position;
            source.Play();
            return true;
        }

        public void SetVolume(float volume) => source.volume = volume;

        public void Silence() => source.Stop();
    }
}
