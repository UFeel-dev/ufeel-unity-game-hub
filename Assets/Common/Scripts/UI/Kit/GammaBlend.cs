using UnityEngine;

namespace GameHub.Common
{
    public static class GammaBlend
    {
        private const float Gamma = 2.2f;
        private const float DarkBackground = 0.04f;
        private const float LightBackground = 0.35f;

        public static float Coverage(float alpha, float luminance)
        {
            if (QualitySettings.activeColorSpace != ColorSpace.Linear)
                return alpha;

            float overDark = Solve(alpha, luminance, DarkBackground);
            float overLight = Solve(alpha, luminance, LightBackground);
            return Mathf.Lerp(overLight, overDark, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.25f, luminance)));
        }

        public static Color Apply(Color color)
        {
            color.a = Coverage(color.a, (0.2126f * color.r) + (0.7152f * color.g) + (0.0722f * color.b));
            return color;
        }

        private static float Solve(float alpha, float color, float background)
        {
            float span = Linear(color) - Linear(background);
            if (Mathf.Abs(span) < 0.0001f)
                return alpha;

            return Mathf.Clamp01((Linear((alpha * color) + ((1f - alpha) * background)) - Linear(background)) / span);
        }

        private static float Linear(float value) => Mathf.Pow(value, Gamma);
    }
}
