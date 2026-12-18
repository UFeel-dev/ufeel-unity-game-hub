using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorFloorPainter
    {
        private static readonly Rgba[] LeafColors =
        {
            new(0.42f, 0.34f, 0.16f, 0.5f),
            new(0.36f, 0.22f, 0.12f, 0.5f),
            new(0.26f, 0.34f, 0.16f, 0.5f),
            new(0.48f, 0.4f, 0.2f, 0.5f),
        };

        private Vector2[] shape = new Vector2[64];
        private Vector2[] clipped = new Vector2[64];
        private Vector2[] swap = new Vector2[64];

        public IUiCanvas Canvas { get; set; } = null!;

        public static Rgba Shade(float r, float g, float b, float a = 1f) => new(r, g, b, a);

        public static float Lerp(float from, float to, float weight) => from + ((to - from) * weight);

        public static Rgba Mix(Rgba from, Rgba to, float weight) => from.Lerp(to, Math.Clamp(weight, 0f, 1f));

        public static Rgba Lift(Rgba color, float amount, float alpha) => new(color.R + amount, color.G + amount, color.B + amount, alpha);

        public void Polygon(ReadOnlySpan<Vector2> points, Rgba color) => Canvas.Polygon(points, color);

        public void Line(ReadOnlySpan<Vector2> points, Rgba color, float width)
        {
            if (points.Length == 2)
                Canvas.Line(points[0], points[1], color, width);
            else
                Canvas.Polyline(points, color, width);
        }

        public void Segment(Vector2 from, Vector2 to, Rgba color, float width) => Canvas.Line(from, to, color, width);

        public void Circle(Vector2 center, float radius, Rgba color) => Canvas.Circle(center, radius, color);

        public void Sector(Vector2 center, float inner, float outer, float from, float to, Rgba color, int steps = 6)
        {
            Span<Vector2> points = Buffer(ref shape, (steps + 1) * 2);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 direction = SurvivorMath.FromAngle(Lerp(from, to, i / (float)steps));
                points[i] = center + (direction * outer);
                points[(steps * 2) + 1 - i] = center + (direction * inner);
            }

            Canvas.Polygon(points, color);
        }

        public void Outline(ReadOnlySpan<Vector2> points, Rgba color, float width)
        {
            Span<Vector2> closed = Buffer(ref swap, points.Length + 1);
            points.CopyTo(closed);
            closed[points.Length] = points[0];
            Canvas.Polyline(closed, color, width);
        }

        public Span<Vector2> Blob(Vector2 center, float radius, int seed, int count = 12, float wobble = 0.28f, float squash = 1f, float rotation = 0f)
        {
            Span<Vector2> points = Buffer(ref shape, count);
            SurvivorFloorRandom random = new(seed, 7, 11);
            float p0 = random.Angle();
            float p1 = random.Angle();
            float p2 = random.Angle();
            float cos = MathF.Cos(rotation);
            float sin = MathF.Sin(rotation);
            for (int i = 0; i < count; i++)
            {
                float angle = i * SurvivorMath.Tau / count;
                float k = 1f + (wobble * ((0.6f * MathF.Sin((2f * angle) + p0)) + (0.3f * MathF.Sin((3f * angle) + p1)) + (0.2f * MathF.Sin((5f * angle) + p2))));
                float x = MathF.Cos(angle) * radius * k;
                float y = MathF.Sin(angle) * radius * k * squash;
                points[i] = center + new Vector2((x * cos) - (y * sin), (x * sin) + (y * cos));
            }

            return points;
        }

        public void FillBlob(Vector2 center, float radius, int seed, Rgba color, int count = 12, float wobble = 0.28f, float squash = 1f, float rotation = 0f)
        {
            Canvas.Polygon(Blob(center, radius, seed, count, wobble, squash, rotation), color);
        }

        public void SoftBlob(Vector2 center, float radius, int seed, Rgba color, int layers = 4, float squash = 1f, float rotation = 0f)
        {
            Rgba layer = new(color, color.A / layers * 1.6f);
            for (int k = 0; k < layers; k++)
                Canvas.Polygon(Blob(center, radius * (1f - (k / (float)layers * 0.55f)), seed, 12, 0.28f, squash, rotation), layer);
        }

        public void Glow(Vector2 center, float radius, Rgba color) => Canvas.Glow(center, radius, color, false);

        public void GlowLine(ReadOnlySpan<Vector2> points, Rgba color, float width)
        {
            Line(points, new Rgba(color, color.A * 0.12f), width * 5f);
            Line(points, new Rgba(color, color.A * 0.25f), width * 2.5f);
            Line(points, color, width);
        }

        public void Crack(Vector2 start, float angle, int steps, ref SurvivorFloorRandom random, Rgba color, float width, float step = 12f)
        {
            Span<Vector2> points = Buffer(ref shape, steps + 1);
            points[0] = start;
            for (int i = 1; i <= steps; i++)
            {
                angle += random.Range(-0.5f, 0.5f);
                points[i] = points[i - 1] + (SurvivorMath.FromAngle(angle) * step);
            }

            Line(points, color, width);
        }

        public Span<Vector2> Chipped(Vector2 position, Vector2 size, ref SurvivorFloorRandom random, float amount)
        {
            Span<Vector2> points = Buffer(ref shape, 8);
            Span<float> cut = stackalloc float[4];
            for (int i = 0; i < 4; i++)
                cut[i] = random.Chance(0.35f) ? random.Range(0f, amount) : 0f;

            float x = position.X;
            float y = position.Y;
            float w = size.X;
            float h = size.Y;
            points[0] = new Vector2(x + cut[0], y);
            points[1] = new Vector2(x + w - cut[1], y);
            points[2] = new Vector2(x + w, y + cut[1]);
            points[3] = new Vector2(x + w, y + h - cut[2]);
            points[4] = new Vector2(x + w - cut[2], y + h);
            points[5] = new Vector2(x + cut[3], y + h);
            points[6] = new Vector2(x, y + h - cut[3]);
            points[7] = new Vector2(x, y + cut[0]);
            return points;
        }

        public Span<Vector2> Ribbon(IReadOnlyList<Vector2> path, IReadOnlyList<float> widths, int from, int to, float extra)
        {
            int count = to - from + 1;
            Span<Vector2> points = Buffer(ref shape, count * 2);
            for (int i = from; i <= to; i++)
            {
                Vector2 before = path[Math.Max(0, i - 1)];
                Vector2 after = path[Math.Min(path.Count - 1, i + 1)];
                Vector2 tangent = after - before;
                float length = tangent.Length();
                Vector2 normal = length > 0f ? new Vector2(-tangent.Y, tangent.X) / length : Vector2.UnitY;
                float half = (widths[i] + extra) / 2f;
                points[i - from] = path[i] + (normal * half);
                points[(count * 2) - 1 - (i - from)] = path[i] - (normal * half);
            }

            return points;
        }

        public Span<Vector2> Clip(ReadOnlySpan<Vector2> subject, ReadOnlySpan<Vector2> convex)
        {
            Span<Vector2> output = Buffer(ref clipped, (subject.Length + convex.Length) * 2);
            Span<Vector2> input = Buffer(ref swap, (subject.Length + convex.Length) * 2);
            subject.CopyTo(output);
            int count = subject.Length;
            float orientation = MathF.Sign(Area(convex));
            for (int edge = 0; edge < convex.Length && count > 0; edge++)
            {
                Vector2 a = convex[edge];
                Vector2 b = convex[(edge + 1) % convex.Length];
                output.Slice(0, count).CopyTo(input);
                int inputCount = count;
                count = 0;
                for (int i = 0; i < inputCount; i++)
                {
                    Vector2 current = input[i];
                    Vector2 previous = input[(i + inputCount - 1) % inputCount];
                    bool currentInside = Side(a, b, current) * orientation >= 0f;
                    bool previousInside = Side(a, b, previous) * orientation >= 0f;
                    if (currentInside != previousInside)
                        output[count++] = Intersection(a, b, previous, current);

                    if (currentInside)
                        output[count++] = current;
                }
            }

            return output.Slice(0, count);
        }

        public static bool Inside(ReadOnlySpan<Vector2> convex, Vector2 point)
        {
            float orientation = MathF.Sign(Area(convex));
            for (int i = 0; i < convex.Length; i++)
            {
                if (Side(convex[i], convex[(i + 1) % convex.Length], point) * orientation < 0f)
                    return false;
            }

            return true;
        }

        public void Candle(Vector2 position, float pool, int seed)
        {
            Glow(position, pool, new Rgba(1f, 0.62f, 0.28f, 0.24f));
            SoftBlob(position + new Vector2(2f, 8f), 9f, seed, new Rgba(0.85f, 0.8f, 0.65f, 0.5f), 3);
            Span<Vector2> body = Buffer(ref shape, 4);
            body[0] = position + new Vector2(-3f, -2f);
            body[1] = position + new Vector2(3f, -2f);
            body[2] = position + new Vector2(3f, 9f);
            body[3] = position + new Vector2(-3f, 9f);
            Canvas.Polygon(body, new Rgba(0.86f, 0.82f, 0.68f, 0.95f));
            Canvas.Circle(position + new Vector2(0f, -6f), 6f, new Rgba(1f, 0.7f, 0.3f, 0.25f));
            Canvas.Circle(position + new Vector2(0f, -6f), 2.6f, new Rgba(1f, 0.82f, 0.45f));
        }

        public void Mushroom(Vector2 position, float radius)
        {
            Canvas.Circle(position + new Vector2(2f, 3f), radius * 1.05f, new Rgba(0f, 0f, 0f, 0.35f));
            Canvas.Circle(position, radius, new Rgba(0.62f, 0.52f, 0.4f));
            Canvas.Circle(position - new Vector2(radius * 0.25f, radius * 0.3f), radius * 0.45f, new Rgba(0.78f, 0.7f, 0.58f, 0.8f));
        }

        public void Leaf(Vector2 position, float angle, float size, Rgba color)
        {
            Span<Vector2> points = Buffer(ref shape, 4);
            Vector2 along = SurvivorMath.FromAngle(angle) * size;
            Vector2 across = new Vector2(-along.Y, along.X) * 0.42f;
            points[0] = position + along;
            points[1] = position + across;
            points[2] = position - along;
            points[3] = position - across;
            Canvas.Polygon(points, color);
        }

        public void Leaves(Vector2 position, ref SurvivorFloorRandom random, int count, float spread, float alpha)
        {
            for (int i = 0; i < count; i++)
                Leaf(position + random.Spread(spread), random.Angle(), 6f, new Rgba(LeafColors[random.Range(0, LeafColors.Length)], alpha));
        }

        public void Tufts(Vector2 position, ref SurvivorFloorRandom random, int count, Rgba color)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 tuft = position + random.Spread(10f);
                for (int blade = -1; blade <= 1; blade++)
                    Canvas.Line(tuft + new Vector2(blade * 2f, 0f), tuft + new Vector2((blade * 5f) + random.Range(-2f, 2f), -random.Range(8f, 14f)), color, 2f);
            }
        }

        public void Fern(Vector2 position, ref SurvivorFloorRandom random)
        {
            Rgba stem = new(0.16f, 0.33f, 0.19f, 0.85f);
            Rgba leaflet = new(0.17f, 0.36f, 0.2f, 0.75f);
            float start = random.Angle();
            int fronds = random.Range(4, 7);
            for (int k = 0; k < fronds; k++)
            {
                float angle = start + (k * SurvivorMath.Tau / 5f) + random.Range(-0.2f, 0.2f);
                float length = random.Range(26f, 40f);
                int count = (int)(length / 4f);
                Span<Vector2> points = Buffer(ref shape, count);
                for (int i = 0; i < count; i++)
                {
                    float t = i * 4f;
                    points[i] = position + (SurvivorMath.FromAngle(angle + (0.25f * MathF.Sin(t / 3f))) * t);
                }

                Canvas.Polyline(points, stem, 2f);
                Vector2 direction = SurvivorMath.FromAngle(angle);
                for (float t = 8f; t < length; t += 6f)
                {
                    Vector2 point = position + (direction * t);
                    Canvas.Line(point, point + (SurvivorMath.FromAngle(angle + 1.1f) * 7f), leaflet, 1.5f);
                    Canvas.Line(point, point + (SurvivorMath.FromAngle(angle - 1.1f) * 7f), leaflet, 1.5f);
                }
            }
        }

        public void Clover(Vector2 position, ref SurvivorFloorRandom random, Rgba color)
        {
            float start = random.Range(0f, 1f);
            for (int i = 0; i < 3; i++)
                Canvas.Circle(position + (SurvivorMath.FromAngle((i * SurvivorMath.Tau / 3f) + start) * 3f), 3f, color);
        }

        public void Flower(Vector2 position, Rgba petals)
        {
            for (int i = 0; i < 5; i++)
                Canvas.Circle(position + (SurvivorMath.FromAngle(i * SurvivorMath.Tau / 5f) * 3f), 2.3f, petals);

            Canvas.Circle(position, 1.6f, new Rgba(1f, 0.9f, 0.45f, 0.9f));
        }

        public void Pebble(Vector2 position, float radius, int seed, Rgba color)
        {
            FillBlob(position, radius, seed, color, 6, 0.3f);
        }

        public void Bone(Vector2 position, float angle, Rgba color)
        {
            Vector2 axis = SurvivorMath.FromAngle(angle) * 8f;
            Canvas.Line(position - axis, position + axis, color, 2.5f);
            Canvas.Circle(position - axis, 2.6f, color);
            Canvas.Circle(position + axis, 2.6f, color);
        }

        public void Shard(Vector2 position, float size, float lift, int seed, Rgba color, Rgba edge)
        {
            SoftBlob(position + new Vector2(5f, lift), size, seed + 1, new Rgba(0f, 0f, 0f, 0.45f), 3, 0.6f);
            Span<Vector2> points = Blob(position, size, seed, 6, 0.3f, 1f, seed * 0.37f);
            Canvas.Polygon(points, color);
            Canvas.Polyline(points.Slice(3, 3), edge, 1.5f);
        }

        private static float Area(ReadOnlySpan<Vector2> points)
        {
            float sum = 0f;
            for (int i = 0; i < points.Length; i++)
                sum += points[i].Cross(points[(i + 1) % points.Length]);

            return sum;
        }

        private static float Side(Vector2 a, Vector2 b, Vector2 point) => (b - a).Cross(point - a);

        private static Vector2 Intersection(Vector2 a, Vector2 b, Vector2 from, Vector2 to)
        {
            Vector2 edge = b - a;
            Vector2 segment = to - from;
            float denominator = edge.Cross(segment);
            if (MathF.Abs(denominator) < 0.000001f)
                return to;

            float t = (a - from).Cross(edge) / -denominator;
            return from + (segment * t);
        }

        private static Span<Vector2> Buffer(ref Vector2[] buffer, int count)
        {
            if (buffer.Length < count)
                buffer = new Vector2[Math.Max(count, buffer.Length * 2)];

            return buffer.AsSpan(0, count);
        }
    }
}
