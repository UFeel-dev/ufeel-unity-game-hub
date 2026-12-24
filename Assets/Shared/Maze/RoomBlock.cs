using System;
using System.Numerics;

namespace GameHub.Maze
{
    public readonly struct RoomBlock
    {
        public RoomBlock(Vector2 center, Vector2 along, float length, float depth, bool isColumn)
        {
            Center = center;
            Angle = MathF.Atan2(along.Y, along.X);
            Length = length;
            Depth = depth;
            IsColumn = isColumn;
        }

        public Vector2 Center { get; }

        /// <summary>Gets the radians from the X axis towards the Y axis.</summary>
        public float Angle { get; }

        public float Length { get; }

        public float Depth { get; }

        public bool IsColumn { get; }
    }
}
