using System;
using System.Numerics;

namespace GameHub.Semaphore
{
    public static class ShipCourse
    {
        public const float Horizon = 0.42f;

        private const float NearScale = 1.2f;
        private const float FarScale = 0.16f;
        private const float PassingScale = 0.9f;
        private const float TurnShare = 0.22f;

        public static Vector2 Rocks(Vector2 size) => new(size.X * 0.13f, size.Y * 0.68f);

        public static (Vector2 Position, float Scale) Sailing(Vector2 size, float approach)
        {
            Vector2 start = new(size.X * 0.4f, (size.Y * Horizon) + 6f);
            Vector2 end = Rocks(size) + new Vector2(210f, 34f);
            return (Vector2.Lerp(start, end, approach), FarScale + ((NearScale - FarScale) * approach));
        }

        public static (Vector2 Position, float Scale, float Heading) Leaving(Vector2 size, float approach, float progress)
        {
            (Vector2 from, float scale) = Sailing(size, approach);
            Vector2 bend = new(size.X * 0.6f, size.Y * 0.76f);
            Vector2 offScreen = new(size.X * 1.12f, size.Y * 0.8f);
            float along = MathF.Pow(progress, 1.3f);
            Vector2 position = Vector2.Lerp(Vector2.Lerp(from, bend, along), Vector2.Lerp(bend, offScreen, along), along);
            float turn = Math.Clamp(progress / TurnShare, 0f, 1f);
            float heading = (2f * turn * turn * (3f - (2f * turn))) - 1f;
            return (position, scale + ((PassingScale - scale) * along), heading);
        }
    }
}
