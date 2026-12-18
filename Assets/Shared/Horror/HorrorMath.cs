using System;

namespace GameHub.Horror
{
    public static class HorrorMath
    {
        public static float Clamp01(float value) => Math.Clamp(value, 0f, 1f);

        public static float Lerp(float from, float to, float weight) => from + ((to - from) * weight);

        public static float InverseLerp(float from, float to, float value) => Clamp01((value - from) / (to - from));

        public static float Approach(float current, float target, float timeConstant, float deltaTime)
        {
            if (timeConstant <= 0f)
                return target;

            return current + ((target - current) * (1f - MathF.Exp(-deltaTime / timeConstant)));
        }
    }
}
