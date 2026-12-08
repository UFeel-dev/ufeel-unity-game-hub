using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorPreviewMove
    {
        public SurvivorPreviewMove(float time, Vector2 direction)
        {
            Time = time;
            Direction = direction;
        }

        public float Time { get; }

        public Vector2 Direction { get; }
    }
}
