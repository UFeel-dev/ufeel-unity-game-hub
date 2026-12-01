using System;
using System.IO;
using GameHub.Sessions;
using UFeel;
using UnityEngine;

namespace GameHub.Common
{
    /// <summary>Saves what UFeel measured during each scene, when the player turned it on.</summary>
    public sealed class SessionRecorder
    {
        private const string EnabledKey = "GameHub.Sessions.Record";
        private const float SampleSeconds = 0.1f;

        private SessionRecording? recording;
        private float startTime;
        private float nextSample;

        public static bool IsEnabled
        {
            get => PlayerPrefs.GetInt(EnabledKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(EnabledKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static string Folder => Path.Combine(Application.persistentDataPath, "Sessions");

        public void Tick()
        {
            UFeelSession? session = UFeelAPI.Session;
            if (!IsEnabled || session is null)
            {
                Finish();
                return;
            }

            float now = Time.unscaledTime;
            if (recording == null || recording.Scene != PlayerScene.Name)
            {
                Finish();
                recording = new SessionRecording(PlayerScene.Name, DateTime.Now);
                startTime = now;
                nextSample = now;
            }

            if (now < nextSample)
                return;

            nextSample = now + SampleSeconds;
            recording.Add(Sample(session.Latest, now - startTime));
        }

        public void Finish()
        {
            SessionRecording? finished = recording;
            recording = null;
            if (finished == null || finished.Samples.Count == 0)
                return;

            try
            {
                Debug.Log($"Session saved: {finished.Save(Folder)}");
            }
            catch (IOException exception)
            {
                Debug.LogException(exception);
            }
            catch (UnauthorizedAccessException exception)
            {
                Debug.LogException(exception);
            }
        }

        private static SessionSample Sample(UFeelSnapshot snapshot, float time)
        {
            EmotionResult emotions = snapshot.Emotions;
            EyeTrackingResult eyes = snapshot.EyeTracking;
            return new SessionSample(
                time,
                emotions.Status.ToString(),
                emotions.Dominant?.ToString().ToLowerInvariant() ?? string.Empty,
                emotions.Probabilities,
                eyes.Status.ToString(),
                eyes.EstimatedX,
                eyes.EstimatedY,
                eyes.AreEyesClosed,
                eyes.BlinkCount,
                snapshot.HeartRate.Status.ToString(),
                snapshot.HeartRate.IsValid ? snapshot.HeartRate.Bpm : 0,
                Milliseconds(snapshot.EmotionsTiming),
                Milliseconds(snapshot.EyeTrackingTiming),
                snapshot.HeartRate.VariabilityMilliseconds ?? double.NaN);
        }

        private static double Milliseconds(FeatureTiming timing)
        {
            return timing.HasResult ? timing.ProcessingTime.TotalMilliseconds : double.NaN;
        }
    }
}
