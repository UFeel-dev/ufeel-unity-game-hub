using System.Numerics;

namespace GameHub.Car
{
    public readonly struct CarPathStroke
    {
        public CarPathStroke(Vector2 from, Vector2 to, float width, float alpha)
        {
            From = from;
            To = to;
            Width = width;
            Alpha = alpha;
        }

        public Vector2 From { get; }

        public Vector2 To { get; }

        public float Width { get; }

        public float Alpha { get; }
    }
}
