using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorFloorContour
    {
        public static void Fill(SurvivorFloorPainter painter, SurvivorRect area, float[,] values, float cell, float threshold, Rgba color)
        {
            Span<Vector2> polygon = stackalloc Vector2[8];
            Span<Vector2> corners = stackalloc Vector2[4];
            Span<float> samples = stackalloc float[4];
            for (int y = 0; y < values.GetLength(1) - 1; y++)
            {
                for (int x = 0; x < values.GetLength(0) - 1; x++)
                {
                    Load(area, values, cell, x, y, corners, samples);
                    int count = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        int next = (i + 1) % 4;
                        if (samples[i] >= threshold)
                            polygon[count++] = corners[i];

                        if ((samples[i] >= threshold) != (samples[next] >= threshold))
                            polygon[count++] = Cross(corners[i], corners[next], samples[i], samples[next], threshold);
                    }

                    if (count >= 3)
                        painter.Polygon(polygon.Slice(0, count), color);
                }
            }
        }

        public static void Edge(SurvivorFloorPainter painter, SurvivorRect area, float[,] values, float cell, float threshold, Rgba color, float width)
        {
            Span<Vector2> crossings = stackalloc Vector2[4];
            Span<Vector2> corners = stackalloc Vector2[4];
            Span<float> samples = stackalloc float[4];
            for (int y = 0; y < values.GetLength(1) - 1; y++)
            {
                for (int x = 0; x < values.GetLength(0) - 1; x++)
                {
                    Load(area, values, cell, x, y, corners, samples);
                    int count = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        int next = (i + 1) % 4;
                        if ((samples[i] >= threshold) != (samples[next] >= threshold))
                            crossings[count++] = Cross(corners[i], corners[next], samples[i], samples[next], threshold);
                    }

                    for (int i = 0; i + 1 < count; i += 2)
                        painter.Segment(crossings[i], crossings[i + 1], color, width);
                }
            }
        }

        private static void Load(SurvivorRect area, float[,] values, float cell, int x, int y, Span<Vector2> corners, Span<float> samples)
        {
            Vector2 origin = area.Position;
            float left = MathF.Min(x * cell, area.Size.X);
            float right = MathF.Min((x + 1) * cell, area.Size.X);
            float top = MathF.Min(y * cell, area.Size.Y);
            float bottom = MathF.Min((y + 1) * cell, area.Size.Y);
            corners[0] = origin + new Vector2(left, top);
            corners[1] = origin + new Vector2(right, top);
            corners[2] = origin + new Vector2(right, bottom);
            corners[3] = origin + new Vector2(left, bottom);
            samples[0] = values[x, y];
            samples[1] = values[x + 1, y];
            samples[2] = values[x + 1, y + 1];
            samples[3] = values[x, y + 1];
        }

        private static Vector2 Cross(Vector2 from, Vector2 to, float fromValue, float toValue, float threshold)
        {
            float t = Math.Clamp((threshold - fromValue) / (toValue - fromValue), 0f, 1f);
            return Vector2.Lerp(from, to, t);
        }
    }
}
