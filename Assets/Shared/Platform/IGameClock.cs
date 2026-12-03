namespace GameHub.Platform
{
    public interface IGameClock
    {
        /// <summary>Gets the seconds since startup, unaffected by pauses.</summary>
        float UnscaledTime { get; }

        /// <summary>Gets the seconds of game time, stopped while paused.</summary>
        float ScaledTime { get; }

        long Frame { get; }

        float TimeScale { get; set; }
    }
}
