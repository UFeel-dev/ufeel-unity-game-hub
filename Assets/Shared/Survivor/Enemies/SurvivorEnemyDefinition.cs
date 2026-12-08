using System;
using UFeel;

namespace GameHub.Survivor
{
    public enum SurvivorEnemyTier
    {
        Fodder,
        Regular,
        Heavy,
        Elite,
        Boss,
    }

    public class SurvivorEnemyDefinition
    {
        public Func<SurvivorEnemyBase>? Create { get; set; }

        public string DisplayName { get; set; } = string.Empty;

        public string FrenchDisplayName { get; set; } = string.Empty;

        public string Id { get; set; } = string.Empty;

        public string Ability { get; set; } = string.Empty;

        public string FrenchAbility { get; set; } = string.Empty;

        public string Counter { get; set; } = string.Empty;

        public string FrenchCounter { get; set; } = string.Empty;

        public SurvivorEnemyTier Tier { get; set; } = SurvivorEnemyTier.Fodder;

        public string DeathCue { get; set; } = nameof(SurvivorSound.EnemyDeath);

        public float SpawnWeight { get; set; } = 1f;

        public int PackSize { get; set; } = 1;

        public float MinimumSpawnDistance { get; set; } = 680f;

        public float MaximumSpawnDistance { get; set; } = 900f;

        public SurvivorSound DeathSound => Enum.TryParse(DeathCue, out SurvivorSound sound) ? sound : SurvivorSound.EnemyDeath;

        public string DisplayNameFor(SpeechLanguage language)
        {
            return language == SpeechLanguage.French && !string.IsNullOrWhiteSpace(FrenchDisplayName) ? FrenchDisplayName : DisplayName;
        }

        public string AbilityFor(SpeechLanguage language) => Localized(language, Ability, FrenchAbility);

        public string CounterFor(SpeechLanguage language) => Localized(language, Counter, FrenchCounter);

        public string? ValidationError()
        {
            if (Create == null || string.IsNullOrWhiteSpace(DisplayName) || string.IsNullOrWhiteSpace(Id))
                return "an enemy needs a scene, a display name and an id";

            if (!SurvivorValidation.IsPositive(SpawnWeight) || PackSize < 1 || !SurvivorValidation.IsNonNegative(MinimumSpawnDistance) ||
                !float.IsFinite(MaximumSpawnDistance) || MaximumSpawnDistance < MinimumSpawnDistance)
            {
                return $"enemy '{DisplayName}' needs a positive spawn weight and a valid spawn distance range";
            }

            return Enum.TryParse(DeathCue, out SurvivorSound _) ? null : $"enemy '{DisplayName}' names an unknown death cue";
        }

        private static string Localized(SpeechLanguage language, string english, string french)
        {
            return language == SpeechLanguage.French && !string.IsNullOrWhiteSpace(french) ? french : english;
        }
    }
}
