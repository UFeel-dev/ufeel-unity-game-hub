using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public static class GameSettings
    {
        private const int MaxVolume = 100;
        private const int VolumeStep = 5;
        private const int DefaultSensitivity = 100;
        private const int MinSensitivity = 25;
        private const int MaxSensitivity = 300;
        private const int SensitivityStep = 5;
        private const int DefaultFlashlight = 100;
        private const int MinFlashlight = 10;
        private const int MaxFlashlight = 100;
        private const int FlashlightStep = 10;
        private const int DefaultFieldOfView = 60;
        private const int MinFieldOfView = 50;
        private const int MaxFieldOfView = 90;
        private const int FieldOfViewStep = 5;

        private const string MasterKey = "GameHub.Settings.MasterVolume";
        private const string MusicKey = "GameHub.Settings.MusicVolume";
        private const string EffectsKey = "GameHub.Settings.EffectsVolume";
        private const string SensitivityKey = "GameHub.Settings.LookSensitivity";
        private const string FullscreenKey = "GameHub.Settings.Fullscreen";
        private const string VSyncKey = "GameHub.Settings.VSync";
        private const string LightPerformanceKey = "GameHub.Settings.LightPerformance";
        private const string FlashlightKey = "GameHub.Settings.FlashlightIntensity";
        private const string FieldOfViewKey = "GameHub.Settings.FieldOfView";
        private const string InvertLookKey = "GameHub.Settings.InvertLook";
        private const string HandControlKey = "GameHub.Settings.HandControl";
        private const string EyeControlKey = "GameHub.Settings.EyeControl";
        private const string HideStartupCheckKey = "GameHub.Settings.HideStartupCheck";

        public static int MasterVolume => Read(MasterKey, MaxVolume, 0, MaxVolume);

        public static int MusicVolume => Read(MusicKey, MaxVolume, 0, MaxVolume);

        public static int EffectsVolume => Read(EffectsKey, MaxVolume, 0, MaxVolume);

        public static int LookSensitivity => Read(SensitivityKey, DefaultSensitivity, MinSensitivity, MaxSensitivity);

        public static float LookMultiplier => LookSensitivity / 100f;

        public static int FlashlightIntensity => Read(FlashlightKey, DefaultFlashlight, MinFlashlight, MaxFlashlight);

        public static float FlashlightMultiplier => FlashlightIntensity / 100f;

        public static int FieldOfView => Read(FieldOfViewKey, DefaultFieldOfView, MinFieldOfView, MaxFieldOfView);

        public static bool InvertLook => HubServices.Preferences.GetInt(InvertLookKey, 0) != 0;

        public static bool HandControl => HubServices.Preferences.GetInt(HandControlKey, 0) != 0;

        public static bool EyeControl => HubServices.Preferences.GetInt(EyeControlKey, 0) != 0;

        public static bool Fullscreen => HubServices.Preferences.GetInt(FullscreenKey, HubServices.Display.IsFullscreen ? 1 : 0) != 0;

        public static bool VSync => HubServices.Preferences.GetInt(VSyncKey, 1) != 0;

        public static PerformanceMode Performance => HubServices.Preferences.GetInt(LightPerformanceKey, 0) != 0 ? PerformanceMode.Light : PerformanceMode.Full;

        public static bool IsStartupCheckSeen => HubServices.Preferences.Has(HideStartupCheckKey);

        public static bool HideStartupCheck => HubServices.Preferences.GetInt(HideStartupCheckKey, 1) != 0;

        public static void AdjustMasterVolume(int steps, bool fine)
        {
            Adjust(MasterKey, MasterVolume, steps * (fine ? 1 : VolumeStep), 0, MaxVolume);
            ApplyAudio();
        }

        public static void AdjustMusicVolume(int steps, bool fine)
        {
            Adjust(MusicKey, MusicVolume, steps * (fine ? 1 : VolumeStep), 0, MaxVolume);
            ApplyAudio();
        }

        public static void AdjustEffectsVolume(int steps, bool fine)
        {
            Adjust(EffectsKey, EffectsVolume, steps * (fine ? 1 : VolumeStep), 0, MaxVolume);
            ApplyAudio();
        }

        public static void AdjustLookSensitivity(int steps, bool fine)
        {
            Adjust(SensitivityKey, LookSensitivity, steps * (fine ? 1 : SensitivityStep), MinSensitivity, MaxSensitivity);
        }

        public static void AdjustFlashlightIntensity(int steps, bool fine)
        {
            Adjust(FlashlightKey, FlashlightIntensity, steps * (fine ? 1 : FlashlightStep), MinFlashlight, MaxFlashlight);
        }

        public static void AdjustFieldOfView(int steps, bool fine)
        {
            Adjust(FieldOfViewKey, FieldOfView, steps * (fine ? 1 : FieldOfViewStep), MinFieldOfView, MaxFieldOfView);
        }

        public static void ToggleInvertLook()
        {
            HubServices.Preferences.SetInt(InvertLookKey, InvertLook ? 0 : 1);
        }

        public static void ToggleHandControl()
        {
            HubServices.Preferences.SetInt(HandControlKey, HandControl ? 0 : 1);
        }

        public static void ToggleEyeControl()
        {
            HubServices.Preferences.SetInt(EyeControlKey, EyeControl ? 0 : 1);
        }

        public static void ToggleFullscreen()
        {
            HubServices.Preferences.SetInt(FullscreenKey, Fullscreen ? 0 : 1);
            ApplyDisplay();
        }

        public static void ToggleVSync()
        {
            HubServices.Preferences.SetInt(VSyncKey, VSync ? 0 : 1);
            ApplyDisplay();
        }

        public static void TogglePerformance()
        {
            HubServices.Preferences.SetInt(LightPerformanceKey, Performance == PerformanceMode.Light ? 0 : 1);
            ApplyPerformance();
        }

        public static void SetHideStartupCheck(bool hide)
        {
            HubServices.Preferences.SetInt(HideStartupCheckKey, hide ? 1 : 0);
            Save();
        }

        public static void Save()
        {
            HubServices.Preferences.Save();
        }

        public static void Apply()
        {
            ApplyAudio();
            ApplyDisplay();
            ApplyPerformance();
        }

        private static void ApplyAudio()
        {
            HubServices.Sounds.SetVolumes(MasterVolume / (float)MaxVolume, MusicVolume / (float)MaxVolume, EffectsVolume / (float)MaxVolume);
        }

        private static void ApplyDisplay()
        {
            HubServices.Display.Apply(Fullscreen, VSync);
        }

        private static void ApplyPerformance()
        {
            HubServices.UFeel.Performance = Performance;
        }

        private static int Read(string key, int fallback, int min, int max)
        {
            return Math.Clamp(HubServices.Preferences.GetInt(key, fallback), min, max);
        }

        private static void Adjust(string key, int current, int delta, int min, int max)
        {
            HubServices.Preferences.SetInt(key, Math.Clamp(current + delta, min, max));
        }
    }
}
