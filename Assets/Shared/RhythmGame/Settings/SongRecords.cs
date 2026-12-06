using System;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public static class SongRecords
    {
        private const string Prefix = "GameHub.RhythmGame.Best.";

        public static SongRecord Load(string songId)
        {
            string key = Prefix + songId;
            if (!HubServices.Preferences.Has(key + ".Score"))
                return default;

            return new SongRecord(
                HubServices.Preferences.GetInt(key + ".Score", 0),
                HubServices.Preferences.GetFloat(key + ".Accuracy", 0f),
                (Grade)HubServices.Preferences.GetInt(key + ".Grade", (int)Grade.D),
                HubServices.Preferences.GetFloat(key + ".Base", DifficultySettings.BaseDefault),
                HubServices.Preferences.GetFloat(key + ".Scaling", DifficultySettings.ScalingDefault));
        }

        public static bool TrySaveBest(RunResult result)
        {
            if (result.Failed)
                return false;

            int score = (int)Math.Min(result.Score, int.MaxValue);
            SongRecord current = Load(result.SongId);
            if (current.HasRecord && current.Score >= score)
                return false;

            string key = Prefix + result.SongId;
            HubServices.Preferences.SetInt(key + ".Score", score);
            HubServices.Preferences.SetFloat(key + ".Accuracy", (float)result.Accuracy);
            HubServices.Preferences.SetInt(key + ".Grade", (int)result.Grade);
            HubServices.Preferences.SetFloat(key + ".Base", result.BaseLevel);
            HubServices.Preferences.SetFloat(key + ".Scaling", result.Scaling);
            HubServices.Preferences.Save();
            return true;
        }
    }
}
