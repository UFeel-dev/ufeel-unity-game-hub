using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorRiftFloor : SurvivorFloor
    {
        public static readonly Rgba Ground = new(0.075f, 0.066f, 0.088f);

        private const float TearSpacing = 1300f;
        private const float FragmentSpacing = 1100f;
        private const int PieceLength = 10;
        private const float FissureReach = 1000f;
        private const float PaintRange = 440f;

        private static readonly Rgba Glow = new(0.5f, 0.25f, 0.85f);
        private static readonly Rgba Rim = new(0.7f, 0.45f, 1f, 0.3f);
        private static readonly Rgba Edge = new(0.85f, 0.7f, 1f, 0.65f);
        private static readonly Rgba Void = new(0.012f, 0.004f, 0.03f);
        private static readonly Rgba Star = new(0.9f, 0.8f, 1f, 0.8f);
        private static readonly Rgba Stone = new(0.16f, 0.14f, 0.19f);
        private static readonly Rgba StoneEdge = new(0.22f, 0.19f, 0.28f, 0.9f);

        private readonly SurvivorFloorNoise soil;
        private readonly SurvivorFloorRegions<Region> regions;
        private readonly SurvivorFloorRegions<Fragment?> fragments;

        public SurvivorRiftFloor(int seed)
            : base(seed)
        {
            soil = Noise(3, 300f);
            regions = new SurvivorFloorRegions<Region>(new Vector2(TearSpacing), FissureReach, CreateRegion);
            fragments = new SurvivorFloorRegions<Fragment?>(new Vector2(FragmentSpacing), 0f, CreateFragment);
        }

        public override void Paint(SurvivorFloorPainter painter, SurvivorRect chunk, SurvivorFloorLayer layer)
        {
            fragments.Focus(chunk);
            regions.Focus(chunk.Grow(PaintRange));
            switch (layer)
            {
                case SurvivorFloorLayer.Base:
                    Scatter(chunk, 90f, 40f, 2, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        float value = soil.At(point);
                        if (MathF.Abs(value - 0.5f) > 0.1f)
                            painter.SoftBlob(point, random.Range(70f, 130f), random.Seed(), value > 0.5f ? new Rgba(0.095f, 0.084f, 0.11f, 0.5f) : new Rgba(0.058f, 0.051f, 0.07f, 0.5f), 4, random.Range(0.6f, 1f), random.Range(0f, 3f));
                    });
                    Scatter(chunk, 60f, 26f, 4, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        if (random.Chance(0.3f))
                            painter.Circle(point, random.Range(2f, 4.5f), new Rgba(0.14f, 0.12f, 0.17f, 0.8f));
                    });
                    Scatter(chunk, 400f, 150f, 6, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        if (random.Chance(0.5f) && Distance(point, 160f) >= 160f && !NearSanctuary(point, 0f))
                            painter.Crack(point, random.Angle(), random.Range(4, 10), ref random, new Rgba(0.035f, 0.03f, 0.045f, 0.8f), 1.4f, 13f);
                    });
                    break;
                case SurvivorFloorLayer.Surface:
                    PaintHaze(painter, chunk);
                    OwnedTears(chunk, tear => PaintRings(painter, tear));
                    break;
                case SurvivorFloorLayer.Structure:
                    PaintFissures(painter, chunk);
                    OwnedTears(chunk, tear => PaintTear(painter, tear));
                    foreach (Fragment? candidate in fragments.Near)
                    {
                        if (candidate is Fragment fragment && chunk.HasPoint(fragment.Center))
                            PaintFragment(painter, fragment);
                    }

                    break;
                case SurvivorFloorLayer.Detail:
                    OwnedTears(chunk, tear => PaintDebris(painter, tear));
                    Scatter(chunk, 70f, 30f, 7, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        float distance = Distance(point, 140f);
                        if (distance < 140f && distance > 45f && random.Chance(0.18f))
                            painter.Shard(point, random.Range(10f, 22f), random.Range(12f, 22f), random.Seed(), new Rgba(0.12f, 0.105f, 0.14f), new Rgba(0.2f, 0.17f, 0.25f, 0.9f));
                    });
                    Scatter(chunk, 50f, 22f, 8, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        if (Distance(point, 32f) < 32f && random.Chance(0.25f))
                            Crystals(painter, point, ref random);
                    });
                    break;
            }
        }

        public override void PaintSanctuary(SurvivorFloorPainter painter)
        {
            SurvivorFloorRandom random = Random(21);
            painter.FillBlob(Vector2.Zero, 505f, random.Seed(), new Rgba(0.105f, 0.095f, 0.125f), 48, 0.03f);
            for (int i = 0; i < 30; i++)
            {
                Vector2 point = SurvivorMath.FromAngle(random.Angle()) * MathF.Sqrt(random.Value()) * 430f;
                painter.SoftBlob(point, random.Range(50f, 100f), random.Seed(), new Rgba(0.13f, 0.12f, 0.155f, 0.4f), 4);
            }

            for (int i = 0; i < 160; i++)
            {
                Vector2 point = SurvivorMath.FromAngle(random.Angle()) * MathF.Sqrt(random.Value()) * 480f;
                painter.Circle(point, random.Range(1.5f, 3.5f), new Rgba(0.17f, 0.155f, 0.2f, 0.8f));
            }

            painter.Canvas.Arc(Vector2.Zero, 505f, 0f, SurvivorMath.Tau, 128, new Rgba(0.04f, 0.03f, 0.05f, 0.9f), 4f, true);
            painter.Canvas.Arc(Vector2.Zero, 498f, 0f, SurvivorMath.Tau, 128, new Rgba(Glow, 0.35f), 2f, true);
            Span<Vector2> ward = stackalloc Vector2[2];
            Vector2[] anchors = new Vector2[6];
            for (int k = 0; k < anchors.Length; k++)
                anchors[k] = SurvivorMath.FromAngle((k * SurvivorMath.Tau / anchors.Length) - (SurvivorMath.Pi / 2f)) * 460f;

            for (int k = 0; k < anchors.Length; k++)
            {
                ward[0] = anchors[k];
                ward[1] = anchors[(k + 1) % anchors.Length];
                painter.GlowLine(ward, new Rgba(Glow, 0.3f), 1.2f);
            }

            foreach (Vector2 anchor in anchors)
            {
                painter.SoftBlob(anchor, 60f, random.Seed(), new Rgba(Glow, 0.14f), 4);
                painter.Shard(anchor, 16f, 10f, random.Seed(), Stone, StoneEdge);
                Crystals(painter, anchor, ref random);
            }

            painter.SoftBlob(Vector2.Zero, 70f, random.Seed(), new Rgba(Glow, 0.16f), 4);
            Crystals(painter, Vector2.Zero, ref random);
        }

        private Region CreateRegion(int x, int y)
        {
            Region region = new();
            // Odd cells read their even neighbors, so the layout does not depend on the order cells are visited in.
            if (((x + y) & 1) != 0)
                region.Around = new[] { regions.Get(x - 1, y), regions.Get(x + 1, y), regions.Get(x, y - 1), regions.Get(x, y + 1) };

            SurvivorFloorRandom cell = new(x, y, Seed + 41);
            Vector2 center = (new Vector2(x + 0.5f, y + 0.5f) * TearSpacing) + new Vector2(cell.Range(-400f, 400f), cell.Range(-400f, 400f));
            if (cell.Chance(0.65f) && !NearSanctuary(center, 500f) && region.Distance(center, 400f) >= 400f)
                AddTear(region, center, ref cell);

            region.Around = Array.Empty<Region>();
            return region;
        }

        private Fragment? CreateFragment(int x, int y)
        {
            SurvivorFloorRandom cell = new(x, y, Seed + 43);
            Vector2 center = (new Vector2(x + 0.5f, y + 0.5f) * FragmentSpacing) + new Vector2(cell.Range(-300f, 300f), cell.Range(-300f, 300f));
            if (!cell.Chance(0.45f) || NearSanctuary(center, 400f))
                return null;

            regions.Focus(new SurvivorRect(center, Vector2.Zero).Grow(300f));
            return Distance(center, 300f) >= 300f ? new Fragment(center, cell.Range(0, 3), cell.Seed()) : null;
        }

        private float Distance(Vector2 point, float limit)
        {
            float distance = limit;
            foreach (Region region in regions.Near)
                distance = region.Paths.Distance(point, distance);

            return distance;
        }

        private void OwnedTears(SurvivorRect chunk, Action<Tear> draw)
        {
            foreach (Region region in regions.Near)
            {
                if (region.Tear is Tear tear && chunk.HasPoint(tear.Center))
                    draw(tear);
            }
        }

        private static void AddTear(Region region, Vector2 center, ref SurvivorFloorRandom random)
        {
            float angle = random.Angle();
            region.Tear = new Tear(center, angle, random.Seed());
            foreach (float arm in new[] { angle, angle + SurvivorMath.Pi + random.Range(-0.4f, 0.4f) })
            {
                Fissure main = Walk(region, center, center + (SurvivorMath.FromAngle(arm) * 26f), arm, random.Range(22, 34), 14f, ref random);
                if (main.Points.Count > 12)
                {
                    int middle = main.Points.Count / 2;
                    region.Add(Walk(region, center, main.Points[middle], arm + ((random.Chance(0.5f) ? 1f : -1f) * 0.8f), 6, 6f, ref random));
                }

                region.Add(main);
            }
        }

        private static Fissure Walk(Region region, Vector2 center, Vector2 start, float angle, int steps, float width, ref SurvivorFloorRandom random)
        {
            List<Vector2> points = new() { start };
            List<float> widths = new() { width };
            Vector2 point = start;
            for (int i = 1; i <= steps; i++)
            {
                angle += random.Range(-0.35f, 0.35f);
                point += SurvivorMath.FromAngle(angle) * random.Range(18f, 34f);
                if (Vector2.Distance(point, center) > FissureReach || NearSanctuary(point, 80f))
                    break;

                float taper = 1f - (i / (float)steps);
                bool joins = i > 3 && region.Distance(point, 40f) < 40f;
                points.Add(point);
                widths.Add(MathF.Max(1.5f, ((8f + (5f * MathF.Sin((i * 0.7f) + random.Value()))) * (0.35f + (0.65f * taper))) + ((width - 8f) * MathF.Max(0f, 1f - (i / 4f)))));
                if (joins)
                    break;
            }

            return new Fissure(points, widths);
        }

        private void PaintHaze(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            foreach (Fissure fissure in regions.Near.SelectMany(region => region.Fissures))
            {
                for (int i = 0; i < fissure.Points.Count; i += 2)
                {
                    if (chunk.HasPoint(fissure.Points[i]))
                        painter.SoftBlob(fissure.Points[i], 55f, Seed + i, new Rgba(Glow, 0.06f), 4);
                }
            }
        }

        private void PaintRings(SurvivorFloorPainter painter, Tear tear)
        {
            SurvivorFloorRandom random = new(tear.Seed, 1, 2);
            painter.SoftBlob(tear.Center, 110f, tear.Seed, new Rgba(Glow, 0.16f), 5);
            Span<Vector2> arc = stackalloc Vector2[40];
            Span<Vector2> lit = stackalloc Vector2[40];
            foreach (float radius in new[] { 120f, 190f, 270f })
            {
                float start = random.Angle();
                for (int i = 0; i < arc.Length; i++)
                {
                    float angle = start + (3.2f * i / (arc.Length - 1));
                    float r = radius + random.Range(-3f, 3f);
                    arc[i] = tear.Center + new Vector2(MathF.Cos(angle) * r, MathF.Sin(angle) * r * 0.9f);
                    lit[i] = arc[i] + new Vector2(0f, 2f);
                }

                painter.Line(arc, new Rgba(0.03f, 0.025f, 0.04f, 0.8f), 2f);
                painter.Line(lit, new Rgba(0.17f, 0.15f, 0.21f, 0.55f), 1.2f);
            }
        }

        private void PaintFissures(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            foreach (Fissure fissure in regions.Near.SelectMany(region => region.Fissures))
            {
                for (int from = 0; from < fissure.Points.Count - 1; from += PieceLength)
                {
                    if (!chunk.HasPoint(fissure.Points[from]))
                        continue;

                    int to = Math.Min(fissure.Points.Count - 1, from + PieceLength);
                    painter.Polygon(painter.Ribbon(fissure.Points, fissure.Widths, from, to, 6f), Rim);
                    painter.Polygon(painter.Ribbon(fissure.Points, fissure.Widths, from, to, 2f), Edge);
                    painter.Polygon(painter.Ribbon(fissure.Points, fissure.Widths, from, to, 0f), Void);
                    SurvivorFloorRandom random = new(from, fissure.Points.Count, Seed + 47);
                    for (int i = from; i < to; i++)
                    {
                        for (int k = 0; k < 2; k++)
                        {
                            Vector2 point = Vector2.Lerp(fissure.Points[i], fissure.Points[i + 1], random.Value());
                            painter.Circle(point + random.Spread(0.6f), random.Range(0.5f, 1.1f), Star);
                        }
                    }
                }
            }
        }

        private static void PaintTear(SurvivorFloorPainter painter, Tear tear)
        {
            SurvivorFloorRandom random = new(tear.Seed, 3, 4);
            painter.FillBlob(tear.Center, 34f, tear.Seed, Edge, 14, 0.3f, 0.7f, tear.Angle);
            painter.FillBlob(tear.Center, 30f, tear.Seed, Void, 14, 0.3f, 0.7f, tear.Angle);
            for (int i = 0; i < 24; i++)
            {
                Vector2 offset = SurvivorMath.FromAngle(random.Angle()) * random.Range(0f, 20f);
                painter.Circle(tear.Center + (offset.Rotated(tear.Angle) * new Vector2(1f, 0.6f)), random.Range(0.5f, 1.3f), new Rgba(0.9f, 0.8f, 1f, 0.85f));
            }
        }

        private void PaintDebris(SurvivorFloorPainter painter, Tear tear)
        {
            SurvivorFloorRandom random = new(tear.Seed, 5, 6);
            float spin = random.Angle();
            for (int i = 0; i < 34; i++)
            {
                float t = i / 33f;
                float angle = spin + (t * 3.6f) + random.Range(-0.15f, 0.15f);
                float radius = 70f + (t * 300f) + random.Range(-12f, 12f);
                Vector2 point = tear.Center + new Vector2(MathF.Cos(angle) * radius, MathF.Sin(angle) * radius * 0.9f);
                if (Distance(point, 20f) < 20f)
                    continue;

                painter.Shard(point, (2f + (t * 9f)) * random.Range(0.7f, 1.3f), ((1f - t) * 18f) + 4f, random.Seed(), Stone, StoneEdge);
            }
        }

        private static void Crystals(SurvivorFloorPainter painter, Vector2 point, ref SurvivorFloorRandom random)
        {
            Span<Vector2> body = stackalloc Vector2[5];
            int count = random.Range(2, 5);
            for (int k = 0; k < count; k++)
            {
                float angle = random.Angle();
                float length = random.Range(12f, 22f);
                float width = random.Range(5f, 8f);
                Vector2 along = SurvivorMath.FromAngle(angle);
                Vector2 across = new(-along.Y, along.X);
                float shaft = length * 0.7f;
                body[0] = point - (across * width / 2f);
                body[1] = point + (along * shaft) - (across * width / 2f);
                body[2] = point + (along * length);
                body[3] = point + (along * shaft) + (across * width / 2f);
                body[4] = point + (across * width / 2f);
                painter.Polygon(body, new Rgba(0.36f, 0.22f, 0.56f, 0.95f));
                body[0] = point;
                body[1] = point + (along * shaft);
                painter.Polygon(body, new Rgba(0.6f, 0.42f, 0.88f, 0.95f));
            }
        }

        private static void PaintFragment(SurvivorFloorPainter painter, Fragment fragment)
        {
            SurvivorFloorRandom random = new(fragment.Seed, 7, 8);
            int count = random.Range(13, 18);
            float step = random.Range(26f, 34f);
            float angle = random.Angle();
            float widest = random.Range(45f, 60f);
            List<Vector2> spine = new();
            Vector2 point = fragment.Center - (SurvivorMath.FromAngle(angle) * step * (count - 1) / 2f);
            for (int i = 0; i < count; i++)
            {
                spine.Add(point);
                angle += random.Range(-0.4f, 0.4f);
                point += SurvivorMath.FromAngle(angle) * step;
            }

            Vector2[] outline = new Vector2[count * 2];
            for (int i = 0; i < count; i++)
            {
                Vector2 tangent = Vector2.Normalize(spine[Math.Min(count - 1, i + 1)] - spine[Math.Max(0, i - 1)]);
                Vector2 normal = new(-tangent.Y, tangent.X);
                float half = widest * MathF.Pow(MathF.Max(0f, MathF.Sin(SurvivorMath.Pi * i / (count - 1))), 0.7f);
                outline[i] = spine[i] + (normal * MathF.Max(1f, half * random.Range(0.55f, 1.2f)));
                outline[(count * 2) - 1 - i] = spine[i] - (normal * MathF.Max(1f, half * random.Range(0.55f, 1.2f)));
            }

            Vector2[][] pieces = new Vector2[count - 1][];
            for (int i = 0; i < count - 1; i++)
                pieces[i] = new[] { outline[i], outline[i + 1], outline[(count * 2) - 2 - i], outline[(count * 2) - 1 - i] };

            foreach (int tip in new[] { 0, count - 1 })
            {
                Vector2 away = Vector2.Normalize(spine[tip] - spine[tip == 0 ? 1 : count - 2]);
                painter.Crack(spine[tip], MathF.Atan2(away.Y, away.X), random.Range(5, 9), ref random, new Rgba(0.02f, 0.01f, 0.035f, 0.9f), 2f, 16f);
            }

            painter.Outline(outline, new Rgba(Glow, 0.1f), 22f);
            painter.Outline(outline, Rim, 8f);
            Rgba ground = fragment.Kind switch
            {
                0 => SurvivorCryptFloor.Ground,
                1 => SurvivorGroveFloor.Ground,
                _ => SurvivorEmberFloor.Ground,
            };
            painter.Polygon(outline, ground);
            switch (fragment.Kind)
            {
                case 0:
                    CryptPiece(painter, fragment, pieces, ref random);
                    break;
                case 1:
                    GrovePiece(painter, spine, pieces, ref random);
                    break;
                default:
                    EmberPiece(painter, fragment, pieces, ref random);
                    break;
            }

            painter.Outline(outline, new Rgba(0.02f, 0.01f, 0.04f, 0.75f), 3f);
            painter.Outline(outline, Edge, 1.5f);
            for (int i = 0; i < 12; i++)
            {
                Vector2 rim = outline[random.Range(0, outline.Length)];
                Vector2 away = rim - fragment.Center;
                Vector2 crumb = rim + (Vector2.Normalize(away) * random.Range(8f, 30f)) + random.Spread(6f);
                painter.Shard(crumb, random.Range(3f, 7f), 8f, random.Seed(), Stone, StoneEdge);
            }
        }

        private static void Fill(SurvivorFloorPainter painter, ReadOnlySpan<Vector2> shape, Vector2[][] pieces, Rgba color)
        {
            foreach (Vector2[] piece in pieces)
            {
                Span<Vector2> part = painter.Clip(shape, piece);
                if (part.Length >= 3)
                    painter.Polygon(part, color);
            }
        }

        private static bool Inside(Vector2[][] pieces, Vector2 point)
        {
            foreach (Vector2[] piece in pieces)
            {
                if (SurvivorFloorPainter.Inside(piece, point))
                    return true;
            }

            return false;
        }

        private static void CryptPiece(SurvivorFloorPainter painter, Fragment fragment, Vector2[][] pieces, ref SurvivorFloorRandom random)
        {
            float angle = random.Angle();
            Span<Vector2> stone = stackalloc Vector2[4];
            for (int row = -4; row <= 4; row++)
            {
                float shift = random.Range(0f, 120f);
                for (int column = -3; column <= 3; column++)
                {
                    Vector2 origin = new((column * 128f) - shift, row * 64f);
                    stone[0] = origin + new Vector2(1.5f, 1.5f);
                    stone[1] = origin + new Vector2(126.5f, 1.5f);
                    stone[2] = origin + new Vector2(126.5f, 62.5f);
                    stone[3] = origin + new Vector2(1.5f, 62.5f);
                    for (int i = 0; i < 4; i++)
                        stone[i] = fragment.Center + stone[i].Rotated(angle);

                    Fill(painter, stone, pieces, SurvivorFloorPainter.Mix(new Rgba(0.1f, 0.097f, 0.11f), new Rgba(0.125f, 0.12f, 0.133f), random.Value()));
                }
            }

            painter.Candle(fragment.Center + random.Spread(6f), 90f, random.Seed());
        }

        private static void GrovePiece(SurvivorFloorPainter painter, List<Vector2> spine, Vector2[][] pieces, ref SurvivorFloorRandom random)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 point = spine[random.Range(0, spine.Count)] + random.Spread(20f);
                Vector2[] patch = painter.Blob(point, random.Range(30f, 55f), random.Seed()).ToArray();
                Fill(painter, patch, pieces, random.Chance(0.5f) ? new Rgba(0.085f, 0.13f, 0.085f, 0.6f) : new Rgba(0.095f, 0.085f, 0.06f, 0.6f));
            }

            for (int i = 0; i < 90; i++)
            {
                Vector2 point = spine[random.Range(0, spine.Count)] + random.Spread(25f);
                if (!Inside(pieces, point))
                    continue;

                if (random.Chance(0.5f))
                    painter.Tufts(point, ref random, 1, new Rgba(0.22f, 0.42f, 0.27f, 0.75f));
                else
                    painter.Leaves(point, ref random, 1, 2f, 0.5f);
            }
        }

        private static void EmberPiece(SurvivorFloorPainter painter, Fragment fragment, Vector2[][] pieces, ref SurvivorFloorRandom random)
        {
            const float radius = 40f;
            float width = radius * MathF.Sqrt(3f);
            Span<Vector2> cell = stackalloc Vector2[6];
            for (int row = -4; row <= 4; row++)
            {
                for (int column = -4; column <= 4; column++)
                {
                    Vector2 center = fragment.Center + new Vector2((column * width) + ((row & 1) != 0 ? width / 2f : 0f), row * radius * 1.5f);
                    for (int k = 0; k < 6; k++)
                        cell[k] = center + (SurvivorMath.FromAngle((SurvivorMath.Pi / 6f) + (k * SurvivorMath.Pi / 3f)) * radius * 0.93f) + random.Spread(2f);

                    Fill(painter, cell, pieces, SurvivorFloorPainter.Mix(new Rgba(0.075f, 0.066f, 0.062f), new Rgba(0.11f, 0.095f, 0.085f), random.Value()));
                }
            }
        }

        private sealed class Region
        {
            public Tear? Tear { get; set; }

            public List<Fissure> Fissures { get; } = new();

            public SurvivorFloorPaths Paths { get; } = new();

            public Region[] Around { get; set; } = Array.Empty<Region>();

            public void Add(Fissure fissure)
            {
                Fissures.Add(fissure);
                Paths.Add(fissure.Points, fissure.Widths);
            }

            public float Distance(Vector2 point, float limit)
            {
                float distance = Paths.Distance(point, limit);
                foreach (Region region in Around)
                    distance = region.Paths.Distance(point, distance);

                return distance;
            }
        }

        private sealed class Fissure
        {
            public Fissure(List<Vector2> points, List<float> widths)
            {
                Points = points;
                Widths = widths;
            }

            public List<Vector2> Points { get; }

            public List<float> Widths { get; }
        }

        private readonly struct Tear
        {
            public Tear(Vector2 center, float angle, int seed)
            {
                Center = center;
                Angle = angle;
                Seed = seed;
            }

            public Vector2 Center { get; }

            public float Angle { get; }

            public int Seed { get; }
        }

        private readonly struct Fragment
        {
            public Fragment(Vector2 center, int kind, int seed)
            {
                Center = center;
                Kind = kind;
                Seed = seed;
            }

            public Vector2 Center { get; }

            public int Kind { get; }

            public int Seed { get; }
        }
    }
}
