using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class NoSurvivorInput : ISurvivorInput
    {
        public static readonly NoSurvivorInput Instance = new();

        public Vector2 MouseWorld => Vector2.Zero;

        public Vector2 ScreenToWorld(float x, float y) => Vector2.Zero;

        public Vector2 WorldToScreen(Vector2 world) => world;

        public void ShowCursor(bool visible)
        {
        }
    }
}
