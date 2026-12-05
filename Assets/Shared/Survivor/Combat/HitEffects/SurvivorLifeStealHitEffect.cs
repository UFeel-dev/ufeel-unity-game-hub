namespace GameHub.Survivor
{
    public sealed class SurvivorLifeStealHitEffect : SurvivorHitEffect
    {
        public float HealingPerDamage { get; set; } = 0.25f;

        public override string? ValidationError()
        {
            return SurvivorValidation.IsPositive(HealingPerDamage)
                ? null
                : "life steal healing per damage must be finite and positive";
        }

        public override void Apply(SurvivorHitInfo hit)
        {
            if (hit.DamageDealt <= 0)
                return;

            hit.Context.HealCaster(hit.DamageDealt * HealingPerDamage);
            hit.Target.World.Sounds.Play(SurvivorSound.Drain);
        }
    }
}
