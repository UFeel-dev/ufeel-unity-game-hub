using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Speech;

namespace GameHub.EscapeRoom
{
    /// <summary>A spoken command: the parts in speaking order, each with its alternatives.</summary>
    public sealed class VoiceCommand
    {
        private const string ElidedArticle = "l'";

        private readonly VoicePart[] parts;

        public VoiceCommand(string id, params VoicePart[] parts)
        {
            Id = id;
            this.parts = parts;
        }

        public string Id { get; }

        public IEnumerable<VoicePhrase> VoicePhrases()
        {
            return Phrases().Select(phrase => new VoicePhrase(Id, phrase));
        }

        public SpeechCommand ToSpeechCommand()
        {
            return new SpeechCommand(
                Id,
                parts.Where(part => !part.Optional)
                    .Select(part => new SpeechConcept(part.Name, Words(part), part.Threshold, 1f))
                    .ToArray());
        }

        /// <summary>Gets every phrase the command accepts, for the speech vocabulary.</summary>
        public IEnumerable<string> Phrases()
        {
            IEnumerable<string> phrases = new[] { string.Empty };
            foreach (VoicePart part in parts)
            {
                IEnumerable<string> choices = part.Optional ? part.Phrases.Prepend(string.Empty) : part.Phrases;
                phrases = phrases.SelectMany(start => choices.Select(choice => Join(start, choice))).ToList();
            }

            return phrases;
        }

        public IReadOnlyList<string> PromptParts()
        {
            return parts.Where(part => !part.Optional).Select(part => part.Phrases[0]).ToArray();
        }

        public string? Alternative()
        {
            VoicePart[] required = parts.Where(part => !part.Optional).ToArray();
            VoicePart? varied = Array.Find(required, part => part.Phrases.Count > 1);
            return varied == null ? null : string.Join(" ", required.Select(part => part.Phrases[part == varied ? 1 : 0]));
        }

        public bool[] Heard(string transcript)
        {
            string[] spoken = SpeechNormalizer.Tokenize(transcript);
            return parts.Where(part => !part.Optional).Select(part => part.Phrases.Any(phrase => Contains(spoken, SpeechNormalizer.Tokenize(phrase)))).ToArray();
        }

        private static bool Contains(string[] spoken, string[] phrase)
        {
            if (phrase.Length == 0)
                return false;

            for (int start = 0; start + phrase.Length <= spoken.Length; start++)
            {
                int matched = 0;
                while (matched < phrase.Length && spoken[start + matched] == phrase[matched])
                    matched++;

                if (matched == phrase.Length)
                    return true;
            }

            return false;
        }

        private static string Join(string start, string next)
        {
            if (start.Length == 0)
                return next;

            return next.Length == 0 ? start : $"{start} {next}";
        }

        private static string[] Words(VoicePart part)
        {
            return part.Phrases
                .Select(phrase => phrase.Split(' ')[^1])
                .SelectMany(word => word.StartsWith(ElidedArticle, StringComparison.Ordinal) ? new[] { word, word[ElidedArticle.Length..] } : new[] { word })
                .Distinct()
                .ToArray();
        }
    }
}
