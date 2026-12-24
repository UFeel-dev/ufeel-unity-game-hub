using System;
using System.Numerics;

namespace GameHub.Common
{
    public static class UiShapes
    {
        private const float Stroke = 0.035f;

        public static bool InBulb(float u, float v)
        {
            float ring = MathF.Abs(Distance(u, v, 0.5f, 0.6f) - 0.27f);
            return ring <= Stroke || InBulbBase(u, v);
        }

        public static bool InBulbLit(float u, float v)
        {
            return Distance(u, v, 0.5f, 0.6f) <= 0.305f || InBulbBase(u, v);
        }

        public static bool InRadio(float u, float v)
        {
            Vector2 point = new(u, v);
            bool body = InBox(u, v, 0.12f, 0.2f, 0.88f, 0.66f, 0.06f);
            bool speaker = MathF.Abs(Distance(u, v, 0.66f, 0.43f) - 0.11f) <= 0.028f;
            bool grille = false;
            for (int i = 0; i < 3; i++)
            {
                float y = 0.33f + (i * 0.1f);
                grille |= ShapeDistance.Segment(point, new Vector2(0.22f, y), new Vector2(0.46f, y)) <= 0.022f;
            }

            bool antenna = ShapeDistance.Segment(point, new Vector2(0.32f, 0.66f), new Vector2(0.2f, 0.9f)) <= 0.025f;
            return body || speaker || grille || antenna;
        }

        public static bool InWindow(float u, float v)
        {
            bool frame = InBox(u, v, 0.16f, 0.1f, 0.84f, 0.9f, 0.065f);
            bool inside = u >= 0.16f && u <= 0.84f && v >= 0.1f && v <= 0.9f;
            bool cross = inside && (MathF.Abs(u - 0.5f) <= 0.03f || MathF.Abs(v - 0.5f) <= 0.03f);
            return frame || cross;
        }

        public static bool InScreen(float u, float v)
        {
            Vector2 point = new(u, v);
            bool body = InBox(u, v, 0.08f, 0.3f, 0.92f, 0.84f, 0.06f);
            bool stand = ShapeDistance.Segment(point, new Vector2(0.5f, 0.3f), new Vector2(0.5f, 0.16f)) <= 0.03f;
            bool foot = ShapeDistance.Segment(point, new Vector2(0.3f, 0.14f), new Vector2(0.7f, 0.14f)) <= 0.03f;
            return body || stand || foot;
        }

        public static bool InMicrophone(float u, float v)
        {
            Vector2 point = new(u, v);
            bool capsule = ShapeDistance.Segment(point, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.78f)) <= 0.12f;
            bool cradle = v <= 0.6f && MathF.Abs(Distance(u, v, 0.5f, 0.6f) - 0.21f) <= 0.03f;
            bool stem = ShapeDistance.Segment(point, new Vector2(0.5f, 0.39f), new Vector2(0.5f, 0.2f)) <= 0.03f;
            bool foot = ShapeDistance.Segment(point, new Vector2(0.34f, 0.18f), new Vector2(0.66f, 0.18f)) <= 0.03f;
            return capsule || cradle || stem || foot;
        }

        public static bool InHeart(float u, float v)
        {
            float x = (u - 0.5f) * 2.6f;
            float y = ((v - 0.5f) * 2.6f) + 0.15f;
            float a = (x * x) + (y * y) - 1f;
            return (a * a * a) - (x * x * y * y * y) <= 0f;
        }

        public static bool InTriangle(float u, float v)
        {
            float half = 0.4f * (1f - ((v - 0.15f) / 0.7f));
            return v >= 0.15f && v <= 0.85f && MathF.Abs(u - 0.5f) <= half;
        }

        public static bool InChevron(float u, float v)
        {
            Vector2 point = new(u, v);
            return MathF.Min(ShapeDistance.Segment(point, new Vector2(0.38f, 0.8f), new Vector2(0.62f, 0.5f)), ShapeDistance.Segment(point, new Vector2(0.62f, 0.5f), new Vector2(0.38f, 0.2f))) <= 0.055f;
        }

        public static bool InPlay(float u, float v)
        {
            return u >= 0.3f && MathF.Abs(v - 0.5f) <= 0.3f * (0.8f - u) / 0.5f;
        }

        public static bool InReset(float u, float v)
        {
            float x = u - 0.5f;
            float y = v - 0.5f;
            float angle = MathF.Atan2(y, x) * 180f / MathF.PI;
            bool onArc = MathF.Abs(MathF.Sqrt((x * x) + (y * y)) - 0.3f) <= 0.05f && (angle < 0f || angle > 70f);
            bool onHead = y >= -0.04f && MathF.Abs(x - 0.3f) <= 0.14f * (0.2f - y) / 0.24f;
            return onArc || onHead;
        }

        public static bool InUnchecked(float u, float v)
        {
            float edge = MathF.Max(MathF.Abs(u - 0.5f), MathF.Abs(v - 0.5f));
            return edge <= 0.34f && edge >= 0.27f;
        }

        public static bool InChecked(float u, float v)
        {
            Vector2 point = new(u, v);
            float tick = MathF.Min(ShapeDistance.Segment(point, new Vector2(0.33f, 0.52f), new Vector2(0.45f, 0.38f)), ShapeDistance.Segment(point, new Vector2(0.45f, 0.38f), new Vector2(0.65f, 0.61f)));
            return InUnchecked(u, v) || tick <= 0.055f;
        }

        public static bool InLock(float u, float v)
        {
            float x = u - 0.5f;
            bool body = MathF.Abs(x) <= 0.3f && v >= 0.1f && v <= 0.56f;
            bool keyhole = ((x * x) + ((v - 0.38f) * (v - 0.38f)) <= 0.0045f) || (MathF.Abs(x) <= 0.03f && v >= 0.2f && v <= 0.38f);
            float ring = MathF.Sqrt((x * x) + ((v - 0.62f) * (v - 0.62f)));
            bool shackle = (v >= 0.62f && MathF.Abs(ring - 0.18f) <= 0.05f) || (v >= 0.5f && v < 0.62f && MathF.Abs(MathF.Abs(x) - 0.18f) <= 0.05f);
            return (body && !keyhole) || shackle;
        }

        public static bool InHexagon(float u, float v)
        {
            const float radius = 0.44f;
            float dx = MathF.Abs(u - 0.5f);
            float dy = MathF.Abs(v - 0.5f);
            return dx <= radius * 0.866f && dy <= radius - (dx * 0.577f);
        }

        public static bool InDoor(float u, float v)
        {
            const float left = 0.2f;
            const float right = 0.8f;
            const float bottom = 0.06f;
            const float top = 0.94f;
            const float stroke = 0.08f;
            const float swing = 0.56f;
            bool inFrame = u >= left && u <= right && v >= bottom && v <= top;
            bool frame = inFrame && (u >= right - stroke || v <= bottom + stroke || v >= top - stroke);
            float t = (u - left) / (swing - left);
            bool panel = t >= 0f && t <= 1f && v >= bottom + ((0.01f - bottom) * t) && v <= top + ((0.99f - top) * t);
            float kx = u - 0.48f;
            float ky = v - 0.48f;
            bool knob = (kx * kx) + (ky * ky) <= 0.0016f;
            return (frame && u > swing + 0.04f) || (panel && !knob);
        }

        private static bool InBulbBase(float u, float v)
        {
            Vector2 point = new(u, v);
            bool neck = ShapeDistance.Segment(point, new Vector2(0.4f, 0.37f), new Vector2(0.41f, 0.27f)) <= Stroke
                || ShapeDistance.Segment(point, new Vector2(0.6f, 0.37f), new Vector2(0.59f, 0.27f)) <= Stroke;
            bool upper = u >= 0.38f && u <= 0.62f && v >= 0.2f && v <= 0.26f;
            bool lower = u >= 0.42f && u <= 0.58f && v >= 0.1f && v <= 0.16f;
            return neck || upper || lower;
        }

        private static bool InBox(float u, float v, float left, float bottom, float right, float top, float stroke)
        {
            bool outer = u >= left && u <= right && v >= bottom && v <= top;
            bool inner = u > left + stroke && u < right - stroke && v > bottom + stroke && v < top - stroke;
            return outer && !inner;
        }

        private static float Distance(float u, float v, float x, float y) => Vector2.Distance(new Vector2(u, v), new Vector2(x, y));
    }
}
