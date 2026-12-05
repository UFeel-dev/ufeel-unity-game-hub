using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public abstract class SurvivorHitShape
    {
        public abstract float Reach { get; }

        public abstract bool Overlaps(Vector2 localPoint, float radius);
    }

    public sealed class SurvivorCircleHitShape : SurvivorHitShape
    {
        public SurvivorCircleHitShape(float radius, Vector2 offset = default)
        {
            Radius = radius;
            Offset = offset;
        }

        public float Radius { get; }

        public Vector2 Offset { get; }

        public override float Reach => Radius + Offset.Length();

        public override bool Overlaps(Vector2 localPoint, float radius)
        {
            float reach = Radius + radius;
            return localPoint.DistanceSquaredTo(Offset) < reach * reach;
        }
    }

    public sealed class SurvivorRectHitShape : SurvivorHitShape
    {
        public SurvivorRectHitShape(Vector2 size, Vector2 offset = default, float rotation = 0f)
        {
            Size = size;
            Offset = offset;
            Rotation = rotation;
        }

        public Vector2 Size { get; }

        public Vector2 Offset { get; }

        public float Rotation { get; }

        public override float Reach => (Size / 2f).Length() + Offset.Length();

        public override bool Overlaps(Vector2 localPoint, float radius)
        {
            Vector2 point = (localPoint - Offset).Rotated(-Rotation);
            Vector2 half = Size / 2f;
            Vector2 closest = Vector2.Clamp(point, -half, half);
            return point.DistanceSquaredTo(closest) < radius * radius;
        }
    }

    public sealed class SurvivorPolygonHitShape : SurvivorHitShape
    {
        private readonly float reach;

        public SurvivorPolygonHitShape(Vector2[] points)
        {
            Points = points;
            foreach (Vector2 point in points)
                reach = Math.Max(reach, point.Length());
        }

        public Vector2[] Points { get; }

        public override float Reach => reach;

        public override bool Overlaps(Vector2 localPoint, float radius)
        {
            bool inside = false;
            float radiusSquared = radius * radius;
            for (int i = 0, j = Points.Length - 1; i < Points.Length; j = i++)
            {
                Vector2 a = Points[i];
                Vector2 b = Points[j];
                if ((a.Y > localPoint.Y) != (b.Y > localPoint.Y) && localPoint.X < ((b.X - a.X) * (localPoint.Y - a.Y) / (b.Y - a.Y)) + a.X)
                    inside = !inside;

                if (SurvivorMath.ClosestPointOnSegment(localPoint, a, b).DistanceSquaredTo(localPoint) < radiusSquared)
                    return true;
            }

            return inside;
        }
    }
}
