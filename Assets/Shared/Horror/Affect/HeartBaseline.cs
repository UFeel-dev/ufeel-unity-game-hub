using System.Collections.Generic;

namespace GameHub.Horror
{
    public sealed class HeartBaseline
    {
        public const float DefaultRestingBpm = 70f;
        public const float SampleInterval = 1f;
        public const int MinSamples = 10;

        private readonly List<float> samples = new();
        private float sinceSample = SampleInterval;

        public float RestingBpm { get; private set; } = DefaultRestingBpm;

        public bool IsCapturing { get; private set; }

        public bool IsCaptured { get; private set; }

        public int SampleCount => samples.Count;

        public void BeginCapture()
        {
            samples.Clear();
            sinceSample = SampleInterval;
            IsCapturing = true;
        }

        public void Observe(float? bpm, float deltaTime)
        {
            if (!IsCapturing || bpm is not float value || value <= 0f)
                return;

            sinceSample += deltaTime;
            if (sinceSample < SampleInterval)
                return;

            sinceSample = 0f;
            samples.Add(value);
            if (samples.Count >= MinSamples)
                RestingBpm = SettledMedian();
        }

        public bool FinishCapture()
        {
            IsCapturing = false;
            if (samples.Count < MinSamples)
                return false;

            RestingBpm = SettledMedian();
            IsCaptured = true;
            return true;
        }

        private float SettledMedian()
        {
            List<float> settled = samples.GetRange(samples.Count / 2, samples.Count - (samples.Count / 2));
            settled.Sort();
            int middle = settled.Count / 2;
            return settled.Count % 2 == 1 ? settled[middle] : (settled[middle - 1] + settled[middle]) / 2f;
        }
    }
}
