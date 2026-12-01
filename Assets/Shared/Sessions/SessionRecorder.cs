using System;
using System.IO;
using GameHub.Platform;
using UFeel;

namespace GameHub.Sessions
{
    /// <summary>Saves what UFeel measured during each scene, when the player turned it on.</summary>
    public sealed class SessionRecorder
    {
        private const string EnabledKey = "GameHub.Sessions.Record";
        private const float SampleSeconds = 0.1f;

        private readonly string folder;
        private readonly Func<string> scene;

        private SessionRecording? recording;
        private float startTime;
        private float nextSample;

        public SessionRecorder(string folder, Func<string> scene)
        {
            this.folder = folder;
            this.scene = scene;
        }

        public static bool IsEnabled
        {
            get => HubServices.Preferences.GetInt(EnabledKey, 0) == 1;
            set
            {
                HubServices.Preferences.SetInt(EnabledKey, value ? 1 : 0);
                HubServices.Preferences.Save();
            }
        }

        public void Tick()
        {
            UFeelSnapshot? snapshot = HubServices.UFeel.Latest;
            if (!IsEnabled || snapshot is null)
            {
                Finish();
                return;
            }

            float now = HubServices.Clock.UnscaledTime;
            string current = scene();
            if (recording == null || recording.Scene != current)
            {
                Finish();
                recording = new SessionRecording(current, DateTime.Now);
                startTime = now;
                nextSample = now;
            }

            if (now < nextSample)
                return;

            nextSample = now + SampleSeconds;
            recording.Add(Sample(snapshot, now - startTime));
        }

        public void Finish()
        {
            SessionRecording? finished = recording;
            recording = null;
            if (finished == null || finished.Samples.Count == 0)
                return;

            try
            {
                HubServices.Log.Info($"Session saved: {finished.Save(folder)}");
            }
            catch (IOException exception)
            {
                HubServices.Log.Exception(exception);
            }
            catch (UnauthorizedAccessException exception)
            {
                HubServices.Log.Exception(exception);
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
