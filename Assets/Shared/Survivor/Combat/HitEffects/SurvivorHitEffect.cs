namespace GameHub.Survivor
{
    public abstract class SurvivorHitEffect
    {
        public virtual string? ValidationError() => null;

        public abstract void Apply(SurvivorHitInfo hit);
    }
}
