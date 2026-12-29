using System.Collections.Generic;
using UFeel;

namespace GameHub.Speech
{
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

        public IReadOnlyList<string> Actions { get; }

        public bool Early { get; }
    }
}
