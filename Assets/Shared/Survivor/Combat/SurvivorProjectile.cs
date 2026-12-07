using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorProjectile : SurvivorEntity
    {
        private readonly SurvivorContacts contacts = new();
        private SurvivorSpellContext context = null!;
        private SurvivorHit hit = null!;
        private Vector2 velocity;
        private float timeLeft;
        private int hitsLeft;

        public float ImpactBurstRadius { get; set; }

        public Rgba BurstColor { get; set; } = Rgba.White;

        public SurvivorHitShape HitShape { get; set; } = new SurvivorCircleHitShape(10f);

        public override void Tick(float deltaTime)
        {
            Position += velocity * deltaTime;
            timeLeft -= deltaTime;
            if (timeLeft <= 0f)
            {
                Remove();
                return;
            }

            contacts.Update(this, HitShape, OnEntered);
        }

        public void Initialize(
            SurvivorSpellContext context,
            SurvivorHit hit,
            Vector2 travelDirection,
            float speed,
            float lifetime,
            int maxHits)
        {
            if (!float.IsFinite(travelDirection.X) ||
                !float.IsFinite(travelDirection.Y) ||
                travelDirection.LengthSquared() <= 0f)
            {
                throw new ArgumentException("A projectile needs a finite, non-zero travel direction.", nameof(travelDirection));
            }

            this.context = context;
            this.hit = hit;
            velocity = travelDirection.Normalized() * speed;
            timeLeft = lifetime;
            hitsLeft = maxHits;
            Rotation = velocity.Angle();
        }

        private void OnEntered(SurvivorEnemyBase enemy)
        {
            if (hitsLeft == 0 || IsRemoved)
                return;

            hit.Apply(context, enemy, Position);
            if (ImpactBurstRadius > 0f)
                SurvivorBurst.Spawn(World, Position, ImpactBurstRadius, BurstColor, 0.25f);

            hitsLeft--;
            if (hitsLeft == 0)
                Remove();
        }
    }
}
