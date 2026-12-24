using System.Linq;
using UnityEngine;
using NumericsVector3 = System.Numerics.Vector3;

namespace GameHub.Common
{
    public static class SolidMeshConversion
    {
        public static Mesh ToUnity(this SolidMesh solid)
        {
            Mesh mesh = new()
            {
                vertices = solid.Vertices.Select(Flip).ToArray(),
                normals = solid.Normals.Select(Flip).ToArray(),
                triangles = solid.Triangles.ToArray(),
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        public static void AddSolid(this Transform parent, SolidMesh solid, Material material)
        {
            GameObject part = new(material.name, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(parent, false);
            part.GetComponent<MeshFilter>().sharedMesh = solid.ToUnity();
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static Vector3 Flip(NumericsVector3 point) => new(point.X, point.Y, -point.Z);
    }
}
