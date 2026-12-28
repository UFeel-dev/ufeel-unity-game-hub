namespace GameHub.Maze
{
    public readonly struct MazeRouteCell
    {
        public MazeRouteCell(int x, int y, int stop, int segment)
        {
            X = x;
            Y = y;
            Stop = stop;
            Segment = segment;
        }

        public int X { get; }

        public int Y { get; }

        public int Stop { get; }

        public int Segment { get; }

        public bool IsStop => Stop >= 0;
    }
}
