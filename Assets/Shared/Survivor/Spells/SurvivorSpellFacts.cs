using System;
using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellFacts
    {
        private readonly List<object> effects = new();

        private SurvivorSpellFacts()
        {
        }

        public float Damage { get; private set; }

        public float Range { get; private set; }

        public bool AroundCaster { get; private set; }

        public int Healing { get; private set; }

        public IReadOnlyList<object> Effects => effects;

        public static SurvivorSpellFacts Of(SurvivorSpellDefinition spell)
        {
            SurvivorSpellFacts facts = new();
            facts.Walk(spell.Effect, 1f);
            return facts;
        }

        public static string EffectName(object effect)
        {
            (string english, string french) = effect switch
            {
                SurvivorLifeStealHitEffect => ("Life steal", "Vol de vie"),
                SurvivorChainLightningHitEffect => ("Chain lightning", "Éclair en chaîne"),
                _ when effect == SurvivorStatuses.Bleed => ("Bleed", "Saignement"),
                _ when effect == SurvivorStatuses.Burn => ("Burn", "Brûlure"),
                _ when effect == SurvivorStatuses.Freeze => ("Freeze", "Gel"),
                _ when effect == SurvivorStatuses.Chill => ("Chill", "Froid"),
                _ when effect == SurvivorStatuses.Confusion => ("Confusion", "Confusion"),
                _ when effect == SurvivorStatuses.Corrosion => ("Corrosion", "Corrosion"),
                _ when effect == SurvivorStatuses.Mark => ("Mark", "Marque"),
                _ when effect == SurvivorStatuses.Poison => ("Poison", "Poison"),
                _ when effect == SurvivorStatuses.Silence => ("Silence", "Silence"),
                _ when effect == SurvivorStatuses.Stun => ("Stun", "Étourdissement"),
                _ when effect == SurvivorStatuses.TimeSlow => ("Time slow", "Ralenti"),
                _ => (string.Empty, string.Empty),
            };
            return SurvivorLocalization.Text(english, french);
        }

        private void Walk(SurvivorSpellEffect? effect, float damage)
        {
            switch (effect)
            {
                case SurvivorStrikeSpellEffect strike:
                    AroundCaster |= strike.FollowCaster;
                    Reach(strike.AutoAimRange);
                    Add(strike.Hit, damage);
                    break;
                case SurvivorZoneSpellEffect zone:
                    AroundCaster |= zone.FollowCaster;
                    Reach(zone.CastDistance);
                    Add(zone.TickHit, damage);
                    Add(zone.ExpirationHit, damage);
                    break;
                case SurvivorProjectileSpellEffect projectile:
                    Reach(projectile.AutoAimRange);
                    Add(projectile.Hit, damage);
                    break;
                case SurvivorOrbitSpellEffect orbit:
                    AroundCaster = true;
                    Reach(orbit.Radius);
                    Add(orbit.Hit, damage);
                    break;
                case SurvivorDashSpellEffect dash:
                    Reach(dash.Distance);
                    Walk(dash.LandingStrike, damage);
                    Walk(dash.Trail, damage);
                    break;
                case SurvivorDecoySpellEffect decoy:
                    Reach(decoy.AttractRadius);
                    Walk(decoy.Explosion, damage);
                    break;
                case SurvivorGrappleSpellEffect grapple:
                    Reach(grapple.Range);
                    Add(grapple.Hit, damage);
                    break;
                case SurvivorTeleportSpellEffect teleport:
                    Reach(teleport.MaxDistance);
                    Walk(teleport.Flash, damage);
                    break;
                case SurvivorGlobalStatusSpellEffect global:
                    Reach(global.Radius);
                    AddEffect(global.Status);
                    Add(global.Hit, damage);
                    break;
                case SurvivorScatterSpellEffect scatter:
                    Reach(scatter.Radius);
                    Walk(scatter.Strike, damage);
                    break;
                case SurvivorMendSpellEffect mend:
                    Healing = Math.Max(Healing, mend.Health);
                    Walk(mend.Pulse, damage);
                    break;
                case SurvivorSlowTimeSpellEffect slow:
                    AddEffect(slow.Status);
                    break;
                case SurvivorCompositeSpellEffect composite:
                    foreach (SurvivorSpellEffect part in composite.Effects)
                        Walk(part, damage);

                    break;
                case SurvivorRepeatSpellEffect repeat:
                    Walk(repeat.Effect, damage);
                    break;
                case SurvivorCastSpellEffect cast:
                    Walk(cast.Spell?.Effect, damage * cast.DamageMultiplier);
                    break;
            }
        }

        private void Reach(float range) => Range = Math.Max(Range, range);

        private void Add(SurvivorHit? hit, float damage)
        {
            if (hit == null)
                return;

            Damage = Math.Max(Damage, hit.Damage * damage);
            foreach (SurvivorStatus status in hit.Statuses)
                AddEffect(status);

            foreach (SurvivorHitEffect effect in hit.Effects)
                AddEffect(effect);
        }

        private void AddEffect(object? effect)
        {
            if (effect != null && !effects.Contains(effect) && EffectName(effect).Length > 0)
                effects.Add(effect);
        }
    }
}
