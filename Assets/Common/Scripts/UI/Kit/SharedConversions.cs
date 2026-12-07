using UnityEngine;

namespace GameHub.Common
{
    public static class SharedConversions
    {
        public static Color ToColor(this Rgba color) => new(color.R, color.G, color.B, color.A);

        public static Rgba ToRgba(this Color color) => new(color.r, color.g, color.b, color.a);

        public static Vector2 ToUnity(this System.Numerics.Vector2 vector) => new(vector.X, vector.Y);

        public static System.Numerics.Vector2 ToNumerics(this Vector2 vector) => new(vector.x, vector.y);
    }
}
