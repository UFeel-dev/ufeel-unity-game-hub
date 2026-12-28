using System.Numerics;
using GameHub.Common;

namespace GameHub.Maze
{
    public readonly struct MazeDoorView
    {
        public MazeDoorView(Vector2 viewport, bool onScreen, float angle, string name, Rgba color, float progress)
        {
            Viewport = viewport;
            OnScreen = onScreen;
            Angle = angle;
            Name = name;
            Color = color;
            Progress = progress;
        }

        public Vector2 Viewport { get; }

        public bool OnScreen { get; }

        public float Angle { get; }

        public string Name { get; }

        public Rgba Color { get; }

        public float Progress { get; }
    }
}
