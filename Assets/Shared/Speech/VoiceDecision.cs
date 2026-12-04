using System.Collections.Generic;
using UFeel;

namespace GameHub.Speech
{
    /// <summary>What a listener did with one utterance, for debugging.</summary>
    public sealed class VoiceDecision
    {
        public VoiceDecision(SpeechUtterance utterance, VoiceParse parse, IReadOnlyList<string> actions, bool early)
        {
            Utterance = utterance;
            Parse = parse;
            Actions = actions;
            Early = early;
        }

        public SpeechUtterance Utterance { get; }

        public VoiceParse Parse { get; }

        /// <summary>Gets the actions decided, including a held command it released.</summary>
        public IReadOnlyList<string> Actions { get; }

        /// <summary>Gets whether stable partials decided before the final.</summary>
        public bool Early { get; }
    }
}
