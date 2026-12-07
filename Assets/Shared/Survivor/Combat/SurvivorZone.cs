using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorZone : SurvivorEntity
    {
        private const float FadeDuration = 0.25f;
        private const float DriftRetargetInterval = 0.25f;

        private readonly SurvivorContacts contacts = new();
        private readonly List<SurvivorEnemyBase> inside = new();
        private SurvivorSpellContext context = null!;
        private SurvivorZoneSettings settings = null!;
        private float elapsed;
        private float tickTimer;
        private float retargetTimer;
        private SurvivorEnemyBase? driftTarget;

        public float ExpirationBurstRadius { get; set; }

        public Rgba BurstColor { get; set; } = Rgba.White;

        public SurvivorHitShape HitShape { get; set; } = new SurvivorCircleHitShape(10f);

        public void Initialize(SurvivorSpellContext context, SurvivorZoneSettings settings)
        {
            this.context = context;
            this.settings = settings;
            tickTimer = settings.TickInterval;
            Scale = Vector2.One * context.AreaMultiplier;
            Modulate = new Rgba(1f, 1f, 1f, 0f);
        }

        public override void Tick(float deltaTime)
        {
            if (deltaTime <= 0f)
                return;

            elapsed += deltaTime;
            Modulate = new Rgba(1f, 1f, 1f, Math.Clamp(Math.Min(elapsed, settings.Duration - elapsed) / FadeDuration, 0f, 1f));
            Move(deltaTime);
            contacts.Update(this, HitShape, null);
            inside.Clear();
            inside.AddRange(contacts.Inside);

            if (settings.PullSpeed > 0f)
                PullTowardCenter(deltaTime);

            tickTimer -= deltaTime;
            if (tickTimer <= 0f)
            {
                tickTimer += settings.TickInterval;
                HitAll(settings.TickHit);
            }

            if (elapsed < settings.Duration)
                return;

            HitAll(settings.ExpirationHit);
            if (ExpirationBurstRadius > 0f)
                SurvivorBurst.Spawn(World, Position, ExpirationBurstRadius * Scale.X, BurstColor, 0.45f);

            Remove();
        }

        private void Move(float deltaTime)
        {
            if (settings.FollowCaster)
            {
                Position = context.Caster.Position;
                return;
            }

            if (settings.DriftSpeed <= 0f)
                return;

            retargetTimer -= deltaTime;
            if (retargetTimer <= 0f || driftTarget is not { IsAlive: true, RegistryIndex: >= 0 })
            {
                retargetTimer = DriftRetargetInterval;
                driftTarget = World.Enemies.FindNearestEnemy(Position, float.PositiveInfinity);
            }

            if (driftTarget != null)
                Position = Position.MoveToward(driftTarget.Position, settings.DriftSpeed * deltaTime);
        }

        private void PullTowardCenter(float deltaTime)
        {
            foreach (SurvivorEnemyBase enemy in inside)
            {
                if (enemy.IsAlive)
                    enemy.Pull(((Position - enemy.Position) / deltaTime).LimitLength(settings.PullSpeed));
            }
        }

        private void HitAll(SurvivorHit? hit)
        {
            if (hit == null)
                return;

            foreach (SurvivorEnemyBase enemy in inside)
            {
                if (enemy.IsAlive)
                    hit.Apply(context, enemy, Position);
            }
        }
    }
}
