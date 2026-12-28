using System.Numerics;

namespace GameHub.Fireflies
{
    public sealed class Firefly
    {
        public Firefly(FireflyKind kind, Vector2 position, float phase)
        {
            Kind = kind;
            Position = position;
            Phase = phase;
        }

        public FireflyKind Kind { get; }

        public float Phase { get; }

        public Vector2 Position { get; set; }

        public Vector2 Velocity { get; set; }

        public int? HandId { get; set; }

        public float Age { get; set; }
    }
}
