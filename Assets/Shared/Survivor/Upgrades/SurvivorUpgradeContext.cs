namespace GameHub.Survivor
{
    public sealed class SurvivorUpgradeContext
    {
        internal SurvivorUpgradeContext(
            SurvivorRunStats stats,
            SurvivorHealth health,
            SurvivorSpellController spellController,
            SurvivorScoreManager score)
        {
            Stats = stats;
            Health = health;
            SpellController = spellController;
            Score = score;
        }

        public SurvivorRunStats Stats { get; }

        public SurvivorHealth Health { get; }

        public SurvivorSpellController SpellController { get; }

        public SurvivorScoreManager Score { get; }
    }
}
