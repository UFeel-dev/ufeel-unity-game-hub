using System;
using System.Numerics;

namespace GameHub.Common
{
    public sealed class UiMeshBatch
    {
        public UiMeshBatch(Vector2[] vertices, Rgba[] shades, int[] indices)
        {
            Vertices = vertices;
            Shades = shades;
            Indices = indices;
            Vector2 min = new(float.MaxValue);
            Vector2 max = new(float.MinValue);
            foreach (Vector2 vertex in vertices)
            {
                min = Vector2.Min(min, vertex);
                max = Vector2.Max(max, vertex);
            }

            Bounds = vertices.Length == 0 ? default : new UiRect(min, max - min);
        }

        public Vector2[] Vertices { get; }

        public Rgba[] Shades { get; }

        public int[] Indices { get; }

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
