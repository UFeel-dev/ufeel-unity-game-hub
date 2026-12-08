using System;

namespace GameHub.Survivor
{
    public static class SurvivorGuard
    {
        public static void Positive(float value, string name)
        {
            if (!(value > 0f))
                throw new ArgumentOutOfRangeException(name, value, "must be positive");
        }

        public static void NonNegative(float value, string name)
        {
            if (!(value >= 0f))
                throw new ArgumentOutOfRangeException(name, value, "must not be negative");
        }

        public static void AtLeast(float value, float minimum, string name)
        {
            if (!(value >= minimum))
                throw new ArgumentOutOfRangeException(name, value, $"must be at least {minimum}");
        }

        public static void NotNull(object? value, string name)
        {
            _ = value ?? throw new ArgumentNullException(name);
        }
    }
}
