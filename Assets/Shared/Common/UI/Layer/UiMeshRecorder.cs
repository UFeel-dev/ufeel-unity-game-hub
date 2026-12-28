using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Common
{
    public sealed class UiMeshRecorder : UiMeshCanvas
    {
        private readonly List<Vector2> vertices = new();
        private readonly List<Rgba> shades = new();
        private readonly List<int> indices = new();

        public UiMeshBatch? Result { get; private set; }

        public override Vector2 MeasureText(string text, int fontSize) => Vector2.Zero;

        protected override void OnBegin()
        {
            vertices.Clear();
            shades.Clear();
            indices.Clear();
            Result = null;
        }

        protected override void OnEnd()
        {
            Result = indices.Count == 0 ? null : new UiMeshBatch(vertices.ToArray(), shades.ToArray(), indices.ToArray());
        }

        protected override void Submit(ReadOnlySpan<Vector2> mesh, ReadOnlySpan<Rgba> shades, ReadOnlySpan<int> order)
        {
            int start = vertices.Count;
            foreach (Vector2 vertex in mesh)
                vertices.Add(vertex);

            foreach (Rgba color in shades)
                this.shades.Add(color);

            foreach (int index in order)
                indices.Add(start + index);
        }

        protected override void DrawText(Matrix3x2 transform, Vector2 baseline, string text, int fontSize, Rgba color, int outlineSize, Rgba outlineColor)
        {
        }
    }
}
