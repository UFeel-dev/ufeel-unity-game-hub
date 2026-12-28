using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Hub
{
    // Godot axes. The player stands on the +Z side.
    public static class ConsoleModel
    {
        public const float MetersPerUnit = 0.0012f;
        public const float Tilt = MathF.PI / 4f;
        public const float Reach = 3.5f;

        private const float Bezel = 0.045f;
        private const float Thickness = 0.07f;
        private const float ScreenGap = 0.002f;

        public static readonly Vector3 ScreenCenter = new(0f, 0.86f, 0f);
        public static readonly Vector3 BodySize = new(1.9f, 1.18f, 0.68f);

        public static Vector2 ScreenMeters => HubConsole.ScreenSize * MetersPerUnit;

        private static Vector3 Up => new(0f, MathF.Sin(Tilt), -MathF.Cos(Tilt));

        private static Vector3 Out => new(0f, MathF.Cos(Tilt), MathF.Sin(Tilt));

        public static SolidMesh Body()
        {
            Vector2 half = (ScreenMeters / 2f) + new Vector2(Bezel, Bezel);
            Vector3 front = ScreenCenter - (Out * ScreenGap);
            Vector3 back = front - (Out * Thickness);
            SolidMeshBuilder builder = new();
            Slab(builder, half.X, front - (Up * half.Y), front + (Up * half.Y), back + (Up * half.Y), back - (Up * half.Y));
            Slab(builder, 0.24f, new Vector3(0f, 0.04f, 0.13f), back - (Up * 0.12f), back + (Up * 0.2f), new Vector3(0f, 0.04f, -0.13f));
            Slab(builder, 0.45f, new Vector3(0f, 0f, 0.27f), new Vector3(0f, 0.04f, 0.24f), new Vector3(0f, 0.04f, -0.24f), new Vector3(0f, 0f, -0.27f));
            return builder.Build();
        }

        public static Vector2? Aim(Vector3 origin, Vector3 direction)
        {
            float toward = -Vector3.Dot(direction, Out);
            float height = Vector3.Dot(origin - ScreenCenter, Out);
            if (toward <= 0f || height <= 0f)
                return null;

            float distance = height / toward;
            if (distance * direction.Length() > Reach)
                return null;

            Vector3 hit = origin + (direction * distance) - ScreenCenter;
            Vector2 point = (new Vector2(hit.X, -Vector3.Dot(hit, Up)) / MetersPerUnit) + (HubConsole.ScreenSize / 2f);
            return new UiRect(Vector2.Zero, HubConsole.ScreenSize).Contains(point) ? point : null;
        }

        // The profile goes from the bottom front over the top to the bottom back.
        private static void Slab(SolidMeshBuilder builder, float halfWidth, params Vector3[] profile)
        {
            Vector3 side = new(halfWidth, 0f, 0f);
            for (int i = 0; i < profile.Length; i++)
            {
                Vector3 from = profile[i];
                Vector3 to = profile[(i + 1) % profile.Length];
                builder.Loft(new[] { new[] { from + side, from - side }, new[] { to + side, to - side } }, closed: false);
            }

            builder
                .Loft(new[] { new[] { profile[3] + side, profile[0] + side }, new[] { profile[2] + side, profile[1] + side } }, closed: false)
                .Loft(new[] { new[] { profile[0] - side, profile[3] - side }, new[] { profile[1] - side, profile[2] - side } }, closed: false);
        }
    }
}
