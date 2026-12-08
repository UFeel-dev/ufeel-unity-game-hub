using System;
using GameHub.Common;

namespace GameHub.Survivor
{
    public enum SurvivorEliteModifier
    {
        Swift,
        Armored,
        Vampiric,
        Volatile,
        Splitting,
        Frenzied,
    }

    public static class SurvivorElites
    {
        public const float HealthMultiplier = 4f;
        public const float SpeedMultiplier = 1.15f;
        public const int ExtraDamage = 1;
        public const int ExperienceMultiplier = 5;

        private static readonly SurvivorEliteModifier[] Modifiers = (SurvivorEliteModifier[])Enum.GetValues(typeof(SurvivorEliteModifier));

        public static SurvivorEliteModifier Random(SurvivorRandom random) => random.Pick(Modifiers);

        public static Rgba Color(SurvivorEliteModifier modifier)
        {
            return modifier switch
            {
                SurvivorEliteModifier.Swift => new Rgba(0.4f, 0.95f, 1f),
                SurvivorEliteModifier.Armored => new Rgba(0.75f, 0.8f, 0.9f),
                SurvivorEliteModifier.Vampiric => new Rgba(0.95f, 0.15f, 0.25f),
                SurvivorEliteModifier.Volatile => new Rgba(1f, 0.55f, 0.15f),
                SurvivorEliteModifier.Splitting => new Rgba(0.3f, 0.95f, 0.7f),
                _ => new Rgba(1f, 0.35f, 0.9f),
            };
        }

        public static string Name(SurvivorEliteModifier modifier)
        {
            return modifier switch
            {
                SurvivorEliteModifier.Swift => SurvivorLocalization.Text("Swift", "Rapide"),
                SurvivorEliteModifier.Armored => SurvivorLocalization.Text("Armored", "Blindé"),
                SurvivorEliteModifier.Vampiric => SurvivorLocalization.Text("Vampiric", "Vampire"),
                SurvivorEliteModifier.Volatile => SurvivorLocalization.Text("Volatile", "Explosif"),
                SurvivorEliteModifier.Splitting => SurvivorLocalization.Text("Splitting", "Scissipare"),
                _ => SurvivorLocalization.Text("Frenzied", "Enragé"),
            };
        }
    }
}
