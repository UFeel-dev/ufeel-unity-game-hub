using System;

namespace GameHub.Common.Synth
{
    public sealed record SynthSound(SynthGroup Group, string Name, Func<float[]> Synthesize);
}
