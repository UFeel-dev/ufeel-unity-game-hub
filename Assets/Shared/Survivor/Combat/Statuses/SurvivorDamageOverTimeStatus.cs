using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorDamageOverTimeStatus : SurvivorStatus
    {
        public float Interval { get; set; } = 1f;

        public int Damage { get; set; } = 1;

        public int DamageWhileMoving { get; set; } = 1;

        public bool StopsRegeneration { get; set; }

        public override float TickInterval => Interval;

        public override bool BlocksRegeneration => StopsRegeneration;

        public override bool DealsDamage => true;

        public override string? ValidationError()
        {
            if (!SurvivorValidation.IsPositive(Interval) || Damage <= 0 || DamageWhileMoving < Damage)
                return "damage over time needs a positive tick interval and damage, and moving damage at least as high";

            return base.ValidationError();
        }

        public override void OnTick(SurvivorEnemyBase target, int stacks, float damageMultiplier, string? source)
        {
            int baseDamage = target.IsMoving ? DamageWhileMoving : Damage;
            target.TakeDamage(Math.Max(1, SurvivorMath.RoundToInt(baseDamage * stacks * damageMultiplier)), sound: null, source: source);
        }
    }
}
