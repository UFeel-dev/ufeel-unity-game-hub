using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorThemes
    {
        public static readonly SurvivorArenaTheme Crypt = new SurvivorArenaTheme
        {
            Terrain = SurvivorTerrain.Crypt,
            Floor = SurvivorCryptFloor.Ground,
            Border = new Rgba(0.4f, 0.42f, 0.5f, 0.7f),
            Accent = new Rgba(0.6f, 0.65f, 0.85f, 0.36f),
        };

        public static readonly SurvivorArenaTheme Ember = new SurvivorArenaTheme
        {
            Terrain = SurvivorTerrain.Ember,
            Floor = SurvivorEmberFloor.Ground,
            Border = new Rgba(0.6f, 0.3f, 0.15f, 0.7f),
            Accent = new Rgba(0.95f, 0.5f, 0.2f, 0.36f),
        };

        public static readonly SurvivorArenaTheme Grove = new SurvivorArenaTheme();

        public static readonly SurvivorArenaTheme Rift = new SurvivorArenaTheme
        {
            Terrain = SurvivorTerrain.Rift,
            Floor = SurvivorRiftFloor.Ground,
            Border = new Rgba(0.6f, 0.35f, 0.9f, 0.7f),
            Accent = new Rgba(0.75f, 0.45f, 1f, 0.4f),
        };
    }
}
