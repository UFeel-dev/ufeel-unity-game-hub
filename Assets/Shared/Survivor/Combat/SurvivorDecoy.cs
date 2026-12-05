using System;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorDecoy : SurvivorEntity
    {
        private const float FadeDuration = 0.2f;
        private const float HitFlashDuration = 0.12f;

        private SurvivorSpellContext context = null!;
        private SurvivorStrikeSpellEffect? explosion;
        private float timeLeft;
        private float duration;
        private int healthLeft;
        private float attractRadius;
        private float hitFlashRemaining;

        public bool IsAttracting => healthLeft > 0;

        public float AttractRadius => attractRadius;

        protected override void OnAdded()
        {
            World.Enemies.RegisterDecoy(this);
        }

        protected override void OnRemoved()
        {
            World.Enemies.UnregisterDecoy(this);
        }

        public void Initialize(SurvivorSpellContext context, float duration, int health, float attractRadius, SurvivorStrikeSpellEffect? explosion)
        {
            this.context = context;
            this.duration = duration;
            this.explosion = explosion;
            this.attractRadius = attractRadius * context.AreaMultiplier;
            timeLeft = duration;
            healthLeft = health;
        }

        public void TakeHit(int damage)
        {
            if (healthLeft <= 0)
                return;

            healthLeft -= damage;
            hitFlashRemaining = HitFlashDuration;
            if (healthLeft <= 0)
                Explode();
        }

        public override void Tick(float deltaTime)
        {
            timeLeft -= deltaTime;
            hitFlashRemaining = Math.Max(0f, hitFlashRemaining - deltaTime);
            float alpha = Math.Clamp(Math.Min(duration - timeLeft, timeLeft) / FadeDuration, 0f, 1f);
            Modulate = hitFlashRemaining > 0f ? new Rgba(1.6f, 1.6f, 1.6f, alpha) : new Rgba(1f, 1f, 1f, alpha);
            if (timeLeft <= 0f)
                Explode();
        }

        private void Explode()
        {
            if (IsRemoved)
                return;

            healthLeft = 0;
            World.Sounds.PlayAt(SurvivorSound.Explosion, Position);
            explosion?.Spawn(context, Position, SurvivorMath.Right, 0f);
            Remove();
        }
    }
}
