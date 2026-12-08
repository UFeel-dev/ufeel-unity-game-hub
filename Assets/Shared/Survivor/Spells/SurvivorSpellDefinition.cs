using System;
using System.Collections.Generic;
using GameHub.Common;
using UFeel;

namespace GameHub.Survivor
{
    public class SurvivorSpellDefinition
    {
        public string Id { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string FrenchDisplayName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string FrenchDescription { get; set; } = string.Empty;

        public bool StartsUnlocked { get; set; } = true;

        public IReadOnlyList<string> EnglishCommandPhrases { get; set; } = Array.Empty<string>();

        public IReadOnlyList<string> FrenchCommandPhrases { get; set; } = Array.Empty<string>();

        public IReadOnlyList<string> GermanCommandPhrases { get; set; } = Array.Empty<string>();

        public SurvivorSpellEffect? Effect { get; set; }

        public float CooldownSeconds { get; set; } = 4f;

        public Rgba IconColor { get; set; } = new(1f, 0.44f, 0.12f, 1f);

        public SurvivorSpellRole Role { get; set; } = SurvivorSpellRole.Damage;

        public string CastCue { get; set; } = nameof(SurvivorSound.CastArcane);

        public string ImpactCue { get; set; } = string.Empty;

        public IReadOnlyList<string> PhrasesFor(SpeechLanguage language)
        {
            return language switch
            {
                SpeechLanguage.English => EnglishCommandPhrases,
                SpeechLanguage.French => FrenchCommandPhrases,
                SpeechLanguage.German => GermanCommandPhrases,
                _ => throw new ArgumentOutOfRangeException(nameof(language), language, null),
            };
        }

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
