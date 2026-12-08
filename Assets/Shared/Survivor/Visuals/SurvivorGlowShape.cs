using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorGlowShape : SurvivorShape
    {
        public const float TextureRadius = 64f;

        public SurvivorGlowShape(bool additive)
        {
            Additive = additive;
        }

        public bool Additive { get; }

        public override SurvivorShape Clone() => this;

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner) => canvas.Glow(Vector2.Zero, TextureRadius, Rgba.White, Additive);
    }
}
