using System;
using System.Numerics;

namespace GameHub.Common
{
    public sealed class UiMeshBatch
    {
        private readonly Vector2[] vertices;
        private readonly Rgba[] shades;
        private readonly int[] indices;

        public UiMeshBatch(Vector2[] vertices, Rgba[] shades, int[] indices)
        {
            this.vertices = vertices;
            this.shades = shades;
            this.indices = indices;
            Vector2 min = new(float.MaxValue);
            Vector2 max = new(float.MinValue);
            foreach (Vector2 vertex in vertices)
            {
                min = Vector2.Min(min, vertex);
                max = Vector2.Max(max, vertex);
            }

            Bounds = vertices.Length == 0 ? default : new UiRect(min, max - min);
        }

        public ReadOnlySpan<Vector2> Vertices => vertices;

        public ReadOnlySpan<Rgba> Shades => shades;

        public ReadOnlySpan<int> Indices => indices;

        public UiRect Bounds { get; }

        public static UiMeshBatch? Record(UiRect view, Action<IUiCanvas> draw)
        {
            UiMeshRecorder recorder = new() { View = view };
            recorder.Begin();
            draw(recorder);
            recorder.End();
            return recorder.Result;
        }

        public bool Intersects(UiRect area)
        {
            return Bounds.X < area.X + area.Width && area.X < Bounds.X + Bounds.Width && Bounds.Y < area.Y + area.Height && area.Y < Bounds.Y + Bounds.Height;
        }
    }
}
