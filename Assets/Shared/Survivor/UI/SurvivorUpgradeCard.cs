using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed record SurvivorUpgradeCard(SurvivorUpgradeDefinition Definition, string VoiceId, IReadOnlyList<string> Phrases, int SpellLevel);
}
