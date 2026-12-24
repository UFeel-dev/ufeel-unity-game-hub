using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Common
{
    // Godot axes, facing -Z. The front of a triangle is clockwise.
    public sealed class SolidMesh
    {
        public SolidMesh(IReadOnlyList<Vector3> vertices, IReadOnlyList<int> triangles)
        {
            Vertices = vertices;
            Triangles = triangles;
            Normals = SmoothNormals(vertices, triangles);
        }

        public IReadOnlyList<Vector3> Vertices { get; }

        public IReadOnlyList<Vector3> Normals { get; }

        public IReadOnlyList<int> Triangles { get; }

        private static Vector3[] SmoothNormals(IReadOnlyList<Vector3> vertices, IReadOnlyList<int> triangles)
        {
            Vector3[] normals = new Vector3[vertices.Count];
            for (int i = 0; i < triangles.Count; i += 3)
            {
                Vector3 a = vertices[triangles[i]];
                Vector3 face = Vector3.Cross(vertices[triangles[i + 2]] - a, vertices[triangles[i + 1]] - a);
                for (int corner = 0; corner < 3; corner++)
                    normals[triangles[i + corner]] += face;
            }

            for (int i = 0; i < normals.Length; i++)
                normals[i] = normals[i].LengthSquared() > 0f ? Vector3.Normalize(normals[i]) : Vector3.UnitY;
            return normals;
        }
    }
}
