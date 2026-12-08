using System;

namespace GameHub.Survivor
{
    public enum SurvivorSpellRole
    {
        Damage,
        Area,
        Control,
        Mobility,
        Defense,
    }

    public static class SurvivorSpellLevels
    {
        public const float CooldownPerLevel = 0.92f;

        public static (float Damage, float Area, float Effect) PerLevel(SurvivorSpellRole role)
        {
            return role switch
            {
                SurvivorSpellRole.Damage => (0.3f, 0.05f, 0f),
                SurvivorSpellRole.Area => (0.2f, 0.1f, 0f),
                SurvivorSpellRole.Control => (0.1f, 0.08f, 0.15f),
                SurvivorSpellRole.Mobility => (0.15f, 0f, 0.08f),
                SurvivorSpellRole.Defense => (0f, 0f, 0.2f),
                _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
            };
        }

        public static float Cooldown(int level) => MathF.Pow(CooldownPerLevel, Math.Max(0, level - 1));
    }
}
