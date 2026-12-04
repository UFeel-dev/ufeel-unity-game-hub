using System.Collections.Generic;
using System.Linq;
using GameHub.EscapeRoom;

namespace GameHub.Speech
{
    /// <summary>The phrases of every command, and the filler words that absorb other speech.</summary>
    public sealed class VoiceVocabulary
    {
        private const float ConfusableSimilarity = 0.7f;
        private const int RhymeLength = 2;

        private readonly HashSet<string> commandWords;

        public VoiceVocabulary(IEnumerable<VoicePhrase> phrases, IEnumerable<string>? fillers = null)
        {
            Phrases = phrases
                .GroupBy(phrase => string.Join(" ", phrase.Words))
                .Select(group => group.First())
                .OrderByDescending(phrase => phrase.Words.Count)
                .ToArray();
            commandWords = new HashSet<string>(Phrases.SelectMany(phrase => phrase.Words));
            Fillers = (fillers ?? Enumerable.Empty<string>())
                .Select(SpeechNormalizer.Normalize)
                .Where(filler => filler.Length > 0 && !IsConfusable(VoiceWords.Key(filler)))
                .Distinct()
                .ToArray();
        }

        /// <summary>Gets the phrases, longest first.</summary>
        public IReadOnlyList<VoicePhrase> Phrases { get; }

        /// <summary>Gets the fillers that sound like no command word.</summary>
        public IReadOnlyList<string> Fillers { get; }

        /// <summary>Gets the phrases and fillers for the speech vocabulary.</summary>
        public IReadOnlyList<string> GrammarPhrases()
        {
            return Phrases.Select(phrase => phrase.Text).Concat(Fillers).Distinct().ToArray();
        }

        public bool IsCommandWord(string key) => commandWords.Contains(key);

        private bool IsConfusable(string filler)
        {
            if (filler.Length == 0)
                return false;

            foreach (string word in commandWords)
            {
                if (word == filler ||
                    SpeechMatcher.Match(filler, word, 1f).Score >= ConfusableSimilarity ||
                    (filler.Length >= RhymeLength && filler.Length < word.Length && word.EndsWith(filler, System.StringComparison.Ordinal)))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
