using System.Numerics;

namespace GameHub.Survivor
{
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
}
