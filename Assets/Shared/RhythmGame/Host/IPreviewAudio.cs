namespace GameHub.RhythmGame
{
    public interface IPreviewAudio
    {
        bool IsPlaying { get; }

        double Position { get; }

        /// <returns>Whether it plays. A song that is still loading does not.</returns>
        bool TryPlay(SongInfo song, float position);

        void SetVolume(float volume);

        void Silence();
    }
}
