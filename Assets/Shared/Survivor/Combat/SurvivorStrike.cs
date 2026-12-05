using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public class SurvivorStrike : SurvivorEntity
    {
        public const float MinimumActiveDuration = 0.05f;

        private const float TelegraphAlpha = 0.3f;
        private const float FadeDuration = 0.2f;

        private readonly HashSet<SurvivorEnemyBase> struck = new();
        private readonly SurvivorContacts contacts = new();
        private SurvivorSpellContext context = null!;
        private SurvivorHit? hit;
        private float delay;
        private float activeDuration;
        private float startScale;
        private float areaMultiplier;
        private bool followCaster;
        private bool activated;
        private float elapsed;

        public float ActivationBurstRadius { get; set; }

        public Rgba BurstColor { get; set; } = Rgba.White;

        public SurvivorHitShape HitShape { get; set; } = new SurvivorCircleHitShape(10f);

        public float WindupProgress => delay <= 0f ? 1f : Math.Clamp(elapsed / delay, 0f, 1f);

        public float ActiveProgress => Math.Clamp((elapsed - delay) / activeDuration, 0f, 1f);

        public void Initialize(
            SurvivorSpellContext context,
            SurvivorHit? hit,
            Vector2 direction,
            float delay,
            float activeDuration,
            float startScale,
            bool followCaster)
        {
            this.context = context;
            this.hit = hit;
            this.delay = delay;
            this.activeDuration = activeDuration;
            this.startScale = startScale;
            this.followCaster = followCaster;
            areaMultiplier = context.AreaMultiplier;
            Rotation = direction.Angle();
            Scale = Vector2.One * startScale * areaMultiplier;
            Modulate = new Rgba(1f, 1f, 1f, delay > 0f ? TelegraphAlpha : 1f);
        }

        public override void Tick(float deltaTime)
        {
            elapsed += deltaTime;
            if (followCaster)
                Position = context.Caster.Position;

            contacts.Update(this, HitShape, null);
            if (elapsed < delay)
                return;

            float activeTime = elapsed - delay;
            if (activeTime <= activeDuration)
            {
                Activate();
                Scale = Vector2.One * SurvivorMath.Lerp(startScale, 1f, activeTime / activeDuration) * areaMultiplier;
                StrikeOverlappingEnemies();
                return;
            }

            float fadeProgress = (activeTime - activeDuration) / FadeDuration;
            Modulate = new Rgba(1f, 1f, 1f, 1f - fadeProgress);
            if (fadeProgress >= 1f)
                Remove();
        }

        private void Activate()
        {
            if (activated)
                return;

            activated = true;
            Modulate = Rgba.White;
            if (ActivationBurstRadius > 0f)
                SurvivorBurst.Spawn(World, Position, ActivationBurstRadius * areaMultiplier, BurstColor);
        }

        private void StrikeOverlappingEnemies()
        {
            if (hit == null)
                return;

            foreach (SurvivorEnemyBase enemy in contacts.Inside)
            {
                if (enemy.IsAlive && struck.Add(enemy))
                    hit.Apply(context, enemy, Position);
            }
        }
    }
}
