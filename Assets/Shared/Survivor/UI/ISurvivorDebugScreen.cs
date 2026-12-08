using System;

namespace GameHub.Survivor
{
    public interface ISurvivorDebugScreen : ISurvivorScreen
    {
        int Tab { get; }

        int Row { get; }

        Action? Pending { get; }
    }
}
