using System.Collections.Generic;

namespace GameHub.Survivor
{
    public interface ISurvivorUpgradeScreen : ISurvivorScreen
    {
        int? HandleVoice(IReadOnlyList<string> commandIds, string chooseId);
    }
}
