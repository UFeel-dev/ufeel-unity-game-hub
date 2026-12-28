using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Maze
{
    public static class RoomWalls
    {
        public const float Thickness = 0.5f;

        private const float DoorHalfWidth = 2f;
        private const float OpeningMargin = 0.2f;
        private const float CorridorOverlap = 0.3f;
        private const float MinLength = 0.05f;
        private const float CornerColumn = 0.8f;
        private const float JambColumn = 0.6f;
        private const float JambLead = 0.08f;
        private const float JambInset = 0.05f;
        private const float JambOffset = DoorHalfWidth + (JambColumn / 2f) + JambInset;

        public static List<RoomBlock> Build(RoomLayout layout, IReadOnlyList<Direction> doorways)
        {
            List<RoomBlock> blocks = new();
            List<Vector2> outline = RoomGeometry.Outline(layout);
            List<(Vector2 A, Vector2 B)> segments = new(outline.Count);
            for (int i = 0; i < outline.Count; i++)
            {
                Vector2 a = outline[i];
                Vector2 b = outline[(i + 1) % outline.Count];
                Vector2 extension = Vector2.Normalize(b - a) * (Thickness / 2f);
                segments.Add((a - extension, b + extension));
                if (layout.Shape != RoomShape.Circle)
                    blocks.Add(new RoomBlock(a, b - a, CornerColumn, CornerColumn, true));
            }

            foreach (Direction direction in doorways)
                RoomGeometry.CutDoorway(segments, direction, DoorHalfWidth + OpeningMargin);
            foreach ((Vector2 a, Vector2 b) in segments)
                AddWall(blocks, a, b);

            foreach (Direction direction in doorways)
            {
                Vector2 forward = RoomGeometry.Forward(direction);
                Vector2 side = RoomGeometry.Lateral(direction);
                foreach (float sign in new[] { 1f, -1f })
                {
                    Vector2 lane = side * (sign * (DoorHalfWidth + (Thickness / 2f)));
                    float start = RoomGeometry.DistanceToOutline(outline, lane, forward) - CorridorOverlap;
                    AddWall(blocks, lane + (forward * start), lane + (forward * RoomGeometry.CellHalf));

                    Vector2 jamb = side * (sign * JambOffset);
                    float jambDistance = start - JambLead + (JambColumn / 2f);
                    blocks.Add(new RoomBlock(jamb + (forward * jambDistance), forward, JambColumn, JambColumn, true));
                }
            }

            return blocks;
        }

        private static void AddWall(List<RoomBlock> blocks, Vector2 a, Vector2 b)
        {
            Vector2 along = b - a;
            float length = along.Length();
            if (length >= MinLength)
                blocks.Add(new RoomBlock((a + b) / 2f, along, length, Thickness, false));
        }
    }
}
