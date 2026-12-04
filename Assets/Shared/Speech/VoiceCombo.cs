namespace GameHub.Speech
{
    public sealed class VoiceCombo
    {
        public VoiceCombo(string id, string first, string second)
        {
            Id = id;
            First = first;
            Second = second;
        }

        public string Id { get; }

        public string First { get; }

        public string Second { get; }

        public bool Joins(string one, string other)
        {
            return (one == First && other == Second) || (one == Second && other == First);
        }
    }
}
