using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public enum SurvivorTerrain
    {
        Grove,
        Crypt,
        Ember,
        Rift,
    }

    public enum SurvivorFloorLayer
    {
        Base,
        Surface,
        Structure,
        Detail,
        Shade,
    }

    public delegate void SurvivorFloorScatter(Vector2 point, ref SurvivorFloorRandom random);

    public abstract class SurvivorFloor
    {
        public const int LayerCount = 5;

        protected const float Extent = SurvivorArena.WorldExtent;

        protected SurvivorFloor(int seed)
        {
            Seed = seed;
        }

        public int Seed { get; }

        public virtual float Reach => 420f;

        public static SurvivorFloor Create(SurvivorTerrain terrain, int seed) => terrain switch
        {
            SurvivorTerrain.Crypt => new SurvivorCryptFloor(seed),
            SurvivorTerrain.Ember => new SurvivorEmberFloor(seed),
            SurvivorTerrain.Rift => new SurvivorRiftFloor(seed),
            _ => new SurvivorGroveFloor(seed),
        };

        public abstract void Paint(SurvivorFloorPainter painter, SurvivorRect chunk, SurvivorFloorLayer layer);

        public abstract void PaintSanctuary(SurvivorFloorPainter painter);

        protected static bool InArena(Vector2 point, float margin) => MathF.Abs(point.X) < Extent - margin && MathF.Abs(point.Y) < Extent - margin;

        protected static bool NearSanctuary(Vector2 point, float margin) => point.Length() < SurvivorArenaSanctuary.Radius + margin;

        protected SurvivorFloorNoise Noise(int salt, float scale) => new((Seed * 977) + salt, scale);

        protected SurvivorFloorRandom Random(int salt) => new(Seed, salt, 0x5EED);

        protected void Scatter(SurvivorRect chunk, float step, float jitter, int salt, SurvivorFloorScatter action)
        {
            int left = (int)MathF.Ceiling(chunk.Position.X / step);
            int right = (int)MathF.Ceiling(chunk.End.X / step);
            int top = (int)MathF.Ceiling(chunk.Position.Y / step);
            int bottom = (int)MathF.Ceiling(chunk.End.Y / step);
            for (int y = top; y < bottom; y++)
            {
                for (int x = left; x < right; x++)
                {
                    SurvivorFloorRandom random = new(x, y, (Seed * 131) + salt);
                    Vector2 point = new((x * step) + random.Range(-jitter, jitter), (y * step) + random.Range(-jitter, jitter));
                    if (InArena(point, 0f))
                        action(point, ref random);
                }
            }
        }

        protected static void Owned<T>(SurvivorRect chunk, IReadOnlyList<T> items, Func<T, Vector2> anchor, Action<T> draw)
        {
            foreach (T item in items)
            {
                if (chunk.HasPoint(anchor(item)))
                    draw(item);
            }
        }

        protected static List<Vector2> Meander(Vector2 origin, Vector2 direction, float length, float step, ref SurvivorFloorRandom random, float wide, float medium, float tight)
        {
            List<Vector2> points = new();
            Vector2 normal = new(-direction.Y, direction.X);
            float p0 = random.Angle();
            float p1 = random.Angle();
            float p2 = random.Angle();
            for (float t = -length; t <= length; t += step)
            {
                float offset = (wide * MathF.Sin((t / 600f) + p0)) + (medium * MathF.Sin((t / 210f) + p1)) + (tight * MathF.Sin((t / 83f) + p2));
                Vector2 point = origin + (direction * t) + (normal * offset);
                if (InArena(point, -200f))
                    points.Add(point);
            }

            return points;
        }

        protected static void PaintPolyline(SurvivorFloorPainter painter, IReadOnlyList<Vector2> points, Rgba color, float width)
        {
            Span<Vector2> buffer = points.Count <= 64 ? stackalloc Vector2[points.Count] : new Vector2[points.Count];
            for (int i = 0; i < points.Count; i++)
                buffer[i] = points[i];

            painter.Line(buffer, color, width);
        }
    }
}
