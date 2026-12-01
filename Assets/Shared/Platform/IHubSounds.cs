using GameHub.Common;

namespace GameHub.Platform
{
    public interface IHubSounds
    {
        void Play(SoundCue cue);

        void SetVolumes(float master, float music, float effects);
    }
}
