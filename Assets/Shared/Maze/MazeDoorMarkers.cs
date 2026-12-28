using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Maze
{
    public static class MazeDoorMarkers
    {
        public const float BehindAngle = 110f;
        public const float EdgeInset = 44f;
        public const float SideSpacing = 84f;
        public const float BottomSpacing = 200f;
        public const float BottomInset = 70f;

        public static MazeEdge EdgeOf(float angle)
        {
            if (MathF.Abs(angle) >= BehindAngle)
                return MazeEdge.Bottom;

            return angle > 0f ? MazeEdge.Right : MazeEdge.Left;
        }

        public static List<(int Index, MazeEdge Edge, Vector2 Position)> Place(IReadOnlyList<MazeDoorView> doors, Vector2 size)
        {
            List<(int Index, MazeEdge Edge, Vector2 Position)> placed = new();
            foreach (MazeEdge edge in new[] { MazeEdge.Left, MazeEdge.Right, MazeEdge.Bottom })
            {
                List<int> group = new();
                for (int i = 0; i < doors.Count; i++)
                {
                    if (!doors[i].OnScreen && EdgeOf(doors[i].Angle) == edge)
                        group.Add(i);
                }

                group.Sort((a, b) => Order(doors[a].Angle, edge).CompareTo(Order(doors[b].Angle, edge)));
                for (int slot = 0; slot < group.Count; slot++)
                {
                    float offset = slot - ((group.Count - 1) / 2f);
                    Vector2 position = edge switch
                    {
                        MazeEdge.Left => new Vector2(EdgeInset, (size.Y / 2f) + (offset * SideSpacing)),
                        MazeEdge.Right => new Vector2(size.X - EdgeInset, (size.Y / 2f) + (offset * SideSpacing)),
                        _ => new Vector2((size.X / 2f) + (offset * BottomSpacing), size.Y - BottomInset),
                    };
                    placed.Add((group[slot], edge, position));
                }
            }

            return placed;
        }

        private static float Order(float angle, MazeEdge edge) => edge switch
        {
            MazeEdge.Bottom => angle < 0f ? -(180f + angle) : 180f - angle,
            _ => MathF.Abs(angle),
        };
    }
}
