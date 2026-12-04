using System;
using System.Collections.Generic;
using GameHub.EscapeRoom;

namespace GameHub.Speech
{
    public sealed class VoicePhrase
    {
        public VoicePhrase(string commandId, string text)
        {
            CommandId = commandId ?? throw new ArgumentNullException(nameof(commandId));
            Text = SpeechNormalizer.Normalize(text);
            Words = VoiceWords.Significant(text);
            if (Words.Count == 0)
                throw new ArgumentException($"The phrase \"{text}\" has no significant word.", nameof(text));
        }

        public string CommandId { get; }

        public string Text { get; }

        public IReadOnlyList<string> Words { get; }
    }
}
