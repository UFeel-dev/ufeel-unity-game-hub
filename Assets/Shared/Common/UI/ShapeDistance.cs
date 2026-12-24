using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Common
{
    public static class ShapeDistance
    {
        public static float Circle(Vector2 point, float radius) => point.Length() - radius;

        public static float Ring(Vector2 point, float radius, float halfWidth) => MathF.Abs(point.Length() - radius) - halfWidth;

        public static float Segment(Vector2 point, Vector2 from, Vector2 to)
        {
            Vector2 edge = to - from;
            float t = Math.Clamp(Vector2.Dot(point - from, edge) / Vector2.Dot(edge, edge), 0f, 1f);
            return Vector2.Distance(point, from + (edge * t));
        }

        public static float Box(Vector2 point, Vector2 center, Vector2 half, float radius)
        {
            Vector2 offset = Vector2.Abs(point - center) - half + new Vector2(radius);
            return Vector2.Max(offset, Vector2.Zero).Length() + MathF.Min(MathF.Max(offset.X, offset.Y), 0f) - radius;
        }

        /// <summary>Gets the distance to the outline, negative inside.</summary>
        public static float Polygon(Vector2 point, IReadOnlyList<Vector2> vertices)
        {
            float distance = float.MaxValue;
            bool inside = false;
            Vector2 previous = vertices[^1];
            foreach (Vector2 vertex in vertices)
            {
                distance = MathF.Min(distance, Segment(point, vertex, previous));
                Vector2 edge = previous - vertex;
                Vector2 offset = point - vertex;
                bool above = point.Y >= vertex.Y;
                bool below = point.Y < previous.Y;
                bool left = edge.X * offset.Y > edge.Y * offset.X;
                if (above == below && below == left)
                    inside = !inside;
                previous = vertex;
            }

            return inside ? -distance : distance;
        }
    }
}
