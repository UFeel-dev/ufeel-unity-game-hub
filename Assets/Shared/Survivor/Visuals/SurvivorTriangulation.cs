using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public static class SurvivorTriangulation
    {
        public static int Triangulate(ReadOnlySpan<Vector2> points, Span<int> triangles, Span<int> work)
        {
            int count = points.Length;
            if (count < 3)
                return 0;

            float area = SignedArea(points);
            if (area == 0f)
                return 0;

            float sign = area > 0f ? 1f : -1f;
            for (int i = 0; i < count; i++)
                work[i] = i;

            int remaining = count;
            int written = 0;
            int current = 0;
            int misses = 0;
            while (remaining > 3)
            {
                int previous = (current + remaining - 1) % remaining;
                int next = (current + 1) % remaining;
                if (!IsEar(points, work, remaining, previous, current, next, sign))
                {
                    current = next;
                    if (++misses > remaining)
                        return Fan(count, triangles);

                    continue;
                }

                triangles[written++] = work[previous];
                triangles[written++] = work[current];
                triangles[written++] = work[next];
                for (int i = current; i < remaining - 1; i++)
                    work[i] = work[i + 1];

                remaining--;
                if (current >= remaining)
                    current = 0;

                misses = 0;
            }

            triangles[written++] = work[0];
            triangles[written++] = work[1];
            triangles[written++] = work[2];
            return written;
        }

        public static float SignedArea(ReadOnlySpan<Vector2> points)
        {
            float area = 0f;
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Length];
                area += (a.X * b.Y) - (b.X * a.Y);
            }

            return area / 2f;
        }

        private static int Fan(int count, Span<int> triangles)
        {
            int written = 0;
            for (int i = 1; i < count - 1; i++)
            {
                triangles[written++] = 0;
                triangles[written++] = i;
                triangles[written++] = i + 1;
            }

            return written;
        }

        private static bool IsEar(ReadOnlySpan<Vector2> points, Span<int> work, int remaining, int previous, int current, int next, float sign)
        {
            Vector2 a = points[work[previous]];
            Vector2 b = points[work[current]];
            Vector2 c = points[work[next]];
            if (Cross(a, b, c) * sign <= 0f)
                return false;

            for (int i = 0; i < remaining; i++)
            {
                if (i == previous || i == current || i == next)
                    continue;

                Vector2 p = points[work[i]];
                if (p == a || p == b || p == c)
                    continue;

                if (Cross(a, b, p) * sign >= 0f && Cross(b, c, p) * sign >= 0f && Cross(c, a, p) * sign >= 0f)
                    return false;
            }

            return true;
        }

        private static float Cross(Vector2 a, Vector2 b, Vector2 c) => ((b.X - a.X) * (c.Y - a.Y)) - ((b.Y - a.Y) * (c.X - a.X));
    }
}
