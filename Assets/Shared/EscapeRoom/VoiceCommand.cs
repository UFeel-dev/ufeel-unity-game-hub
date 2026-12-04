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

        private readonly string id;
        private readonly VoicePart[] parts;

        public VoiceCommand(string id, params VoicePart[] parts)
        {
            this.id = id;
            this.parts = parts;
        }

        public string Id => id;

        /// <summary>Gets every phrase the command accepts, for a <see cref="VoiceVocabulary"/>.</summary>
        public IEnumerable<VoicePhrase> VoicePhrases()
        {
            return Phrases().Select(phrase => new VoicePhrase(id, phrase));
        }

        public SpeechCommand ToSpeechCommand()
        {
            return new SpeechCommand(
                id,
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

        /// <summary>Gets the main phrase and one alternative.</summary>
        public string Hint(string say, string or)
        {
            VoicePart[] required = parts.Where(part => !part.Optional).ToArray();
            VoicePart? varied = Array.Find(required, part => part.Phrases.Count > 1);
            string main = string.Join(" ", required.Select(part => part.Phrases[0]));
            if (varied == null)
                return $"{say}\n\"{main}\"";

            string alternative = string.Join(" ", required.Select(part => part.Phrases[part == varied ? 1 : 0]));
            return $"{say}\n\"{main}\"\n{or} \"{alternative}\"";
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
