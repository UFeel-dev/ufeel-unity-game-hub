namespace GameHub.Horror
{
    public sealed class HorrorReport
    {
        private HorrorReport()
        {
        }

        public float Duration { get; private set; }

        public float? PeakBpm { get; private set; }

        public float FearShare { get; private set; }

        public ScareKind? StrongestScare { get; private set; }

        public int TimesCaught { get; private set; }

        public int TimesStartled { get; private set; }

        public static HorrorReport From(HorrorSession session)
        {
            AffectTimeline timeline = session.Timeline;
            HorrorReport report = new()
            {
                Duration = session.Time,
                PeakBpm = timeline.PeakBpm()?.Bpm,
                TimesCaught = session.TimesCaught,
                TimesStartled = session.TimesStartled,
            };

            int afraid = 0;
            foreach (TimelinePoint point in timeline.Points)
            {
                if (point.Mood is AffectMood.Afraid or AffectMood.Panicked)
                    afraid++;
            }

            report.FearShare = timeline.Points.Count == 0 ? 0f : (float)afraid / timeline.Points.Count;

            ScareSelector scares = session.Scares;
            float best = 0f;
            foreach (ScareKind kind in scares.Kinds)
            {
                if (scares.Uses(kind) > 0 && scares.Effect(kind) > best)
                {
                    best = scares.Effect(kind);
                    report.StrongestScare = kind;
                }
            }

            return report;
        }
    }
}
