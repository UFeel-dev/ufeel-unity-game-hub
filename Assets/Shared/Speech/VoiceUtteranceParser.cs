using System.Collections.Generic;
using UFeel;

namespace GameHub.Speech
{
    /// <summary>Finds the commands of one utterance.</summary>
    public sealed class VoiceUtteranceParser
    {
        private readonly List<Token> tokens = new();

        public VoiceUtteranceParser(VoiceVocabulary vocabulary, VoiceMatchSettings settings)
        {
            Vocabulary = vocabulary;
            Settings = settings;
        }

        public VoiceVocabulary Vocabulary { get; }

        public VoiceMatchSettings Settings { get; }

        public VoiceParse Parse(SpeechUtterance utterance)
        {
            Tokenize(utterance);
            if (tokens.Count == 0)
                return VoiceParse.Empty;

            if (Settings.MinPeakLevel > 0f && utterance.PeakLevel < Settings.MinPeakLevel)
                return new VoiceParse(System.Array.Empty<VoiceHit>(), 0, VoiceRejection.TooQuiet);

            List<VoiceHit> hits = new();
            int extraWords = 0;
            bool lowConfidence = false;
            for (int index = 0; index < tokens.Count;)
            {
                VoiceHit? hit = Match(index, out int doubtfulLength);
                if (hit != null)
                {
                    hits.Add(hit);
                    index += hit.Phrase.Words.Count;
                }
                else if (doubtfulLength > 0)
                {
                    lowConfidence = true;
                    index += doubtfulLength;
                }
                else
                {
                    extraWords++;
                    index++;
                }
            }

            if (extraWords > Settings.MaxExtraWords)
                return new VoiceParse(System.Array.Empty<VoiceHit>(), extraWords, VoiceRejection.TooManyExtraWords);

            if (hits.Count == 0)
                return new VoiceParse(hits, extraWords, lowConfidence ? VoiceRejection.LowConfidence : VoiceRejection.NoCommand);

            return new VoiceParse(hits, extraWords, VoiceRejection.None);
        }

        private VoiceHit? Match(int start, out int doubtfulLength)
        {
            doubtfulLength = 0;
            foreach (VoicePhrase phrase in Vocabulary.Phrases)
            {
                int count = phrase.Words.Count;
                if (start + count > tokens.Count)
                    continue;

                float total = 0f;
                bool matched = true;
                bool confident = true;
                for (int offset = 0; offset < count && matched; offset++)
                {
                    Token token = tokens[start + offset];
                    matched = token.Key == phrase.Words[offset];
                    confident &= token.Confidence >= Settings.MinWordConfidence;
                    total += token.Confidence;
                }

                if (!matched)
                    continue;

                float mean = total / count;
                if (!confident || mean < Settings.MinMeanConfidence)
                {
                    doubtfulLength = System.Math.Max(doubtfulLength, count);
                    continue;
                }

                return new VoiceHit(phrase, mean, tokens[start].Start, tokens[start + count - 1].End);
            }

            return null;
        }

        private void Tokenize(SpeechUtterance utterance)
        {
            tokens.Clear();
            if (utterance.Words.Count == 0)
            {
                foreach (string word in VoiceWords.Significant(utterance.Text))
                    tokens.Add(new Token(word, 1f, 0f, 0f));

                return;
            }

            foreach (SpeechWord word in utterance.Words)
            {
                string key = word.IsUnknown ? SpeechWord.UnknownText : VoiceWords.Key(word.Text);
                if (key.Length > 0)
                    tokens.Add(new Token(key, word.Confidence, word.StartSeconds, word.EndSeconds));
            }
        }

        private readonly struct Token
        {
            public Token(string key, float confidence, float start, float end)
            {
                Key = key;
                Confidence = confidence;
                Start = start;
                End = end;
            }

            public string Key { get; }

            public float Confidence { get; }

            public float Start { get; }

            public float End { get; }
        }
    }
}
