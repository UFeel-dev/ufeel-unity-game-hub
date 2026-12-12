using UnityEngine;

namespace GameHub.Common
{
    public sealed class UnityUiDrawing : UnityUiNode, IUiDrawing
    {
        public UnityUiDrawing(RectTransform transform, UiRect rect, UiKit kit, bool gammaBlend = false)
            : base(transform, rect)
        {
            Canvas = new UnityUiMeshCanvas(transform, kit, gammaBlend);
        }

        public UiMeshCanvas Canvas { get; }
    }
}
