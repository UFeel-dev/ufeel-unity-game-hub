using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Maze
{
    public static class MazeIconImages
    {
        private const int Resolution = 128;
        private const float RimWidth = 0.06f;
        private const float ShadowWidth = 0.2f;
        private const float ShadowOpacity = 0.55f;
        private const float ConeHalfAngle = 38f;
        private const float ConeOpacity = 0.45f;
        private const float ConeEdge = 6f;

        private static readonly Rgba RimColor = new(5f / 255f, 8f / 255f, 9f / 255f);

        private static readonly Vector2[] TriangleRoomShape = { new(-0.96f, -0.96f), new(0.96f, -0.96f), new(0f, 0.96f) };

        private static readonly Vector2[] ArrowShape = { new(0f, 0.7f), new(0.48f, -0.56f), new(0f, -0.3f), new(-0.48f, -0.56f) };

        private static readonly Vector2[] StarShape =
        {
            new(0f, 0.7f), new(0.16f, 0.16f), new(0.7f, 0f), new(0.16f, -0.16f),
            new(0f, -0.7f), new(-0.16f, -0.16f), new(-0.7f, 0f), new(-0.16f, 0.16f),
        };

        public static PixelImage? Of(RoomKind kind) => kind switch
        {
            RoomKind.Exit => Fill(p => MathF.Min(ShapeDistance.Ring(p, 0.72f, 0.11f), ShapeDistance.Circle(p, 0.3f))),
            RoomKind.Hint => Fill(p => MathF.Min(ShapeDistance.Polygon(p, StarShape), ShapeDistance.Ring(p, 0.86f, 0.05f))),
            RoomKind.Bonus => Fill(Tiles),
            RoomKind.Trap => Fill(p => MathF.Min(
                ShapeDistance.Segment(p, new Vector2(-0.62f, -0.62f), new Vector2(0.62f, 0.62f)),
                ShapeDistance.Segment(p, new Vector2(-0.62f, 0.62f), new Vector2(0.62f, -0.62f))) - 0.12f),
            RoomKind.Start => Fill(p => ShapeDistance.Ring(p, 0.6f, 0.13f)),
            _ => null,
        };

        public static PixelImage TriangleRoom() => Fill(p => ShapeDistance.Polygon(p, TriangleRoomShape));

        public static PixelImage Player() => Paint(p =>
        {
            float distance = ShapeDistance.Polygon(p, ArrowShape) - 0.08f;
            float shadow = ShadowOpacity * Math.Clamp(1f - (distance / ShadowWidth), 0f, 1f);
            float opacity = MathF.Max(Coverage(distance), distance > 0f ? shadow * shadow : 0f);
            return RimColor.Lerp(Rgba.White, Coverage(distance + RimWidth)).WithAlpha(opacity);
        });

        public static PixelImage ViewCone() => Paint(p =>
        {
            float angle = MathF.Abs(MathF.Atan2(p.X, p.Y)) * 180f / MathF.PI;
            float edge = Math.Clamp((ConeHalfAngle - angle) / ConeEdge, 0f, 1f);
            return Rgba.White.WithAlpha(ConeOpacity * edge * MathF.Max(0f, 1f - p.Length()));
        });

        private static float Tiles(Vector2 p)
        {
            Vector2 corner = Vector2.Abs(p);
            return ShapeDistance.Box(corner, new Vector2(0.36f), new Vector2(0.28f), 0.08f);
        }

        private static float Coverage(float distance) => Math.Clamp(0.5f - (distance * Resolution / 2f), 0f, 1f);

        private static PixelImage Fill(Func<Vector2, float> shape) => Paint(p => Rgba.White.WithAlpha(Coverage(shape(p))));

        private static PixelImage Paint(Func<Vector2, Rgba> shade) => new(Resolution, Resolution, (x, y) => shade((new Vector2(x + 0.5f, y + 0.5f) * 2f / Resolution) - Vector2.One));
    }
}
