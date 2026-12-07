using System.Numerics;

namespace GameHub.Survivor
{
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
}
