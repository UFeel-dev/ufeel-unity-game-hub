using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorEmberFloor : SurvivorFloor
    {
        public static readonly Rgba Ground = new(0.018f, 0.013f, 0.012f);

        private const float Radius = 44f;
        private const float NodeSpacing = 2000f;
        private const float RegionReach = 1200f;
        private const float FlowRange = 260f;
        private const float VentSpacing = 700f;
        private const float RowStep = Radius * 1.5f;

        private static readonly float ColumnWidth = Radius * MathF.Sqrt(3f);
        private static readonly Rgba Cold = new(0.075f, 0.066f, 0.062f);
        private static readonly Rgba ColdHigh = new(0.11f, 0.095f, 0.085f);
        private static readonly Rgba Warm = new(0.16f, 0.08f, 0.045f);
        private static readonly Rgba Ash = new(0.17f, 0.16f, 0.155f);
        private static readonly Rgba Lava = new(1f, 0.4f, 0.08f);
        private static readonly Rgba Sulfur = new(0.85f, 0.76f, 0.3f, 0.75f);

        private readonly SurvivorFloorNoise ash;
        private readonly SurvivorFloorNoise wander;
        private readonly SurvivorFloorRegions<Region> regions;
        private readonly float wind;

        public SurvivorEmberFloor(int seed)
            : base(seed)
        {
            ash = Noise(3, 300f);
            wander = Noise(5, 260f);
            wind = Random(1).Angle();
            regions = new SurvivorFloorRegions<Region>(new Vector2(NodeSpacing), RegionReach, CreateRegion);
        }

        public override void PaintSanctuary(SurvivorFloorPainter painter)
        {
            SurvivorFloorRandom random = Random(21);
            painter.SoftBlob(Vector2.Zero, 560f, random.Seed(), new Rgba(0f, 0f, 0f, 0.35f), 5);
            int seed = random.Seed();
            painter.FillBlob(Vector2.Zero, 496f, seed, new Rgba(0.11f, 0.1f, 0.11f), 48, 0.03f);
            painter.FillBlob(new Vector2(3f, 4f), 486f, seed, new Rgba(0.075f, 0.068f, 0.076f), 48, 0.03f);
            for (int i = 0; i < 3; i++)
            {
                float radius = random.Range(180f, 430f);
                float start = random.Angle();
                painter.Canvas.Arc(Vector2.Zero, radius, start, start + random.Range(1f, 2.2f), 48, new Rgba(0.05f, 0.045f, 0.05f, 0.7f), 1.5f, true);
            }

            for (int i = 0; i < 16; i++)
            {
                Vector2 point = SurvivorMath.FromAngle(random.Angle()) * MathF.Sqrt(random.Value()) * 400f;
                painter.SoftBlob(point, random.Range(60f, 120f), random.Seed(), new Rgba(0.32f, 0.32f, 0.38f, 0.09f), 4, 0.15f, random.Angle());
            }

            for (int i = 0; i < 9; i++)
            {
                float angle = (i * SurvivorMath.Tau / 9f) + random.Range(-0.2f, 0.2f);
                painter.Crack(SurvivorMath.FromAngle(angle) * 90f, angle, random.Range(10, 18), ref random, new Rgba(0.015f, 0.01f, 0.01f, 0.9f), 1.8f, 18f);
            }

            painter.Circle(Vector2.Zero, 70f, new Rgba(0.07f, 0.06f, 0.06f));
            painter.SoftBlob(Vector2.Zero, 64f, random.Seed(), new Rgba(Ash, 0.4f), 4);
            const int pillars = 40;
            Span<Vector2> top = stackalloc Vector2[6];
            for (int k = 0; k < pillars; k++)
            {
                if (!random.Chance(0.85f))
                    continue;

                Vector2 center = SurvivorMath.FromAngle(k * SurvivorMath.Tau / pillars) * (505f + random.Range(-12f, 12f));
                float size = random.Range(26f, 36f);
                float tilt = random.Angle();
                for (int c = 0; c < 6; c++)
                    top[c] = center + (SurvivorMath.FromAngle(tilt + (c * SurvivorMath.Pi / 3f)) * size * random.Range(0.9f, 1.05f));

                Rgba tone = SurvivorFloorPainter.Mix(Cold, ColdHigh, random.Value());
                for (int c = 0; c < 6; c++)
                    top[c] += new Vector2(10f, 14f);

                painter.Polygon(top, new Rgba(0f, 0f, 0f, 0.5f));
                for (int c = 0; c < 6; c++)
                    top[c] -= new Vector2(10f, 14f);

                painter.Polygon(top, SurvivorFloorPainter.Lift(tone, 0.04f, 1f));
                painter.Outline(top, new Rgba(0.02f, 0.015f, 0.012f, 0.9f), 2f);
                painter.Line(top.Slice(3, 3), SurvivorFloorPainter.Lift(tone, 0.09f, 0.7f), 1.5f);
            }
        }

        private static List<Vector2> Link(Vector2 from, Vector2 to, ref SurvivorFloorRandom random)
        {
            List<Vector2> points = new();
            Vector2 along = to - from;
            float length = along.Length();
            Vector2 normal = new Vector2(-along.Y, along.X) / length;
            float p0 = random.Angle();
            float p1 = random.Angle();
            float p2 = random.Angle();
            for (float t = 0f; t <= length; t += 12f)
            {
                float envelope = MathF.Sin(SurvivorMath.Pi * t / length);
                float offset = envelope * ((260f * MathF.Sin((t / 700f) + p0)) + (70f * MathF.Sin((t / 210f) + p1)) + (30f * MathF.Sin((t / 83f) + p2)));
                Vector2 point = from + (along * (t / length)) + (normal * offset);
                if (point.Length() >= 820f)
                    points.Add(point);
            }

            return points;
        }

        public override void Paint(SurvivorFloorPainter painter, SurvivorRect chunk, SurvivorFloorLayer layer)
        {
            regions.Focus(chunk.Grow(FlowRange + 60f));
            switch (layer)
            {
                case SurvivorFloorLayer.Base:
                    Columns(chunk, (center, corners, random) => PaintColumn(painter, center, corners, ref random));
                    break;
                case SurvivorFloorLayer.Surface:
                    Scatter(chunk, 70f, 30f, 6, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        if (ash.At(point) > 0.6f && Near(point) > 160f)
                            painter.SoftBlob(point, random.Range(50f, 100f), random.Seed(), new Rgba(Ash, 0.35f), 4, 0.4f, wind);
                    });
                    Scatter(chunk, 120f, 50f, 11, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        float near = Near(point);
                        if (near < 50f)
                            painter.SoftBlob(point, random.Range(60f, 100f), random.Seed(), new Rgba(1f, 0.32f, 0.05f, 0.06f * (1f - (near / 75f))), 5);
                    });
                    break;
                case SurvivorFloorLayer.Structure:
                    Columns(chunk, (_, corners, _) => PaintJoints(painter, corners));
                    break;
                case SurvivorFloorLayer.Detail:
                    foreach (Region region in regions.Near)
                        Owned(chunk, region.Vents, vent => vent, vent => PaintVent(painter, vent));

                    Scatter(chunk, 110f, 40f, 7, (Vector2 point, ref SurvivorFloorRandom random) => Bomb(painter, point, ref random));
                    Scatter(chunk, 30f, 14f, 8, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        if (Near(point) < 70f && random.Chance(0.3f))
                            painter.Circle(point + random.Spread(8f), 1.8f, new Rgba(1f, 0.65f, 0.25f, 0.8f));
                    });
                    break;
            }
        }

        private Region CreateRegion(int x, int y)
        {
            Region region = new();
            SurvivorFloorRandom random = new(x, y, Seed + 51);
            if (random.Chance(0.6f))
                AddFlow(region, Link(Node(x, y), Node(x + 1, y), ref random), ref random);

            if (random.Chance(0.6f))
                AddFlow(region, Link(Node(x, y), Node(x, y + 1), ref random), ref random);

            return region;
        }

        private Vector2 Node(int x, int y)
        {
            SurvivorFloorRandom random = new(x, y, Seed + 53);
            return (new Vector2(x, y) * NodeSpacing) + random.Spread(220f);
        }

        private static void AddFlow(Region region, List<Vector2> points, ref SurvivorFloorRandom random)
        {
            int start = 0;
            for (int i = 1; i <= points.Count; i++)
            {
                if (i < points.Count && Vector2.DistanceSquared(points[i], points[i - 1]) < 30f * 30f)
                    continue;

                List<Vector2> run = points.GetRange(start, i - start);
                if (run.Count > 1)
                {
                    region.Paths.Add(run);
                    float side = 1f;
                    for (int k = 25; k < run.Count - 1; k += (int)(VentSpacing / 12f))
                    {
                        Vector2 tangent = Vector2.Normalize(run[k + 1] - run[k]);
                        Vector2 vent = run[k] + (new Vector2(-tangent.Y, tangent.X) * 95f * side) + (tangent * random.Range(-60f, 60f));
                        if (!NearSanctuary(vent, 200f))
                            region.Vents.Add(vent);

                        side = -side;
                    }
                }

                start = i;
            }
        }

        private float Near(Vector2 point)
        {
            float distance = FlowRange;
            foreach (Region region in regions.Near)
                distance = region.Paths.Distance(point, distance);

            return distance + ((wander.At(point) - 0.5f) * 40f);
        }

        private delegate void ColumnAction(Vector2 center, Vector2[] corners, SurvivorFloorRandom random);

        private void Columns(SurvivorRect chunk, ColumnAction action)
        {
            Vector2[] corners = new Vector2[6];
            int firstRow = (int)MathF.Floor(chunk.Position.Y / RowStep) - 1;
            int lastRow = (int)MathF.Ceiling(chunk.End.Y / RowStep) + 1;
            int firstColumn = (int)MathF.Floor(chunk.Position.X / ColumnWidth) - 1;
            int lastColumn = (int)MathF.Ceiling(chunk.End.X / ColumnWidth) + 1;
            for (int row = firstRow; row <= lastRow; row++)
            {
                for (int column = firstColumn; column <= lastColumn; column++)
                {
                    Vector2 center = new((column * ColumnWidth) + ((row & 1) != 0 ? ColumnWidth / 2f : 0f), row * RowStep);
                    if (!chunk.HasPoint(center))
                        continue;

                    for (int k = 0; k < 6; k++)
                        corners[k] = Corner(center + (SurvivorMath.FromAngle((SurvivorMath.Pi / 6f) + (k * SurvivorMath.Pi / 3f)) * Radius));

                    action(center, corners, new SurvivorFloorRandom(column, row, Seed + 3));
                }
            }
        }

        private Vector2 Corner(Vector2 point)
        {
            int x = SurvivorMath.RoundToInt(point.X * 0.5f);
            int y = SurvivorMath.RoundToInt(point.Y * 0.5f);
            return point + new Vector2((SurvivorFloorRandom.Unit(x, y, Seed) - 0.5f) * 18f, (SurvivorFloorRandom.Unit(y, x, Seed + 1) - 0.5f) * 18f);
        }

        private void PaintColumn(SurvivorFloorPainter painter, Vector2 center, Vector2[] corners, ref SurvivorFloorRandom random)
        {
            float near = Near(center);
            Rgba tone = SurvivorFloorPainter.Mix(Cold, ColdHigh, random.Value());
            tone = SurvivorFloorPainter.Mix(tone, Warm, MathF.Max(0f, 1f - (near / 140f)) * 0.5f);
            Span<Vector2> inner = stackalloc Vector2[6];
            for (int k = 0; k < 6; k++)
                inner[k] = center + ((corners[k] - center) * 0.93f);

            painter.Polygon(inner, tone);
            painter.Line(inner.Slice(3, 3), SurvivorFloorPainter.Lift(tone, 0.03f, 0.7f), 1.5f);
            float dust = ash.At(center);
            if (dust > 0.55f && near > 140f)
                painter.Outline(corners, new Rgba(Ash, MathF.Min(0.8f, (dust - 0.55f) * 4f)), 4f);

            if (random.Chance(0.1f))
                painter.Crack(center + random.Spread(5f), random.Angle(), 2, ref random, new Rgba(0.02f, 0.015f, 0.012f, 0.8f), 1.5f);
        }

        private void PaintJoints(SurvivorFloorPainter painter, Vector2[] corners)
        {
            Span<Vector2> edge = stackalloc Vector2[2];
            foreach (int k in new[] { 5, 0, 1 })
            {
                edge[0] = corners[k];
                edge[1] = corners[(k + 1) % 6];
                float heat = MathF.Max(0f, 1f - (Near((edge[0] + edge[1]) / 2f) / 75f));
                if (heat > 0.15f)
                    painter.GlowLine(edge, new Rgba(Lava, heat * 0.75f), 1.3f);
            }
        }

        private void PaintVent(SurvivorFloorPainter painter, Vector2 vent)
        {
            SurvivorFloorRandom random = new(SurvivorMath.RoundToInt(vent.X), SurvivorMath.RoundToInt(vent.Y), Seed + 9);
            for (int i = 0; i < 30; i++)
            {
                float distance = MathF.Abs(random.Gauss(16f)) + 7f;
                painter.Circle(vent + (SurvivorMath.FromAngle(random.Angle()) * distance), random.Range(2f, 4f), Sulfur);
            }

            painter.Circle(vent, 6f, new Rgba(0.04f, 0.03f, 0.02f));
            painter.Circle(vent, 3.5f, new Rgba(1f, 0.55f, 0.18f, 0.9f));
            Vector2 downwind = SurvivorMath.FromAngle(wind);
            painter.SoftBlob(vent + (downwind * 40f) - new Vector2(0f, 16f), 50f, random.Seed(), new Rgba(0.7f, 0.68f, 0.64f, 0.12f), 5, 0.5f, wind);
        }

        private void Bomb(SurvivorFloorPainter painter, Vector2 point, ref SurvivorFloorRandom random)
        {
            if (!random.Chance(0.16f) || Near(point) < 130f)
                return;

            float size = random.Range(8f, 15f);
            Vector2 downwind = SurvivorMath.FromAngle(wind);
            for (int k = 0; k < 4; k++)
            {
                float t = (k + 1) / 4f;
                painter.SoftBlob(point + (downwind * size * 2f * t), size * (1.05f - (t * 0.55f)), random.Seed(), new Rgba(0.18f, 0.17f, 0.165f, 0.25f), 3, 0.7f, wind);
            }

            painter.SoftBlob(point + new Vector2(3f, 5f), size * 1.1f, random.Seed(), new Rgba(0f, 0f, 0f, 0.4f), 3);
            int seed = random.Seed();
            Span<Vector2> shape = painter.Blob(point, size, seed, 9, 0.22f);
            painter.Polygon(shape, new Rgba(0.12f, 0.1f, 0.095f));
            painter.Line(shape.Slice(5, 3), new Rgba(0.24f, 0.21f, 0.19f, 0.8f), 1.5f);
        }

        private sealed class Region
        {
            public SurvivorFloorPaths Paths { get; } = new();

            public List<Vector2> Vents { get; } = new();
        }
    }
}
