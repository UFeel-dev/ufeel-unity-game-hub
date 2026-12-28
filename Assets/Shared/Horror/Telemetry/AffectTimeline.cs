using System.Collections.Generic;

namespace GameHub.Horror
{
    public sealed class AffectTimeline
    {
        public const float SampleInterval = 1f;
        public const int Capacity = 3600;

        private readonly List<TimelinePoint> points = new();
        private readonly List<TimelineEvent> events = new();
        private float lastRecord = float.NegativeInfinity;

        public IReadOnlyList<TimelinePoint> Points => points;

        public IReadOnlyList<TimelineEvent> Events => events;

        public void Record(float time, float? bpm, in AffectState state)
        {
            if (time - lastRecord < SampleInterval || points.Count >= Capacity)
                return;

            lastRecord = time;
            points.Add(new TimelinePoint(time, bpm, state.Arousal, state.Valence, state.Mood));
        }

        public void Mark(float time, string label) => events.Add(new TimelineEvent(time, label));

        public TimelinePoint? PeakBpm()
        {
            TimelinePoint? peak = null;
            foreach (TimelinePoint point in points)
            {
                if (point.Bpm is float bpm && (peak?.Bpm is not float best || bpm > best))
                    peak = point;
            }

            return peak;
        }
    }
}
