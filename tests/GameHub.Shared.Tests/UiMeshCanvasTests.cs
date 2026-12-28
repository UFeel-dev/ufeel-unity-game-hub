using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public class UiMeshCanvasTests
{
    [Fact]
    public void ConcavePolygonsTriangulateToTheirArea()
    {
        Vector2[] shape = { new(0f, 0f), new(4f, 0f), new(4f, 1f), new(1f, 1f), new(1f, 4f), new(0f, 4f) };
        int[] triangles = new int[12];
        int written = UiTriangulation.Triangulate(shape, triangles, new int[6]);

        Assert.Equal(12, written);
        float area = 0f;
        for (int i = 0; i < written; i += 3)
            area += MathF.Abs(UiTriangulation.SignedArea(new[] { shape[triangles[i]], shape[triangles[i + 1]], shape[triangles[i + 2]] }));

        Assert.Equal(7f, area, 3);
    }

    [Fact]
    public void AdditiveGlowsKeepZeroAlpha()
    {
        RecordingCanvas canvas = new();
        canvas.Begin();
        canvas.Glow(Vector2.Zero, 20f, new Rgba(1f, 0.5f, 0f));
        canvas.End();

        Assert.Single(canvas.Batches);
        Assert.All(canvas.Batches[0].Shades, shade => Assert.Equal(0f, shade.A));
        Assert.Contains(canvas.Batches[0].Shades, shade => shade.R > 0f);
    }

    [Fact]
    public void TransformsAndModulatesApplyToVertices()
    {
        RecordingCanvas canvas = new();
        canvas.Begin();
        canvas.PushTransform(new Vector2(10f, 0f), 0f, new Vector2(2f, 2f));
        canvas.PushModulate(new Rgba(1f, 1f, 1f, 0.5f));
        canvas.Rect(new SurvivorRect(Vector2.Zero, Vector2.One), new Rgba(1f, 0f, 0f));
        canvas.End();

        Batch batch = Assert.Single(canvas.Batches);
        Assert.Contains(new Vector2(12f, 2f), batch.Vertices);
        Assert.All(batch.Shades, shade => Assert.Equal(new Rgba(0.5f, 0f, 0f, 0.5f), shade));
        Assert.Equal(6, batch.Indices.Length);
    }

    [Fact]
    public void TextFlushesTheShapesDrawnBeforeIt()
    {
        RecordingCanvas canvas = new();
        canvas.Begin();
        canvas.Circle(Vector2.Zero, 10f, Rgba.White);
        canvas.Text(Vector2.Zero, "hit", 12, Rgba.White);
        canvas.Line(Vector2.Zero, Vector2.One, Rgba.White, 2f);
        canvas.End();

        Assert.Equal(new[] { "batch", "text", "batch" }, canvas.Calls);
    }

    [Fact]
    public void HiddenShapesAddNothing()
    {
        RecordingCanvas canvas = new();
        canvas.Begin();
        canvas.PushModulate(new Rgba(1f, 1f, 1f, 0f));
        canvas.Circle(Vector2.Zero, 10f, Rgba.White);
        canvas.Polygon(new[] { Vector2.Zero, Vector2.UnitX, Vector2.UnitY }, Rgba.White);
        canvas.End();

        Assert.Empty(canvas.Batches);
    }

    [Fact]
    public void DegenerateShapesAddNothing()
    {
        RecordingCanvas canvas = new();
        canvas.Begin();
        canvas.Polygon(new[] { Vector2.Zero, Vector2.UnitX }, Rgba.White);
        canvas.Polygon(new[] { Vector2.Zero, Vector2.UnitX }, new[] { Rgba.White, Rgba.White });
        canvas.Polygon(new[] { Vector2.Zero, Vector2.UnitX, Vector2.UnitY }, Array.Empty<Rgba>());
        canvas.Polyline(new[] { Vector2.Zero }, Rgba.White);
        canvas.Circle(Vector2.Zero, 0f, Rgba.White);
        canvas.Glow(Vector2.Zero, 0f, Rgba.White);
        canvas.Text(Vector2.Zero, string.Empty, 12, Rgba.White);
        canvas.Mesh(new UiMeshBatch(Array.Empty<Vector2>(), Array.Empty<Rgba>(), Array.Empty<int>()));
        canvas.End();
        Assert.Empty(canvas.Calls);
        Assert.Null(UiMeshBatch.Record(new UiRect(0f, 0f, 10f, 10f), _ => { }));
        Assert.Equal(0, UiTriangulation.Triangulate(new[] { Vector2.Zero, Vector2.One }, new int[3], new int[2]));
    }

    [Fact]
    public void OneShadeFillsTheWholePolygon()
    {
        RecordingCanvas canvas = new();
        canvas.Begin();
        canvas.Polygon(new[] { Vector2.Zero, Vector2.UnitX, Vector2.UnitY }, new[] { new Rgba(1f, 0f, 0f) });
        canvas.End();
        Assert.All(Assert.Single(canvas.Batches).Shades, shade => Assert.Equal(new Rgba(1f, 0f, 0f), shade));
    }

    [Fact]
    public void ALargePolygonAndASharpTurnStayFinite()
    {
        RecordingCanvas canvas = new();
        canvas.Begin();
        Vector2[] circle = Enumerable.Range(0, 600).Select(i => SurvivorMath.FromAngle(i * SurvivorMath.Tau / 600f) * 100f).ToArray();
        canvas.Polygon(circle, Rgba.White);
        canvas.Polyline(new[] { Vector2.Zero, new Vector2(10f, 0f), Vector2.Zero }, Rgba.White, 4f, true);
        canvas.Polyline(new[] { Vector2.Zero, Vector2.Zero }, Rgba.White);
        canvas.End();
        Assert.All(canvas.Batches.SelectMany(batch => batch.Vertices), point => Assert.True(float.IsFinite(point.X) && float.IsFinite(point.Y)));
        Assert.True(canvas.Batches.Sum(batch => batch.Indices.Length) >= 598 * 3);
    }

    private sealed record Batch(Vector2[] Vertices, Rgba[] Shades, int[] Indices);

    private sealed class RecordingCanvas : UiMeshCanvas
    {
        public List<Batch> Batches { get; } = new();

        public List<string> Calls { get; } = new();

        public override Vector2 MeasureText(string text, int fontSize) => new(text.Length * fontSize, fontSize);

        protected override void OnBegin()
        {
            Batches.Clear();
            Calls.Clear();
        }

        protected override void Submit(ReadOnlySpan<Vector2> mesh, ReadOnlySpan<Rgba> shades, ReadOnlySpan<int> order)
        {
            int count = mesh.Length;
            Assert.All(order.ToArray(), index => Assert.InRange(index, 0, count - 1));
            Batches.Add(new Batch(mesh.ToArray(), shades.ToArray(), order.ToArray()));
            Calls.Add("batch");
        }

        protected override void DrawText(Matrix3x2 transform, Vector2 baseline, string text, int fontSize, Rgba color, int outlineSize, Rgba outlineColor)
        {
            Calls.Add("text");
        }
    }
}
