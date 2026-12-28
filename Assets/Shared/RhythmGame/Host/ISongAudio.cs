namespace GameHub.RhythmGame
{
    public interface ISongAudio
    {
        double Now { get; }

        double? Position { get; }

        void Load(SongInfo song);

        void PlayAt(double time, double position);

        void SetPitch(float pitch);

        void SetVolume(float volume);

        void Silence();

        void Tick();
    }
}
