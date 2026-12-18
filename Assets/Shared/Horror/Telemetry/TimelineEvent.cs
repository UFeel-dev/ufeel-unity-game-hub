namespace GameHub.Horror
{
    public readonly struct TimelineEvent
    {
        public TimelineEvent(float time, string label)
        {
            Time = time;
            Label = label;
        }

        public float Time { get; }

        public string Label { get; }
    }
}
