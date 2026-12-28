using System;
using System.Numerics;
using UFeel;

namespace GameHub.Common
{
    public static class HandDrawing
    {
        public const float OpenRadius = 30f;
        public const float PinchRadius = 13f;

        private const float CameraLine = 2f;
        private const float RingWidth = 3f;
        private const float RingBorder = 7f;
        private const float DotRadius = 4f;
        private const float ProgressGap = 9f;
        private const float ProgressWidth = 5f;
        private const int ProgressPoints = 40;
        private const float Tau = MathF.PI * 2f;

        private static readonly Rgba Border = UiPalette.Backdrop.WithAlpha(0.7f);

        public static void Bones(IUiCanvas canvas, Hand hand, UiRect view, Rgba color, float width)
        {
            foreach ((int from, int to) in HandLandmark.Bones)
                canvas.Line(Place(hand.Landmarks[from].X, hand.Landmarks[from].Y, view), Place(hand.Landmarks[to].X, hand.Landmarks[to].Y, view), color, width, true);
        }

        public static void Bones(IUiCanvas canvas, Body body, UiRect view, Rgba color, float width)
        {
            foreach ((int from, int to) in BodyLandmark.Bones)
            {
                BodyPoint start = body.Landmarks[from];
                BodyPoint end = body.Landmarks[to];
                if (MathF.Min(start.Visibility, end.Visibility) >= 0.5f)
                    canvas.Line(Place(start.X, start.Y, view), Place(end.X, end.Y, view), color, width, true);
            }
        }

        public static void OverCamera(IUiDrawing drawing, HandTrackingResult hands, BodyTrackingResult tracking, Vector2 size)
        {
            UiRect view = new(Vector2.Zero, size);
            drawing.Rect = view;
            drawing.Canvas.View = view;
            drawing.Canvas.Begin();
            if (tracking.Body is { } body)
                Bones(drawing.Canvas, body, view, UiPalette.Accent, CameraLine);
            foreach (Hand hand in hands.Hands)
                Bones(drawing.Canvas, hand, view, UiPalette.Accent, CameraLine);
            drawing.Canvas.End();
        }

        public static void Ring(IUiCanvas canvas, Vector2 center, float pinchStrength, bool pinching, Rgba color)
        {
            float radius = OpenRadius + ((PinchRadius - OpenRadius) * Math.Clamp(pinchStrength, 0f, 1f));
            if (pinching)
            {
                canvas.Circle(center, PinchRadius + 2f, Border, antialiased: true);
                canvas.Circle(center, PinchRadius, color, antialiased: true);
                return;
            }

            canvas.Circle(center, radius, Border, false, RingBorder, true);
            canvas.Circle(center, radius, color, false, RingWidth, true);
            canvas.Circle(center, DotRadius + 1f, Border, antialiased: true);
            canvas.Circle(center, DotRadius, color, antialiased: true);
        }

        public static void Progress(IUiCanvas canvas, Vector2 center, float progress, Rgba color)
        {
            if (progress <= 0f)
                return;

            const float radius = OpenRadius + ProgressGap;
            const float start = -MathF.PI / 2f;
            canvas.Circle(center, radius, Border, false, ProgressWidth + 4f, true);
            canvas.Arc(center, radius, start, start + (Tau * Math.Min(progress, 1f)), ProgressPoints, color, ProgressWidth, true);
        }

        public static void EdgeArrows(IUiCanvas canvas, HandFeedback feedback, UiRect view, float size, Rgba color)
        {
            if ((feedback & HandFeedback.LeftEdge) != 0)
                Arrow(canvas, new Vector2(view.X + size, view.Center.Y), Vector2.UnitX, size, color);
            if ((feedback & HandFeedback.RightEdge) != 0)
                Arrow(canvas, new Vector2(view.End.X - size, view.Center.Y), -Vector2.UnitX, size, color);
            if ((feedback & HandFeedback.TopEdge) != 0)
                Arrow(canvas, new Vector2(view.Center.X, view.Y + size), Vector2.UnitY, size, color);
            if ((feedback & HandFeedback.BottomEdge) != 0)
                Arrow(canvas, new Vector2(view.Center.X, view.End.Y - size), -Vector2.UnitY, size, color);
        }

        private static void Arrow(IUiCanvas canvas, Vector2 center, Vector2 direction, float size, Rgba color)
        {
            Vector2 side = new Vector2(-direction.Y, direction.X) * (size * 0.6f);
            Vector2 back = center - (direction * (size * 0.4f));
            ReadOnlySpan<Vector2> points = stackalloc Vector2[] { center + (direction * (size * 0.6f)), back + side, back - side };
            canvas.Polygon(points, color);
        }

        private static Vector2 Place(float x, float y, UiRect view)
        {
            return view.Position + (new Vector2(1f - x, y) * view.Size);
        }
    }
}
