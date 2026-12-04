using System;
using System.Collections.Generic;
using UFeel;

namespace GameHub.Speech
{
    /// <summary>Turns utterance events into actions. A final utterance, or stable partials when enabled, act once.</summary>
    public sealed class VoiceListener
    {
        private readonly VoiceUtteranceParser parser;
        private readonly List<string> decided = new();
        private long actedUtterance = -1;
        private long stableUtterance = -1;
        private string stableKey = string.Empty;
        private int stableCount;

        public VoiceListener(VoiceVocabulary vocabulary, VoiceMatchSettings settings)
        {
            parser = new VoiceUtteranceParser(vocabulary, settings);
            Combos = new VoiceSequenceResolver(settings.ComboGraceSeconds);
        }

        public event Action<VoiceDecision>? Decided;

        public VoiceVocabulary Vocabulary => parser.Vocabulary;

        public VoiceMatchSettings Settings => parser.Settings;

        public VoiceSequenceResolver Combos { get; }

        public void Process(SpeechUtterance utterance, float now, ICollection<string> actions)
        {
            if (utterance.Id == actedUtterance)
                return;

            Combos.GraceSeconds = Settings.ComboGraceSeconds;
            if (!utterance.IsFinal)
            {
                ProcessPartial(utterance, now, actions);
                return;
            }

            Decide(utterance, parser.Parse(utterance), now, actions, false);
        }

        public void Tick(float now, ICollection<string> actions) => Combos.Tick(now, actions);

        public void Reset()
        {
            Combos.Clear();
            actedUtterance = -1;
            stableUtterance = -1;
            stableKey = string.Empty;
            stableCount = 0;
        }

        private void ProcessPartial(SpeechUtterance utterance, float now, ICollection<string> actions)
        {
            if (Settings.StablePartials <= 0)
                return;

            VoiceParse parse = parser.Parse(utterance);
            string key = parse.Hits.Count == 0 ? string.Empty : string.Join("+", HitIds(parse.Hits));
            if (key.Length == 0)
            {
                stableCount = 0;
                return;
            }

            if (utterance.Id == stableUtterance && key == stableKey)
            {
                stableCount++;
            }
            else
            {
                stableUtterance = utterance.Id;
                stableKey = key;
                stableCount = 1;
            }

            if (stableCount >= Settings.StablePartials)
            {
                actedUtterance = utterance.Id;
                Decide(utterance, parse, now, actions, true);
            }
        }

        private void Decide(SpeechUtterance utterance, VoiceParse parse, float now, ICollection<string> actions, bool early)
        {
            decided.Clear();
            Combos.Submit(parse.Hits, now, decided);
            foreach (string action in decided)
                actions.Add(action);

            Decided?.Invoke(new VoiceDecision(utterance, parse, decided.ToArray(), early));
        }

        private static IEnumerable<string> HitIds(IReadOnlyList<VoiceHit> hits)
        {
            foreach (VoiceHit hit in hits)
                yield return hit.CommandId;
        }
    }
}
