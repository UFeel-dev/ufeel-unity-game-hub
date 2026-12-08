using System.Numerics;

namespace GameHub.Survivor
{
    public interface ISurvivorAudio
    {
        bool IsPlaying(int voice);

        void Play(int voice, string clip, float volumeDb, float pitch, SurvivorCueBus bus, Vector2? position);

        void StopAll();

        void PlayMusic(string song);

        void StopMusic();

        void SetMusicLayer(int layer, float volumeDb);

        void SetMusicCutoff(float hertz);
    }
}
