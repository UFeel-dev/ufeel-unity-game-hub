namespace GameHub.RhythmGame
{
    public readonly struct RhythmSongRow
    {
        public RhythmSongRow(string title, string artist, float length, SongRecord record)
        {
            Title = title;
            Artist = artist;
            Length = length;
            Record = record;
        }

        public string Title { get; }

        public string Artist { get; }

        public float Length { get; }

        public SongRecord Record { get; }

        public static string Clock(float seconds)
        {
            int total = (int)seconds;
            return $"{total / 60}:{total % 60:00}";
        }
    }
}
