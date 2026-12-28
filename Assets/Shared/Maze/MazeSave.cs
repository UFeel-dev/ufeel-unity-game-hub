using System;
using GameHub.Platform;

namespace GameHub.Maze
{
    public static class MazeSave
    {
        private const string UnlockedKey = "GameHub.Maze.UnlockedLevels";
        private const string BestKey = "GameHub.Maze.UnlimitedBest";
        private const string TimeKey = "GameHub.Maze.BestTime.";
        private const int MaxLevels = 32;

        public static int UnlockedLevels => Math.Max(1, HubServices.Preferences.GetInt(UnlockedKey, 1));

        public static int UnlimitedBest => HubServices.Preferences.GetInt(BestKey, 0);

        public static void CompleteLevel(int levelIndex)
        {
            if (levelIndex + 2 <= UnlockedLevels)
                return;

            HubServices.Preferences.SetInt(UnlockedKey, levelIndex + 2);
            HubServices.Preferences.Save();
        }

        public static void RecordUnlimited(int cleared)
        {
            if (cleared <= UnlimitedBest)
                return;

            HubServices.Preferences.SetInt(BestKey, cleared);
            HubServices.Preferences.Save();
        }

        public static float? BestTime(int levelIndex)
        {
            string key = TimeKey + levelIndex;
            return HubServices.Preferences.Has(key) ? HubServices.Preferences.GetFloat(key, 0f) : null;
        }

        public static void RecordTime(int levelIndex, float seconds)
        {
            if (BestTime(levelIndex) is float best && best <= seconds)
                return;

            HubServices.Preferences.SetFloat(TimeKey + levelIndex, seconds);
            HubServices.Preferences.Save();
        }

        public static void Reset() => Reset(HubServices.Preferences);

        public static void Reset(IPreferences preferences)
        {
            preferences.Delete(UnlockedKey);
            preferences.Delete(BestKey);
            for (int i = 0; i < MaxLevels; i++)
                preferences.Delete(TimeKey + i);

            preferences.Save();
        }
    }
}
