using System;
using static GameHub.Common.Synth.GameSynth;
using static GameHub.Common.Synth.ProceduralAudio;

namespace GameHub.Common.Synth
{
    public static class SemaphoreSynth
    {
        private const float Tempo = 116f;
        private const int BarSteps = 8;
        private const int PartBars = 8;

        private static readonly int[][] VerseChords =
        {
            new[] { 38, 57, 62, 65 },
            new[] { 36, 55, 60, 64 },
            new[] { 38, 57, 62, 65 },
            new[] { 45, 57, 60, 64 },
            new[] { 38, 57, 62, 65 },
            new[] { 43, 59, 62, 67 },
            new[] { 36, 55, 60, 64 },
            new[] { 38, 57, 62, 65 },
        };

        private static readonly int[][] ChorusChords =
        {
            new[] { 41, 57, 60, 65 },
            new[] { 36, 55, 60, 64 },
            new[] { 43, 55, 59, 62 },
            new[] { 38, 57, 62, 65 },
            new[] { 41, 57, 60, 65 },
            new[] { 36, 55, 60, 64 },
            new[] { 45, 57, 60, 64 },
            new[] { 38, 57, 62, 65 },
        };

        private static readonly (int Step, int Note, int Steps)[][] Verse =
        {
            new[] { (0, 69, 2), (2, 74, 2), (4, 74, 1), (5, 76, 1), (6, 77, 2) },
            new[] { (0, 76, 2), (2, 72, 2), (4, 67, 3), (7, 69, 1) },
            new[] { (0, 74, 2), (2, 74, 1), (3, 76, 1), (4, 74, 2), (6, 69, 2) },
            new[] { (0, 72, 3), (3, 71, 1), (4, 69, 4) },
            new[] { (0, 69, 1), (1, 69, 1), (2, 74, 2), (4, 77, 2), (6, 76, 1), (7, 74, 1) },
            new[] { (0, 71, 2), (2, 74, 2), (4, 79, 3), (7, 77, 1) },
            new[] { (0, 76, 2), (2, 74, 1), (3, 72, 1), (4, 71, 2), (6, 72, 2) },
            new[] { (0, 74, 6) },
        };

        private static readonly (int Step, int Note, int Steps)[][] Chorus =
        {
            new[] { (0, 77, 3), (3, 77, 1), (4, 76, 2), (6, 74, 2) },
            new[] { (0, 76, 3), (3, 74, 1), (4, 72, 4) },
            new[] { (0, 74, 3), (3, 74, 1), (4, 71, 2), (6, 67, 2) },
            new[] { (0, 69, 6), (6, 69, 1), (7, 72, 1) },
            new[] { (0, 77, 2), (2, 79, 1), (3, 77, 1), (4, 76, 2), (6, 72, 2) },
            new[] { (0, 76, 2), (2, 77, 1), (3, 76, 1), (4, 74, 2), (6, 72, 2) },
            new[] { (0, 69, 2), (2, 72, 2), (4, 76, 2), (6, 72, 2) },
            new[] { (0, 74, 6) },
        };

        private static readonly (int[][] Chords, (int Step, int Note, int Steps)[][]? Melody, bool Doubled)[] Song =
        {
            (VerseChords, null, false),
            (VerseChords, Verse, false),
            (ChorusChords, Chorus, true),
            (VerseChords, Verse, true),
        };

        public static float[] Music()
        {
            int step = (int)MathF.Round(Rate * 60f / Tempo / 2f);
            float[] samples = new float[step * BarSteps * PartBars * Song.Length];
            for (int bar = 0; bar < PartBars * Song.Length; bar++)
            {
                (int[][] chords, (int Step, int Note, int Steps)[][]? melody, bool doubled) = Song[bar / PartBars];
                int start = bar * BarSteps * step;
                AddRhythm(samples, start, step, chords[bar % PartBars], bar);
                if (melody == null)
                    continue;

                foreach ((int s, int note, int steps) in melody[bar % PartBars])
                {
                    AddReed(samples, start + (s * step), steps * step, note, 0.13f);
                    if (doubled)
                        AddReed(samples, start + (s * step), steps * step, note - 12, 0.07f);
                }
            }

            AddBuoy(samples, 0.05f, 9.3f);
            AddSea(samples, 0.05f, 71);
            return Normalize(samples, 0.76f);
        }

        private static float Frequency(int note) => 440f * MathF.Pow(2f, (note - 69) / 12f);

        private static void AddRhythm(float[] samples, int start, int step, int[] chord, int bar)
        {
            float root = Frequency(chord[0]);
            AddNote(samples, start, 0.9f, 0.2f, t => Bass(root, t));
            AddNote(samples, start + (4 * step), 0.7f, 0.15f, t => Bass(root * 1.5f, t));
            for (int s = 0; s < BarSteps; s += 4)
                AddNote(samples, start + (s * step), 0.25f, 0.34f, Stomp);

            Random random = new(300 + bar);
            for (int s = 2; s < BarSteps; s += 4)
            {
                AddNote(samples, start + (s * step), 0.12f, 0.09f, t => Noise(random) * MathF.Exp(-t * 45f));
                for (int i = 1; i < chord.Length; i++)
                    AddReed(samples, start + (s * step), step, chord[i], 0.035f);
            }
        }

        private static void AddReed(float[] samples, int start, int length, int note, float level)
        {
            const float Attack = 0.03f;
            const float Release = 0.06f;
            float frequency = Frequency(note);
            float seconds = (float)length / Rate;
            AddNote(samples, start, seconds, level, t =>
            {
                float envelope = Clamp01(t / Attack) * Clamp01((seconds - t) / Release) * (0.8f + (0.2f * MathF.Exp(-t * 6f)));
                return envelope * 0.5f * (Reed(frequency * 0.9985f, t) + Reed(frequency * 1.0025f, t));
            });
        }

        private static float Reed(float frequency, float t)
        {
            return Sine(frequency, t) + (0.5f * Sine(frequency * 2f, t)) + (0.36f * Sine(frequency * 3f, t)) + (0.16f * Sine(frequency * 4f, t)) + (0.12f * Sine(frequency * 5f, t));
        }

        private static float Stomp(float t)
        {
            return MathF.Sin(2f * MathF.PI * ((58f * t) + (1.6f * (1f - MathF.Exp(-t * 30f))))) * MathF.Exp(-t * 16f);
        }

        private static void AddBuoy(float[] samples, float level, float spacing)
        {
            float seconds = (float)samples.Length / Rate;
            for (float time = 1.2f; time < seconds - spacing; time += spacing)
            {
                AddNote(samples, Count(time), 2.4f, level, t => Bell(587.33f, t, 2.2f));
                AddNote(samples, Count(time + 0.7f), 2.4f, level * 0.5f, t => Bell(587.33f, t, 2.2f));
            }
        }

        private static void AddSea(float[] samples, float level, int seed)
        {
            const float SwellSeconds = 7f;
            float[] wash = new float[samples.Length];
            AddAir(wash, level, seed);
            int swells = (int)MathF.Round(samples.Length / (SwellSeconds * Rate));
            for (int i = 0; i < samples.Length; i++)
                samples[i] += wash[i] * (0.55f + (0.45f * MathF.Sin(2f * MathF.PI * swells * i / samples.Length)));
        }
    }
}
