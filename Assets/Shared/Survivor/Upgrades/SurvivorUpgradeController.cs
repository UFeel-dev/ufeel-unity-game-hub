using System;
using System.Collections.Generic;
using System.Linq;

namespace GameHub.Survivor
{
    public sealed class SurvivorUpgradeController
    {
        private readonly Dictionary<string, SurvivorUpgradeDefinition> definitionsById =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> stacksById =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly List<SurvivorUpgradeDefinition> definitions = new();
        private readonly SurvivorRandom random;

        public SurvivorUpgradeController(
            IEnumerable<SurvivorUpgradeDefinition> upgrades,
            IEnumerable<SurvivorUpgradeDefinition> generatedDefinitions,
            SurvivorRandom random)
        {
            this.random = random;
            SurvivorGuard.NotNull(upgrades, nameof(upgrades));
            SurvivorGuard.NotNull(generatedDefinitions, nameof(generatedDefinitions));

            foreach (SurvivorUpgradeDefinition? definition in upgrades.Concat(generatedDefinitions))
                Register(definition);

            if (!definitions.Any(definition => definition.IsFallback))
                throw new ArgumentException("The Survivor upgrade catalog needs at least one fallback upgrade.", nameof(upgrades));

            if (!double.IsFinite(definitions.Sum(definition => definition.ChoiceWeight)))
                throw new ArgumentException("Survivor upgrade choice weights have an invalid total.", nameof(upgrades));
        }

        public IReadOnlyList<SurvivorUpgradeDefinition> CreateChoices(
            SurvivorUpgradeContext context,
            int choiceCount,
            Func<SurvivorUpgradeDefinition, bool>? filter = null)
        {
            SurvivorGuard.NotNull(context, nameof(context));
            SurvivorGuard.Positive(choiceCount, nameof(choiceCount));

            List<SurvivorUpgradeDefinition> eligible = Eligible(context, fallback: false);
            if (filter != null)
                eligible.RemoveAll(definition => !filter(definition));
            else if (eligible.Count == 0)
                eligible = Eligible(context, fallback: true);

            List<SurvivorUpgradeDefinition> choices = new(Math.Min(choiceCount, eligible.Count));
            while (choices.Count < choiceCount && eligible.Count > 0)
            {
                double totalWeight = eligible.Sum(Weight);
                double draw = random.Value() * totalWeight;
                int selectedIndex = eligible.Count - 1;
                for (int i = 0; i < eligible.Count; i++)
                {
                    draw -= Weight(eligible[i]);
                    if (draw < 0d)
                    {
                        selectedIndex = i;
                        break;
                    }
                }

                choices.Add(eligible[selectedIndex]);
                eligible.RemoveAt(selectedIndex);
            }

            return choices;
        }

        public void Apply(SurvivorUpgradeDefinition definition, SurvivorUpgradeContext context)
        {
            SurvivorGuard.NotNull(definition, nameof(definition));
            SurvivorGuard.NotNull(context, nameof(context));
            if (!definitionsById.TryGetValue(definition.Id, out SurvivorUpgradeDefinition? registered) ||
                !ReferenceEquals(registered, definition))
            {
                throw new ArgumentException("The selected upgrade is not part of this run's catalog.", nameof(definition));
            }

            if (!CanApply(definition, context))
                throw new InvalidOperationException($"Survivor upgrade '{definition.Id}' can no longer be applied.");

            definition.Effect!.Apply(context);
            stacksById[definition.Id] = checked(GetStackCount(definition.Id) + 1);
        }

        public int GetStackCount(string id)
        {
            return stacksById.TryGetValue(id, out int stacks) ? stacks : 0;
        }

        public void Reset()
        {
            stacksById.Clear();
        }

        private void Register(SurvivorUpgradeDefinition? definition)
        {
            if (definition == null ||
                string.IsNullOrWhiteSpace(definition.DisplayName) ||
                string.IsNullOrWhiteSpace(definition.Description) ||
                definition.Effect == null ||
                definition.MaximumStacks <= 0 ||
                !Enum.IsDefined(typeof(SurvivorUpgradeRarity), definition.Rarity) ||
                !SurvivorValidation.IsPositive(definition.ChoiceWeight))
            {
                throw new ArgumentException("The Survivor upgrade catalog contains an incomplete or invalid definition.");
            }

            if (!SurvivorValidation.IsValidId(definition.Id))
                throw new ArgumentException($"Survivor upgrade id '{definition.Id}' may only contain letters, numbers, underscores, and hyphens.");

            string? error = definition.Effect.ValidationError();
            if (error != null)
                throw new ArgumentException($"Survivor upgrade '{definition.Id}' has an invalid effect: {error}");

            if (!definitionsById.TryAdd(definition.Id, definition))
                throw new ArgumentException($"Duplicate Survivor upgrade id '{definition.Id}'.");

            definitions.Add(definition);
        }

        private List<SurvivorUpgradeDefinition> Eligible(SurvivorUpgradeContext context, bool fallback)
        {
            return definitions
                .Where(definition => definition.IsFallback == fallback && CanApply(definition, context))
                .ToList();
        }

        private bool CanApply(SurvivorUpgradeDefinition definition, SurvivorUpgradeContext context)
        {
            return GetStackCount(definition.Id) < definition.MaximumStacks && definition.Effect!.CanApply(context);
        }

        private static double Weight(SurvivorUpgradeDefinition definition)
        {
            return definition.ChoiceWeight * definition.Rarity switch
            {
                SurvivorUpgradeRarity.Common => 1d,
                SurvivorUpgradeRarity.Uncommon => 0.5d,
                SurvivorUpgradeRarity.Rare => 0.22d,
                SurvivorUpgradeRarity.Epic => 0.09d,
                SurvivorUpgradeRarity.Legendary => 0.035d,
                _ => throw new ArgumentOutOfRangeException(nameof(definition), definition.Rarity, null),
            };
        }
    }
}
