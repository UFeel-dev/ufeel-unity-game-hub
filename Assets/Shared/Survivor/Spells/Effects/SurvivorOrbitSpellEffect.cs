using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorOrbitSpellEffect : SurvivorSpellEffect
    {
        public SurvivorHit? Hit { get; set; }
        public int Blades { get; set; } = 4;
        public float Radius { get; set; } = 110f;
        public float AngularSpeed { get; set; } = 5f;
        public float Duration { get; set; } = 4f;
        public float BladeRadius { get; set; } = 22f;
        public float HitInterval { get; set; } = 0.4f;
        public Rgba Color { get; set; } = new(0.85f, 0.95f, 1f);

        public override bool DealsDamage => Hit?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (Hit == null || Blades < 1 || !SurvivorValidation.IsPositive(Radius) || !SurvivorValidation.IsPositive(AngularSpeed) ||
                !SurvivorValidation.IsPositive(Duration) || !SurvivorValidation.IsPositive(BladeRadius) || !SurvivorValidation.IsPositive(HitInterval))
            {
                return "orbit effect needs a hit and positive blades, radius, speed, duration, blade radius and hit interval";
            }

            return Hit.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorOrbit orbit = new();
            orbit.Initialize(context, Hit!, Blades, Radius * context.AreaMultiplier, AngularSpeed, Duration * context.EffectMultiplier, BladeRadius * context.AreaMultiplier, HitInterval, Color);
            context.Spawn(orbit, context.Caster.Position);
            return true;
        }
    }
}
