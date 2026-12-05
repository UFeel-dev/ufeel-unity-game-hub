using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorGlobalStatusSpellEffect : SurvivorSpellEffect
    {
        private static readonly List<SurvivorEnemyBase> Targets = new();

        public SurvivorStatus? Status { get; set; }
        public SurvivorHit? Hit { get; set; }
        public float Radius { get; set; } = 900f;
        public Rgba Flash { get; set; } = new(0.7f, 0.9f, 1f);

        public override bool DealsDamage => Hit?.DealsDamage == true || Status?.DealsDamage == true;

        public override string? ValidationError()
        {
            if ((Status == null && Hit == null) || !SurvivorValidation.IsPositive(Radius))
                return "global status effect needs a status or a hit and a positive radius";

            return Status?.ValidationError() ?? Hit?.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            Vector2 center = context.Caster.Position;
            float reach = Radius * context.AreaMultiplier;
            SurvivorBurst.Spawn(context.World, center, reach, Flash, 0.6f);
            context.World.Enemies.EnemiesWithin(center, reach, Targets);
            foreach (SurvivorEnemyBase enemy in Targets)
            {
                if (!enemy.IsAlive)
                    continue;

                if (Status != null)
                    enemy.ApplyStatus(Status, context.EffectMultiplier, context.DamageMultiplier, context.SpellId);

                Hit?.Apply(context, enemy, center);
            }

            return true;
        }
    }
}
