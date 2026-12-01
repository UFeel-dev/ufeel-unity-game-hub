using System.Collections.Generic;

namespace GameHub.EscapeRoom
{
    public class SpeechCommand
    {
        public SpeechCommand(string id, SpeechConcept[] requiredConcepts)
        {
            Id = id;
            RequiredConcepts = requiredConcepts;
        }

        public string Id { get; }

        public IReadOnlyList<SpeechConcept> RequiredConcepts { get; }
    }
}
