using System.Numerics;

namespace GameHub.Fireflies
{
    public sealed class Moth
    {
        public Moth(Lantern target, Vector2 position)
        {
            Target = target;
            Position = position;
        }

        public Lantern Target { get; }

        public Vector2 Position { get; set; }

        public Vector2 Velocity { get; set; }

        public bool IsSettled { get; set; }

        public bool IsChased { get; set; }

        public float Age { get; set; }

        public float TouchTime { get; set; }
    }
}
