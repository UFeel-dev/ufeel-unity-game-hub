using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public static class RhythmShapes
    {
        private const int HeartPoints = 36;
        private const int CirclePoints = 32;
        private const float GridStep = 20f;

        private static readonly float[] ArrowAngles = { -MathF.PI / 2f, MathF.PI, 0f, MathF.PI / 2f };
        private static readonly Vector2[] Heart = BuildHeart();
        private static readonly Vector2[] Circle = BuildCircle();

        private static readonly Vector2[] Arrow =
        {
            new(0f, -0.5f),
            new(0.48f, -0.02f),
            new(0.19f, -0.02f),
            new(0.19f, 0.46f),
            new(-0.19f, 0.46f),
            new(-0.19f, -0.02f),
            new(-0.48f, -0.02f),
        };

        public static void Note(UiMeshCanvas canvas, NoteStyle style, int lane, Vector2 center, float size, Rgba fill, Rgba outline = default, float width = 2f)
        {
            ReadOnlySpan<Vector2> unit = style switch
            {
                NoteStyle.Arrows => Arrow,
                NoteStyle.Circles => Circle,
                _ => Heart,
            };
            float angle = style == NoteStyle.Arrows ? ArrowAngles[lane % ArrowAngles.Length] : 0f;
            Draw(canvas, unit, center, size, angle, fill, outline, width);
        }

        public static void HeartIcon(UiMeshCanvas canvas, Vector2 center, float size, Rgba fill, Rgba outline = default, float width = 2f)
        {
            Draw(canvas, Heart, center, size, 0f, fill, outline, width);
        }

        public static void Strip(UiMeshCanvas canvas, UiRect area, RhythmSkin skin)
        {
            bool monitor = skin == RhythmSkin.Monitor;
            canvas.Rect(area, monitor ? RhythmColors.Strip : RhythmColors.PlainStrip);
            if (!monitor)
                return;

            Rgba line = new(RhythmColors.Trace, 0.05f);
            for (float x = area.X + GridStep; x < area.X + area.Width; x += GridStep)
                canvas.Line(new Vector2(x, area.Y), new Vector2(x, area.Y + area.Height), line, 1f);
            for (float y = area.Y + GridStep; y < area.Y + area.Height; y += GridStep)
                canvas.Line(new Vector2(area.X, y), new Vector2(area.X + area.Width, y), line, 1f);
        }

        private static void Draw(UiMeshCanvas canvas, ReadOnlySpan<Vector2> unit, Vector2 center, float size, float angle, Rgba fill, Rgba outline, float width)
        {
            Span<Vector2> points = stackalloc Vector2[unit.Length + 1];
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);
            for (int i = 0; i < unit.Length; i++)
            {
                Vector2 point = unit[i];
                points[i] = center + (new Vector2((point.X * cos) - (point.Y * sin), (point.X * sin) + (point.Y * cos)) * size);
            }

            points[unit.Length] = points[0];
            if (fill.A > 0f)
                canvas.Polygon(points[..unit.Length], fill);

            if (outline.A > 0f)
                canvas.Polyline(points, outline, width, true);
        }

        private static Vector2[] BuildHeart()
        {
            Vector2[] points = new Vector2[HeartPoints];
            for (int i = 0; i < HeartPoints; i++)
            {
                float t = MathF.PI * 2f * i / HeartPoints;
                float sin = MathF.Sin(t);
                float x = 16f * sin * sin * sin;
                float y = (13f * MathF.Cos(t)) - (5f * MathF.Cos(2f * t)) - (2f * MathF.Cos(3f * t)) - MathF.Cos(4f * t);
                points[i] = new Vector2(x / 34f, (-y / 34f) - 0.07f);
            }

            return points;
        }

        private static Vector2[] BuildCircle()
        {
            Vector2[] points = new Vector2[CirclePoints];
            for (int i = 0; i < CirclePoints; i++)
            {
                float t = MathF.PI * 2f * i / CirclePoints;
                points[i] = new Vector2(MathF.Cos(t), MathF.Sin(t)) * 0.42f;
            }

            return points;
        }
    }
}
