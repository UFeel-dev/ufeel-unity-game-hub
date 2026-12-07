namespace GameHub.Survivor
{
    public sealed record SurvivorZoneSettings(
        float Duration,
        float TickInterval,
        SurvivorHit? TickHit,
        float PullSpeed,
        SurvivorHit? ExpirationHit,
        bool FollowCaster,
        float DriftSpeed);
}
