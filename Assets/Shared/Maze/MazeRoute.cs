using System;
using System.Collections.Generic;

namespace GameHub.Maze
{
    public sealed class MazeRoute
    {
        public const int Columns = 10;
        public const int Rows = 6;

        private static readonly Direction[][] Segments =
        {
            new[] { Direction.East, Direction.East },
            new[] { Direction.North, Direction.North },
            new[] { Direction.East, Direction.East },
            new[] { Direction.South, Direction.East, Direction.East },
            new[] { Direction.North, Direction.North },
            new[] { Direction.East, Direction.East },
            new[] { Direction.North, Direction.North, Direction.East },
        };

        private readonly List<MazeRouteCell> cells = new();
        private readonly int[] stops;

        private MazeRoute(int levelCount)
        {
            if (levelCount < 1 || levelCount > Segments.Length)
                throw new ArgumentOutOfRangeException(nameof(levelCount), $"The route holds 1 to {Segments.Length} levels.");

            LevelCount = levelCount;
            stops = new int[levelCount + 1];
            int x = 0;
            int y = 0;
            cells.Add(new MazeRouteCell(x, y, 0, 0));
            for (int level = 1; level <= levelCount; level++)
            {
                Direction[] steps = Segments[level - 1];
                for (int i = 0; i < steps.Length; i++)
                {
                    (x, y) = Step(x, y, steps[i]);
                    bool stop = i == steps.Length - 1;
                    cells.Add(new MazeRouteCell(x, y, stop ? level : -1, level));
                }

                stops[level] = cells.Count - 1;
            }
        }

        public int LevelCount { get; }

        public int Unlimited => LevelCount;

        public IReadOnlyList<MazeRouteCell> Cells => cells;

        public static MazeRoute Build(int levelCount) => new(levelCount);

        public int CellOf(int stop) => stops[Math.Clamp(stop, 0, LevelCount)];

        public static Direction Heading(MazeRouteCell from, MazeRouteCell to)
        {
            if (to.X > from.X)
                return Direction.East;

            if (to.X < from.X)
                return Direction.West;

            return to.Y > from.Y ? Direction.North : Direction.South;
        }

        private static (int X, int Y) Step(int x, int y, Direction direction) => direction switch
        {
            Direction.East => (x + 1, y),
            Direction.West => (x - 1, y),
            Direction.North => (x, y + 1),
            _ => (x, y - 1),
        };
    }
}
