using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed record SurvivorSpellLine(string Id, string Name, Rgba Color, int Level, bool IsEvolution, int Damage, int Kills, int Casts);
}
