using GameHub.Common;

namespace GameHub.Survivor
{
    public interface ISurvivorDrawing : IUiNode
    {
        SurvivorMeshCanvas Canvas { get; }
    }
}
