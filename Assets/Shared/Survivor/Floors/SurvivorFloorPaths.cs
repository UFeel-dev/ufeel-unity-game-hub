using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorFloorPaths
    {
        private const float Cell = 128f;

        private readonly Dictionary<long, List<int>> buckets = new();
        private readonly List<Segment> segments = new();
        private Vector2 minimum = new(float.PositiveInfinity);
        private Vector2 maximum = new(float.NegativeInfinity);

        public void Add(IReadOnlyList<Vector2> points, IReadOnlyList<float>? widths = null)
        {
            for (int i = 0; i < points.Count - 1; i++)
            {
                int index = segments.Count;
                segments.Add(new Segment(points[i], points[i + 1], widths?[i] ?? 0f, widths?[i + 1] ?? 0f));
                Vector2 min = Vector2.Min(points[i], points[i + 1]);
                Vector2 max = Vector2.Max(points[i], points[i + 1]);
                minimum = Vector2.Min(minimum, min);
                maximum = Vector2.Max(maximum, max);
                for (int y = Bucket(min.Y); y <= Bucket(max.Y); y++)
                {
                    for (int x = Bucket(min.X); x <= Bucket(max.X); x++)
                    {
                        long key = Key(x, y);
                        if (!buckets.TryGetValue(key, out List<int>? list))
                        {
                            list = new List<int>();
                            buckets[key] = list;
                        }

                        list.Add(index);
                    }
                }
            }
        }

        public float Distance(Vector2 point, float limit) => Distance(point, limit, out _);

        public float Distance(Vector2 point, float limit, out float width)
        {
            float best = limit;
            width = 0f;
            if (point.X < minimum.X - limit || point.Y < minimum.Y - limit || point.X > maximum.X + limit || point.Y > maximum.Y + limit)
                return best;

            for (int y = Bucket(point.Y - limit); y <= Bucket(point.Y + limit); y++)
            {
                for (int x = Bucket(point.X - limit); x <= Bucket(point.X + limit); x++)
                {
                    if (!buckets.TryGetValue(Key(x, y), out List<int>? list))
                        continue;

                    foreach (int index in list)
                    {
                        Segment segment = segments[index];
                        Vector2 along = segment.To - segment.From;
                        float length = along.LengthSquared();
                        float t = length > 0f ? Math.Clamp(Vector2.Dot(point - segment.From, along) / length, 0f, 1f) : 0f;
                        float distance = Vector2.Distance(point, segment.From + (along * t));
                        if (distance < best)
                        {
                            best = distance;
                            width = SurvivorMath.Lerp(segment.FromWidth, segment.ToWidth, t);
                        }
                    }
                }
            }

            return best;
        }

        private static int Bucket(float value) => (int)MathF.Floor(value / Cell);

        private static long Key(int x, int y) => ((long)x << 32) | (uint)y;

        private readonly struct Segment
        {
            public Segment(Vector2 from, Vector2 to, float fromWidth, float toWidth)
            {
                From = from;
                To = to;
                FromWidth = fromWidth;
                ToWidth = toWidth;
            }

            public Vector2 From { get; }

            public Vector2 To { get; }

            public float FromWidth { get; }

            public float ToWidth { get; }
        }
    }
}
