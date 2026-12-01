using System.Collections.Generic;
using System.IO;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public static class CameraReadout
    {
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
            return string.IsNullOrEmpty(current) ? "..." : current!;
        }

        public static string HeartRate(IUFeel ufeel)
        {
            uint bpm = ufeel.HeartRate;
            return bpm == 0 ? $"Code {ufeel.PairingCode}" : $"{bpm} BPM";
        }

        public static string Details(IUFeel ufeel)
        {
            List<string> parts = new();
            AddTiming(parts, ufeel, "Emotions", DetectionType.Emotions);
            AddTiming(parts, ufeel, "Eyes", DetectionType.EyeTracking);
            if (ufeel.HeartRateVariability is float rmssd)
                parts.Add($"HRV {rmssd:0} ms");

            return string.Join("  ·  ", parts);
        }

        public static string Status(IUFeel ufeel)
        {
            if (!ufeel.IsAvailable)
                return $"UFeel is unavailable: {ufeel.StartError ?? "no consent"}";

            return ufeel.StatusMessage
                ?? (ufeel.DemoVideo is null ? string.Empty : $"Demo video: {Path.GetFileName(ufeel.DemoVideo)}");
        }

        private static void AddTiming(List<string> parts, IUFeel ufeel, string label, DetectionType feature)
        {
            FeatureTiming timing = ufeel.Timing(feature);
            if (timing.HasResult)
                parts.Add($"{label} {timing.ProcessingTime.TotalMilliseconds:0} ms");
        }
    }
}
