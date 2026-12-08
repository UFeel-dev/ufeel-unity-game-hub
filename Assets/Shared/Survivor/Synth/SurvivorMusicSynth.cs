using System;
using System.Collections.Generic;
using static GameHub.Common.Synth.ProceduralAudio;

namespace GameHub.Survivor
{
    public static class SurvivorMusicSynth
    {
        public const int Bars = 16;

        private const int BeatsPerBar = 4;
        private const int StepsPerBeat = 4;
        private const int BarSteps = BeatsPerBar * StepsPerBeat;
        private const int BarsPerChord = 2;
        private const float BasePeak = 0.5f;
        private const float LayerPeak = 0.45f;

        public static IReadOnlyList<SurvivorSong> Songs { get; } = new SurvivorSong[]
        {
            new(
                "Survivor",
                132f,
                new[] { new[] { 146.83f, 174.61f, 220f }, new[] { 116.54f, 146.83f, 174.61f }, new[] { 174.61f, 220f, 261.63f }, new[] { 130.81f, 164.81f, 196f } },
                new[] { 73.42f, 58.27f, 87.31f, 65.41f },
                new[] { 0, 1, 2, 1, 0, 2, 1, 2 },
                new[] { 0, 0, 12, 0, 0, 3, 0, 7, 0, 0, 12, 0, 10, 7, 3, 0 },
                SurvivorDrumStyle.Rock,
                600),
            new(
                "Ember",
                144f,
                new[] { new[] { 164.81f, 196f, 246.94f }, new[] { 174.61f, 220f, 261.63f }, new[] { 196f, 246.94f, 293.66f }, new[] { 174.61f, 220f, 261.63f } },
                new[] { 82.41f, 87.31f, 98f, 87.31f },
                new[] { 0, 1, 2, 0, 1, 2, 0, 2 },
                new[] { 0, 0, 1, 0, 0, 7, 0, 1, 0, 0, 12, 0, 10, 7, 1, 0 },
                SurvivorDrumStyle.Driving,
                700,
                PluckDecay: 18f),
            new(
                "Crypt",
                112f,
                new[] { new[] { 164.81f, 220f, 261.63f }, new[] { 174.61f, 220f, 261.63f }, new[] { 174.61f, 220f, 293.66f }, new[] { 164.81f, 207.65f, 246.94f } },
                new[] { 110f, 87.31f, 73.42f, 82.41f },
                new[] { 0, 2, 1, 2, 0, 1, 2, 1 },
                new[] { 0, 0, 0, 1, 0, 0, 3, 0, 0, 0, 0, 1, 0, 6, 3, 0 },
                SurvivorDrumStyle.HalfTime,
                800,
                PluckDecay: 6f,
                ShakerEvery: 4),
            new(
                "Rift",
                150f,
                new[] { new[] { 138.59f, 164.81f, 207.65f }, new[] { 138.59f, 164.81f, 220f }, new[] { 164.81f, 207.65f, 246.94f }, new[] { 155.56f, 185f, 246.94f } },
                new[] { 69.3f, 55f, 82.41f, 61.74f },
                new[] { 0, 1, 2, 1, 2, 1, 0, 1 },
                new[] { 0, 12, 0, 7, 0, 12, 0, 10, 0, 12, 0, 7, 3, 5, 7, 10 },
                SurvivorDrumStyle.Club,
                900,
                PluckDecay: 12f,
                ShakerEvery: 2),
        };

        public static IReadOnlyList<(string Name, Func<float[]> Synthesize)> Stems { get; } = BuildStems();

        public static float[] Base(SurvivorSong song)
        {
            float[] samples = new float[Length(song)];
            Random random = new(song.Seed + 1);
            float step = StepSeconds(song);
            for (int bar = 0; bar < Bars; bar += BarsPerChord)
            {
                int chord = (bar / BarsPerChord) % song.Chords.Count;
                float start = bar * BarSteps * step;
                float duration = BarsPerChord * BarSteps * step;
                foreach (float note in song.Chords[chord])
                    AddPadNote(samples, start, duration, note);

                AddBass(samples, start, duration, song.Roots[chord], 0.5f, 250f);
            }

            for (int i = 0; i < TotalSteps; i += song.ShakerEvery)
                AddShaker(samples, i * step, random, i % 2 == 0 ? 0.05f : 0.09f);

            return Normalize(samples, BasePeak);
        }

        public static float[] Pulse(SurvivorSong song)
        {
            float[] samples = new float[Length(song)];
            Random random = new(song.Seed + 11);
            float stepSeconds = StepSeconds(song);
            int arpeggioEvery = song.Drums == SurvivorDrumStyle.HalfTime ? 2 : 1;
            for (int step = 0; step < TotalSteps; step++)
            {
                float time = step * stepSeconds;
                int inBar = step % BarSteps;
                int chord = (step / (BarsPerChord * BarSteps)) % song.Chords.Count;
                bool secondHalf = step >= TotalSteps / 2;
                AddDrums(samples, song.Drums, inBar, time, random);

                if (step % arpeggioEvery == 0)
                {
                    float arpNote = song.Chords[chord][song.Arpeggio[(step / arpeggioEvery) % song.Arpeggio.Count]] * song.ArpeggioOctave * (secondHalf ? 2f : 1f);
                    AddPluck(samples, time, arpNote, 0.22f, song.PluckDecay);
                }

                if (step % 2 == 0)
                {
                    float bass = song.Roots[chord] * (step % 4 == 2 ? 2f : 1f);
                    AddBass(samples, time, stepSeconds * 1.8f, bass, 0.45f, 700f);
                }
            }

            return Normalize(samples, LayerPeak);
        }

        public static float[] Boss(SurvivorSong song)
        {
            float[] samples = new float[Length(song)];
            Random random = new(song.Seed + 21);
            float stepSeconds = StepSeconds(song);
            for (int step = 0; step < TotalSteps; step++)
            {
                float time = step * stepSeconds;
                int chord = (step / (BarsPerChord * BarSteps)) % song.Chords.Count;
                float note = song.Roots[chord] * MathF.Pow(2f, song.Ostinato[step % song.Ostinato.Count] / 12f);
                AddGrit(samples, time, stepSeconds * 0.9f, note);

                int bar = step / BarSteps;
                int inBar = step % BarSteps;
                if (inBar == 0 && bar % BarsPerChord == 0)
                    AddStab(samples, time, song.Chords[chord]);

                if (bar % 4 == 3 && inBar >= 8 && inBar % 2 == 0)
                    AddTom(samples, time, 140f - (inBar * 4f));

                if (bar % 4 == 3 && inBar == 0)
                    AddSwell(samples, time, BarSteps * stepSeconds, random);
            }

            return Normalize(samples, LayerPeak);
        }

        private static int TotalSteps => Bars * BarSteps;

        private static float StepSeconds(SurvivorSong song) => 60f / song.Tempo / StepsPerBeat;

        private static int Length(SurvivorSong song) => Count(TotalSteps * StepSeconds(song));

        private static (string Name, Func<float[]> Synthesize)[] BuildStems()
        {
            List<(string, Func<float[]>)> stems = new();
            foreach (SurvivorSong song in Songs)
            {
                stems.Add(($"{song.Name}Base", () => Base(song)));
                stems.Add(($"{song.Name}Pulse", () => Pulse(song)));
                stems.Add(($"{song.Name}Boss", () => Boss(song)));
            }

            return stems.ToArray();
        }

        private static void AddDrums(float[] samples, SurvivorDrumStyle style, int inBar, float time, Random random)
        {
            switch (style)
            {
                case SurvivorDrumStyle.Rock:
                    if (inBar % StepsPerBeat == 0)
                        AddKick(samples, time);

                    if (inBar is 4 or 12)
                        AddSnare(samples, time, random);

                    if (inBar % StepsPerBeat == 2)
                        AddHat(samples, time, random, 0.35f, 30f);

                    break;
                case SurvivorDrumStyle.Driving:
                    if (inBar % StepsPerBeat == 0 || inBar is 7 or 14)
                        AddKick(samples, time);

                    if (inBar is 4 or 12)
                        AddSnare(samples, time, random);

                    AddHat(samples, time, random, inBar % 2 == 0 ? 0.3f : 0.16f, 40f);
                    break;
                case SurvivorDrumStyle.HalfTime:
                    if (inBar is 0 or 10)
                        AddKick(samples, time);

                    if (inBar == 8)
                        AddSnare(samples, time, random);

                    if (inBar % 2 == 0)
                        AddHat(samples, time, random, 0.22f, 22f);

                    break;
                default:
                    if (inBar % StepsPerBeat == 0)
                        AddKick(samples, time);

                    if (inBar is 4 or 12)
                        AddSnare(samples, time, random);

                    AddHat(samples, time, random, inBar % StepsPerBeat == 2 ? 0.32f : 0.1f, inBar % StepsPerBeat == 2 ? 12f : 60f);
                    break;
            }
        }

        private static void Add(float[] samples, float start, float seconds, Func<float, float> voice)
        {
            int first = Count(start);
            int count = Count(seconds);
            for (int i = 0; i < count; i++)
                samples[(first + i) % samples.Length] += voice((float)i / Rate);
        }

        private static float Release(float t, float duration, float fade)
        {
            return Clamp01((duration - t) / fade);
        }

        private static void AddPadNote(float[] samples, float start, float duration, float note)
        {
            float[] detune = { 0.996f, 1f, 1.004f };
            float[] phases = new float[detune.Length];
            float state = 0f;
            Add(samples, start, duration + 0.6f, t =>
            {
                float sum = 0f;
                for (int i = 0; i < detune.Length; i++)
                {
                    phases[i] += note * detune[i] / Rate;
                    phases[i] -= MathF.Floor(phases[i]);
                    sum += (2f * phases[i]) - 1f;
                }

                state += 0.04f * (sum - state);
                float envelope = Clamp01(t / 0.6f) * Clamp01((duration + 0.6f - t) / 0.6f);
                return state * envelope * 0.12f;
            });
        }

        private static void AddBass(float[] samples, float start, float duration, float note, float level, float cutoff)
        {
            float phase = 0f;
            float state = 0f;
            float coefficient = 1f - MathF.Exp(-2f * MathF.PI * cutoff / Rate);
            Add(samples, start, duration, t =>
            {
                phase += note / Rate;
                phase -= MathF.Floor(phase);
                float saw = (2f * phase) - 1f;
                state += coefficient * (saw - state);
                return (state + (Sine(note, t) * 0.6f)) * Clamp01(t / 0.005f) * Release(t, duration, 0.02f) * level;
            });
        }

        private static void AddKick(float[] samples, float start)
        {
            float phase = 0f;
            Add(samples, start, 0.3f, t =>
            {
                phase += (45f + (110f * MathF.Exp(-t * 35f))) / Rate;
                return MathF.Sin(2f * MathF.PI * phase) * MathF.Exp(-t * 11f) * Clamp01(t * 1500f);
            });
        }

        private static void AddSnare(float[] samples, float start, Random random)
        {
            SweepFilter filter = new();
            Add(samples, start, 0.2f, t =>
                ((filter.Next(Noise(random), 2200f) * 1.2f) + (Sine(196f, t) * 0.4f)) * MathF.Exp(-t * 20f) * 0.6f);
        }

        private static void AddHat(float[] samples, float start, Random random, float level, float decay)
        {
            float last = 0f;
            Add(samples, start, 0.12f, t =>
            {
                float noise = Noise(random);
                float high = noise - last;
                last = noise;
                return high * MathF.Exp(-t * decay) * level;
            });
        }

        private static void AddShaker(float[] samples, float start, Random random, float level)
        {
            AddHat(samples, start, random, level, 70f);
        }

        private static void AddPluck(float[] samples, float start, float note, float level, float decay)
        {
            float phase = 0f;
            float state = 0f;
            Add(samples, start, MathF.Max(0.25f, 3f / decay), t =>
            {
                phase += note / Rate;
                phase -= MathF.Floor(phase);
                float square = phase < 0.5f ? 1f : -1f;
                float cutoff = 400f + (3500f * MathF.Exp(-t * 25f));
                state += (1f - MathF.Exp(-2f * MathF.PI * cutoff / Rate)) * (square - state);
                return state * MathF.Exp(-t * decay) * Clamp01(t * 2000f) * level;
            });
        }

        private static void AddGrit(float[] samples, float start, float duration, float note)
        {
            float phase = 0f;
            float state = 0f;
            Add(samples, start, duration, t =>
            {
                phase += note / Rate;
                phase -= MathF.Floor(phase);
                float saw = (2f * phase) - 1f;
                float cutoff = 300f + (1800f * MathF.Exp(-t * 18f));
                state += (1f - MathF.Exp(-2f * MathF.PI * cutoff / Rate)) * (saw - state);
                return MathF.Tanh(state * 3f) * Clamp01(t / 0.003f) * Release(t, duration, 0.015f) * 0.35f;
            });
        }

        private static void AddStab(float[] samples, float start, IReadOnlyList<float> chord)
        {
            float[] phases = new float[chord.Count * 2];
            float state = 0f;
            Add(samples, start, 0.9f, t =>
            {
                float sum = 0f;
                for (int i = 0; i < phases.Length; i++)
                {
                    float frequency = chord[i / 2] * 2f * (i % 2 == 0 ? 0.997f : 1.003f);
                    phases[i] += frequency / Rate;
                    phases[i] -= MathF.Floor(phases[i]);
                    sum += (2f * phases[i]) - 1f;
                }

                float cutoff = 500f + (3000f * MathF.Exp(-t * 6f));
                state += (1f - MathF.Exp(-2f * MathF.PI * cutoff / Rate)) * (sum - state);
                return state * MathF.Exp(-t * 3.5f) * Clamp01(t / 0.01f) * 0.12f;
            });
        }

        private static void AddTom(float[] samples, float start, float pitch)
        {
            float phase = 0f;
            Add(samples, start, 0.35f, t =>
            {
                phase += pitch * (1f + (0.6f * MathF.Exp(-t * 20f))) / Rate;
                return MathF.Sin(2f * MathF.PI * phase) * MathF.Exp(-t * 9f) * Clamp01(t * 1500f) * 0.7f;
            });
        }

        private static void AddSwell(float[] samples, float start, float duration, Random random)
        {
            SweepFilter filter = new();
            Add(samples, start, duration, t =>
            {
                float progress = t / duration;
                return filter.Next(Noise(random), 800f + (4000f * progress)) * progress * progress * Release(t, duration, 0.01f) * 0.5f;
            });
        }
    }
}
