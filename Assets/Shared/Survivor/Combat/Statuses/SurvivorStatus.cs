using GameHub.Common;

namespace GameHub.Survivor
{
    public abstract class SurvivorStatus
    {
        public float Duration { get; set; } = 3f;

        public Rgba Tint { get; set; } = Rgba.White;

        public SurvivorStatusKind Kind { get; set; } = SurvivorStatusKind.Debuff;

        public int MaxStacks { get; set; } = 1;

        public int FreezeAtStacks { get; set; }

        public SurvivorStatus? FreezeStatus { get; set; }

        public virtual float MoveSpeedMultiplier => 1f;

        public virtual float DamageTakenMultiplier => 1f;

        public virtual int ArmorReduction => 0;

        public virtual bool BlocksRegeneration => false;

        public virtual bool BlocksAttacks => false;

        public virtual SurvivorEnemyTarget? TargetOverride => null;

        public virtual float TickInterval => 0f;

        public virtual bool DealsDamage => false;

        public virtual string? ValidationError()
        {
            if (!SurvivorValidation.IsPositive(Duration) || MaxStacks < 1 || FreezeAtStacks < 0)
                return "status duration must be finite and positive, with at least one stack";

            return FreezeAtStacks > 0 && (FreezeStatus == null || FreezeAtStacks > MaxStacks)
                ? "a status that freezes needs a freeze status and as many stacks as the freeze takes"
                : null;
        }

        public virtual void OnTick(SurvivorEnemyBase target, int stacks, float damageMultiplier, string? source)
        {
        }
    }
}
