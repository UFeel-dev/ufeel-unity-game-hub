using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    internal static class SurvivorTargetMarker
    {
        private const float EdgeMargin = 36f;
        private static readonly Rgba MarkerColor = new(1f, 0.3f, 0.22f, 0.95f);

        public static void Draw(SurvivorMeshCanvas canvas, Vector2 target, Vector2 viewport)
        {
            Vector2 center = viewport / 2f;
            Vector2 direction = target - center;
            bool offscreen = target.X < 0f || target.Y < 0f || target.X > viewport.X || target.Y > viewport.Y;
            float rotation = 0f;
            if (offscreen && direction.LengthSquared() > 0f)
            {
                float horizontal = MathF.Abs(direction.X) > 0f ? (center.X - EdgeMargin) / MathF.Abs(direction.X) : float.PositiveInfinity;
                float vertical = MathF.Abs(direction.Y) > 0f ? (center.Y - EdgeMargin) / MathF.Abs(direction.Y) : float.PositiveInfinity;
                target = center + (direction * MathF.Min(horizontal, vertical));
                rotation = MathF.Atan2(direction.Y, direction.X);
            }

            canvas.View = new SurvivorRect(Vector2.Zero, viewport);
            canvas.Begin();
            canvas.PushTransform(target, rotation, Vector2.One);
            canvas.Arc(Vector2.Zero, 17f, 0f, MathF.PI * 2f, 36, MarkerColor, 2f, true);
            canvas.Line(new Vector2(-24f, 0f), new Vector2(-12f, 0f), MarkerColor, 2f);
            canvas.Line(new Vector2(12f, 0f), new Vector2(24f, 0f), MarkerColor, 2f);
            canvas.Line(new Vector2(0f, -24f), new Vector2(0f, -12f), MarkerColor, 2f);
            canvas.Line(new Vector2(0f, 12f), new Vector2(0f, 24f), MarkerColor, 2f);
            canvas.Circle(Vector2.Zero, 3f, MarkerColor);
            if (offscreen)
                canvas.Polygon(new[] { new Vector2(20f, 0f), new Vector2(10f, -6f), new Vector2(10f, 6f) }, MarkerColor);

            canvas.PopTransform();
            canvas.End();
        }
    }
}
