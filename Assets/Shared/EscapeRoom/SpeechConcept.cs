using System.Collections.Generic;

namespace GameHub.EscapeRoom
{
    public class SpeechConcept
    {
        public SpeechConcept(string name, string[] words, float fuzzyThreshold, float weight)
        {
            Name = name;
            Words = words;
            FuzzyThreshold = fuzzyThreshold;
            Weight = weight;
        }

        public string Name { get; }

        public IReadOnlyList<string> Words { get; }

        public float FuzzyThreshold { get; }

        public float Weight { get; }
    }
}
