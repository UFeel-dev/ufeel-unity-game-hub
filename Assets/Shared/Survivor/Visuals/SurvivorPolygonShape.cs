using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorPolygonShape : SurvivorShape
    {
        private readonly Vector2[] points;

        public SurvivorPolygonShape(Vector2[] points, Rgba color)
        {
            this.points = points;
            Color = color;
        }

        public Rgba Color { get; set; }

        public IReadOnlyList<Vector2> Points => points;

        public override SurvivorShape Clone() => new SurvivorPolygonShape(points, Color);

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner) => canvas.Polygon(points, Color);
    }
}
