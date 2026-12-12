using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class UiSolidGraphic : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            Rect rect = GetPixelAdjustedRect();
            Color tint = color;
            Vector4 shading = tint.a > 0.002f ? new Vector4(tint.a, tint.r, tint.g, tint.b) : Vector4.zero;
            Color32 white = new(255, 255, 255, 255);
            helper.AddVert(new Vector3(rect.xMin, rect.yMin), white, shading);
            helper.AddVert(new Vector3(rect.xMin, rect.yMax), white, shading);
            helper.AddVert(new Vector3(rect.xMax, rect.yMax), white, shading);
            helper.AddVert(new Vector3(rect.xMax, rect.yMin), white, shading);
            helper.AddTriangle(0, 1, 2);
            helper.AddTriangle(2, 3, 0);
        }
    }
}
