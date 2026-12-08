using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorZoneSpellEffect : SurvivorSpellEffect
    {
        public Func<SurvivorZone>? Zone { get; set; }
        public float AutoAimRange { get; set; }
        public float CastDistance { get; set; }
        public float Duration { get; set; } = 4f;
        public float TickInterval { get; set; } = 0.5f;
        public SurvivorHit? TickHit { get; set; }
        public float PullSpeed { get; set; }
        public SurvivorHit? ExpirationHit { get; set; }
        public bool FollowCaster { get; set; }
        public float DriftSpeed { get; set; }

        public override bool DealsDamage => TickHit?.DealsDamage == true || ExpirationHit?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (Zone == null)
                return "zone effect needs a zone scene";

            if (!SurvivorValidation.IsNonNegative(AutoAimRange) ||
                !SurvivorValidation.IsNonNegative(CastDistance) ||
                !SurvivorValidation.IsPositive(Duration) ||
                !SurvivorValidation.IsPositive(TickInterval) ||
                !SurvivorValidation.IsNonNegative(PullSpeed) ||
                !SurvivorValidation.IsNonNegative(DriftSpeed))
            {
                return "zone effect needs a non-negative auto-aim range, cast distance, pull speed, and drift speed, and a positive duration and tick interval";
            }

            return TickHit?.ValidationError() ?? ExpirationHit?.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorPlayerController caster = context.Caster;
            if (caster.ScriptedAim is Vector2 aim && !FollowCaster)
                return Spawn(context, aim);

            SurvivorEnemyBase? target = context.FindNearestEnemy(AutoAimRange);
            return Spawn(context, target?.Position ?? caster.Position + (caster.LookDirection * CastDistance));
        }

        public bool Spawn(SurvivorSpellContext context, Vector2 globalPosition)
        {
            SurvivorZone zone = Zone!();

            zone.Initialize(
                context,
                new SurvivorZoneSettings(Duration, TickInterval, TickHit, PullSpeed, ExpirationHit, FollowCaster, DriftSpeed));
            context.Spawn(zone, globalPosition);
            return true;
        }
    }
}
