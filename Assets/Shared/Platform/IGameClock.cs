namespace GameHub.Platform
{
    public interface IGameClock
    {
        float UnscaledTime { get; }

        float ScaledTime { get; }

        long Frame { get; }

        float TimeScale { get; set; }
    }
}
