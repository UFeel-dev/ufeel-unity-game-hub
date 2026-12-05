using System.Numerics;

namespace GameHub.Survivor
{
    public interface ISurvivorInput
    {
        Vector2 MouseWorld { get; }

        Vector2 ScreenToWorld(float x, float y);

        void ShowCursor(bool visible);
    }
}
