using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorHealth
    {
        private int currentMaxHealth;
        private float regenerationTimer;

        public int StartingMaxHealth { get; set; } = 5;

        public float RegenerationInterval { get; set; }

        public int CurrentHealth { get; private set; }

        public int MaxHealth => currentMaxHealth;

        public event Action? Depleted;

        public event Action<int>? Changed;

        public void Reset()
        {
            if (StartingMaxHealth <= 0 || !SurvivorValidation.IsNonNegative(RegenerationInterval))
                throw new InvalidOperationException("Health needs a positive maximum and a non-negative regeneration interval.");

            currentMaxHealth = StartingMaxHealth;
            CurrentHealth = currentMaxHealth;
            regenerationTimer = 0f;
        }

        public int TakeDamage(int amount)
        {
            SurvivorGuard.Positive(amount, nameof(amount));

            if (CurrentHealth == 0)
                return 0;

            int damageDealt = Math.Min(CurrentHealth, amount);
            CurrentHealth -= damageDealt;
            Changed?.Invoke(-damageDealt);
            if (CurrentHealth == 0)
                Depleted?.Invoke();

            return damageDealt;
        }

        public void Heal(int amount)
        {
            SurvivorGuard.Positive(amount, nameof(amount));

            if (CurrentHealth <= 0 || CurrentHealth >= currentMaxHealth)
                return;

            int healed = (int)Math.Min(currentMaxHealth - CurrentHealth, (long)amount);
            CurrentHealth += healed;
            Changed?.Invoke(healed);
        }

        public void Regenerate(float deltaTime)
        {
            if (RegenerationInterval <= 0f || CurrentHealth == 0 || CurrentHealth >= currentMaxHealth)
            {
                regenerationTimer = 0f;
                return;
            }

            regenerationTimer += deltaTime;
            if (regenerationTimer < RegenerationInterval)
                return;

            regenerationTimer -= RegenerationInterval;
            Heal(1);
        }

        public void Revive(int amount)
        {
            CurrentHealth = Math.Clamp(amount, 1, currentMaxHealth);
        }

        public void ScaleMaximum(float multiplier)
        {
            currentMaxHealth = Math.Max(1, (int)MathF.Round(StartingMaxHealth * multiplier));
            CurrentHealth = currentMaxHealth;
        }

        public void IncreaseMaxHealth(int amount)
        {
            SurvivorGuard.Positive(amount, nameof(amount));

            currentMaxHealth = checked(currentMaxHealth + amount);
            CurrentHealth = checked(CurrentHealth + amount);
        }
    }
}
