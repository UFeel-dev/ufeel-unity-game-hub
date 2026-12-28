using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorStatuses
    {
        public static readonly SurvivorDamageOverTimeStatus Bleed = new SurvivorDamageOverTimeStatus
        {
            Duration = 4f,
            Tint = new Rgba(0.85f, 0.15f, 0.2f),
            Kind = SurvivorStatusKind.Damage,
            Interval = 1f,
            Damage = 1,
            DamageWhileMoving = 2,
        };

        public static readonly SurvivorDamageOverTimeStatus Burn = new SurvivorDamageOverTimeStatus
        {
            Duration = 3f,
            Tint = new Rgba(1f, 0.55f, 0.2f),
            Kind = SurvivorStatusKind.Damage,
            Interval = 1f,
            Damage = 1,
            DamageWhileMoving = 1,
            StopsRegeneration = true,
        };

        public static readonly SurvivorChainLightningHitEffect ChainLightning = new SurvivorChainLightningHitEffect { Jumps = 3, JumpRange = 180f, Damage = 1, ArcColor = new Rgba(0.55f, 0.82f, 1f) };

        public static readonly SurvivorModifierStatus Freeze = new SurvivorModifierStatus
        {
            Duration = 1f,
            Tint = new Rgba(0.75f, 0.95f, 1f),
            Kind = SurvivorStatusKind.Stun,
            SpeedMultiplier = 0f,
            StopsAttacks = true,
        };

        public static readonly SurvivorModifierStatus Chill = new SurvivorModifierStatus
        {
            Duration = 1.3f,
            Tint = new Rgba(0.6f, 0.85f, 1f),
            Kind = SurvivorStatusKind.Slow,
            MaxStacks = 3,
            FreezeAtStacks = 3,
            FreezeStatus = SurvivorStatuses.Freeze,
            SpeedMultiplier = 0.45f,
        };

        public static readonly SurvivorTargetingStatus Confusion = new SurvivorTargetingStatus
        {
            Duration = 4f,
            Tint = new Rgba(1f, 0.5f, 0.9f),
            Kind = SurvivorStatusKind.Control,
            Target = SurvivorEnemyTarget.NearestEnemy,
        };

        public static readonly SurvivorModifierStatus Corrosion = new SurvivorModifierStatus
        {
            Duration = 6f,
            Tint = new Rgba(0.65f, 0.8f, 0.25f),
            Kind = SurvivorStatusKind.Debuff,
            ArmorLoss = 2,
        };

        public static readonly SurvivorModifierStatus Mark = new SurvivorModifierStatus
        {
            Duration = 5f,
            Tint = new Rgba(1f, 0.92f, 0.3f),
            Kind = SurvivorStatusKind.Debuff,
            DamageMultiplier = 1.5f,
        };

        public static readonly SurvivorDamageOverTimeStatus Poison = new SurvivorDamageOverTimeStatus
        {
            Duration = 4f,
            Tint = new Rgba(0.5f, 1f, 0.35f),
            Kind = SurvivorStatusKind.Damage,
            MaxStacks = 3,
            Interval = 1f,
            Damage = 1,
            DamageWhileMoving = 1,
        };

        public static readonly SurvivorModifierStatus Silence = new SurvivorModifierStatus
        {
            Duration = 4f,
            Tint = new Rgba(0.7f, 0.7f, 0.78f),
            Kind = SurvivorStatusKind.Control,
            StopsAttacks = true,
        };

        public static readonly SurvivorModifierStatus Stun = new SurvivorModifierStatus
        {
            Duration = 1.2f,
            Tint = new Rgba(1f, 0.95f, 0.35f),
            Kind = SurvivorStatusKind.Stun,
            SpeedMultiplier = 0f,
            StopsAttacks = true,
        };

        public static readonly SurvivorModifierStatus TimeSlow = new SurvivorModifierStatus
        {
            Duration = 4f,
            Tint = new Rgba(0.55f, 0.6f, 1f),
            Kind = SurvivorStatusKind.Slow,
            SpeedMultiplier = 0.3f,
        };
    }
}
