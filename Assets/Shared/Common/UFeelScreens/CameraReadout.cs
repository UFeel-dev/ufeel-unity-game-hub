using System;
using System.Collections.Generic;
using System.IO;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public static class CameraReadout
    {
        public const int SpeechCharacters = 24;

        private const string Ellipsis = "...";

        public static string Emotion(EmotionResult emotions)
        {
            if (emotions.Dominant is not EmotionType dominant)
                return "None";

            string label = dominant.ToString().ToLowerInvariant();
            return emotions.Probabilities.TryGetValue(label, out float probability)
                ? $"{dominant} {probability:P0}"
                : dominant.ToString();
        }

        public static string Speech(IUFeel ufeel)
        {
            if (!ufeel.IsSpeechRunning)
                return "Off";

            string? current = ufeel.Speech;
            return string.IsNullOrEmpty(current) ? Ellipsis : Tail(current!, SpeechCharacters);
        }

        public static string Tail(string text, int maxCharacters)
        {
            if (text.Length <= maxCharacters)
                return text;

            int budget = maxCharacters - Ellipsis.Length - 1;
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int start = words.Length;
            int length = 0;
            while (start > 0 && length + words[start - 1].Length + (length > 0 ? 1 : 0) <= budget)
            {
                length += words[start - 1].Length + (length > 0 ? 1 : 0);
                start--;
            }

            return start == words.Length
                ? Ellipsis + text[(text.Length - maxCharacters + Ellipsis.Length)..]
                : $"{Ellipsis} {string.Join(" ", words, start, words.Length - start)}";
        }

        public static void Rows(IUFeel ufeel, List<(string Label, string Value)> rows)
        {
            rows.Clear();
            rows.Add(("Emotion", Emotion(ufeel.Emotions)));
            rows.Add(("Eye tracking", ufeel.EyeTracking.Directions.ToString()));
            uint bpm = ufeel.HeartRate;
            if (bpm == 0)
            {
                rows.Add(("Heart rate", "Not connected"));
                rows.Add(("Pairing code", ufeel.PairingCode));
            }
            else
            {
                rows.Add(("Heart rate", $"{bpm} BPM"));
            }

            if (ufeel.HeartRateVariability is float rmssd)
                rows.Add(("Heart rate variability", $"{rmssd:0} ms"));

            rows.Add(("Speech", Speech(ufeel)));
            AddTiming(rows, ufeel, "Emotion processing", DetectionType.Emotions);
            AddTiming(rows, ufeel, "Eye processing", DetectionType.EyeTracking);
        }

        public static string Status(IUFeel ufeel)
        {
            if (!ufeel.IsAvailable)
                return $"UFeel is unavailable: {ufeel.StartError ?? "no consent"}";

            return ufeel.StatusMessage
                ?? (ufeel.DemoVideo is null ? string.Empty : $"Demo video: {Path.GetFileName(ufeel.DemoVideo)}");
        }

        private static void AddTiming(List<(string Label, string Value)> rows, IUFeel ufeel, string label, DetectionType feature)
        {
            FeatureTiming timing = ufeel.Timing(feature);
            if (timing.HasResult)
                rows.Add((label, $"{timing.ProcessingTime.TotalMilliseconds:0} ms"));
        }
    }
}
