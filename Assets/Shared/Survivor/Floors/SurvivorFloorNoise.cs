using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public readonly struct SurvivorFloorNoise
    {
        private readonly int seed;
        private readonly float inverse;

        public SurvivorFloorNoise(int seed, float scale)
        {
            this.seed = seed;
            inverse = 1f / scale;
        }

        public float At(Vector2 point)
        {
            float x = point.X * inverse;
            float y = point.Y * inverse;
            int x0 = (int)MathF.Floor(x);
            int y0 = (int)MathF.Floor(y);
            float fx = x - x0;
            float fy = y - y0;
            float sx = fx * fx * (3f - (2f * fx));
            float sy = fy * fy * (3f - (2f * fy));
            float a = SurvivorMath.Lerp(SurvivorFloorRandom.Unit(x0, y0, seed), SurvivorFloorRandom.Unit(x0 + 1, y0, seed), sx);
            float b = SurvivorMath.Lerp(SurvivorFloorRandom.Unit(x0, y0 + 1, seed), SurvivorFloorRandom.Unit(x0 + 1, y0 + 1, seed), sx);
            return SurvivorMath.Lerp(a, b, sy);
        }
    }
}
