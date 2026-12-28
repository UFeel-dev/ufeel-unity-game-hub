namespace GameHub.Maze
{
    public readonly struct MazeMenuChoice
    {
        private MazeMenuChoice(int level, bool hub, bool reset)
        {
            Level = level;
            IsHub = hub;
            IsReset = reset;
        }

        public int Level { get; }

        public bool IsHub { get; }

        public bool IsReset { get; }

        public static MazeMenuChoice Hub => new(-1, true, false);

        public static MazeMenuChoice Reset => new(-1, false, true);

        public static MazeMenuChoice Play(int level) => new(level, false, false);
    }
}
