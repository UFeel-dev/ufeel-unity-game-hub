using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Semaphore
{
    public static class SignalDrawing
    {
        public const float ShoulderReach = 46f;
        public const float Feet = 330f;

        private const float ArmLength = 128f;
        private const float PoleEnd = 142f;
        private const float ClothStart = 22f;
        private const float ClothSize = 112f;

        private static readonly Rgba Coat = new(0.1f, 0.17f, 0.29f);
        private static readonly Rgba Sleeve = new(0.13f, 0.21f, 0.35f);
        private static readonly Rgba Collar = new(0.27f, 0.47f, 0.69f);
        private static readonly Rgba Trousers = new(0.07f, 0.11f, 0.19f);
        private static readonly Rgba Skin = new(0.76f, 0.56f, 0.44f);
        private static readonly Rgba Hair = new(0.2f, 0.13f, 0.1f);
        private static readonly Rgba Cap = new(0.93f, 0.95f, 0.96f);
        private static readonly Rgba Pole = new(0.55f, 0.4f, 0.26f);
        private static readonly Rgba Red = new(0.85f, 0.2f, 0.17f);
        private static readonly Rgba Yellow = new(0.98f, 0.8f, 0.24f);

        public static void Sailor(IUiCanvas canvas, Vector2 chest, Arms arms, float scale = 1f)
        {
            canvas.PushTransform(chest, 0f, new Vector2(scale, scale));
            canvas.Line(new Vector2(-21f, 160f), new Vector2(-25f, Feet - 8f), Trousers, 36f, true);
            canvas.Line(new Vector2(21f, 160f), new Vector2(25f, Feet - 8f), Trousers, 36f, true);
            ReadOnlySpan<Vector2> coat = stackalloc Vector2[] { new(-38f, -20f), new(38f, -20f), new(60f, 2f), new(50f, 186f), new(-50f, 186f), new(-60f, 2f) };
            canvas.Polygon(coat, Coat);
            canvas.Line(new Vector2(0f, -20f), new Vector2(0f, -48f), Skin.Darkened(0.12f), 26f);
            canvas.Rect(new UiRect(-38f, -20f, 76f, 66f), Collar);
            canvas.Rect(new UiRect(-31f, -20f, 62f, 59f), Cap, false, 3f);
            canvas.Circle(new Vector2(0f, -66f), 31f, Skin, antialiased: true);
            canvas.Circle(new Vector2(0f, -70f), 30f, Hair, antialiased: true);
            ReadOnlySpan<Vector2> cap = stackalloc Vector2[] { new(-33f, -80f), new(-29f, -104f), new(29f, -104f), new(33f, -80f) };
            canvas.Polygon(cap, Cap);

            Arm(canvas, arms.Left, -1f);
            Arm(canvas, arms.Right, 1f);
            canvas.PopTransform();
        }

        public static void Target(IUiCanvas canvas, Vector2 chest, Signal signal, (bool Left, bool Right) held, float alpha, float scale = 1f)
        {
            canvas.PushTransform(chest, 0f, new Vector2(scale, scale));
            Ghost(canvas, signal.Arms.Left, -1f, held.Left, alpha);
            Ghost(canvas, signal.Arms.Right, 1f, held.Right, alpha);
            canvas.PopTransform();
        }

        private static void Arm(IUiCanvas canvas, float angle, float side)
        {
            Vector2 shoulder = new(side * ShoulderReach, 0f);
            Vector2 direction = Direction(angle, side);
            Vector2 hand = shoulder + (direction * ArmLength);
            canvas.Line(hand - (direction * 14f), hand + (direction * PoleEnd), Pole, 7f, true);
            Span<Vector2> cloth = stackalloc Vector2[4];
            Cloth(cloth, hand, direction, side);
            ReadOnlySpan<Vector2> hoist = stackalloc Vector2[] { cloth[0], cloth[1], cloth[3] };
            ReadOnlySpan<Vector2> fly = stackalloc Vector2[] { cloth[1], cloth[2], cloth[3] };
            canvas.Polygon(hoist, Yellow);
            canvas.Polygon(fly, Red);
            canvas.Circle(shoulder, 17f, Sleeve, antialiased: true);
            canvas.Line(shoulder, hand - (direction * 12f), Sleeve, 32f, true);
            canvas.Circle(hand, 14f, Skin, antialiased: true);
        }

        private static void Ghost(IUiCanvas canvas, float angle, float side, bool held, float alpha)
        {
            Rgba color = held ? UiSkin.Current.Accent : UiPalette.Text;
            Vector2 shoulder = new(side * ShoulderReach, 0f);
            Vector2 direction = Direction(angle, side);
            Vector2 hand = shoulder + (direction * ArmLength);
            Span<Vector2> outline = stackalloc Vector2[5];
            Cloth(outline, hand, direction, side);
            outline[4] = outline[0];
            canvas.Line(shoulder, hand + (direction * PoleEnd), color.WithAlpha(0.6f * alpha), 5f, true);
            canvas.Polygon(outline[..4], color.WithAlpha((held ? 0.45f : 0.22f) * alpha));
            canvas.Polyline(outline, color.WithAlpha(alpha), 4f, true);
        }

        private static Vector2 Direction(float angle, float side)
        {
            float radians = angle * MathF.PI / 180f;
            return new Vector2(side * MathF.Sin(radians), MathF.Cos(radians));
        }

        private static void Cloth(Span<Vector2> corners, Vector2 hand, Vector2 direction, float side)
        {
            Vector2 fly = new Vector2(-direction.Y, direction.X) * (side * ClothSize);
            corners[0] = hand + (direction * ClothStart);
            corners[1] = corners[0] + (direction * ClothSize);
            corners[2] = corners[1] + fly;
            corners[3] = corners[0] + fly;
        }
    }
}
