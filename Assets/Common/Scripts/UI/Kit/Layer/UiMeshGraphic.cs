using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class UiMeshGraphic : MaskableGraphic
    {
        private Mesh? mesh;
        private Mesh? shared;

        public void Show(Mesh batch)
        {
            if (shared == batch)
                return;

            shared = batch;
            SetVerticesDirty();
        }

        public void SetMesh(List<Vector3> vertices, List<Color32> colors, List<Vector4> shading, List<int> triangles)
        {
            if (mesh == null)
            {
                mesh = new Mesh { name = "UiMesh" };
                mesh.MarkDynamic();
            }

            shared = null;
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, shading);
            mesh.SetTriangles(triangles, 0, false);
            SetVerticesDirty();
        }

        protected override void UpdateGeometry()
        {
            if (shared != null)
            {
                canvasRenderer.SetMesh(shared);
                return;
            }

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
