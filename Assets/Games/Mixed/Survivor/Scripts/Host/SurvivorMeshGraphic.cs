using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Survivor
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class SurvivorMeshGraphic : MaskableGraphic
    {
        private Mesh? mesh;

        public void SetMesh(List<Vector3> vertices, List<Color32> colors, List<Vector2> alphas, List<int> triangles)
        {
            if (mesh == null)
            {
                mesh = new Mesh { name = "SurvivorMesh" };
                mesh.MarkDynamic();
            }

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, alphas);
            mesh.SetTriangles(triangles, 0, false);
            SetVerticesDirty();
        }

        protected override void UpdateGeometry()
        {
            if (mesh == null)
            {
                workerMesh.Clear();
                canvasRenderer.SetMesh(workerMesh);
                return;
            }

            canvasRenderer.SetMesh(mesh);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (mesh != null)
                Destroy(mesh);
        }
    }
}
