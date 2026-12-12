using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public interface ISurvivorUiBackend : IUiLayers
    {

        IEnumerable<string> EngineLines();

        void ShowCursor(bool visible);
    }
}
