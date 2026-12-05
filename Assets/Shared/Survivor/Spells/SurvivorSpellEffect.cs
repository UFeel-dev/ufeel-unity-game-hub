namespace GameHub.Survivor
{
    public abstract class SurvivorSpellEffect
    {
        public virtual bool DealsDamage => true;

        public virtual string? ValidationError() => null;

        public abstract bool Cast(SurvivorSpellContext context);
    }
}
