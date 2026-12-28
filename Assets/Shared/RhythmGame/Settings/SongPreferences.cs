using System;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public static class SongPreferences
    {
        private const string Prefix = "GameHub.RhythmGame.Song.";

        public static float Base(string songId)
        {
            return Math.Clamp(HubServices.Preferences.GetFloat(Prefix + songId + ".Base", DifficultySettings.BaseDefault), DifficultySettings.BaseMin, DifficultySettings.BaseMax);
        }

        public static float Scaling(string songId)
        {
            return Math.Clamp(HubServices.Preferences.GetFloat(Prefix + songId + ".Scaling", DifficultySettings.ScalingDefault), DifficultySettings.ScalingMin, DifficultySettings.ScalingMax);
        }

        public static void Save(string songId, float baseLevel, float scaling)
        {
            HubServices.Preferences.SetFloat(Prefix + songId + ".Base", baseLevel);
            HubServices.Preferences.SetFloat(Prefix + songId + ".Scaling", scaling);
        }
    }
}
