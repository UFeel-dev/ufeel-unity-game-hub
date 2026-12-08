using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorPlayerBuffs
    {
        private float invulnerabilityTime;
        private float shieldTime;
        private float hasteTime;
        private float hasteMoveSpeedMultiplier = 1f;
        private float hasteCooldownRateMultiplier = 1f;

        public bool IsInvulnerable => invulnerabilityTime > 0f;

        public int Shield { get; private set; }

        public float MoveSpeedMultiplier => hasteTime > 0f ? hasteMoveSpeedMultiplier : 1f;

        public float CooldownRateMultiplier => hasteTime > 0f ? hasteCooldownRateMultiplier : 1f;

        public void GrantInvulnerability(float duration)
        {
            invulnerabilityTime = Math.Max(invulnerabilityTime, duration);
        }

        public void GrantShield(int amount, float duration)
        {
            Shield = Math.Max(Shield, amount);
            shieldTime = Math.Max(shieldTime, duration);
        }

        public void GrantHaste(float duration, float moveSpeedMultiplier, float cooldownRateMultiplier)
        {
            hasteTime = duration;
            hasteMoveSpeedMultiplier = moveSpeedMultiplier;
            hasteCooldownRateMultiplier = cooldownRateMultiplier;
        }

        public int AbsorbDamage(int amount)
        {
            if (IsInvulnerable)
                return 0;

            int absorbed = Math.Min(Shield, amount);
            Shield -= absorbed;
            return amount - absorbed;
        }

        public void Tick(float deltaTime)
        {
            invulnerabilityTime = Math.Max(0f, invulnerabilityTime - deltaTime);
            hasteTime = Math.Max(0f, hasteTime - deltaTime);
            shieldTime = Math.Max(0f, shieldTime - deltaTime);
            if (shieldTime <= 0f)
                Shield = 0;
        }

        public void Reset()
        {
            invulnerabilityTime = 0f;
            shieldTime = 0f;
            hasteTime = 0f;
            Shield = 0;
        }
    }
}
