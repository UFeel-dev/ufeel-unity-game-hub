using System.Numerics;

namespace GameHub.Survivor
{
    public interface ISurvivorInput
    {
        Vector2 MouseWorld { get; }

        Vector2 ScreenToWorld(float x, float y);

        Vector2 WorldToScreen(Vector2 world);

        void ShowCursor(bool visible);
    }
}
