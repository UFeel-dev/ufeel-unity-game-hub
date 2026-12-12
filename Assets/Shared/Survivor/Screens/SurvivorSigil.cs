using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorSigil
    {
        public const float Cut = 26f;

        public static readonly Rgba Gold = new(1f, 0.8f, 0.36f);

        private const float Pointy = MathF.PI / 6f;
        private const float ArrowLength = 22f;

        public static Rgba Mix(Rgba from, Rgba to, float weight, float alpha = 1f) => new(from.Lerp(to, weight), alpha);

        public static void Hexagon(SurvivorMeshCanvas canvas, Vector2 center, float radius, Rgba color)
        {
            Span<Vector2> points = stackalloc Vector2[6];
            HexagonPoints(points, center, radius);
            canvas.Polygon(points, color);
        }

        public static void HexagonOutline(SurvivorMeshCanvas canvas, Vector2 center, float radius, Rgba color, float width)
        {
            Span<Vector2> points = stackalloc Vector2[7];
            HexagonPoints(points, center, radius);
            points[6] = points[0];
            canvas.Polyline(points, color, width, true);
        }

        public static void Chamfer(SurvivorMeshCanvas canvas, UiRect rect, float cut, Rgba fill, Rgba outline = default, float width = 1.5f)
        {
            Span<Vector2> points = stackalloc Vector2[9];
            ChamferPoints(points, rect, cut);
            if (fill.A > 0f)
                canvas.Polygon(points[..8], fill);

            if (outline.A <= 0f)
                return;

            points[8] = points[0];
            canvas.Polyline(points, outline, width, true);
        }

        public static void Panel(SurvivorMeshCanvas canvas, UiRect rect, UiSkin skin, float cut = Cut)
        {
            Chamfer(canvas, rect, cut, new Rgba(skin.Fill, 0.97f), new Rgba(skin.Accent, 0.7f), 2f);
            Chamfer(canvas, rect.Grow(-7f), cut - 4f, default, new Rgba(skin.Accent, 0.16f), 1f);
            float half = cut / 2f;
            Rgba stud = new(skin.Accent, 0.8f);
            Hexagon(canvas, new Vector2(rect.X + half, rect.Y + half), 3.5f, stud);
            Hexagon(canvas, new Vector2(rect.X + rect.Width - half, rect.Y + half), 3.5f, stud);
            Hexagon(canvas, new Vector2(rect.X + half, rect.Y + rect.Height - half), 3.5f, stud);
            Hexagon(canvas, new Vector2(rect.X + rect.Width - half, rect.Y + rect.Height - half), 3.5f, stud);
        }

        public static ISurvivorDrawing Frame(ISurvivorUiBackend backend, IUiLayer layer, UiRect frame, float dividerY, float inset = 40f)
        {
            UiSkin skin = UiSkin.Current;
            ISurvivorDrawing drawing = backend.Drawing(layer, new UiRect(Vector2.Zero, layer.Size));
            SurvivorMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            Panel(canvas, frame, skin);
            Divider(canvas, new Vector2(frame.X + inset, dividerY), frame.Width - (2f * inset), skin.Accent);
            canvas.End();
            return drawing;
        }

        public static void Divider(SurvivorMeshCanvas canvas, Vector2 start, float width, Rgba accent)
        {
            Hexagon(canvas, start + new Vector2(6f, 0f), 5f, accent);
            canvas.Line(start + new Vector2(18f, 0f), start + new Vector2(width, 0f), new Rgba(accent, 0.3f), 1f, true);
        }

        public static void Band(SurvivorMeshCanvas canvas, UiRect rect, UiSkin skin, float strength = 1f)
        {
            if (strength <= 0f)
                return;

            float right = rect.X + rect.Width;
            float bottom = rect.Y + rect.Height;
            float middle = rect.Y + (rect.Height / 2f);
            Span<Vector2> shape = stackalloc Vector2[]
            {
                new(rect.X, rect.Y),
                new(right - ArrowLength, rect.Y),
                new(right, middle),
                new(right - ArrowLength, bottom),
                new(rect.X, bottom),
            };
            canvas.Polygon(shape, Mix(skin.Fill, skin.Accent, 0.3f, strength));
            Rgba edge = new(skin.Accent, 0.75f * strength);
            canvas.Line(new Vector2(rect.X, rect.Y), new Vector2(right - ArrowLength, rect.Y), edge, 1.5f, true);
            canvas.Line(new Vector2(rect.X, bottom), new Vector2(right - ArrowLength, bottom), edge, 1.5f, true);
            Hexagon(canvas, new Vector2(rect.X + 22f, middle), 8f, new Rgba(skin.Accent, strength));
        }

        public static void Medallion(SurvivorMeshCanvas canvas, Vector2 center, float radius, Rgba accent, Rgba fill, bool selected, bool studs = true, bool faint = false)
        {
            Hexagon(canvas, center, radius, Mix(fill, accent, selected ? 0.28f : 0.1f, 0.97f));
            float edge = faint ? 0.3f : 0.6f;
            HexagonOutline(canvas, center, radius, new Rgba(accent, selected ? 1f : edge), selected ? 3f : 2f);
            HexagonOutline(canvas, center, radius - 9f, new Rgba(accent, 0.22f), 1f);
            if (studs)
            {
                Span<Vector2> corners = stackalloc Vector2[6];
                HexagonPoints(corners, center, radius);
                foreach (Vector2 corner in corners)
                    Hexagon(canvas, corner, 3.5f, new Rgba(accent, 0.9f));
            }

            if (selected)
                Reticle(canvas, center, radius + 16f, accent, 3f);
        }

        public static void Reticle(SurvivorMeshCanvas canvas, Vector2 center, float radius, Rgba color, float width)
        {
            Span<Vector2> corners = stackalloc Vector2[6];
            HexagonPoints(corners, center, radius);
            Span<Vector2> bracket = stackalloc Vector2[3];
            for (int i = 0; i < 6; i++)
            {
                Vector2 corner = corners[i];
                bracket[0] = Vector2.Lerp(corner, corners[(i + 5) % 6], 0.22f);
                bracket[1] = corner;
                bracket[2] = Vector2.Lerp(corner, corners[(i + 1) % 6], 0.22f);
                canvas.Polyline(bracket, color, width, true);
            }
        }

        public static void Coin(SurvivorMeshCanvas canvas, Vector2 center, float size)
        {
            Hexagon(canvas, center, size, Gold);
            Hexagon(canvas, center, size * 0.45f, Gold.Darkened(0.45f));
        }

        public static void Pips(SurvivorMeshCanvas canvas, Vector2 start, int level, int total, bool showNext, float size = 6f, float gap = 18f)
        {
            for (int i = 0; i < total; i++)
            {
                Vector2 center = start + new Vector2(i * gap, 0f);
                if (i < level)
                    Hexagon(canvas, center, size, UiPalette.Text);
                else if (i == level && showNext)
                    Hexagon(canvas, center, size, Gold);
                else
                    HexagonOutline(canvas, center, size, new Rgba(UiPalette.TextFaint, 0.7f), 1.2f);
            }
        }

        public static float PipsWidth(int total, float gap = 18f) => (total - 1) * gap;

        public static void HexagonPoints(Span<Vector2> points, Vector2 center, float radius)
        {
            for (int i = 0; i < 6; i++)
            {
                float angle = Pointy + (i * MathF.PI / 3f);
                points[i] = center + (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius);
            }
        }

        private static void ChamferPoints(Span<Vector2> points, UiRect rect, float cut)
        {
            float right = rect.X + rect.Width;
            float bottom = rect.Y + rect.Height;
            points[0] = new Vector2(rect.X + cut, rect.Y);
            points[1] = new Vector2(right - cut, rect.Y);
            points[2] = new Vector2(right, rect.Y + cut);
            points[3] = new Vector2(right, bottom - cut);
            points[4] = new Vector2(right - cut, bottom);
            points[5] = new Vector2(rect.X + cut, bottom);
            points[6] = new Vector2(rect.X, bottom - cut);
            points[7] = new Vector2(rect.X, rect.Y + cut);
        }
    }
}
