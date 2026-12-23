using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellLevelUpgradeEffect : SurvivorUpgradeEffect
    {
        public string Spell { get; set; } = string.Empty;

        public override string? SpellId => Spell;

        public static SurvivorUpgradeDefinition CreateDefinition(SurvivorSpellDefinition spell)
        {
            (float damage, float area, float effect) = SurvivorSpellLevels.PerLevel(spell.Role);
            List<string> parts = new();
            if (spell.Effect?.DealsDamage != false)
                AddPart(parts, damage, "damage");
            AddPart(parts, area, "area");
            string effectLabel = spell.Role switch
            {
                SurvivorSpellRole.Control => "status duration",
                SurvivorSpellRole.Mobility => "distance",
                _ => "strength and duration",
            };
            AddPart(parts, effect, effectLabel);
            int cooldown = SurvivorMath.RoundToInt((1f - SurvivorSpellLevels.CooldownPerLevel) * 100f);
            parts.Add($"-{cooldown}% cooldown");
            return new SurvivorUpgradeDefinition
            {
                Id = $"level_{spell.Id}",
                DisplayName = spell.DisplayName,
                FrenchDisplayName = spell.FrenchDisplayName,
                Description = string.Join("\n", parts),
                Rarity = SurvivorUpgradeRarity.Uncommon,
                MaximumStacks = SurvivorSpellController.MaximumSpellLevel - 1,
                Effect = new SurvivorSpellLevelUpgradeEffect { Spell = spell.Id },
            };
        }

        private static void AddPart(List<string> parts, float perLevel, string label)
        {
            if (perLevel <= 0f)
                return;

            int percent = SurvivorMath.RoundToInt(perLevel * 100f);
            parts.Add($"+{percent}% {label}");
        }

        public override bool CanApply(SurvivorUpgradeContext context)
        {
            return context.SpellController.CanLevelUpSpell(Spell);
        }

        public override string? ValidationError()
        {
            return string.IsNullOrWhiteSpace(Spell) ? "spell level effect needs a spell id" : null;
        }

        public override void Apply(SurvivorUpgradeContext context)
        {
            context.SpellController.LevelUpSpell(Spell);
        }
    }
}
