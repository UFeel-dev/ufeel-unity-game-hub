using System;
using GameHub.Platform;
using UnityEngine;

namespace GameHub.Common
{
    public static class UnityServices
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Install()
        {
            HubServices.Install(new Preferences(), new Clock(), new Log(), new UFeelPort(), new Sounds());
            UiFocus.Reset();
        }

        private sealed class Preferences : IPreferences
        {
            public bool Has(string key) => PlayerPrefs.HasKey(key);

            public int GetInt(string key, int fallback) => PlayerPrefs.GetInt(key, fallback);

            public long GetLong(string key, long fallback) => long.TryParse(PlayerPrefs.GetString(key, string.Empty), out long value) ? value : fallback;

            public float GetFloat(string key, float fallback) => PlayerPrefs.GetFloat(key, fallback);

            public string GetString(string key, string fallback) => PlayerPrefs.GetString(key, fallback);

            public void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);

            public void SetLong(string key, long value) => PlayerPrefs.SetString(key, value.ToString(System.Globalization.CultureInfo.InvariantCulture));

            public void SetFloat(string key, float value) => PlayerPrefs.SetFloat(key, value);

            public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);

            public void Delete(string key) => PlayerPrefs.DeleteKey(key);

            public void Save() => PlayerPrefs.Save();
        }

        private sealed class Clock : IGameClock
        {
            public float UnscaledTime => Time.unscaledTime;

            public float ScaledTime => Time.time;

            public long Frame => Time.frameCount;
        }

        private sealed class Log : IHubLog
        {
            public void Info(string message) => Debug.Log(message);

            public void Warning(string message) => Debug.LogWarning(message);

            public void Failure(string message) => Debug.LogError(message);

            public void Exception(Exception exception) => Debug.LogException(exception);
        }

        private sealed class Sounds : IHubSounds
        {
            public void Play(SoundCue cue) => GameSounds.Play(cue);
        }
    }
}
