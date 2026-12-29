using System.Collections.Generic;

namespace GameHub.EscapeRoom
{
    public sealed class VoicePart
    {
        private const float DefaultThreshold = 0.72f;

        private VoicePart(string name, IReadOnlyList<string> phrases, float threshold, bool optional)
        {
            Name = name;
            Phrases = phrases;
            Threshold = threshold;
            Optional = optional;
        }

        public string Name { get; }

        public IReadOnlyList<string> Phrases { get; }

        public float Threshold { get; }

        public bool Optional { get; }

        public static VoicePart Of(string name, params string[] phrases) => new(name, phrases, DefaultThreshold, false);

        public static VoicePart Of(string name, float threshold, params string[] phrases) => new(name, phrases, threshold, false);

        public static VoicePart OptionalOf(string name, params string[] phrases) => new(name, phrases, DefaultThreshold, true);
    }
}
