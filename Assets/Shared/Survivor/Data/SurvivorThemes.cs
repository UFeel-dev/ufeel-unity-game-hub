using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorThemes
    {
        public static readonly SurvivorArenaTheme Crypt = new SurvivorArenaTheme
        {
            Floor = new Rgba(0.05f, 0.05f, 0.07f),
            Border = new Rgba(0.4f, 0.42f, 0.5f, 0.7f),
            Grid = new Rgba(0.2f, 0.2f, 0.26f, 0.3f),
            SanctuaryFill = new Rgba(0.08f, 0.08f, 0.11f, 0.72f),
            SanctuaryRune = new Rgba(0.6f, 0.65f, 0.85f, 0.36f),
            Tuft = new Rgba(0.35f, 0.45f, 0.35f, 0.55f),
            Pebble = new Rgba(0.3f, 0.3f, 0.34f, 0.7f),
            Crack = new Rgba(0.01f, 0.01f, 0.02f, 0.75f),
            Bone = new Rgba(0.85f, 0.82f, 0.72f, 0.7f),
            TuftWeight = 0.15f,
            FlowerWeight = 0f,
            PebbleWeight = 0.3f,
            CrackWeight = 0.25f,
            BoneWeight = 0.3f,
        };

        public static readonly SurvivorArenaTheme Ember = new SurvivorArenaTheme
        {
            Floor = new Rgba(0.09f, 0.05f, 0.04f),
            Border = new Rgba(0.6f, 0.3f, 0.15f, 0.7f),
            Grid = new Rgba(0.3f, 0.15f, 0.08f, 0.3f),
            SanctuaryFill = new Rgba(0.13f, 0.07f, 0.05f, 0.72f),
            SanctuaryRune = new Rgba(0.95f, 0.5f, 0.2f, 0.36f),
            Tuft = new Rgba(0.55f, 0.45f, 0.2f, 0.6f),
            Pebble = new Rgba(0.2f, 0.17f, 0.16f, 0.75f),
            Crack = new Rgba(0.85f, 0.3f, 0.08f, 0.55f),
            Ember = new Rgba(1f, 0.55f, 0.15f, 0.85f),
            TuftWeight = 0.1f,
            FlowerWeight = 0f,
            PebbleWeight = 0.3f,
            CrackWeight = 0.35f,
            EmberWeight = 0.25f,
        };

        public static readonly SurvivorArenaTheme Grove = new SurvivorArenaTheme();

        public static readonly SurvivorArenaTheme Rift = new SurvivorArenaTheme
        {
            Floor = new Rgba(0.05f, 0.03f, 0.08f),
            Border = new Rgba(0.6f, 0.35f, 0.9f, 0.7f),
            Grid = new Rgba(0.3f, 0.15f, 0.45f, 0.3f),
            SanctuaryFill = new Rgba(0.09f, 0.05f, 0.13f, 0.72f),
            SanctuaryRune = new Rgba(0.75f, 0.45f, 1f, 0.4f),
            Pebble = new Rgba(0.25f, 0.2f, 0.32f, 0.7f),
            Crack = new Rgba(0.7f, 0.35f, 1f, 0.5f),
            Ember = new Rgba(0.75f, 0.5f, 1f, 0.85f),
            TuftWeight = 0f,
            FlowerWeight = 0f,
            PebbleWeight = 0.4f,
            CrackWeight = 0.3f,
            EmberWeight = 0.3f,
        };
    }
}
