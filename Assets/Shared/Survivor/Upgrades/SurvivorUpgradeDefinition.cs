using UFeel;

namespace GameHub.Survivor
{
    public class SurvivorUpgradeDefinition
    {
        public string Id { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string FrenchDisplayName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string FrenchDescription { get; set; } = string.Empty;

        public SurvivorUpgradeRarity Rarity { get; set; } = SurvivorUpgradeRarity.Common;

        public SurvivorUpgradeEffect? Effect { get; set; }

        public int MaximumStacks { get; set; } = 1;

        public float ChoiceWeight { get; set; } = 1f;

        public bool IsFallback { get; set; }

        public string DisplayNameFor(SpeechLanguage language)
        {
            return language == SpeechLanguage.French && !string.IsNullOrWhiteSpace(FrenchDisplayName)
                ? FrenchDisplayName
                : DisplayName;
        }

        public string DescriptionFor(SpeechLanguage language)
        {
            return language == SpeechLanguage.French && !string.IsNullOrWhiteSpace(FrenchDescription)
                ? FrenchDescription
                : Description;
        }
    }
}
