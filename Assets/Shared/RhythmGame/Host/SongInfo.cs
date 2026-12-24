namespace GameHub.RhythmGame
{
    public sealed class SongInfo
    {
        public SongInfo(string id, string title, string artist, double length)
        {
            Id = id;
            Title = title;
            Artist = artist;
            Length = length;
        }

        public string Id { get; }

        public string Title { get; }

        public string Artist { get; }

        /// <summary>Gets the seconds of audio, 0 when the song has none.</summary>
        public double Length { get; }

        public float Bpm { get; init; }

        public float FirstBeatOffset { get; init; }

        public float PreviewStart { get; init; }

        public bool HasAudio => Length > 0d;
    }
}
