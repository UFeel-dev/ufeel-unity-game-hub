using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Maze
{
    public static class RoomGeometry
    {
        public const float CellHalf = 10f;
        public const float WallHalf = 9.5f;
        public const float NarrowHalf = 6f;
        public const float DoorDistance = 9f;
        public const float Spacing = CellHalf * 2f;

        private const int CircleSegments = 32;

        public static List<Vector2> Outline(RoomLayout layout)
        {
            switch (layout.Shape)
            {
                case RoomShape.Rectangle:
                    bool alongY = layout.Orientation is Direction.North or Direction.South;
                    return Box(alongY ? NarrowHalf : WallHalf, alongY ? WallHalf : NarrowHalf);
                case RoomShape.Circle:
                    List<Vector2> circle = new(CircleSegments);
                    for (int i = 0; i < CircleSegments; i++)
                    {
                        float angle = i * 2f * MathF.PI / CircleSegments;
                        circle.Add(new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * WallHalf);
                    }

                    return circle;
                case RoomShape.Triangle:
                    return new List<Vector2>
                    {
                        Rotate(new Vector2(-WallHalf, -WallHalf), layout.Orientation),
                        Rotate(new Vector2(WallHalf, -WallHalf), layout.Orientation),
                        Rotate(new Vector2(0f, WallHalf), layout.Orientation),
                    };
                default:
                    return Box(WallHalf, WallHalf);
            }
        }

        public static Vector2 Forward(Direction direction)
        {
            MazeRoom offset = default(MazeRoom).Next(direction);
            return new Vector2(offset.X, offset.Y);
        }

        public static Vector2 Lateral(Direction direction)
        {
            Vector2 forward = Forward(direction);
            return new Vector2(-forward.Y, forward.X);
        }

        public static float DistanceToOutline(IReadOnlyList<Vector2> outline, Vector2 origin, Vector2 forward)
        {
            float best = CellHalf;
            for (int i = 0; i < outline.Count; i++)
            {
                Vector2 a = outline[i];
                Vector2 edge = outline[(i + 1) % outline.Count] - a;
                float denominator = Cross(forward, edge);
                if (MathF.Abs(denominator) < 1e-5f)
                    continue;

                Vector2 toA = a - origin;
                float t = Cross(toA, edge) / denominator;
                float u = Cross(toA, forward) / denominator;
                if (t > 0f && u >= 0f && u <= 1f)
                    best = MathF.Min(best, t);
            }

            return best;
        }

        public static void CutDoorway(List<(Vector2 A, Vector2 B)> segments, Direction direction, float halfWidth)
        {
            Vector2 forward = Forward(direction);
            Vector2 lateral = Lateral(direction);
            for (int i = segments.Count - 1; i >= 0; i--)
            {
                (Vector2 a, Vector2 b) = segments[i];
                float la = Vector2.Dot(a, lateral);
                float lb = Vector2.Dot(b, lateral);
                if (MathF.Abs(la - lb) < 1e-5f)
                {
                    if (MathF.Abs(la) < halfWidth && Vector2.Dot((a + b) / 2f, forward) > 0f)
                        segments.RemoveAt(i);
                    continue;
                }

                float t1 = Math.Clamp((-halfWidth - la) / (lb - la), 0f, 1f);
                float t2 = Math.Clamp((halfWidth - la) / (lb - la), 0f, 1f);
                if (t1 > t2)
                    (t1, t2) = (t2, t1);
                if (t2 - t1 <= 0f || Vector2.Dot(Vector2.Lerp(a, b, (t1 + t2) / 2f), forward) <= 0f)
                    continue;

                segments.RemoveAt(i);
                if (t1 > 0f)
                    segments.Add((a, Vector2.Lerp(a, b, t1)));
                if (t2 < 1f)
                    segments.Add((Vector2.Lerp(a, b, t2), b));
            }
        }

        private static List<Vector2> Box(float halfX, float halfY)
        {
            return new List<Vector2>
            {
                new(-halfX, -halfY),
                new(halfX, -halfY),
                new(halfX, halfY),
                new(-halfX, halfY),
            };
        }

        private static Vector2 Rotate(Vector2 point, Direction direction) => direction switch
        {
            Direction.East => new Vector2(point.Y, -point.X),
            Direction.South => -point,
            Direction.West => new Vector2(-point.Y, point.X),
            _ => point,
        };

        private static float Cross(Vector2 a, Vector2 b) => (a.X * b.Y) - (a.Y * b.X);
    }
}
