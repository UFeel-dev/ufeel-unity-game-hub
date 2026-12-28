using GameHub.Common;

namespace GameHub.Maze
{
    public readonly struct MazeEmotionChip
    {
        public MazeEmotionChip(string name, Rgba color, bool isNew)
        {
            Name = name;
            Color = color;
            IsNew = isNew;
        }

        public string Name { get; }

        public Rgba Color { get; }

        public bool IsNew { get; }
    }
}
