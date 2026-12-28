using System;
using System.Numerics;

namespace GameHub.Common
{
    public interface IUiCanvas
    {
        UiRect View { get; }

        void PushTransform(Vector2 position, float rotation, Vector2 scale);

        void PopTransform();

        void PushModulate(Rgba color);

        void PopModulate();

        void Polygon(ReadOnlySpan<Vector2> points, Rgba color);

        void Polygon(ReadOnlySpan<Vector2> points, ReadOnlySpan<Rgba> colors);

        void Polyline(ReadOnlySpan<Vector2> points, Rgba color, float width = -1f, bool antialiased = false);

        void Line(Vector2 origin, Vector2 target, Rgba color, float width = -1f, bool antialiased = false);

        void Circle(Vector2 center, float radius, Rgba color, bool filled = true, float width = -1f, bool antialiased = false);

        void Arc(Vector2 center, float radius, float startAngle, float endAngle, int pointCount, Rgba color, float width = -1f, bool antialiased = false);

        void Rect(UiRect rect, Rgba color, bool filled = true, float width = -1f);

        void Glow(Vector2 center, float radius, Rgba color, bool additive = true);

        void Mesh(UiMeshBatch batch);

        void Text(Vector2 baseline, string text, int fontSize, Rgba color, int outlineSize = 0, Rgba outlineColor = default);

        Vector2 MeasureText(string text, int fontSize);
    }
}
