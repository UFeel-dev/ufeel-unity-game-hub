using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Common
{
    public sealed class SolidMeshBuilder
    {
        private const float Flat = 1e-16f;

        private readonly List<Vector3> vertices = new();
        private readonly List<int> triangles = new();

        public SolidMesh Build() => new(vertices, triangles);

        // Rings go around the +Y axis from +X towards +Z, and from bottom to top.
        public SolidMeshBuilder Loft(IReadOnlyList<Vector3[]> rings, bool closed = true, bool capped = false, bool inside = false)
        {
            int count = rings[0].Length;
            int first = vertices.Count;
            foreach (Vector3[] ring in rings)
                vertices.AddRange(ring);

            int columns = closed ? count : count - 1;
            for (int ring = 0; ring + 1 < rings.Count; ring++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int next = (column + 1) % count;
                    int low = first + (ring * count);
                    Quad(low + column, low + next, low + count + next, low + count + column, inside);
                }
            }

            if (capped)
            {
                Cap(rings[0], !inside);
                Cap(rings[rings.Count - 1], inside);
            }

            return this;
        }

        public SolidMeshBuilder Ellipsoid(Vector3 center, Vector3 size, int segments = 16, int levels = 10)
        {
            Vector3[][] rings = new Vector3[levels + 1][];
            for (int level = 0; level <= levels; level++)
            {
                float angle = MathF.PI * level / levels;
                float radius = MathF.Sin(angle);
                float height = -MathF.Cos(angle);
                rings[level] = Ring(segments, turn => center + (size / 2f * new Vector3(radius * MathF.Cos(turn), height, radius * MathF.Sin(turn))));
            }

            return Loft(rings);
        }

        public SolidMeshBuilder Tube(int segments, params (Vector3 At, float Radius)[] path)
        {
            Vector3[][] rings = new Vector3[path.Length][];
            for (int i = 0; i < path.Length; i++)
            {
                Vector3 along = Vector3.Normalize(path[Math.Min(i + 1, path.Length - 1)].At - path[Math.Max(i - 1, 0)].At);
                Vector3 side = Vector3.Normalize(Vector3.Cross(along, MathF.Abs(along.Z) < 0.9f ? Vector3.UnitZ : Vector3.UnitX));
                Vector3 across = Vector3.Cross(side, along);
                (Vector3 center, float radius) = path[i];
                rings[i] = Ring(segments, turn => center + (((side * MathF.Cos(turn)) + (across * MathF.Sin(turn))) * radius));
            }

            return Loft(rings, capped: true);
        }

        public static Vector3[] Ring(int segments, Func<float, Vector3> point)
        {
            Vector3[] ring = new Vector3[segments];
            for (int i = 0; i < segments; i++)
                ring[i] = point(MathF.PI * 2f * i / segments);
            return ring;
        }

        private void Quad(int a, int b, int c, int d, bool inside)
        {
            Triangle(a, b, c, inside);
            Triangle(a, c, d, inside);
        }

        private void Triangle(int a, int b, int c, bool inside)
        {
            if (Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]).LengthSquared() < Flat)
                return;

            triangles.Add(a);
            triangles.Add(inside ? c : b);
            triangles.Add(inside ? b : c);
        }

        private void Cap(Vector3[] ring, bool down)
        {
            int first = vertices.Count;
            vertices.AddRange(ring);
            Vector3 center = Vector3.Zero;
            foreach (Vector3 point in ring)
                center += point / ring.Length;
            vertices.Add(center);
            for (int i = 0; i < ring.Length; i++)
                Triangle(first + i, first + ((i + 1) % ring.Length), first + ring.Length, down);
        }
    }
}
