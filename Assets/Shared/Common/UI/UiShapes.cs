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
                grille |= Segment(point, new Vector2(0.22f, y), new Vector2(0.46f, y)) <= 0.022f;
            }

            bool antenna = Segment(point, new Vector2(0.32f, 0.66f), new Vector2(0.2f, 0.9f)) <= 0.025f;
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
            bool stand = Segment(point, new Vector2(0.5f, 0.3f), new Vector2(0.5f, 0.16f)) <= 0.03f;
            bool foot = Segment(point, new Vector2(0.3f, 0.14f), new Vector2(0.7f, 0.14f)) <= 0.03f;
            return body || stand || foot;
        }

        public static bool InMicrophone(float u, float v)
        {
            Vector2 point = new(u, v);
            bool capsule = Segment(point, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.78f)) <= 0.12f;
            bool cradle = v <= 0.6f && MathF.Abs(Distance(u, v, 0.5f, 0.6f) - 0.21f) <= 0.03f;
            bool stem = Segment(point, new Vector2(0.5f, 0.39f), new Vector2(0.5f, 0.2f)) <= 0.03f;
            bool foot = Segment(point, new Vector2(0.34f, 0.18f), new Vector2(0.66f, 0.18f)) <= 0.03f;
            return capsule || cradle || stem || foot;
        }

        private static bool InBulbBase(float u, float v)
        {
            Vector2 point = new(u, v);
            bool neck = Segment(point, new Vector2(0.4f, 0.37f), new Vector2(0.41f, 0.27f)) <= Stroke
                || Segment(point, new Vector2(0.6f, 0.37f), new Vector2(0.59f, 0.27f)) <= Stroke;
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

        private static float Segment(Vector2 point, Vector2 from, Vector2 to)
        {
            Vector2 edge = to - from;
            float t = Math.Clamp(Vector2.Dot(point - from, edge) / Vector2.Dot(edge, edge), 0f, 1f);
            return Vector2.Distance(point, from + (edge * t));
        }
    }
}
