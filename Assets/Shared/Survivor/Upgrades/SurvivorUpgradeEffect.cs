namespace GameHub.Survivor
{
    public abstract class SurvivorUpgradeEffect
    {
        public virtual string? SpellId => null;

        public virtual bool CanApply(SurvivorUpgradeContext context) => true;

        public virtual string? ValidationError() => null;

        public abstract void Apply(SurvivorUpgradeContext context);
    }
}
