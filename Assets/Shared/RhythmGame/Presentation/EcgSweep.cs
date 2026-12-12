using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class EcgSweep
    {
        private const int SegmentCount = 120;
        private const int GapSegments = 7;
        private const float SweepSeconds = 3f;
        private const float Amplitude = 0.42f;

        private readonly float[] values = new float[SegmentCount + 1];
        private readonly bool[] written = new bool[SegmentCount + 1];
        private float pending;
        private float phase;
        private int cursor;

        public static float Waveform(float t)
        {
            return Bump(t, 0.12f, 0.025f, 0.12f)
                + Bump(t, 0.22f, 0.008f, -0.15f)
                + Bump(t, 0.25f, 0.012f, 1f)
                + Bump(t, 0.29f, 0.012f, -0.3f)
                + Bump(t, 0.48f, 0.045f, 0.25f);
        }

        public void Reset()
        {
            Array.Clear(written, 0, written.Length);
            cursor = 0;
            pending = 0f;
        }

        public void Advance(float deltaTime, float bpm, bool flat)
        {
            const float segmentSeconds = SweepSeconds / SegmentCount;
            pending += deltaTime;
            while (pending >= segmentSeconds)
            {
                pending -= segmentSeconds;
                phase += segmentSeconds * bpm / 60f;
                phase -= MathF.Floor(phase);
                cursor = (cursor + 1) % (SegmentCount + 1);
                values[cursor] = flat ? 0f : Waveform(phase);
                written[cursor] = true;
                if (cursor == 0)
                    values[0] = flat ? 0f : Waveform(phase);
            }
        }

        public void Draw(UiMeshCanvas canvas, UiRect area, Rgba color, float width)
        {
            Span<Vector2> points = stackalloc Vector2[SegmentCount + 1];
            int count = 0;
            for (int i = 0; i <= SegmentCount; i++)
            {
                int ahead = (i - cursor + SegmentCount + 1) % (SegmentCount + 1);
                bool gap = ahead > 0 && ahead <= GapSegments;
                if (gap || !written[i])
                {
                    Flush(canvas, points[..count], color, width);
                    count = 0;
                    continue;
                }

                points[count++] = new Vector2(area.X + (area.Width * i / SegmentCount), area.Y + (area.Height / 2f) - (values[i] * Amplitude * area.Height));
            }

            Flush(canvas, points[..count], color, width);
        }

        public static void DrawStatic(UiMeshCanvas canvas, UiRect area, int beats, Rgba color, float width, float flatShare = 1f)
        {
            const int perBeat = 40;
            int total = beats * perBeat;
            Span<Vector2> points = stackalloc Vector2[total + 1];
            for (int i = 0; i <= total; i++)
            {
                float t = (float)i / perBeat;
                float value = t > flatShare * beats ? 0f : Waveform(t - MathF.Floor(t));
                points[i] = new Vector2(area.X + (area.Width * i / total), area.Y + (area.Height / 2f) - (value * Amplitude * area.Height));
            }

            canvas.Polyline(points, color, width, true);
        }

        private static void Flush(UiMeshCanvas canvas, ReadOnlySpan<Vector2> points, Rgba color, float width)
        {
            if (points.Length >= 2)
                canvas.Polyline(points, color, width, true);
        }

        private static float Bump(float t, float center, float width, float height)
        {
            float distance = (t - center) / width;
            return height * MathF.Exp(-distance * distance);
        }
    }
}
