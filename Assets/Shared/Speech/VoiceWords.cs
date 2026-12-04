using System.Collections.Generic;
using GameHub.EscapeRoom;

namespace GameHub.Speech
{
    public static class VoiceWords
    {
        /// <summary>Gets the comparison form of a word: lowercase, without accents nor elided article, empty for an article.</summary>
        public static string Key(string word)
        {
            string normalized = SpeechNormalizer.NormalizeForComparison(word);
            int apostrophe = normalized.IndexOf('\'');
            if (apostrophe >= 0 && apostrophe <= 2)
                normalized = normalized.Substring(apostrophe + 1);

            return normalized.Length == 0 || SpeechNormalizer.Tokenize(normalized).Length == 0 ? string.Empty : normalized;
        }

        public static IReadOnlyList<string> Significant(string text)
        {
            List<string> words = new();
            foreach (string word in SpeechNormalizer.Normalize(text).Split(' '))
            {
                string key = Key(word);
                if (key.Length > 0)
                    words.Add(key);
            }

            return words;
        }
    }
}
