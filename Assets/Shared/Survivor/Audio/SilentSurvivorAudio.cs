using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SilentSurvivorAudio : ISurvivorAudio
    {
        public static readonly SilentSurvivorAudio Instance = new();

        public bool IsPlaying(int voice) => false;

        public void Play(int voice, string clip, float volumeDb, float pitch, SurvivorCueBus bus, Vector2? position)
        {
        }

        public void StopAll()
        {
        }

        public void PlayMusic(string song)
        {
        }

        public void StopMusic()
        {
        }

        public void SetMusicLayer(int layer, float volumeDb)
        {
        }

        public void SetMusicCutoff(float hertz)
        {
        }
    }
}
