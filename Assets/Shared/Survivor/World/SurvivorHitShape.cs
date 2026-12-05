using System.Numerics;

namespace GameHub.Survivor
{
    public abstract class SurvivorHitShape
    {
        public abstract float Reach { get; }

        public abstract bool Overlaps(Vector2 localPoint, float radius);
    }
}
