using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GameHub.Car
{
    public sealed class CarPathView
    {
        private const float Lift = 0.06f;
        private const string ShaderResource = "WorldVertexColor";

        private readonly Transform car;
        private readonly Terrain terrain;
        private readonly GameObject root;
        private readonly Mesh mesh;
        private readonly List<Vector3> vertices = new();
        private readonly List<Color> colors = new();
        private readonly List<int> triangles = new();

        public CarPathView(Transform car, Terrain terrain)
        {
            this.car = car;
            this.terrain = terrain;
            root = new GameObject("CarPath");
            SceneManager.MoveGameObjectToScene(root, car.gameObject.scene);
            mesh = new Mesh { name = "CarPath" };
            mesh.MarkDynamic();
            root.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = root.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sharedMaterial = new Material(Resources.Load<Shader>(ShaderResource)) { name = ShaderResource };
        }

        public void SetVisible(bool visible)
        {
            if (root != null)
                root.SetActive(visible);
        }

        public void Draw(CarPath path)
        {
            Vector3 forward = Vector3.ProjectOnPlane(car.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f)
                return;

            forward.Normalize();
            // The hub shifts every root object of a room scene after it loads.
            root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Color tint = path.Color.ToColor().linear;
            vertices.Clear();
            colors.Clear();
            triangles.Clear();
            foreach (CarPathStroke stroke in path.Strokes)
            {
                System.Numerics.Vector2 along = stroke.To - stroke.From;
                if (along.LengthSquared() < 0.000001f)
                    continue;

                System.Numerics.Vector2 side = System.Numerics.Vector2.Normalize(new System.Numerics.Vector2(along.Y, -along.X)) * (stroke.Width / 2f);
                int first = vertices.Count;
                vertices.Add(Ground(stroke.From - side, right, forward));
                vertices.Add(Ground(stroke.From + side, right, forward));
                vertices.Add(Ground(stroke.To + side, right, forward));
                vertices.Add(Ground(stroke.To - side, right, forward));
                Color color = new(tint.r, tint.g, tint.b, stroke.Alpha);
                for (int i = 0; i < 4; i++)
                    colors.Add(color);

                triangles.Add(first);
                triangles.Add(first + 1);
                triangles.Add(first + 2);
                triangles.Add(first);
                triangles.Add(first + 2);
                triangles.Add(first + 3);
            }

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
        }

        public void Release()
        {
            if (root != null)
                Object.Destroy(root);

            Object.Destroy(mesh);
        }

        private Vector3 Ground(System.Numerics.Vector2 local, Vector3 right, Vector3 forward)
        {
            Vector3 point = car.position + (right * local.X) + (forward * local.Y);
            point.y = terrain.SampleHeight(point) + terrain.GetPosition().y + Lift;
            return point;
        }
    }
}
