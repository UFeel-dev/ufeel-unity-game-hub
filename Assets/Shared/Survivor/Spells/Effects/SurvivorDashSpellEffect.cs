using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorDashSpellEffect : SurvivorSpellEffect
    {
        private const float ArenaMargin = 64f;

        public float Distance { get; set; } = 220f;
        public float Duration { get; set; } = 0.18f;
        public bool Invulnerable { get; set; } = true;
        public Rgba AfterimageColor { get; set; } = new(0.4f, 0.95f, 0.8f, 0.6f);
        public SurvivorZoneSpellEffect? Trail { get; set; }
        public float TrailSpacing { get; set; } = 40f;
        public SurvivorStrikeSpellEffect? LandingStrike { get; set; }

        public override bool DealsDamage => Trail?.DealsDamage == true || LandingStrike?.DealsDamage == true;

        public override string? ValidationError()
        {
            if (!SurvivorValidation.IsPositive(Distance) ||
                !SurvivorValidation.IsPositive(Duration) ||
                !SurvivorValidation.IsPositive(TrailSpacing))
            {
                return "dash effect needs a positive distance, duration, and trail spacing";
            }

            return Trail?.ValidationError() ?? LandingStrike?.ValidationError();
        }

        public override bool Cast(SurvivorSpellContext context)
        {
            SurvivorPlayerController caster = context.Caster;
            Vector2 displacement = caster.LookDirection * Distance * context.EffectMultiplier;
            if (!SurvivorDashMotion.TryStart(context, displacement, Duration, AfterimageColor, Trail, TrailSpacing))
                return false;

            if (Invulnerable)
                caster.Buffs.GrantInvulnerability(Duration);

            Vector2 landing = SurvivorArena.ClampInside(caster.Position + displacement, ArenaMargin);
            LandingStrike?.Spawn(context, landing, caster.LookDirection, Duration);
            return true;
        }
    }
}
