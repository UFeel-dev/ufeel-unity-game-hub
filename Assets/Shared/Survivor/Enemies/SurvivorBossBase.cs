using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public abstract class SurvivorBossBase : SurvivorEnemyBase
    {
        private static readonly Rgba InvulnerableTint = new(1f, 1f, 1f, 0.55f);

        public float IntroSeconds { get; set; } = 2f;
        public float PhaseInvulnerability { get; set; } = 1f;
        public IReadOnlyList<float> PhaseThresholds { get; set; } = new[] { 0.66f, 0.33f };

        private float invulnerable;

        public int Phase { get; private set; }

        public float HealthRatio => MaxHealth <= 0 ? 0f : (float)CurrentHealth / MaxHealth;

        protected bool IsInvulnerable => invulnerable > 0f;

        protected sealed override void OnSpawned()
        {
            invulnerable = IntroSeconds;
            Phase = 0;
            World.Sounds.Play(SurvivorSound.BossRoar);
            OnBossSpawned();
        }

        protected sealed override Vector2 Steer(float deltaTime)
        {
            invulnerable = Math.Max(0f, invulnerable - deltaTime);
            Modulate = IsInvulnerable ? InvulnerableTint : Rgba.White;
            while (Phase < PhaseThresholds.Count && HealthRatio <= PhaseThresholds[Phase])
            {
                Phase++;
                invulnerable = PhaseInvulnerability;
                World.Sounds.Play(SurvivorSound.BossPhase);
                Manager?.AnnounceBossPhase(this);
                OnPhaseChanged(Phase);
            }

            return SteerBoss(deltaTime);
        }

        protected override int ModifyIncomingDamage(int damage, Vector2? origin)
        {
            return IsInvulnerable ? 0 : damage;
        }

        protected virtual void OnBossSpawned()
        {
        }

        protected virtual void OnPhaseChanged(int phase)
        {
        }

        protected abstract Vector2 SteerBoss(float deltaTime);
    }
}
