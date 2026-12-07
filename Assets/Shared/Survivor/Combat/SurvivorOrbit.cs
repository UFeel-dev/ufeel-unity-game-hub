using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorOrbit : SurvivorEntity
    {
        private const float FadeSeconds = 0.25f;

        private readonly List<SurvivorEnemyBase> nearby = new();
        private readonly Dictionary<SurvivorEnemyBase, float> lastHits = new();
        private SurvivorSpellContext context = null!;
        private SurvivorHit hit = null!;
        private int blades;
        private float radius;
        private float angularSpeed;
        private float duration;
        private float bladeRadius;
        private float hitInterval;
        private Rgba color;
        private float elapsed;
        private float angle;

        public void Initialize(SurvivorSpellContext spellContext, SurvivorHit bladeHit, int bladeCount, float orbitRadius, float speed, float lifetime, float size, float interval, Rgba tint)
        {
            context = spellContext;
            hit = bladeHit;
            blades = bladeCount;
            radius = orbitRadius;
            angularSpeed = speed;
            duration = lifetime;
            bladeRadius = size;
            hitInterval = interval;
            color = tint;
            Layer = 9;
        }

        public override void Tick(float deltaTime)
        {
            Position = context.Caster.Position;
            elapsed += deltaTime;
            angle += angularSpeed * deltaTime;
            if (elapsed >= duration)
            {
                Remove();
                return;
            }

            Vector2 center = context.Caster.Position;
            for (int i = 0; i < blades; i++)
            {
                Vector2 blade = center + (SurvivorMath.FromAngle(angle + (SurvivorMath.Tau * i / blades)) * radius);
                World.Enemies.EnemiesWithin(blade, bladeRadius, nearby);
                foreach (SurvivorEnemyBase enemy in nearby)
                {
                    if (!enemy.IsAlive || (lastHits.TryGetValue(enemy, out float last) && elapsed - last < hitInterval))
                        continue;

                    lastHits[enemy] = elapsed;
                    hit.Apply(context, enemy, blade);
                }
            }
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            float alpha = Math.Clamp(Math.Min(elapsed, duration - elapsed) / FadeSeconds, 0f, 1f);
            canvas.Arc(Vector2.Zero, radius, 0f, SurvivorMath.Tau, 48, new Rgba(color, 0.18f * alpha), bladeRadius * 0.6f, true);
            for (int i = 0; i < blades; i++)
            {
                float bladeAngle = angle + (SurvivorMath.Tau * i / blades);
                Vector2 tip = SurvivorMath.FromAngle(bladeAngle) * radius;
                Vector2 tangent = SurvivorMath.FromAngle(bladeAngle + (SurvivorMath.Pi / 2f)) * bladeRadius;
                Vector2 outward = SurvivorMath.FromAngle(bladeAngle) * bladeRadius * 0.35f;
                canvas.Polygon(new[] { tip + tangent, tip + outward, tip - (tangent * 0.4f), tip - outward }, new Rgba(color, alpha));
            }
        }
    }
}
