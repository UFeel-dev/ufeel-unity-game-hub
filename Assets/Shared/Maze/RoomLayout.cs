namespace GameHub.Maze
{
    public readonly struct RoomLayout
    {
        public RoomLayout(RoomShape shape, Direction orientation)
        {
            Shape = shape;
            Orientation = orientation;
        }

        public RoomShape Shape { get; }

        public Direction Orientation { get; }
    }
}
