using System;
using System.Collections.Generic;
using GameHub.Common.Synth;

namespace GameHub.Horror
{
    public static class HorrorSynth
    {
        public const float LoopSeconds = 16f;
        public const float LoopFade = 1f;
        public const float StemPeak = 0.6f;
        public const float SoundPeak = 0.85f;
        public const float BreathSeconds = 8f;
        public const float DreadSeconds = 8f;

        private const float TwoPi = 2f * MathF.PI;

        private static readonly float[] ScreamPitches = { 720f, 761f, 1090f };

        public static IReadOnlyList<(string Name, Func<float[]> Synthesize)> Stems { get; } = new (string, Func<float[]>)[]
        {
            ("Drone", Drone),
            ("Pulse", Pulse),
            ("Strings", Strings),
            ("Drums", Drums),
        };

        public static IReadOnlyList<(string Name, Func<float[]> Synthesize)> Sounds { get; } = new (string, Func<float[]>)[]
        {
            ("Knock", Knock),
            ("Creak", Creak),
            ("Sting", Sting),
            ("Fuse", Fuse),
            ("PowerOn", PowerOn),
            ("Growl", Growl),
            ("Step", Step),
            ("Caught", Caught),
            ("Whisper", Whisper),
            ("Scrape", Scrape),
            ("Slam", Slam),
            ("Wail", Wail),
        };

        public static IReadOnlyList<(string Name, Func<float[]> Synthesize)> Loops { get; } = new (string, Func<float[]>)[]
        {
            ("Breath", Breath),
            ("Dread", Dread),
        };

        public static float[] Drone()
        {
            return Stem(1, 0.12f, t =>
            {
                float swell = 0.6f + (0.4f * MathF.Sin(TwoPi * t / 8f));
                float body = ProceduralAudio.Sine(55f, t) + (0.7f * ProceduralAudio.Sine(58.3f, t)) + (0.35f * ProceduralAudio.Sine(82.4f, t)) + (0.2f * ProceduralAudio.Sine(110.5f, t));
                return body * swell;
            });
        }

        public static float[] Pulse()
        {
            return Stem(2, 0f, t =>
            {
                float beat = t % 1f;
                float tick = t % 2f;
                return Thud(beat, 45f, 9f) + (0.25f * ProceduralAudio.Sine(1800f, tick) * MathF.Exp(-tick * 90f));
            });
        }

        public static float[] Strings()
        {
            float[] notes = { 220f, 233.08f, 329.63f, 349.23f };
            return Stem(3, 0.05f, t =>
            {
                float tremolo = 0.6f + (0.4f * MathF.Sin(TwoPi * 6.5f * t));
                float swell = 0.55f + (0.45f * MathF.Sin((TwoPi * t / LoopSeconds) - 1f));
                float sum = 0f;
                for (int n = 0; n < notes.Length; n++)
                {
                    float vibrato = 1f + (0.004f * MathF.Sin((TwoPi * (5f + n) * t) + n));
                    for (int harmonic = 1; harmonic <= 4; harmonic++)
                        sum += ProceduralAudio.Sine(notes[n] * vibrato * harmonic, t) / harmonic;
                }

                return sum * tremolo * swell;
            });
        }

        public static float[] Drums()
        {
            const float Bar = 2.4f;
            float[] hits = { 0f, 0.9f, 1.2f, 1.8f };
            float[] gains = { 1f, 0.6f, 0.8f, 0.45f };
            Random random = new(4);
            return Stem(4, 0f, t =>
            {
                float local = t % Bar;
                float sum = 0f;
                for (int i = 0; i < hits.Length; i++)
                {
                    float since = local - hits[i];
                    if (since >= 0f)
                        sum += gains[i] * (Taiko(since) + (0.3f * ProceduralAudio.Noise(random) * MathF.Exp(-since * 40f)));
                }

                return sum;
            });
        }

        public static float[] Knock()
        {
            Random random = new(11);
            float[] starts = { 0f, 0.28f, 0.5f };
            return Sound(0.8f, 0.35f, t =>
            {
                float sum = 0f;
                foreach (float start in starts)
                {
                    float since = t - start;
                    if (since >= 0f)
                        sum += MathF.Exp(-since * 45f) * ((0.7f * ProceduralAudio.Sine(180f, since)) + (0.5f * ProceduralAudio.Noise(random)));
                }

                return sum;
            });
        }

        public static float[] Creak()
        {
            float phase = 0f;
            return Sound(1.6f, 0.2f, t =>
            {
                float envelope = MathF.Sin(MathF.PI * Math.Min(1f, t / 1.6f));
                float grain = MathF.Pow(0.5f + (0.5f * MathF.Sin(TwoPi * 18f * t)), 3f);
                phase += (140f + (60f * MathF.Sin(TwoPi * 1.3f * t))) / ProceduralAudio.Rate;
                float saw = 0f;
                for (int harmonic = 1; harmonic <= 6; harmonic++)
                    saw += MathF.Sin(TwoPi * phase * harmonic) / harmonic;
                return saw * grain * envelope;
            });
        }

        public static float[] Sting()
        {
            Random random = new(12);
            float[] notes = { 220f, 233.08f, 311.13f, 466.16f };
            return Sound(2.5f, 0.6f, t =>
            {
                float cluster = 0f;
                foreach (float note in notes)
                {
                    for (int harmonic = 1; harmonic <= 3; harmonic++)
                        cluster += ProceduralAudio.Sine(note * harmonic, t) / harmonic;
                }

                float attack = Math.Min(1f, t * 200f);
                return (cluster * attack * MathF.Exp(-t * 1.5f) * 0.4f) + (ProceduralAudio.Noise(random) * MathF.Exp(-t * 14f)) + Thud(t, 50f, 2.5f);
            });
        }

        public static float[] Fuse()
        {
            Random random = new(13);
            return Sound(0.5f, 0.1f, t =>
            {
                float click = ProceduralAudio.Noise(random) * MathF.Exp(-t * 300f);
                float zap = MathF.Sin(TwoPi * ((800f * t) + (1200f * t * t))) * MathF.Exp(-t * 12f);
                return click + (0.5f * zap);
            });
        }

        public static float[] PowerOn()
        {
            return Sound(2f, 0f, t =>
            {
                float rise = Math.Min(1f, t / 1.2f);
                float hum = (ProceduralAudio.Sine(50f, t) + (0.5f * ProceduralAudio.Sine(100f, t)) + (0.2f * ProceduralAudio.Sine(150f, t))) * rise * 0.4f;
                return Thud(t, 60f, 7f) + hum;
            });
        }

        public static float[] Growl()
        {
            Random random = new(14);
            float rough = 0f;
            float phase = 0f;
            return Sound(2.5f, 0.3f, t =>
            {
                rough += 0.05f * (ProceduralAudio.Noise(random) - rough);
                float envelope = MathF.Sin(MathF.PI * Math.Min(1f, t / 2.5f));
                phase += (62f + (10f * rough) - (8f * t)) / ProceduralAudio.Rate;
                float voice = 0f;
                for (int harmonic = 1; harmonic <= 5; harmonic++)
                    voice += MathF.Sin(TwoPi * phase * harmonic) / harmonic;
                float flutter = 0.6f + (0.4f * ProceduralAudio.Sine(27f, t));
                return MathF.Tanh(3f * ((voice * flutter) + (2f * rough))) * envelope;
            });
        }

        public static float[] Step()
        {
            Random random = new(15);
            float body = 0f;
            return Sound(0.4f, 0.1f, t =>
            {
                body += 0.1f * (ProceduralAudio.Noise(random) - body);
                return Thud(t, 55f, 18f) + (2f * body * MathF.Exp(-t * 25f));
            });
        }

        public static float[] Caught()
        {
            Random random = new(16);
            return Sound(2.2f, 0.8f, t =>
            {
                float fall = Math.Min(1f, t / 2.2f);
                float wobble = 1f + (0.04f * MathF.Sin(TwoPi * 32f * t));
                float scream = 0f;
                foreach (float start in ScreamPitches)
                    scream += MathF.Sin(TwoPi * (start - (330f * fall)) * t * wobble);
                float envelope = Math.Min(1f, t * 40f) * MathF.Exp(-t * 1.3f);
                float raw = (scream * 0.6f) + (0.8f * ProceduralAudio.Noise(random));
                return (MathF.Tanh(2.5f * raw) * envelope) + Thud(t, 40f, 2.5f);
            });
        }

        public static float[] Whisper()
        {
            Random random = new(17);
            float slow = 0f;
            float fast = 0f;
            float hiss = 0f;
            return Sound(2.2f, 0f, t =>
            {
                float noise = ProceduralAudio.Noise(random);
                fast += 0.35f * (noise - fast);
                slow += 0.04f * (noise - slow);
                hiss = noise - (0.9f * hiss);
                float syllables = MathF.Pow(MathF.Max(0f, MathF.Sin((TwoPi * 4.3f * t) + (1.2f * MathF.Sin(TwoPi * 0.9f * t)))), 2f);
                float sibilant = MathF.Pow(MathF.Max(0f, MathF.Sin((TwoPi * 1.7f * t) + 2f)), 12f);
                float envelope = MathF.Sin(MathF.PI * Math.Min(1f, t / 2.2f));
                return (((fast - slow) * syllables * 1.6f) + (hiss * sibilant * 0.25f)) * envelope;
            });
        }

        public static float[] Scrape()
        {
            Random random = new(18);
            float bright = 0f;
            return Sound(2f, 0.1f, t =>
            {
                float noise = ProceduralAudio.Noise(random);
                bright = noise - (0.8f * bright);
                float sum = 0f;
                for (int claw = 0; claw < 3; claw++)
                {
                    float local = t - (claw * 0.06f);
                    if (local < 0f)
                        continue;

                    float rate = 26f + (claw * 7f) + (14f * local);
                    float grain = MathF.Pow(0.5f + (0.5f * MathF.Sin(TwoPi * rate * local)), 6f);
                    float squeal = 0.3f * ProceduralAudio.Sine(2100f + (claw * 340f) - (300f * local), local);
                    sum += grain * (bright + squeal);
                }

                float envelope = Math.Min(1f, t * 20f) * MathF.Max(0f, 1f - (t / 2f));
                return sum * envelope;
            });
        }

        public static float[] Slam()
        {
            Random random = new(19);
            return Sound(1.6f, 0.2f, t =>
            {
                float crack = ProceduralAudio.Noise(random) * MathF.Exp(-t * 35f);
                float rattle = (ProceduralAudio.Sine(183f, t) + (0.7f * ProceduralAudio.Sine(247f, t))) * MathF.Exp(-t * 9f) * (0.5f + (0.5f * MathF.Sin(TwoPi * 22f * t)));
                return (1.4f * Thud(t, 48f, 5f)) + crack + (0.4f * rattle);
            });
        }

        public static float[] Wail()
        {
            Random random = new(20);
            float[] echoes = { 0f, 0.23f, 0.41f, 0.67f };
            float[] gains = { 1f, 0.45f, 0.3f, 0.18f };
            return Sound(4f, 0.4f, t =>
            {
                float sum = 0f;
                for (int echo = 0; echo < echoes.Length; echo++)
                {
                    float local = t - echoes[echo];
                    if (local < 0f || local > 3f)
                        continue;

                    float contour = local < 1.2f ? HorrorMath.Lerp(380f, 540f, local / 1.2f) : HorrorMath.Lerp(540f, 290f, (local - 1.2f) / 1.8f);
                    float vibrato = 1f + (0.025f * MathF.Sin(TwoPi * 5.5f * local));
                    float voice = 0f;
                    for (int harmonic = 1; harmonic <= 6; harmonic++)
                        voice += MathF.Sin(TwoPi * contour * vibrato * harmonic * local) / MathF.Pow(harmonic, 1.6f);
                    float envelope = MathF.Sin(MathF.PI * local / 3f);
                    sum += gains[echo] * voice * envelope;
                }

                return sum + (0.05f * ProceduralAudio.Noise(random));
            });
        }

        public static float[] Breath()
        {
            Random random = new(21);
            float dark = 0f;
            float bright = 0f;
            return Loop(BreathSeconds, t =>
            {
                float cycle = t % 4f;
                float depth = t < 4f ? 1f : 0.8f;
                float inhale = cycle < 1.4f ? MathF.Pow(MathF.Sin(MathF.PI * cycle / 1.4f), 1.5f) : 0f;
                float exhale = cycle is >= 1.7f and < 3.8f ? MathF.Pow(MathF.Sin(MathF.PI * (cycle - 1.7f) / 2.1f), 1.2f) : 0f;
                float noise = ProceduralAudio.Noise(random);
                bright += 0.25f * (noise - bright);
                dark += 0.06f * (noise - dark);
                float wheeze = 0.08f * ProceduralAudio.Sine(880f + (60f * MathF.Sin(TwoPi * 0.7f * t)), t);
                float fry = MathF.Pow(MathF.Max(0f, MathF.Sin(TwoPi * 71f * t)), 8f);
                return depth * ((inhale * (bright + wheeze)) + (exhale * dark * 2.5f * (0.35f + fry)));
            });
        }

        public static float[] Dread()
        {
            Random random = new(22);
            float rumble = 0f;
            return Loop(DreadSeconds, t =>
            {
                rumble += 0.01f * (ProceduralAudio.Noise(random) - rumble);
                float sub = ProceduralAudio.Sine(32f, t) + (0.8f * ProceduralAudio.Sine(33.6f, t));
                float whine = (ProceduralAudio.Sine(2960f, t) + ProceduralAudio.Sine(3137f, t)) * (0.5f + (0.5f * MathF.Sin(TwoPi * t / 4f)));
                return sub + (6f * rumble) + (0.06f * whine);
            });
        }

        public static float[] Seamless(float[] samples, int fade)
        {
            int length = samples.Length - fade;
            float[] loop = new float[length];
            for (int i = 0; i < length; i++)
            {
                float weight = i < fade ? (float)i / fade : 1f;
                loop[i] = (samples[i] * weight) + (i < fade ? samples[length + i] * (1f - weight) : 0f);
            }

            return loop;
        }

        private static float Thud(float t, float frequency, float decay)
        {
            float pitch = frequency * (1f + (0.8f * MathF.Exp(-t * 25f)));
            return ProceduralAudio.Sine(pitch, t) * MathF.Exp(-t * decay) * Math.Min(1f, t * 400f);
        }

        private static float Taiko(float t)
        {
            float pitch = 40f + (25f * MathF.Exp(-t * 18f));
            return ProceduralAudio.Sine(pitch, t) * MathF.Exp(-t * 6f) * Math.Min(1f, t * 500f);
        }

        private static float[] Stem(int seed, float air, Func<float, float> wave)
        {
            float[] samples = ProceduralAudio.Wave(LoopSeconds + LoopFade, 0f, wave);
            if (air > 0f)
            {
                ProceduralAudio.Normalize(samples, 1f);
                ProceduralAudio.AddAir(samples, air, seed);
            }

            return ProceduralAudio.Normalize(Seamless(samples, ProceduralAudio.Count(LoopFade)), StemPeak);
        }

        private static float[] Loop(float seconds, Func<float, float> wave)
        {
            float[] samples = ProceduralAudio.Wave(seconds + LoopFade, 0f, wave);
            return ProceduralAudio.Normalize(Seamless(samples, ProceduralAudio.Count(LoopFade)), SoundPeak);
        }

        private static float[] Sound(float seconds, float air, Func<float, float> wave)
        {
            float[] samples = ProceduralAudio.Wave(seconds, 1f, wave);
            if (air > 0f)
            {
                float[] noise = new float[samples.Length];
                ProceduralAudio.AddAir(noise, air, samples.Length);
                for (int i = 0; i < samples.Length; i++)
                    samples[i] += noise[i] * MathF.Exp(-(float)i / samples.Length * 4f);
            }

            float fadeOut = ProceduralAudio.Count(0.05f);
            for (int i = 0; i < fadeOut && i < samples.Length; i++)
                samples[samples.Length - 1 - i] *= i / fadeOut;
            return ProceduralAudio.Normalize(samples, SoundPeak);
        }
    }
}
