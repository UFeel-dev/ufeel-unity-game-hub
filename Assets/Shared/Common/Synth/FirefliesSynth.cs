using System;
using static GameHub.Common.Synth.GameSynth;
using static GameHub.Common.Synth.ProceduralAudio;

namespace GameHub.Common.Synth
{
    public static class FirefliesSynth
    {
        private const float Tempo = 104f;
        private const int BarSteps = 6;
        private const int PartBars = 8;

        private static readonly float[] Detune = { 0.998f, 1.002f };

        private static readonly int[][] VerseChords =
        {
            new[] { 50, 57, 66, 69 },
            new[] { 47, 54, 62, 69 },
            new[] { 43, 59, 62, 66 },
            new[] { 45, 57, 61, 64 },
            new[] { 42, 57, 62, 69 },
            new[] { 40, 55, 62, 71 },
            new[] { 43, 59, 66, 69 },
            new[] { 45, 57, 61, 64 },
        };

        private static readonly int[][] BridgeChords =
        {
            new[] { 47, 54, 62, 66 },
            new[] { 42, 57, 61, 66 },
            new[] { 43, 55, 62, 71 },
            new[] { 50, 57, 62, 66 },
            new[] { 40, 55, 59, 67 },
            new[] { 47, 54, 62, 69 },
            new[] { 43, 58, 62, 64 },
            new[] { 45, 55, 61, 64 },
        };

        private static readonly (int Step, int Note)[][] Verse =
        {
            new[] { (0, 78), (4, 81) },
            new[] { (0, 86), (4, 83) },
            new[] { (0, 83), (3, 81), (4, 79) },
            new[] { (0, 76) },
            new[] { (0, 78), (2, 79), (4, 81) },
            new[] { (0, 83), (4, 79) },
            new[] { (0, 78), (4, 74) },
            new[] { (0, 76), (4, 73) },
        };

        private static readonly (int Step, int Note)[][] Bridge =
        {
            new[] { (0, 83), (2, 85), (4, 86) },
            new[] { (0, 85), (4, 81) },
            new[] { (0, 83), (2, 81), (4, 79) },
            new[] { (0, 81) },
            new[] { (0, 79), (2, 81), (4, 83) },
            new[] { (0, 78), (4, 83) },
            new[] { (0, 82), (4, 79) },
            new[] { (0, 81), (3, 79), (4, 76) },
        };

        private static readonly (int[][] Chords, (int Step, int Note)[][]? Melody, bool Twinkles)[] Song =
        {
            (VerseChords, null, false),
            (VerseChords, Verse, false),
            (BridgeChords, Bridge, false),
            (VerseChords, Verse, true),
        };

        public static float[] Music()
        {
            int step = (int)MathF.Round(Rate * 60f / Tempo / 2f);
            float[] samples = new float[step * BarSteps * PartBars * Song.Length];
            float[][] pad = new float[PartBars * Song.Length][];
            for (int bar = 0; bar < pad.Length; bar++)
            {
                (int[][] chords, (int Step, int Note)[][]? melody, bool twinkles) = Song[bar / PartBars];
                int start = bar * BarSteps * step;
                int[] chord = chords[bar % PartBars];
                pad[bar] = new[] { Frequency(chord[1]), Frequency(chord[2]), Frequency(chord[3]) };
                AddWaltz(samples, start, step, chord);
                if (melody != null)
                {
                    foreach ((int s, int note) in melody[bar % PartBars])
                        AddNote(samples, start + (s * step), 2f, 0.15f, t => MusicBox(Frequency(note), t));
                }

                if (twinkles || melody == null)
                    AddTwinkle(samples, start, step, chord, bar);
            }

            AddPad(samples, pad, Detune, 0.035f, 0.08f);
            AddCrickets(samples, 0.012f, 61);
            AddAir(samples, 0.02f, 67);
            return Normalize(samples, 0.55f);
        }

        private static float Frequency(int note) => 440f * MathF.Pow(2f, (note - 69) / 12f);

        private static void AddWaltz(float[] samples, int start, int step, int[] chord)
        {
            AddNote(samples, start, 1.6f, 0.16f, t => Bass(Frequency(chord[0]), t));
            for (int beat = 1; beat <= 2; beat++)
            {
                for (int i = 1; i < chord.Length; i++)
                {
                    float note = Frequency(chord[i]);
                    int strum = (i - 1) * Count(0.018f);
                    AddNote(samples, start + (beat * 2 * step) + strum, 1.2f, beat == 1 ? 0.05f : 0.04f, t => Pluck(note, t));
                }
            }
        }

        private static void AddTwinkle(float[] samples, int start, int step, int[] chord, int bar)
        {
            int s = bar % 2 == 0 ? 3 : 1;
            float note = Frequency(chord[1 + (bar % 3)] + 24);
            AddNote(samples, start + (s * step), 1.5f, 0.05f, t => MusicBox(note, t));
            AddNote(samples, start + ((s + 2) * step), 1.5f, 0.03f, t => MusicBox(note * 1.5f, t));
        }

        private static void AddCrickets(float[] samples, float level, int seed)
        {
            Random random = new(seed);
            float seconds = (float)samples.Length / Rate;
            for (float time = 0.4f; time < seconds; time += 0.9f + ((float)random.NextDouble() * 1.6f))
            {
                float pitch = 3900f + (400f * (float)random.NextDouble());
                float distance = 0.4f + (0.6f * (float)random.NextDouble());
                for (int chirp = 0; chirp < 4; chirp++)
                {
                    AddNote(samples, Count(time + (chirp * 0.055f)), 0.035f, level * distance, t => Sine(pitch, t) * MathF.Sin(MathF.PI * Clamp01(t / 0.035f)));
                }
            }
        }
    }
}
