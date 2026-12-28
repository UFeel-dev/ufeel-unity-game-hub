using System;
using System.Numerics;

namespace GameHub.Maze
{
    public readonly struct MazeRoom : IEquatable<MazeRoom>
    {
        public MazeRoom(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X { get; }

        public int Y { get; }

        public Vector2 Center => new Vector2(X, Y) * RoomGeometry.Spacing;

        public static bool operator ==(MazeRoom left, MazeRoom right) => left.Equals(right);

        public static bool operator !=(MazeRoom left, MazeRoom right) => !left.Equals(right);

        public MazeRoom Next(Direction direction) => direction switch
        {
            Direction.North => new MazeRoom(X, Y + 1),
            Direction.South => new MazeRoom(X, Y - 1),
            Direction.East => new MazeRoom(X + 1, Y),
            _ => new MazeRoom(X - 1, Y),
        };

        public bool Equals(MazeRoom other) => X == other.X && Y == other.Y;

        public override bool Equals(object? obj) => obj is MazeRoom other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Y);

        public override string ToString() => $"({X}, {Y})";
    }
}
