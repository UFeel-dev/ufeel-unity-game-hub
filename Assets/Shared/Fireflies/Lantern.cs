using System.Numerics;

namespace GameHub.Fireflies
{
    public sealed class Lantern
    {
        public Lantern(FireflyKind kind, Vector2 position)
        {
            Kind = kind;
            Position = position;
        }

        public FireflyKind Kind { get; }

        public Vector2 Position { get; set; }

        public int Fireflies { get; set; }

        public float Light { get; set; } = 1f;

        public bool IsDark => Light <= 0f;
    }
}
