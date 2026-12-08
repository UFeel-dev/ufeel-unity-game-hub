using GameHub.Platform;

namespace GameHub.Common
{
    public static class PlayerScene
    {
        public static string? Pinned { get; set; }

        public static string? Active { get; set; }

        public static string ActiveName => Active ?? HubServices.Flow.LoadedScene;

        public static string Name => Pinned ?? ActiveName;

        public static void Reset()
        {
            Pinned = null;
            Active = null;
        }
    }
}
