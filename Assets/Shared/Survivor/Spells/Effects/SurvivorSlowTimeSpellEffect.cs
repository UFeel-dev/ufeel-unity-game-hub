using System;
namespace GameHub.Survivor
{
    public sealed class SurvivorSlowTimeSpellEffect : SurvivorSpellEffect
    {
        public SurvivorStatus? Status { get; set; }
        public Func<SurvivorTimeWarp>? Warp { get; set; }

        public override bool DealsDamage => false;

        public override string? ValidationError()
        {
            return Status == null || Warp == null ? "slow time effect needs a status and a warp scene" : Status.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorTimeWarp warp = Warp!();

            if (context.World.Enemies is SurvivorEnemyRegistry registry)
            {
                foreach (SurvivorEnemyBase enemy in registry.Enemies)
                {
                    if (enemy.IsAlive)
                        enemy.ApplyStatus(Status!, context.EffectMultiplier, context.DamageMultiplier, context.SpellId);
                }
            }

            warp.Initialize(context.Caster, Status!.Duration);
            context.Spawn(warp, context.Caster.Position);
            return true;
        }
    }
}
