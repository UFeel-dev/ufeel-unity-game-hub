using UFeel;

namespace GameHub.Survivor
{
    public class SurvivorEvolutionUpgradeEffect : SurvivorUpgradeEffect
    {
        private const float EvolutionWeight = 30f;

        public string EvolvedId { get; set; } = string.Empty;

        public override string? SpellId => EvolvedId;

        public static SurvivorUpgradeDefinition CreateDefinition(SurvivorEvolutionDefinition evolution)
        {
            SurvivorSpellDefinition evolved = evolution.Evolved!;
            SurvivorSpellDefinition first = evolution.FirstSpell!;
            SurvivorSpellDefinition second = evolution.SecondSpell!;
            static string Describe(string first, string second) =>
                $"Evolution of {first} and {second}. Say both names to cast it. Both spells stay castable.";

            return new SurvivorUpgradeDefinition
            {
                Id = $"evolve_{evolved.Id}",
                DisplayName = evolved.DisplayName,
                FrenchDisplayName = evolved.FrenchDisplayName,
                Description = Describe(first.DisplayName, second.DisplayName),
                FrenchDescription = Describe(first.DisplayNameFor(SpeechLanguage.French), second.DisplayNameFor(SpeechLanguage.French)),
                Rarity = SurvivorUpgradeRarity.Legendary,
                ChoiceWeight = EvolutionWeight,
                MaximumStacks = 1,
                Effect = new SurvivorEvolutionUpgradeEffect { EvolvedId = evolved.Id },
            };
        }

        public override bool CanApply(SurvivorUpgradeContext context)
        {
            return context.SpellController.CanEvolve(EvolvedId);
        }

        public override string? ValidationError()
        {
            return string.IsNullOrWhiteSpace(EvolvedId) ? "evolution effect needs an evolved spell id" : null;
        }

        public override void Apply(SurvivorUpgradeContext context)
        {
            context.SpellController.UnlockSpell(EvolvedId);
            context.SpellController.World.Sounds.Play(SurvivorSound.Evolution);
        }
    }
}
