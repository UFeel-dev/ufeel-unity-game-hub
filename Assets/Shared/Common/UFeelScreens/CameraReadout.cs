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

        public static string Hands(HandTrackingResult hands)
        {
            if (hands.Hands.Count > 1)
                return "Both";
            if (hands.Primary is not { } hand)
                return "None";

            string gesture = hand.IsPinching ? "pinch" : Gesture(hand.Gesture);
            return gesture.Length > 0 ? $"{hand.Handedness}, {gesture}" : hand.Handedness.ToString();
        }

        public static string Body(BodyTrackingResult tracking)
        {
            return tracking.Body is { } body
                ? FormattableString.Invariant($"Arms {body.LeftArm.Angle:0} and {body.RightArm.Angle:0} degrees")
                : "None";
        }

        public static string Player(FaceRecognitionResult player) => player.Status switch
        {
            FaceRecognitionStatus.Valid => FormattableString.Invariant($"{PlayersPanel.Name(player.PersonId)}, {player.Similarity:0.00} similarity"),
            FaceRecognitionStatus.Unknown => "Not remembered",
            FaceRecognitionStatus.Checking => "Checking",
            FaceRecognitionStatus.Remembering => FormattableString.Invariant($"Remembering, {player.RememberProgress * 100f:0}%"),
            _ => "None",
        };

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
            rows.Add(("Hands", Hands(ufeel.HandTracking)));
            rows.Add(("Body", Body(ufeel.BodyTracking)));
            if (ufeel.IsPlayerRecognitionEnabled)
                rows.Add(("Player", Player(ufeel.PlayerRecognition)));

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
            AddTiming(rows, ufeel, "Hand processing", DetectionType.HandTracking);
            AddTiming(rows, ufeel, "Body processing", DetectionType.BodyTracking);
            AddTiming(rows, ufeel, "Player processing", DetectionType.FaceRecognition);
        }

        public static string Status(IUFeel ufeel)
        {
            if (!ufeel.IsAvailable)
                return $"UFeel is unavailable: {ufeel.StartError ?? "no consent"}";

            return ufeel.StatusMessage
                ?? (ufeel.DemoVideo is null ? string.Empty : $"Demo video: {Path.GetFileName(ufeel.DemoVideo)}");
        }

        private static string Gesture(HandGesture gesture) => gesture switch
        {
            HandGesture.Fist => "fist",
            HandGesture.OpenPalm => "open palm",
            HandGesture.PointingUp => "pointing up",
            HandGesture.ThumbDown => "thumb down",
            HandGesture.ThumbUp => "thumb up",
            HandGesture.Victory => "victory",
            HandGesture.ILoveYou => "I love you",
            _ => string.Empty,
        };

        private static void AddTiming(List<(string Label, string Value)> rows, IUFeel ufeel, string label, DetectionType feature)
        {
            FeatureTiming timing = ufeel.Timing(feature);
            if (timing.HasResult)
                rows.Add((label, $"{timing.ProcessingTime.TotalMilliseconds:0} ms"));
        }
    }
}
