using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class SongSamples : ISongSamples
    {
        private readonly AudioClip clip;
        private string? problem;

        public SongSamples(AudioClip clip)
        {
            this.clip = clip;
            if (clip.loadType != AudioClipLoadType.DecompressOnLoad)
                problem = "its clip needs the load type 'Decompress On Load'";
            else if (clip.loadState == AudioDataLoadState.Unloaded)
                clip.LoadAudioData();
        }

        public int SampleRate => clip.frequency;

        public int Channels => clip.channels;

        public int Frames => clip.samples;

        public bool IsLoaded => clip.loadState == AudioDataLoadState.Loaded;

        public string? Problem => clip.loadState == AudioDataLoadState.Failed ? "its audio failed to load" : problem;

        public void Read(float[] buffer, int firstFrame, int frames)
        {
            if (!clip.GetData(buffer, firstFrame))
                problem = "its audio data could not be read";
        }
    }
}
