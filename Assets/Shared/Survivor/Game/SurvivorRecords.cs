using System;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public static class SurvivorRecords
    {
        private const string BestScoreKey = "GameHub.Survivor.BestScore";
        private const string BestTimeKey = "GameHub.Survivor.BestTime";

        public static int BestScore => HubServices.Preferences.GetInt(BestScoreKey, 0);

        public static int BestSeconds => HubServices.Preferences.GetInt(BestTimeKey, 0);

        public static void Reset()
        {
            HubServices.Preferences.SetInt(BestScoreKey, 0);
            HubServices.Preferences.SetInt(BestTimeKey, 0);
            HubServices.Preferences.Save();
        }

        public static bool Submit(int score, int seconds)
        {
            bool isBest = score > BestScore || seconds > BestSeconds;
            if (!isBest)
                return false;

            HubServices.Preferences.SetInt(BestScoreKey, Math.Max(score, BestScore));
            HubServices.Preferences.SetInt(BestTimeKey, Math.Max(seconds, BestSeconds));
            HubServices.Preferences.Save();
            return true;
        }
    }
}
