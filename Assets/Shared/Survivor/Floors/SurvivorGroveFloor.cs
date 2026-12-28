using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorGroveFloor : SurvivorFloor
    {
        public static readonly Rgba Ground = new(0.05f, 0.08f, 0.07f);

        private const float CrossingSpacing = 2400f;
        private const float CrossingRow = 2078f;
        private const float CrossingJitter = 200f;
        private const float TrailChance = 0.45f;
        private const float TrailReach = 1700f;
        private const float StumpReach = 650f;
        private const float PaintRange = 170f;
        private const float TrailStep = 10f;
        private const float StumpSpacing = 1100f;

        private static readonly Rgba Earth = new(0.095f, 0.085f, 0.06f, 0.5f);
        private static readonly Rgba MossHigh = new(0.085f, 0.13f, 0.085f, 0.5f);
        private static readonly Rgba MossLow = new(0.04f, 0.07f, 0.055f, 0.5f);
        private static readonly Rgba Tuft = new(0.22f, 0.42f, 0.27f, 0.75f);
        private static readonly Rgba CloverLeaf = new(0.24f, 0.45f, 0.24f, 0.8f);
        private static readonly Rgba[] Petals = { new(0.95f, 0.6f, 0.72f, 0.85f), new(1f, 0.95f, 0.85f, 0.85f) };

        private readonly SurvivorFloorNoise moss;
        private readonly SurvivorFloorNoise dirt;
        private readonly SurvivorFloorNoise shade;
        private readonly SurvivorFloorRegions<TrailRegion> trails;
        private readonly SurvivorFloorRegions<List<Stump>> stumps;

        public SurvivorGroveFloor(int seed)
            : base(seed)
        {
            moss = Noise(3, 340f);
            dirt = Noise(5, 420f);
            shade = Noise(7, 520f);
            trails = new SurvivorFloorRegions<TrailRegion>(new Vector2(CrossingSpacing, CrossingRow), TrailReach, CreateTrails);
            stumps = new SurvivorFloorRegions<List<Stump>>(new Vector2(StumpSpacing), StumpReach, CreateStumps);
        }

        public override void Paint(SurvivorFloorPainter painter, SurvivorRect chunk, SurvivorFloorLayer layer)
        {
            stumps.Focus(chunk.Grow(PaintRange));
            trails.Focus(chunk.Grow(PaintRange));
            switch (layer)
            {
                case SurvivorFloorLayer.Base:
                    Scatter(chunk, 90f, 40f, 2, (Vector2 point, ref SurvivorFloorRandom random) => Patch(painter, point, ref random));
                    Scatter(chunk, 120f, 50f, 8, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        float light = Light(point);
                        if (light > 0.1f)
                            painter.SoftBlob(point, random.Range(80f, 130f), random.Seed(), new Rgba(0.3f, 0.33f, 0.15f, 0.12f * MathF.Min(1f, light * 1.5f)));
                    });
                    PaintTrails(painter, chunk);
                    break;
                case SurvivorFloorLayer.Surface:
                    PaintRoots(painter, chunk);
                    break;
                case SurvivorFloorLayer.Structure:
                    foreach (List<Stump> region in stumps.Near)
                        Owned(chunk, region, stump => stump.Center, stump => PaintStump(painter, stump));

                    break;
                case SurvivorFloorLayer.Detail:
                    Scatter(chunk, 34f, 14f, 9, (Vector2 point, ref SurvivorFloorRandom random) => Cover(painter, point, ref random));
                    break;
                default:
                    Scatter(chunk, 150f, 70f, 10, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        if (shade.At(point) < 0.4f && Light(point) < 0.05f)
                            painter.SoftBlob(point, random.Range(170f, 240f), random.Seed(), new Rgba(0f, 0.01f, 0.005f, 0.1f), 6);
                    });
                    break;
            }
        }

        public override void PaintSanctuary(SurvivorFloorPainter painter)
        {
            SurvivorFloorRandom random = Random(21);
            painter.SoftBlob(Vector2.Zero, 600f, random.Seed(), new Rgba(0.13f, 0.17f, 0.08f, 0.3f), 6);
            for (int i = 0; i < 26; i++)
            {
                Vector2 point = SurvivorMath.FromAngle(random.Angle()) * MathF.Sqrt(random.Value()) * 420f;
                painter.SoftBlob(point, random.Range(70f, 120f), random.Seed(), new Rgba(0.3f, 0.33f, 0.15f, 0.1f), 4);
            }

            for (int i = 0; i < 72; i++)
            {
                Vector2 point = SurvivorMath.FromAngle(i * SurvivorMath.Tau / 72f) * (440f + random.Range(-8f, 8f));
                painter.SoftBlob(point, random.Range(26f, 34f), random.Seed(), new Rgba(0.11f, 0.095f, 0.065f, 0.4f), 3);
            }

            for (int i = 0; i < 220; i++)
            {
                Vector2 point = SurvivorMath.FromAngle(random.Angle()) * MathF.Sqrt(random.Value()) * 410f;
                if (point.Length() < 95f)
                    continue;

                float pick = random.Value();
                if (pick < 0.45f)
                    painter.Tufts(point, ref random, 1, new Rgba(0.22f, 0.42f, 0.27f, 0.75f));
                else if (pick < 0.8f)
                    painter.Clover(point, ref random, new Rgba(0.2f, 0.4f, 0.24f, 0.85f));
                else
                    painter.Flower(point, random.Chance(0.5f) ? new Rgba(0.92f, 0.88f, 0.7f) : new Rgba(0.9f, 0.6f, 0.7f));
            }

            Altar(painter, ref random);
            const int stones = 11;
            float start = random.Angle();
            for (int k = 0; k < stones; k++)
            {
                float angle = start + (k * SurvivorMath.Tau / stones) + random.Range(-0.08f, 0.08f);
                StandingStone(painter, SurvivorMath.FromAngle(angle) * (490f + random.Range(-10f, 10f)), random.Range(30f, 42f), random.Seed());
            }
        }

        private static void Altar(SurvivorFloorPainter painter, ref SurvivorFloorRandom random)
        {
            int seed = random.Seed();
            float tilt = random.Angle();
            painter.FillBlob(new Vector2(10f, 14f), 80f, seed, new Rgba(0f, 0f, 0f, 0.4f), 8, 0.1f, 0.7f, tilt);
            painter.FillBlob(Vector2.Zero, 76f, seed, new Rgba(0.19f, 0.19f, 0.17f), 8, 0.1f, 0.7f, tilt);
            painter.FillBlob(new Vector2(-4f, -6f), 62f, seed, new Rgba(0.23f, 0.23f, 0.21f), 8, 0.1f, 0.7f, tilt);
            for (int i = 0; i < 4; i++)
                painter.FillBlob(random.Spread(30f), random.Range(12f, 22f), random.Seed(), new Rgba(0.16f, 0.3f, 0.15f, 0.8f), 9, 0.35f);

            painter.Leaves(random.Spread(20f), ref random, 3, 20f, 0.8f);
        }

        private static void StandingStone(SurvivorFloorPainter painter, Vector2 center, float size, int seed)
        {
            SurvivorFloorRandom random = new(seed, 3, 5);
            float tilt = random.Angle();
            painter.FillBlob(center + new Vector2(12f, 16f), size * 1.05f, seed, new Rgba(0f, 0f, 0f, 0.45f), 9, 0.2f, 0.8f, tilt);
            painter.FillBlob(center, size, seed, new Rgba(0.18f, 0.19f, 0.17f), 9, 0.2f, 0.8f, tilt);
            painter.FillBlob(center - new Vector2(5f, 6f), size * 0.65f, seed, new Rgba(0.24f, 0.25f, 0.22f), 9, 0.2f, 0.8f, tilt);
            painter.FillBlob(center + random.Spread(size * 0.3f), size * 0.45f, random.Seed(), new Rgba(0.16f, 0.3f, 0.15f, 0.85f), 9, 0.35f);
        }

        private TrailRegion CreateTrails(int x, int y)
        {
            TrailRegion region = new();
            SurvivorFloorRandom random = new(x, y, Seed + 61);
            for (int direction = 0; direction < 3; direction++)
            {
                if (!HasTrail(x, y, direction))
                    continue;

                (int toX, int toY) = Next(x, y, direction);
                region.Add(CreateTrail(Crossing(x, y), Crossing(toX, toY), ref random));
            }

            if (TrailsAt(x, y) == 1)
                region.End = Crossing(x, y);

            return region;
        }

        private static (int X, int Y) Next(int x, int y, int direction) => direction switch
        {
            0 => (x + 1, y),
            1 => (x + (y & 1), y + 1),
            _ => (x + (y & 1) - 1, y + 1),
        };

        private bool HasTrail(int x, int y, int direction)
        {
            return (x, y) == (0, 0) || Next(x, y, direction) == (0, 0) || SurvivorFloorRandom.Unit(x, y, Seed + 63 + direction) < TrailChance;
        }

        private int TrailsAt(int x, int y)
        {
            int above = (y - 1) & 1;
            int count = HasTrail(x - 1, y, 0) ? 1 : 0;
            count += HasTrail(x - above, y - 1, 1) ? 1 : 0;
            count += HasTrail(x - above + 1, y - 1, 2) ? 1 : 0;
            for (int direction = 0; direction < 3; direction++)
                count += HasTrail(x, y, direction) ? 1 : 0;

            return count;
        }

        private Vector2 Crossing(int x, int y)
        {
            if ((x, y) == (0, 0))
                return Vector2.Zero;

            SurvivorFloorRandom random = new(x, y, Seed + 67);
            return new Vector2((x + ((y & 1) * 0.5f)) * CrossingSpacing, y * CrossingRow) + new Vector2(random.Range(-CrossingJitter, CrossingJitter), random.Range(-CrossingJitter, CrossingJitter));
        }

        private static Trail CreateTrail(Vector2 from, Vector2 to, ref SurvivorFloorRandom random)
        {
            List<Vector2> points = new();
            List<float> widths = new();
            Vector2 along = to - from;
            float length = along.Length();
            Vector2 normal = new Vector2(-along.Y, along.X) / length;
            float p0 = random.Angle();
            float p1 = random.Angle();
            float p2 = random.Angle();
            float p3 = random.Angle();
            for (float t = 0f; t <= length; t += TrailStep)
            {
                float envelope = MathF.Min(1f, MathF.Sin(SurvivorMath.Pi * t / length) * 2f);
                float offset = envelope * ((150f * MathF.Sin((t / 420f) + p0)) + (60f * MathF.Sin((t / 170f) + p1)) + (16f * MathF.Sin((t / 70f) + p2)));
                Vector2 point = from + (along * (t / length)) + (normal * offset);
                if (NearSanctuary(point, 30f))
                    continue;

                points.Add(point);
                widths.Add(58f + (16f * MathF.Sin((t / 150f) + p3)));
            }

            return new Trail(points, widths);
        }

        private List<Stump> CreateStumps(int x, int y)
        {
            List<Stump> region = new();
            SurvivorRect area = stumps.Area(x, y);
            trails.Focus(area.Grow(220f));
            SurvivorFloorRandom cell = new(x, y, Seed + 17);
            foreach (TrailRegion trail in trails.Near)
            {
                if (trail.End is Vector2 end && area.HasPoint(end))
                    region.Add(CreateStump(end, ref cell));
            }

            Vector2 center = (new Vector2(x + 0.5f, y + 0.5f) * StumpSpacing) + new Vector2(cell.Range(-350f, 350f), cell.Range(-350f, 350f));
            if (cell.Chance(0.55f) && center.Length() >= 900f && TrailDistance(center, 220f, out _) >= 220f)
                region.Add(CreateStump(center, ref cell));

            return region;
        }

        private static Stump CreateStump(Vector2 center, ref SurvivorFloorRandom random)
        {
            return new Stump(center, random.Range(50f, 64f), random.Seed(), center + new Vector2(random.Range(40f, 140f), random.Range(20f, 90f)));
        }

        private float TrailDistance(Vector2 point, float limit, out float width)
        {
            float distance = limit;
            width = 0f;
            foreach (TrailRegion region in trails.Near)
            {
                float found = region.Paths.Distance(point, distance, out float foundWidth);
                if (found >= distance)
                    continue;

                distance = found;
                width = foundWidth;
            }

            return distance;
        }

        private float Light(Vector2 point)
        {
            float best = 0f;
            foreach (List<Stump> region in stumps.Near)
            {
                foreach (Stump stump in region)
                {
                    Vector2 offset = point - stump.Light;
                    if (MathF.Abs(offset.X) > 420f || MathF.Abs(offset.Y) > 300f)
                        continue;

                    best = MathF.Max(best, 1f - MathF.Sqrt((offset.X / 420f * (offset.X / 420f)) + (offset.Y / 300f * (offset.Y / 300f))));
                }
            }

            return best + (MathF.Max(0f, shade.At(point) - 0.62f) * 2f);
        }

        private void Patch(SurvivorFloorPainter painter, Vector2 point, ref SurvivorFloorRandom random)
        {
            float m = moss.At(point);
            Rgba? color = null;
            if (dirt.At(point) > 0.62f)
                color = Earth;
            else if (m > 0.55f)
                color = MossHigh;
            else if (m < 0.35f)
                color = MossLow;

            if (color is Rgba patch)
                painter.SoftBlob(point, random.Range(70f, 140f), random.Seed(), patch, 4, random.Range(0.6f, 1f), random.Range(0f, 3f));
        }

        private void PaintTrails(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            foreach (Trail trail in trails.Near.SelectMany(region => region.Trails))
            {
                for (int i = 0; i < trail.Points.Count; i += 2)
                {
                    Vector2 point = trail.Points[i];
                    if (!chunk.HasPoint(point))
                        continue;

                    float heading = Heading(trail.Points, i);
                    painter.SoftBlob(point, trail.Widths[i] * 0.7f, (i * 31) + Seed, new Rgba(0.11f, 0.095f, 0.065f, 0.75f), 4, 0.7f, heading);
                }
            }
        }

        private void PaintRoots(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            Span<Vector2> root = stackalloc Vector2[16];
            Span<Vector2> offset = stackalloc Vector2[16];
            foreach (Trail trail in trails.Near.SelectMany(region => region.Trails))
            {
                for (int i = 8; i < trail.Points.Count - 8; i += 23)
                {
                    Vector2 point = trail.Points[i];
                    if (!chunk.HasPoint(point))
                        continue;

                    SurvivorFloorRandom random = new(i, Seed, 41);
                    float angle = Heading(trail.Points, i) + (SurvivorMath.Pi / 2f) + random.Range(-0.35f, 0.35f);
                    float reach = trail.Widths[i] * 0.8f;
                    int count = Math.Min(root.Length, (int)(reach * 2f / 12f) + 1);
                    Vector2 direction = SurvivorMath.FromAngle(angle);
                    for (int k = 0; k < count; k++)
                        root[k] = point + (direction * (-reach + (k * 12f))) + random.Spread(1.5f);

                    Span<Vector2> line = root.Slice(0, count);
                    Span<Vector2> shadow = offset.Slice(0, count);
                    for (int k = 0; k < count; k++)
                        shadow[k] = line[k] + new Vector2(2f, 3f);

                    painter.Line(shadow, new Rgba(0.02f, 0.02f, 0.015f, 0.5f), 9f);
                    painter.Line(line, new Rgba(0.13f, 0.1f, 0.065f), 7f);
                    painter.Line(line, new Rgba(0.2f, 0.16f, 0.1f, 0.6f), 2.5f);
                }
            }
        }

        private void PaintStump(SurvivorFloorPainter painter, Stump stump)
        {
            SurvivorFloorRandom random = new(stump.Seed, 3, 5);
            Span<Vector2> root = stackalloc Vector2[16];
            int roots = random.Range(5, 8);
            for (int k = 0; k < roots; k++)
            {
                float angle = (k * SurvivorMath.Tau / roots) + random.Range(-0.3f, 0.3f);
                int count = random.Range(10, 15);
                Vector2 point = stump.Center;
                for (int i = 0; i < count; i++)
                {
                    angle += random.Range(-0.18f, 0.18f);
                    point += SurvivorMath.FromAngle(angle) * 16f;
                    root[i] = point;
                }

                for (int i = 0; i < count - 1; i++)
                {
                    float width = (22f * (1f - (i / (float)count))) + 3f;
                    painter.Segment(root[i], root[i + 1], new Rgba(0.03f, 0.028f, 0.02f, 0.55f), width + 5f);
                    painter.Segment(root[i], root[i + 1], new Rgba(0.15f, 0.12f, 0.08f), width);
                    painter.Segment(root[i], root[i + 1], new Rgba(0.2f, 0.165f, 0.1f, 0.5f), width * 0.35f);
                }

                if (k % 2 == 0)
                {
                    Vector2 middle = root[count / 2];
                    int caps = random.Range(3, 6);
                    for (int i = 0; i < caps; i++)
                        painter.Mushroom(middle + random.Spread(12f), random.Range(3f, 5.5f));
                }
            }

            float radius = stump.Radius;
            painter.Circle(stump.Center + new Vector2(6f, 8f), radius * 1.06f, new Rgba(0f, 0f, 0f, 0.4f));
            painter.FillBlob(stump.Center, radius, stump.Seed, new Rgba(0.16f, 0.125f, 0.08f), 24, 0.08f);
            painter.FillBlob(stump.Center, radius * 0.85f, stump.Seed, new Rgba(0.42f, 0.34f, 0.23f), 24, 0.08f);
            int rings = (int)(radius / 8f);
            for (int k = 1; k < rings; k++)
            {
                float size = (radius * 0.85f) - (k * 7f);
                if (size < 4f)
                    break;

                painter.Outline(painter.Blob(stump.Center + new Vector2(k * 0.7f, -k * 0.4f), size, stump.Seed + k, 24, 0.06f), new Rgba(0.3f, 0.23f, 0.15f, 0.8f), 1.3f);
            }

            float crack = random.Angle();
            painter.Segment(stump.Center - (SurvivorMath.FromAngle(crack) * radius * 0.15f), stump.Center + (SurvivorMath.FromAngle(crack) * radius * 0.75f), new Rgba(0.2f, 0.15f, 0.09f, 0.9f), 2f);
        }

        private void Cover(SurvivorFloorPainter painter, Vector2 point, ref SurvivorFloorRandom random)
        {
            foreach (List<Stump> region in stumps.Near)
            {
                foreach (Stump stump in region)
                {
                    if (Vector2.DistanceSquared(point, stump.Center) < (stump.Radius + 30f) * (stump.Radius + 30f))
                        return;
                }
            }

            float distance = TrailDistance(point, 90f, out float width);
            if (distance < width * 0.6f)
            {
                if (random.Chance(0.3f))
                    painter.Pebble(point, random.Range(2f, 4f), random.Seed(), new Rgba(0.22f, 0.2f, 0.16f, 0.85f));

                return;
            }

            if (distance < width * 1.1f && random.Chance(0.7f))
                painter.Leaves(point, ref random, random.Range(2, 5), 10f, 0.5f);

            float light = Light(point);
            if (light > 0.25f && random.Chance(light * 0.6f))
            {
                int clovers = random.Range(1, 4);
                for (int i = 0; i < clovers; i++)
                    painter.Clover(point + random.Spread(10f), ref random, CloverLeaf);

                if (random.Chance(0.25f))
                    painter.Flower(point + random.Spread(8f), Petals[random.Range(0, Petals.Length)]);
            }
            else if (shade.At(point) < 0.42f && random.Chance(0.12f))
            {
                painter.Fern(point, ref random);
            }
            else if (moss.At(point) > 0.48f && random.Chance(0.3f))
            {
                painter.Tufts(point, ref random, random.Range(1, 4), Tuft);
            }
            else if (dirt.At(point) > 0.55f && random.Chance(0.35f))
            {
                painter.Leaves(point, ref random, random.Range(2, 6), 18f, 0.42f);
            }
        }

        private static float Heading(List<Vector2> points, int index)
        {
            Vector2 delta = points[Math.Min(points.Count - 1, index + 1)] - points[Math.Max(0, index - 1)];
            return MathF.Atan2(delta.Y, delta.X);
        }

        private sealed class TrailRegion
        {
            public List<Trail> Trails { get; } = new();

            public SurvivorFloorPaths Paths { get; } = new();

            public Vector2? End { get; set; }

            public void Add(Trail trail)
            {
                Trails.Add(trail);
                Paths.Add(trail.Points, trail.Widths);
            }
        }

        private sealed class Trail
        {
            public Trail(List<Vector2> points, List<float> widths)
            {
                Points = points;
                Widths = widths;
            }

            public List<Vector2> Points { get; }

            public List<float> Widths { get; }
        }

        private readonly struct Stump
        {
            public Stump(Vector2 center, float radius, int seed, Vector2 light)
            {
                Center = center;
                Radius = radius;
                Seed = seed;
                Light = light;
            }

            public Vector2 Center { get; }

            public float Radius { get; }

            public int Seed { get; }

            public Vector2 Light { get; }
        }
    }
}
