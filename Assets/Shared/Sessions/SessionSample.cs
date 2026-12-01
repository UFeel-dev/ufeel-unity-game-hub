using System.Collections.Generic;

namespace GameHub.Sessions
{
    public readonly struct SessionSample
    {
        public SessionSample(
            double time,
            string emotionStatus,
            string dominantEmotion,
            IReadOnlyDictionary<string, float> probabilities,
            string gazeStatus,
            float gazeX,
            float gazeY,
            bool eyesClosed,
            uint blinkCount,
            string heartRateStatus,
            uint bpm,
            double emotionsProcessingMs,
            double eyeTrackingProcessingMs,
            double variabilityMs = double.NaN)
        {
            Time = time;
            EmotionStatus = emotionStatus;
            DominantEmotion = dominantEmotion;
            Probabilities = probabilities;
            GazeStatus = gazeStatus;
            GazeX = gazeX;
            GazeY = gazeY;
            EyesClosed = eyesClosed;
            BlinkCount = blinkCount;
            HeartRateStatus = heartRateStatus;
            Bpm = bpm;
            EmotionsProcessingMs = emotionsProcessingMs;
            EyeTrackingProcessingMs = eyeTrackingProcessingMs;
            VariabilityMs = variabilityMs;
        }

        public double Time { get; }

        public string EmotionStatus { get; }

        public string DominantEmotion { get; }

        public IReadOnlyDictionary<string, float> Probabilities { get; }

        public string GazeStatus { get; }

        public float GazeX { get; }

        public float GazeY { get; }

        public bool EyesClosed { get; }

        public uint BlinkCount { get; }

        public string HeartRateStatus { get; }

        public uint Bpm { get; }

        public double EmotionsProcessingMs { get; }

        public double EyeTrackingProcessingMs { get; }

        public double VariabilityMs { get; }
    }
}
