using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorLineShape : SurvivorShape
    {
        private readonly Vector2[] points;

        public SurvivorLineShape(Vector2[] points, Rgba color, float width, bool closed)
        {
            this.points = points;
            Color = color;
            Width = width;
            Closed = closed;
        }

        public Rgba Color { get; set; }

        public float Width { get; set; }

        public bool Closed { get; }

        public override SurvivorShape Clone() => new SurvivorLineShape(points, Color, Width, Closed);

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner)
        {
            if (!Closed)
            {
                canvas.Polyline(points, Color, Width);
                return;
            }

            Span<Vector2> closed = stackalloc Vector2[points.Length + 1];
            points.CopyTo(closed);
            closed[points.Length] = points[0];
            canvas.Polyline(closed, Color, Width);
        }
    }
}
