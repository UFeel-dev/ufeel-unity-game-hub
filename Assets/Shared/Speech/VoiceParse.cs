using System;
using System.Collections.Generic;

namespace GameHub.Speech
{
    public enum VoiceRejection
    {
        None,
        NoWords,
        TooQuiet,
        TooManyExtraWords,
        LowConfidence,
        NoCommand,
    }

    public sealed class VoiceParse
    {
        public static readonly VoiceParse Empty = new(Array.Empty<VoiceHit>(), 0, VoiceRejection.NoWords);

        public VoiceParse(IReadOnlyList<VoiceHit> hits, int extraWords, VoiceRejection rejection)
        {
            Hits = hits;
            ExtraWords = extraWords;
            Rejection = rejection;
        }

        public IReadOnlyList<VoiceHit> Hits { get; }

        public int ExtraWords { get; }

        public VoiceRejection Rejection { get; }
    }
}
