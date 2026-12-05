using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorRectShape : SurvivorShape
    {
        public SurvivorRectShape(Vector2 size, Rgba color)
        {
            Size = size;
            Color = color;
        }

        public Vector2 Size { get; }

        public Rgba Color { get; set; }

        public override SurvivorShape Clone() => new SurvivorRectShape(Size, Color);

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner) => canvas.Rect(new SurvivorRect(-Size / 2f, Size), Color);
    }
}
