namespace GameHub.RhythmGame
{
    public interface ISongSamples
    {
        int SampleRate { get; }

        int Channels { get; }

        int Frames { get; }

        bool IsLoaded { get; }

        string? Problem { get; }

        void Read(float[] buffer, int firstFrame, int frames);
    }
}
