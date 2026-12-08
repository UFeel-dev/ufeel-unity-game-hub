namespace GameHub.Survivor
{
    public sealed class SurvivorRepeatSpellEffect : SurvivorSpellEffect
    {
        public SurvivorSpellEffect? Effect { get; set; }
        public int Count { get; set; } = 3;
        public float Interval { get; set; } = 0.2f;

        public override bool DealsDamage => Effect?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (Effect == null || Count < 1 || !SurvivorValidation.IsPositive(Interval))
                return "repeat effect needs an effect, a positive count and a positive interval";

            return Effect.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            if (!Effect!.Cast(context))
                return false;

            for (int i = 1; i < Count; i++)
            {
                context.World.After(i * Interval, () =>
                {
                    if (context.CanCast)
                        Effect.Cast(context);
                });
            }

            return true;
        }
    }
}
