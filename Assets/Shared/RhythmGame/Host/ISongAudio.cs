namespace GameHub.RhythmGame
{
    public interface ISongAudio
    {
        /// <summary>Gets the seconds of the clock the audio is scheduled on. It never goes back.</summary>
        double Now { get; }

        /// <summary>Gets the seconds into the song being heard, or null when nothing plays.</summary>
        double? Position { get; }

        void Load(SongInfo song);

        void PlayAt(double time, double position);

        void SetPitch(float pitch);

        void SetVolume(float volume);

        void Silence();

        void Tick();
    }
}
