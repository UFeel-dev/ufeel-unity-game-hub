namespace GameHub.Survivor
{
    public sealed class SurvivorUnlockSpellUpgradeEffect : SurvivorUpgradeEffect
    {
        public string Spell { get; set; } = string.Empty;

        public override string? SpellId => Spell;

        public override bool CanApply(SurvivorUpgradeContext context)
        {
            return !string.IsNullOrWhiteSpace(Spell) &&
                   context.SpellController.CanUnlockSpell(Spell);
        }

        public override string? ValidationError()
        {
            return string.IsNullOrWhiteSpace(Spell)
                ? "spell unlock effect needs a spell id"
                : null;
        }

        public override void Apply(SurvivorUpgradeContext context)
        {
            context.SpellController.UnlockSpell(Spell);
        }
    }
}
