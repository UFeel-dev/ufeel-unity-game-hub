using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public class SurvivorMeshCanvasTests
{
    [Fact]
    public void ConcavePolygonsTriangulateToTheirArea()
    {
        Vector2[] shape = { new(0f, 0f), new(4f, 0f), new(4f, 1f), new(1f, 1f), new(1f, 4f), new(0f, 4f) };
        int[] triangles = new int[12];
        int written = SurvivorTriangulation.Triangulate(shape, triangles, new int[6]);

        Assert.Equal(12, written);
        float area = 0f;
        for (int i = 0; i < written; i += 3)
            area += MathF.Abs(SurvivorTriangulation.SignedArea(new[] { shape[triangles[i]], shape[triangles[i + 1]], shape[triangles[i + 2]] }));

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

    private sealed record Batch(Vector2[] Vertices, Rgba[] Shades, int[] Indices);

    private sealed class RecordingCanvas : SurvivorMeshCanvas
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
