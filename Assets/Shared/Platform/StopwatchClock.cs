using System.Diagnostics;

namespace GameHub.Platform
{
    public sealed class StopwatchClock : IGameClock
    {
        private readonly Stopwatch watch = Stopwatch.StartNew();

        public float UnscaledTime => (float)watch.Elapsed.TotalSeconds;

        public float ScaledTime => UnscaledTime;

        public long Frame => 0;

        public float TimeScale { get; set; } = 1f;
    }
}
