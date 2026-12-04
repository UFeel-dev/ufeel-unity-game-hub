using System;
using System.Collections.Generic;
using GameHub.EscapeRoom;

namespace GameHub.Speech
{
    /// <summary>A phrase that triggers a command. Every significant word is required, in order.</summary>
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

        /// <summary>Gets the phrase for the speech vocabulary.</summary>
        public string Text { get; }

        public IReadOnlyList<string> Words { get; }
    }
}
