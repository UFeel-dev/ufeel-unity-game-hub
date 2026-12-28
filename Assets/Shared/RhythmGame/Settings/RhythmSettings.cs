using System;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public static class RhythmSettings
    {
        public const int MinScrollTimeMs = 400;
        public const int MaxScrollTimeMs = 2000;
        public const int MaxAudioOffsetMs = 300;

        private const int DefaultScrollTimeMs = 900;
        private const int ScrollStepMs = 50;
        private const int OffsetStepMs = 5;
        private const int DefaultFlashPercent = 100;
        private const int FlashStepPercent = 10;
        private const int StyleCount = 3;

        private const string ScrollKey = "GameHub.RhythmGame.ScrollTimeMs";
        private const string OffsetKey = "GameHub.RhythmGame.AudioOffsetMs";
        private const string FlashKey = "GameHub.RhythmGame.FlashPercent";
        private const string StyleKey = "GameHub.RhythmGame.NoteStyle";
        private const string ShowKeysKey = "GameHub.RhythmGame.ShowKeys";
        private const string SkinKey = "GameHub.RhythmGame.Skin";

        private static readonly string[] StoredKeys = { ScrollKey, OffsetKey, FlashKey, StyleKey, ShowKeysKey, SkinKey };

        private static IPreferences Preferences => HubServices.Preferences;

        public static int ScrollTimeMs => Math.Clamp(Preferences.GetInt(ScrollKey, DefaultScrollTimeMs), MinScrollTimeMs, MaxScrollTimeMs);

        public static int AudioOffsetMs => Math.Clamp(Preferences.GetInt(OffsetKey, 0), -MaxAudioOffsetMs, MaxAudioOffsetMs);

        public static int FlashPercent => Math.Clamp(Preferences.GetInt(FlashKey, DefaultFlashPercent), 0, 100);

        public static NoteStyle NoteStyle => (NoteStyle)Math.Clamp(Preferences.GetInt(StyleKey, (int)NoteStyle.Hearts), 0, StyleCount - 1);

        public static bool ShowKeys => Preferences.GetInt(ShowKeysKey, 1) != 0;

        public static RhythmSkin Skin => Preferences.GetInt(SkinKey, (int)RhythmSkin.Monitor) == (int)RhythmSkin.Standard ? RhythmSkin.Standard : RhythmSkin.Monitor;

        public static int AdjustScroll(int steps, bool fine)
        {
            int value = Math.Clamp(ScrollTimeMs + (steps * (fine ? 1 : ScrollStepMs)), MinScrollTimeMs, MaxScrollTimeMs);
            Preferences.SetInt(ScrollKey, value);
            return value;
        }

        public static int AdjustOffset(int steps, bool fine)
        {
            int value = Math.Clamp(AudioOffsetMs + (steps * (fine ? 1 : OffsetStepMs)), -MaxAudioOffsetMs, MaxAudioOffsetMs);
            Preferences.SetInt(OffsetKey, value);
            return value;
        }

        public static void SetAudioOffset(int milliseconds)
        {
            Preferences.SetInt(OffsetKey, Math.Clamp(milliseconds, -MaxAudioOffsetMs, MaxAudioOffsetMs));
            Preferences.Save();
        }

        public static int AdjustFlash(int steps, bool fine)
        {
            int value = Math.Clamp(FlashPercent + (steps * (fine ? 1 : FlashStepPercent)), 0, 100);
            Preferences.SetInt(FlashKey, value);
            return value;
        }

        public static NoteStyle StepNoteStyle(int steps)
        {
            NoteStyle style = (NoteStyle)(((((int)NoteStyle + steps) % StyleCount) + StyleCount) % StyleCount);
            Preferences.SetInt(StyleKey, (int)style);
            return style;
        }

        public static void ToggleShowKeys()
        {
            Preferences.SetInt(ShowKeysKey, ShowKeys ? 0 : 1);
        }

        public static RhythmSkin ToggleSkin()
        {
            RhythmSkin skin = Skin == RhythmSkin.Monitor ? RhythmSkin.Standard : RhythmSkin.Monitor;
            Preferences.SetInt(SkinKey, (int)skin);
            return skin;
        }

        public static void ResetDefaults()
        {
            foreach (string key in StoredKeys)
                Preferences.Delete(key);
        }
    }
}
