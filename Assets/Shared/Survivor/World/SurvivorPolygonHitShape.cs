using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorPolygonHitShape : SurvivorHitShape
    {
        private readonly Vector2[] points;

        public SurvivorPolygonHitShape(Vector2[] points)
        {
            this.points = points;
            foreach (Vector2 point in points)
                Reach = Math.Max(Reach, point.Length());
        }

        public override float Reach { get; }

        public override bool Overlaps(Vector2 localPoint, float radius)
        {
            bool inside = false;
            float radiusSquared = radius * radius;
            for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[j];
                if ((a.Y > localPoint.Y) != (b.Y > localPoint.Y) && localPoint.X < ((b.X - a.X) * (localPoint.Y - a.Y) / (b.Y - a.Y)) + a.X)
                    inside = !inside;

                if (SurvivorMath.ClosestPointOnSegment(localPoint, a, b).DistanceSquaredTo(localPoint) < radiusSquared)
                    return true;
            }

            return inside;
        }
    }
}
