using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public interface ISurvivorUiBackend : IUiLayers
    {
        ISurvivorDrawing Drawing(IUiLayer layer, UiRect rect, IUiNode? parent = null);

        IEnumerable<string> EngineLines();

        void ShowCursor(bool visible);
    }
}
