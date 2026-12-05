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

        public static void NotNull(object? value, string name)
        {
            if (value == null)
                throw new ArgumentNullException(name);
        }
    }
}
