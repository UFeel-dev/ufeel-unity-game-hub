using UnityEngine;

namespace GameHub.Common
{
    public sealed class UnityUiDrawing : UnityUiNode, IUiDrawing
    {
        public UnityUiDrawing(RectTransform transform, UiRect rect, UiKit kit)
            : base(transform, rect)
        {
            Canvas = new UnityUiMeshCanvas(transform, kit);
        }

        public UiMeshCanvas Canvas { get; }
    }
}
