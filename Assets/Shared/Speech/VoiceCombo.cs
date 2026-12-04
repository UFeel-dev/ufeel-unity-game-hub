namespace GameHub.Speech
{
    /// <summary>
    /// Two commands said together. In one utterance their order is free. Across utterances the first one is
    /// held for a short time, waiting for the second.
    /// </summary>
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
