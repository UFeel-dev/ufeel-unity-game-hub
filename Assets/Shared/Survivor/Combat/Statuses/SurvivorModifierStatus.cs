namespace GameHub.Survivor
{
    public sealed class SurvivorModifierStatus : SurvivorStatus
    {
        public float SpeedMultiplier { get; set; } = 1f;

        public float DamageMultiplier { get; set; } = 1f;

        public int ArmorLoss { get; set; }

        public bool StopsAttacks { get; set; }

        public override float MoveSpeedMultiplier => SpeedMultiplier;

        public override float DamageTakenMultiplier => DamageMultiplier;

        public override int ArmorReduction => ArmorLoss;

        public override bool BlocksAttacks => StopsAttacks;

        public override string? ValidationError()
        {
            if (!SurvivorValidation.IsNonNegative(SpeedMultiplier) || !SurvivorValidation.IsPositive(DamageMultiplier) || ArmorLoss < 0)
                return "modifier needs a non-negative speed multiplier and armor reduction, and a positive damage multiplier";

            return base.ValidationError();
        }
    }
}
