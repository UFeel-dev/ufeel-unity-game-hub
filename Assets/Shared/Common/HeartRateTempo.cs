using GameHub.Platform;

namespace GameHub.Common
{
    public static class HeartRateTempo
    {
        public static bool TryGetBpm(out uint bpm)
        {
            bpm = HubServices.UFeel.HeartRate;
            return bpm != 0;
        }
    }
}
