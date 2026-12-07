using System;
using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed class SurvivorRunStats
    {
        private const float CapTolerance = 0.0001f;
        private const float BaseCriticalChance = 0.05f;

        private readonly float[] bonuses = new float[Stats.Count];

        public static IReadOnlyList<SurvivorStat> Stats { get; } = (SurvivorStat[])Enum.GetValues(typeof(SurvivorStat));

        public float MoveSpeedMultiplier => Multiplier(SurvivorStat.MoveSpeed);

        public float DamageMultiplier => Multiplier(SurvivorStat.Damage);

        public float CooldownMultiplier => 1f - Bonus(SurvivorStat.CooldownReduction);

        public float PickupRangeMultiplier => Multiplier(SurvivorStat.PickupRange);

        public float OrbPullMultiplier => Multiplier(SurvivorStat.OrbPull);

        public float AreaMultiplier => Multiplier(SurvivorStat.Area);

        public float ProjectileSpeedMultiplier => Multiplier(SurvivorStat.ProjectileSpeed);

        public int ProjectilePiercing => (int)MathF.Round(Bonus(SurvivorStat.Piercing));

        public float CriticalChance => BaseCriticalChance + Bonus(SurvivorStat.CriticalChance);

        public static bool IsWhole(SurvivorStat stat) => stat == SurvivorStat.Piercing;

        public float Bonus(SurvivorStat stat) => bonuses[(int)stat];

        public bool CanIncrease(SurvivorStat stat, float amount)
        {
            return SurvivorValidation.IsPositive(amount) &&
                   Bonus(stat) + amount <= Cap(stat) + CapTolerance;
        }

        public void Increase(SurvivorStat stat, float amount)
        {
            if (!CanIncrease(stat, amount))
                throw new ArgumentOutOfRangeException(nameof(amount), $"The {stat} bonus is invalid or has reached its run limit.");

            bonuses[(int)stat] += amount;
        }

        public void Add(SurvivorStat stat, float amount)
        {
            bonuses[(int)stat] = Math.Clamp(Bonus(stat) + amount, 0f, Cap(stat));
        }

        public void Maximize()
        {
            foreach (SurvivorStat stat in Stats)
            {
                float cap = Cap(stat);
                bonuses[(int)stat] = float.IsFinite(cap) ? cap : bonuses[(int)stat] + 1f;
            }
        }

        public void Reset()
        {
            Array.Clear(bonuses, 0, bonuses.Length);
        }

        private float Multiplier(SurvivorStat stat) => 1f + Bonus(stat);

        public static float Cap(SurvivorStat stat)
        {
            return stat switch
            {
                SurvivorStat.MoveSpeed => 1f,
                SurvivorStat.Damage => float.PositiveInfinity,
                SurvivorStat.CooldownReduction => 0.5f,
                SurvivorStat.PickupRange => 2f,
                SurvivorStat.OrbPull => 2f,
                SurvivorStat.Area => 2f,
                SurvivorStat.ProjectileSpeed => 2f,
                SurvivorStat.Piercing => 5f,
                SurvivorStat.CriticalChance => 0.3f,
                _ => throw new ArgumentOutOfRangeException(nameof(stat), stat, null),
            };
        }
    }
}
