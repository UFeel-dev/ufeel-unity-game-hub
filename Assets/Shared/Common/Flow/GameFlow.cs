using GameHub.Platform;

namespace GameHub.Common
{
    public static class GameFlow
    {
        public static bool IsInHub => PlayerScene.ActiveName == SceneNames.Hub;

        public static void ReturnToHub()
        {
            HubServices.UFeel.StopSpeech();
            if (IsInHub)
                return;

            PlayerScene.Reset();
            HubServices.Flow.LoadHub();
        }

        public static void Quit() => HubServices.Flow.Quit();
    }
}
