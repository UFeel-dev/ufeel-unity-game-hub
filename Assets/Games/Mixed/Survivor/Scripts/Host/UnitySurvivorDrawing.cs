using GameHub.Common;
using UnityEngine;

namespace GameHub.Survivor
{
    public sealed class UnitySurvivorDrawing : UnityUiNode, ISurvivorDrawing
    {
        public UnitySurvivorDrawing(RectTransform transform, UiRect rect, UiKit kit)
            : base(transform, rect)
        {
            Canvas = new UnitySurvivorCanvas(transform, kit);
        }

        public SurvivorMeshCanvas Canvas { get; }
    }
}
