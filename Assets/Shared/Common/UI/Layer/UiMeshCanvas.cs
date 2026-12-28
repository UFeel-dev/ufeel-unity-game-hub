using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Common
{
    public abstract class UiMeshCanvas : IUiCanvas
    {
        private const float Feather = 1f;
        private const float MinimumMiter = 0.35f;
        private const float CircleTolerance = 0.25f;
        private const float Tau = MathF.PI * 2f;

        private static readonly float[] GlowRings = { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f };

        private readonly List<Matrix3x2> transforms = new();
        private readonly List<Rgba> modulates = new();
        private Vector2[] vertices = new Vector2[8192];
        private Rgba[] colors = new Rgba[8192];
        private int[] indices = new int[16384];
        private Vector2[] points = new Vector2[128];
        private int[] work = new int[128];
        private int[] triangles = new int[384];
        private int vertexCount;
        private int indexCount;

        public UiRect View { get; set; }

        public void Begin()
        {
            vertexCount = 0;
            indexCount = 0;
            transforms.Clear();
            transforms.Add(Matrix3x2.Identity);
            modulates.Clear();
            modulates.Add(Rgba.White);
            OnBegin();
        }

        public void End()
        {
            Flush();
            OnEnd();
        }

        public void PushTransform(Vector2 position, float rotation, Vector2 scale)
        {
            Matrix3x2 local = Matrix3x2.CreateScale(scale) * Matrix3x2.CreateRotation(rotation) * Matrix3x2.CreateTranslation(position);
            transforms.Add(local * transforms[^1]);
        }

        public void PopTransform() => transforms.RemoveAt(transforms.Count - 1);

        public void PushModulate(Rgba color) => modulates.Add(modulates[^1] * color);

        public void PopModulate() => modulates.RemoveAt(modulates.Count - 1);

        public void Polygon(ReadOnlySpan<Vector2> points, Rgba color)
        {
            if (points.Length < 3 || Hidden(color))
                return;

            Fill(points, Premultiply(Tint(color), false), default);
        }

        public void Polygon(ReadOnlySpan<Vector2> points, ReadOnlySpan<Rgba> colors)
        {
            if (points.Length < 3 || colors.Length == 0)
                return;

            if (colors.Length != points.Length)
            {
                Polygon(points, colors[0]);
                return;
            }

            Fill(points, default, colors);
        }

        public void Polyline(ReadOnlySpan<Vector2> points, Rgba color, float width = -1f, bool antialiased = false)
        {
            if (points.Length < 2 || Hidden(color))
                return;

            bool closed = points.Length > 3 && points[0] == points[^1];
            int count = closed ? points.Length - 1 : points.Length;
            Span<Vector2> world = Points(count);
            for (int i = 0; i < count; i++)
                world[i] = Vector2.Transform(points[i], transforms[^1]);

            Stroke(world, closed, width, Premultiply(Tint(color), false), antialiased);
        }

        public void Line(Vector2 origin, Vector2 target, Rgba color, float width = -1f, bool antialiased = false)
        {
            if (Hidden(color))
                return;

            Span<Vector2> world = Points(2);
            world[0] = Vector2.Transform(origin, transforms[^1]);
            world[1] = Vector2.Transform(target, transforms[^1]);
            Stroke(world, false, width, Premultiply(Tint(color), false), antialiased);
        }

        public void Circle(Vector2 center, float radius, Rgba color, bool filled = true, float width = -1f, bool antialiased = false)
        {
            if (radius <= 0f || Hidden(color))
                return;

            int segments = Segments(radius);
            if (!filled)
            {
                Ring(center, radius, 0f, Tau, segments, true, color, width, antialiased);
                return;
            }

            Matrix3x2 transform = transforms[^1];
            Rgba shade = Premultiply(Tint(color), false);
            int rings = antialiased ? 2 : 1;
            Reserve(1 + (segments * rings), segments * 3 * ((2 * rings) - 1));
            int start = vertexCount;
            Add(Vector2.Transform(center, transform), shade);
            for (int i = 0; i < segments; i++)
                Add(Vector2.Transform(center + (Direction(i * Tau / segments) * radius), transform), shade);

            for (int i = 0; i < segments; i++)
                Triangle(start, start + 1 + i, start + 1 + ((i + 1) % segments));

            if (antialiased)
                Feathered(start + 1, segments, Vector2.Transform(center, transform));
        }

        public void Arc(Vector2 center, float radius, float startAngle, float endAngle, int pointCount, Rgba color, float width = -1f, bool antialiased = false)
        {
            if (pointCount < 2 || radius <= 0f || Hidden(color))
                return;

            bool closed = MathF.Abs(endAngle - startAngle) >= Tau - 0.0001f && pointCount > 3;
            Ring(center, radius, startAngle, endAngle, closed ? pointCount - 1 : pointCount, closed, color, width, antialiased);
        }

        public void Rect(UiRect rect, Rgba color, bool filled = true, float width = -1f)
        {
            if (Hidden(color))
                return;

            Span<Vector2> corners = stackalloc Vector2[4];
            corners[0] = rect.Position;
            corners[1] = new Vector2(rect.Position.X + rect.Size.X, rect.Position.Y);
            corners[2] = rect.Position + rect.Size;
            corners[3] = new Vector2(rect.Position.X, rect.Position.Y + rect.Size.Y);
            if (filled)
            {
                Polygon(corners, color);
                return;
            }

            Span<Vector2> world = Points(4);
            for (int i = 0; i < 4; i++)
                world[i] = Vector2.Transform(corners[i], transforms[^1]);

            Stroke(world, true, width, Premultiply(Tint(color), false), false);
        }

        public void Glow(Vector2 center, float radius, Rgba color, bool additive = true)
        {
            if (radius <= 0f || Hidden(color))
                return;

            Matrix3x2 transform = transforms[^1];
            Rgba tint = Tint(color);
            int segments = Math.Clamp((int)(radius * Scale(transform) / 3f), 10, 28);
            int rings = GlowRings.Length - 1;
            Reserve(1 + (segments * rings), segments * 3 * ((2 * rings) - 1));
            int start = vertexCount;
            Add(Vector2.Transform(center, transform), Premultiply(new Rgba(tint, tint.A * GlowAlpha(0f)), additive));
            for (int ring = 1; ring <= rings; ring++)
            {
                Rgba shade = Premultiply(new Rgba(tint, tint.A * GlowAlpha(GlowRings[ring])), additive);
                for (int i = 0; i < segments; i++)
                    Add(Vector2.Transform(center + (Direction(i * Tau / segments) * radius * GlowRings[ring]), transform), shade);
            }

            for (int i = 0; i < segments; i++)
                Triangle(start, start + 1 + i, start + 1 + ((i + 1) % segments));

            for (int ring = 1; ring < rings; ring++)
            {
                int inner = start + 1 + ((ring - 1) * segments);
                int outer = inner + segments;
                for (int i = 0; i < segments; i++)
                {
                    int next = (i + 1) % segments;
                    Quad(inner + i, outer + i, outer + next, inner + next);
                }
            }
        }

        public void Mesh(UiMeshBatch batch)
        {
            Rgba modulate = modulates[^1];
            if (batch.Indices.Length == 0 || modulate.A <= 0f)
                return;

            Matrix3x2 transform = transforms[^1];
            if (CanDrawBatch(transform, modulate))
            {
                Flush();
                DrawBatch(batch, transform, modulate);
                return;
            }

            bool plain = modulate == Rgba.White;
            Reserve(batch.Vertices.Length, batch.Indices.Length);
            int start = vertexCount;
            for (int i = 0; i < batch.Vertices.Length; i++)
            {
                Rgba shade = batch.Shades[i];
                Add(Vector2.Transform(batch.Vertices[i], transform), plain ? shade : new Rgba(shade.R * modulate.R * modulate.A, shade.G * modulate.G * modulate.A, shade.B * modulate.B * modulate.A, shade.A * modulate.A));
            }

            foreach (int index in batch.Indices)
                indices[indexCount++] = start + index;
        }

        public void Text(Vector2 baseline, string text, int fontSize, Rgba color, int outlineSize = 0, Rgba outlineColor = default)
        {
            if (string.IsNullOrEmpty(text) || Hidden(color))
                return;

            Flush();
            DrawText(transforms[^1], baseline, text, fontSize, Tint(color), outlineSize, Tint(outlineColor));
        }

        public abstract Vector2 MeasureText(string text, int fontSize);

        protected virtual bool CanDrawBatch(Matrix3x2 transform, Rgba modulate) => false;

        protected abstract void OnBegin();

        protected virtual void OnEnd()
        {
        }

        protected abstract void Submit(ReadOnlySpan<Vector2> mesh, ReadOnlySpan<Rgba> shades, ReadOnlySpan<int> order);

        protected virtual void DrawBatch(UiMeshBatch batch, Matrix3x2 transform, Rgba modulate)
        {
        }

        protected abstract void DrawText(Matrix3x2 transform, Vector2 baseline, string text, int fontSize, Rgba color, int outlineSize, Rgba outlineColor);

        private static Rgba Premultiply(Rgba color, bool additive) => new(color.R * color.A, color.G * color.A, color.B * color.A, additive ? 0f : color.A);

        private static Vector2 Direction(float angle) => new(MathF.Cos(angle), MathF.Sin(angle));

        private static Vector2 Normal(Vector2 from, Vector2 to)
        {
            Vector2 delta = to - from;
            float length = delta.Length();
            return length > 0.0001f ? new Vector2(-delta.Y / length, delta.X / length) : Vector2.Zero;
        }

        private static Vector2 Miter(Vector2 before, Vector2 after)
        {
            if (before == Vector2.Zero)
                return after;

            if (after == Vector2.Zero)
                return before;

            Vector2 sum = before + after;
            if (sum.LengthSquared() < 0.0001f)
                return after;

            Vector2 average = Vector2.Normalize(sum);
            return average / MathF.Max(Vector2.Dot(average, after), MinimumMiter);
        }

        private static float Scale(Matrix3x2 transform) => MathF.Sqrt(MathF.Abs(transform.GetDeterminant()));

        private static float GlowAlpha(float distance) => MathF.Exp(-distance * distance * 3.5f) * (distance >= 1f ? 0f : 1f);

        private int Segments(float radius)
        {
            float world = radius * Scale(transforms[^1]);
            if (world <= CircleTolerance)
                return 8;

            float step = MathF.Acos(1f - (CircleTolerance / world));
            return Math.Clamp((int)MathF.Ceiling(MathF.PI / step), 8, 96);
        }

        private bool Hidden(Rgba color) => color.A * modulates[^1].A <= 0f;

        private Rgba Tint(Rgba color) => color * modulates[^1];

        private void Fill(ReadOnlySpan<Vector2> shape, Rgba shade, ReadOnlySpan<Rgba> shades)
        {
            int count = shape.Length;
            if (work.Length < count)
            {
                work = new int[count * 2];
                triangles = new int[count * 6];
            }

            int written = UiTriangulation.Triangulate(shape, triangles, work);
            if (written == 0)
                return;

            Matrix3x2 transform = transforms[^1];
            Reserve(count, written);
            int start = vertexCount;
            for (int i = 0; i < count; i++)
                Add(Vector2.Transform(shape[i], transform), shades.IsEmpty ? shade : Premultiply(Tint(shades[i]), false));

            for (int i = 0; i < written; i++)
                indices[indexCount++] = start + triangles[i];
        }

        private void Ring(Vector2 center, float radius, float startAngle, float endAngle, int count, bool closed, Rgba color, float width, bool antialiased)
        {
            Matrix3x2 transform = transforms[^1];
            Span<Vector2> world = Points(count);
            float span = closed ? Tau : endAngle - startAngle;
            int steps = closed ? count : count - 1;
            for (int i = 0; i < count; i++)
                world[i] = Vector2.Transform(center + (Direction(startAngle + (span * i / steps)) * radius), transform);

            Stroke(world, closed, width, Premultiply(Tint(color), false), antialiased);
        }

        private void Stroke(ReadOnlySpan<Vector2> line, bool closed, float width, Rgba shade, bool antialiased)
        {
            int count = line.Length;
            float half = width > 0f ? width * Scale(transforms[^1]) / 2f : 0.5f;
            int lanes = antialiased ? 4 : 2;
            int segments = closed ? count : count - 1;
            Reserve(count * lanes, segments * 6 * (lanes - 1));
            Rgba clear = new(0f, 0f, 0f, 0f);
            int start = vertexCount;
            for (int i = 0; i < count; i++)
            {
                bool hasPrevious = closed || i > 0;
                bool hasNext = closed || i < count - 1;
                Vector2 before = hasPrevious ? Normal(line[(i + count - 1) % count], line[i]) : Vector2.Zero;
                Vector2 after = hasNext ? Normal(line[i], line[(i + 1) % count]) : Vector2.Zero;
                Vector2 offset = Miter(before, after);
                if (antialiased)
                    Add(line[i] + (offset * (half + Feather)), clear);

                Add(line[i] + (offset * half), shade);
                Add(line[i] - (offset * half), shade);
                if (antialiased)
                    Add(line[i] - (offset * (half + Feather)), clear);
            }

            for (int i = 0; i < segments; i++)
            {
                int a = start + (i * lanes);
                int b = start + (((i + 1) % count) * lanes);
                for (int lane = 0; lane < lanes - 1; lane++)
                    Quad(a + lane, b + lane, b + lane + 1, a + lane + 1);
            }
        }

        private void Feathered(int ring, int segments, Vector2 center)
        {
            Rgba clear = new(0f, 0f, 0f, 0f);
            int outer = vertexCount;
            for (int i = 0; i < segments; i++)
            {
                Vector2 edge = vertices[ring + i];
                Vector2 outward = edge - center;
                float length = outward.Length();
                Add(length > 0f ? edge + (outward / length * Feather) : edge, clear);
            }

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                Quad(ring + i, outer + i, outer + next, ring + next);
            }
        }

        private Span<Vector2> Points(int count)
        {
            if (points.Length < count)
                points = new Vector2[count * 2];

            return points.AsSpan(0, count);
        }

        private void Reserve(int vertexNeed, int indexNeed)
        {
            if (vertexCount + vertexNeed > vertices.Length)
            {
                int size = Math.Max(vertices.Length * 2, vertexCount + vertexNeed);
                Array.Resize(ref vertices, size);
                Array.Resize(ref colors, size);
            }

            if (indexCount + indexNeed > indices.Length)
                Array.Resize(ref indices, Math.Max(indices.Length * 2, indexCount + indexNeed));
        }

        private void Add(Vector2 position, Rgba shade)
        {
            vertices[vertexCount] = position;
            colors[vertexCount] = shade;
            vertexCount++;
        }

        private void Triangle(int a, int b, int c)
        {
            indices[indexCount++] = a;
            indices[indexCount++] = b;
            indices[indexCount++] = c;
        }

        private void Quad(int a, int b, int c, int d)
        {
            Triangle(a, b, c);
            Triangle(a, c, d);
        }

        private void Flush()
        {
            if (indexCount > 0)
                Submit(vertices.AsSpan(0, vertexCount), colors.AsSpan(0, vertexCount), indices.AsSpan(0, indexCount));

            vertexCount = 0;
            indexCount = 0;
        }
    }
}
