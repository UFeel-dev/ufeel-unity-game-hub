using System.Collections.Generic;
using GameHub.Platform;
using UFeel;

namespace GameHub.Horror
{
    public sealed class LiveAffectSource : IAffectSource
    {
        private readonly IUFeel ufeel;

        public LiveAffectSource(IUFeel ufeel)
        {
            this.ufeel = ufeel;
        }

        public bool IsSimulated => false;

        public AffectSample Read(float deltaTime)
        {
            uint bpm = ufeel.HeartRate;
            EmotionResult emotions = ufeel.Emotions;
            FaceReading? face = emotions.FacePresent && emotions.Status != EmotionStatus.Calibrating ? Face(emotions.Probabilities) : null;
            return new AffectSample(
                bpm == 0 ? null : bpm,
                ufeel.HeartRateStress,
                face,
                ufeel.CameraBrightness,
                ufeel.EyeTracking.AreEyesClosed);
        }

        private static FaceReading Face(IReadOnlyDictionary<string, float> probabilities)
        {
            return new FaceReading(
                Probability(probabilities, "happy"),
                Probability(probabilities, "surprised"),
                Probability(probabilities, "fearful"),
                Probability(probabilities, "sad"),
                Probability(probabilities, "disgusted"),
                Probability(probabilities, "angry"));
        }

        private static float Probability(IReadOnlyDictionary<string, float> probabilities, string label)
        {
            return probabilities.TryGetValue(label, out float value) ? value : 0f;
        }
    }
}
