using System;
using System.Collections.Generic;
using static GameHub.Common.Synth.ProceduralAudio;

namespace GameHub.Survivor
{
    public static class SurvivorSynth
    {
        public const int HitVariants = 3;
        public const int DeathVariants = 4;
        public const int ImpactVariants = 3;

        private const float Peak = 0.8f;
        private const float MaxPeak = 0.9f;
        private const float TargetRms = 0.16f;
        private const float FadeSeconds = 0.025f;
        private const float DcCutoff = 25f;

        public static IReadOnlyList<(string Name, Func<float[]> Synthesize)> Sounds { get; } = CreateSounds();

        public static float[] CastFire()
        {
            Func<float, float> whoosh = Whoosh(101, 0.32f, 500f, 2600f);
            Func<float, float> crackle = Crackle(102, 900f);
            Osc body = new();
            return Wave(0.4f, Peak, t =>
                whoosh(t) +
                (crackle(t) * 0.5f * Env(t, 0.02f, 6f)) +
                (body.Sine(Glide(220f, 90f, t, 0.3f)) * Env(t, 0.004f, 14f) * 0.35f));
        }

        public static float[] ImpactFire(int variant)
        {
            Func<float, float> boom = Boom(110 + variant, 120f + (variant * 15f), 50f, 10f, 2400f);
            Func<float, float> crackle = Crackle(120 + variant, 1400f);
            return Wave(0.45f, Peak, t => boom(t) + (crackle(t) * 0.6f * Env(t, 0.01f, 7f)));
        }

        public static float[] CastArcane()
        {
            Func<float, float> swell = Whoosh(131, 0.25f, 1500f, 5000f);
            Osc thump = new();
            return Wave(0.7f, Peak, t =>
            {
                float vibrato = 1f + (0.012f * Sine(9f, t));
                float chord = (Bell(1318.5f * vibrato, t, 5f) + (Bell(1975.5f * vibrato, t - 0.03f, 6f) * 0.7f) + (Bell(2637f, t - 0.06f, 7f) * 0.5f)) * 0.6f;
                return chord + (swell(t) * 0.35f) + (thump.Sine(Glide(160f, 60f, t, 0.15f)) * Env(t, 0.003f, 18f) * 0.6f);
            });
        }

        public static float[] ImpactArcane(int variant)
        {
            float root = 1760f * Semitones((variant * 3) - 2);
            return Wave(0.22f, Peak, t => (Bell(root, t, 22f) + (Bell(root * 1.5f, t - 0.02f, 26f) * 0.6f)) * 0.8f);
        }

        public static float[] CastHex()
        {
            Osc carrier = new();
            Osc modulator = new();
            Func<float, float> air = Whoosh(141, 0.6f, 2500f, 700f);
            return Wave(0.7f, Peak, t =>
            {
                float pitch = Glide(740f, 370f, t, 0.6f);
                float fm = modulator.Sine(pitch * 1.414f) * 2.5f * Env(t, 0.05f, 3f);
                float tone = carrier.Sine(pitch + (fm * pitch * 0.25f)) * Env(t, 0.03f, 4f);
                return (tone * 0.7f) + (air(t) * 0.3f);
            });
        }

        public static float[] CastSlashLight()
        {
            Func<float, float> swish = Whoosh(151, 0.16f, 1800f, 5200f);
            return Wave(0.22f, Peak, t => swish(t) + (Bell(3150f, t - 0.09f, 40f) * 0.25f));
        }

        public static float[] CastSlashHeavy()
        {
            Func<float, float> swish = Whoosh(161, 0.32f, 450f, 3200f);
            Osc whoom = new();
            return Wave(0.4f, Peak, t => swish(t) + (whoom.Sine(Glide(110f, 70f, t, 0.3f)) * Window(t, 0.3f) * 0.3f));
        }

        public static float[] ImpactBlade(int variant)
        {
            Random random = new(170 + variant);
            HighPass click = new();
            float shift = Semitones((variant * 2) - 2);
            return Wave(0.18f, Peak, t =>
            {
                float metal = (Sine(523f * shift, t) * 0.5f) + (Sine(1381f * shift, t) * 0.35f) + (Sine(2213f * shift, t) * 0.25f);
                return (metal * Env(t, 0.001f, 28f)) + (click.Next(Noise(random), 1800f) * Env(t, 0.0005f, 90f) * 1.2f);
            });
        }

        public static float[] CastWhirl()
        {
            Random random = new(181);
            SweepFilter filter = new();
            return Wave(0.9f, Peak, t =>
            {
                float cutoff = Glide(500f, 2200f, t, 0.8f) * (1f + (0.45f * Sine(Glide(4f, 9f, t, 0.8f), t)));
                return filter.Next(Noise(random), cutoff) * Window(t, 0.9f);
            });
        }

        public static float[] CastQuake()
        {
            Func<float, float> boom = Boom(191, 75f, 32f, 4.5f, 700f);
            Func<float, float> grit = Crackle(192, 300f);
            return Wave(1f, Peak, t => boom(t) + (grit(t) * 0.25f * Env(t, 0.02f, 5f)));
        }

        public static float[] CastLeap()
        {
            Func<float, float> rise = Whoosh(201, 0.3f, 400f, 2200f);
            return Wave(0.32f, Peak, rise);
        }

        public static float[] ImpactQuake(int variant)
        {
            Func<float, float> boom = Boom(210 + variant, 95f - (variant * 8f), 38f, 9f, 1200f);
            Func<float, float> grit = Crackle(220 + variant, 700f);
            return Wave(0.55f, Peak, t => boom(t) + (grit(t) * 0.4f * Env(t, 0.005f, 9f)));
        }

        public static float[] CastIce()
        {
            Random random = new(231);
            HighPass wind = new();
            SweepFilter howl = new();
            Func<float, float> sparkle = Sparkle(232, 0.8f, 14f, 2200f, 4200f);
            return Wave(1.3f, Peak, t =>
            {
                float gust = howl.Next(wind.Next(Noise(random), 1500f), 1800f + (600f * Sine(2.5f, t))) * Window(t, 1.1f);
                return (gust * 0.8f) + sparkle(t);
            });
        }

        public static float[] ImpactIce(int variant)
        {
            Func<float, float> shards = Sparkle(240 + variant, 0.12f, 50f, 2600f, 5200f);
            Random random = new(250 + variant);
            HighPass click = new();
            return Wave(0.3f, Peak, t => shards(t) + (click.Next(Noise(random), 3000f) * Env(t, 0.0005f, 60f) * 0.8f));
        }

        public static float[] CastVoid()
        {
            Osc sub = new();
            Osc wobble = new();
            Func<float, float> suck = Whoosh(261, 0.9f, 4000f, 200f);
            return Wave(1.3f, Peak, t =>
            {
                float swell = MathF.Pow(Clamp01(t / 0.9f), 2f) * MathF.Exp(-MathF.Max(0f, t - 0.9f) * 9f);
                float pitch = t < 0.9f ? Glide(40f, 70f, t, 0.9f) : Glide(70f, 30f, t - 0.9f, 0.3f);
                float body = sub.Sine(pitch) + (wobble.Saw(pitch * 2.01f) * 0.2f);
                return (Clip(body * 1.5f) * swell * 0.8f) + (suck(t) * 0.4f);
            });
        }

        public static float[] CastPoison()
        {
            Random random = new(271);
            LowPass hiss = new();
            Func<float, float> bubbles = Bubbles(272, 0.9f, 24f);
            return Wave(0.95f, Peak, t => bubbles(t) + (hiss.Next(Noise(random), 2500f) * Window(t, 0.95f) * 0.5f));
        }

        public static float[] ImpactPoison(int variant)
        {
            Func<float, float> bubbles = Bubbles(280 + variant, 0.12f, 30f);
            return Wave(0.16f, Peak, bubbles);
        }

        public static float[] CastDash()
        {
            Func<float, float> rush = Whoosh(291, 0.2f, 900f, 3400f);
            return Wave(0.22f, Peak, rush);
        }

        public static float[] CastTeleport()
        {
            Osc zap = new();
            LowPass soften = new();
            return Wave(0.34f, Peak, t =>
            {
                float pitch = t < 0.18f ? Glide(300f, 2400f, t, 0.18f) : Glide(2400f, 900f, t - 0.18f, 0.12f);
                return soften.Next(zap.Square(pitch), 5000f) * Window(t, 0.32f) * 0.6f;
            });
        }

        public static float[] CastShadow()
        {
            Func<float, float> rush = Whoosh(301, 0.38f, 1200f, 300f);
            Osc low = new();
            Osc detuned = new();
            return Wave(0.42f, Peak, t =>
            {
                float pitch = Glide(196f, 98f, t, 0.38f);
                return rush(t) + ((low.Sine(pitch) + detuned.Sine(pitch * 1.06f)) * 0.25f * Window(t, 0.38f));
            });
        }

        public static float[] CastGrapple()
        {
            Func<float, float> throwing = Whoosh(311, 0.2f, 700f, 2800f);
            float[] links = { 0.16f, 0.21f, 0.25f, 0.29f, 0.32f, 0.35f };
            return Wave(0.55f, Peak, t =>
            {
                float chain = 0f;
                for (int i = 0; i < links.Length; i++)
                    chain += Metal(2900f + (i * 170f), t - links[i]) * 0.3f;

                return throwing(t) + chain;
            });
        }

        public static float[] CastShield()
        {
            Func<float, float> sparkle = Sparkle(321, 0.6f, 10f, 1500f, 3000f);
            return Wave(0.85f, Peak, t =>
            {
                float envelope = Clamp01(t / 0.12f) * MathF.Exp(-MathF.Max(0f, t - 0.12f) * 3.5f);
                float hum = (Sine(220f, t) * 0.5f) + (Sine(441f, t) * 0.3f) + (Sine(659f, t) * 0.2f) + (Sine(882f, t) * 0.12f);
                return (hum * envelope * 0.7f) + sparkle(t);
            });
        }

        public static float[] CastMend()
        {
            Func<float, float> sparkle = Sparkle(351, 0.7f, 8f, 1800f, 3600f);
            return Wave(1f, Peak, t =>
            {
                float swell = Clamp01(t / 0.18f) * MathF.Exp(-MathF.Max(0f, t - 0.18f) * 3f);
                float pad = (Sine(261.63f, t) * 0.4f) + (Sine(329.63f, t) * 0.3f) + (Sine(392f, t) * 0.25f);
                return (pad * swell * 0.6f) + (Arpeggio(t, 0.08f, 523.25f, 659.25f, 783.99f, 1046.5f) * 0.9f) + (sparkle(t) * 0.6f);
            });
        }

        public static float[] ShieldBreak()
        {
            Func<float, float> shards = Sparkle(331, 0.25f, 60f, 1800f, 4800f);
            Osc fall = new();
            return Wave(0.55f, Peak, t => shards(t) + (fall.Triangle(Glide(880f, 220f, t, 0.4f)) * Env(t, 0.005f, 7f) * 0.35f));
        }

        public static float[] CastHaste()
        {
            Func<float, float> rush = Whoosh(341, 0.4f, 800f, 4000f);
            return Wave(0.85f, Peak, t => (Arpeggio(t, 0.04f, 1046.5f, 1318.5f, 1568f, 2093f) * 1.4f) + (rush(t) * 0.4f));
        }

        public static float[] CastSlowTime()
        {
            Osc[] voices = { new(), new(), new() };
            float[] chord = { 220f, 277.18f, 329.63f };
            LowPass tone = new();
            float stretch = 0f;
            return Wave(1.1f, Peak, t =>
            {
                float rate = MathF.Exp(-t * 2.2f);
                stretch += rate / Rate;
                float sum = 0f;
                for (int i = 0; i < voices.Length; i++)
                    sum += voices[i].Saw(chord[i] * rate);

                float tick = 0f;
                for (int i = 0; i < 6; i++)
                    tick += Metal(2400f, stretch - (i * 0.09f)) * 0.25f;

                return (tone.Next(sum, 300f + (2200f * rate)) * Window(t, 1.1f) * 0.6f) + tick;
            });
        }

        public static float[] CastDecoy()
        {
            Osc pop = new();
            return Wave(0.45f, Peak, t =>
            {
                float shimmer = (Bell(1174.7f, t, 6f) + Bell(1180.5f, t, 6f)) * 0.35f;
                return shimmer + (pop.Sine(Glide(500f, 180f, t, 0.06f)) * Env(t, 0.002f, 40f) * 0.6f);
            });
        }

        public static float[] CastEcho()
        {
            (float Delay, float Gain)[] taps = { (0f, 1f), (0.16f, 0.55f), (0.32f, 0.3f), (0.48f, 0.15f) };
            return Wave(0.8f, Peak, t =>
            {
                float sum = 0f;
                foreach ((float delay, float gain) in taps)
                    sum += (Bell(987.8f, t - delay, 9f) + (Bell(1480f, t - delay, 11f) * 0.5f)) * gain;

                return sum * 0.6f;
            });
        }

        public static float[] Zap(int variant)
        {
            Random random = new(350 + variant);
            Osc buzz = new();
            HighPass hiss = new();
            float pitch = 90f;
            return Wave(0.16f, Peak, t =>
            {
                if (random.NextDouble() < 0.004)
                    pitch = 70f + (float)(random.NextDouble() * 90.0);

                float body = Clip(buzz.Square(pitch) + (Noise(random) * 0.6f));
                return ((body * 0.45f) + (hiss.Next(Noise(random), 3500f) * 0.5f)) * Env(t, 0.002f, 18f);
            });
        }

        public static float[] Drain()
        {
            Osc tone = new();
            Func<float, float> sparkle = Sparkle(361, 0.25f, 20f, 2000f, 3200f);
            return Wave(0.35f, Peak, t => (tone.Sine(Glide(392f, 784f, t, 0.25f)) * Window(t, 0.32f) * 0.5f) + (sparkle(t) * 0.5f));
        }

        public static float[] MeteorFall()
        {
            Osc whistle = new();
            Func<float, float> roar = Whoosh(371, 0.8f, 600f, 2400f);
            return Wave(0.8f, Peak, t => (whistle.Sine(Glide(1800f, 500f, t, 0.8f)) * Clamp01(t / 0.6f) * 0.3f) + (roar(t) * 0.7f));
        }

        public static float[] MeteorImpact()
        {
            Func<float, float> boom = Boom(381, 70f, 28f, 3.5f, 2000f);
            Func<float, float> debris = Crackle(382, 1100f);
            return Wave(1.1f, Peak, t => (boom(t) * 1.2f) + (debris(t) * 0.5f * Env(t, 0.02f, 3.5f)));
        }

        public static float[] EnemyHit(int variant)
        {
            Random random = new(400 + variant);
            SweepFilter snap = new();
            Osc body = new();
            float shift = Semitones((variant * 2) - 2);
            return Wave(0.09f, Peak, t =>
                (snap.Next(Noise(random), 1800f * shift) * Env(t, 0.0005f, 70f) * 1.5f) +
                (body.Sine(Glide(190f * shift, 110f * shift, t, 0.05f)) * Env(t, 0.001f, 45f) * 0.7f));
        }

        public static float[] EnemyCritical()
        {
            Random random = new(411);
            SweepFilter snap = new();
            Osc body = new();
            return Wave(0.25f, Peak, t =>
                (snap.Next(Noise(random), 1400f) * Env(t, 0.0005f, 40f) * 1.5f) +
                (body.Sine(Glide(240f, 90f, t, 0.08f)) * Env(t, 0.001f, 25f) * 0.8f) +
                (Bell(2349.3f, t - 0.01f, 18f) * 0.35f));
        }

        public static float[] EnemyDeath(int variant)
        {
            Random random = new(420 + variant);
            LowPass splat = new();
            Osc pop = new();
            float shift = Semitones((variant * 2) - 3);
            return Wave(0.28f, Peak, t =>
                (pop.Sine(Glide(620f * shift, 140f * shift, t, 0.12f)) * Env(t, 0.002f, 16f) * 0.7f) +
                (splat.Next(Noise(random), Glide(3000f, 500f, t, 0.2f)) * Env(t, 0.001f, 14f) * 1.4f));
        }

        public static float[] EnemyDeathBig()
        {
            Func<float, float> boom = Boom(431, 160f, 45f, 6f, 1500f);
            Func<float, float> splat = Crackle(432, 500f);
            return Wave(0.55f, Peak, t => boom(t) + (splat(t) * 0.4f * Env(t, 0.003f, 8f)));
        }

        public static float[] Telegraph()
        {
            Osc tone = new();
            return Wave(0.5f, Peak, t =>
            {
                float pitch = Glide(440f, 880f, t, 0.45f);
                float pulse = 0.6f + (0.4f * Sine(16f, t));
                return tone.Triangle(pitch) * pulse * Window(t, 0.5f) * 0.6f;
            });
        }

        public static float[] EnemyShot()
        {
            Random random = new(441);
            SweepFilter spit = new();
            Osc blip = new();
            return Wave(0.16f, Peak, t =>
                (spit.Next(Noise(random), 900f) * Env(t, 0.002f, 30f) * 1.2f) +
                (blip.Sine(Glide(700f, 300f, t, 0.1f)) * Env(t, 0.002f, 25f) * 0.5f));
        }

        public static float[] Explosion()
        {
            Func<float, float> boom = Boom(451, 90f, 30f, 4.5f, 3000f);
            Func<float, float> debris = Crackle(452, 1300f);
            return Wave(0.85f, Peak, t => boom(t) + (debris(t) * 0.5f * Env(t, 0.01f, 5f)));
        }

        public static float[] EnemyHeal() => Wave(0.8f, Peak, t => Arpeggio(t, 0.06f, 523.25f, 659.25f, 783.99f) * 1.6f);

        public static float[] Summon()
        {
            Osc[] voices = { new(), new(), new() };
            float[] notes = { 110f, 116.54f, 164.81f };
            Func<float, float> rumble = Boom(461, 50f, 40f, 2.5f, 400f);
            return Wave(0.9f, Peak, t =>
            {
                float sum = 0f;
                for (int i = 0; i < voices.Length; i++)
                    sum += voices[i].Sine(notes[i] * Glide(1f, 1.5f, t, 0.8f));

                return (sum * Window(t, 0.9f) * 0.35f) + (rumble(t) * 0.5f);
            });
        }

        public static float[] ShieldBlock()
        {
            Random random = new(471);
            HighPass click = new();
            return Wave(0.25f, Peak, t => (Metal(1250f, t) * 0.8f) + (click.Next(Noise(random), 2000f) * Env(t, 0.0005f, 70f)));
        }

        public static float[] Blink()
        {
            Osc zap = new();
            LowPass soften = new();
            return Wave(0.26f, Peak, t => soften.Next(zap.Square(Glide(2000f, 250f, t, 0.24f)), 3500f) * Window(t, 0.26f) * 0.6f);
        }

        public static float[] Lob()
        {
            Func<float, float> thump = Boom(481, 140f, 80f, 25f, 600f);
            Osc whistle = new();
            return Wave(0.45f, Peak, t => thump(t) + (whistle.Sine(Glide(500f, 1400f, t, 0.4f)) * Window(t - 0.05f, 0.4f) * 0.25f));
        }

        public static float[] BossRoar()
        {
            Osc growl = new();
            Osc rattle = new();
            Random random = new(491);
            SweepFilter formant = new();
            LowPass low = new();
            return Wave(1.7f, Peak, t =>
            {
                float envelope = Clamp01(t / 0.25f) * MathF.Exp(-MathF.Max(0f, t - 0.9f) * 3f);
                float pitch = (Glide(62f, 48f, t, 1.6f) * (1f + (0.03f * Sine(5.5f, t)))) + (rattle.Sine(31f) * 3f);
                float body = growl.Saw(pitch) + (Noise(random) * 0.3f);
                float shaped = formant.Next(body, Glide(380f, 650f, t, 0.6f)) + (low.Next(body, 220f) * 0.8f);
                return Clip(shaped * 2f) * envelope * 0.7f;
            });
        }

        public static float[] BossPhase()
        {
            Osc[] voices = { new(), new(), new(), new() };
            float[] chord = { 73.42f, 110f, 146.83f, 174.61f };
            LowPass brass = new();
            Func<float, float> boom = Boom(501, 60f, 30f, 3f, 600f);
            return Wave(1.6f, Peak, t =>
            {
                float sum = 0f;
                for (int i = 0; i < voices.Length; i++)
                    sum += voices[i].Saw(chord[i] * (1f + (0.003f * i)));

                float opening = 300f + (2400f * Env(t, 0.06f, 2.5f));
                return (brass.Next(sum, opening) * Env(t, 0.02f, 1.6f) * 0.5f) + (boom(t) * 0.8f);
            });
        }

        public static float[] BossDeath()
        {
            Func<float, float> first = Boom(511, 80f, 25f, 2.2f, 2600f);
            Func<float, float> second = Boom(512, 60f, 22f, 1.6f, 1800f);
            Func<float, float> debris = Crackle(513, 1200f);
            return Wave(2.6f, Peak, t =>
                first(t) +
                (t > 0.45f ? second(t - 0.45f) * 0.9f : 0f) +
                (debris(t) * 0.4f * Env(t, 0.02f, 1.5f)) +
                (Arpeggio(t - 0.8f, 0.18f, 659.25f, 523.25f, 440f, 329.63f) * 1.2f));
        }

        public static float[] PlayerHurt()
        {
            Func<float, float> thump = Boom(521, 150f, 70f, 14f, 900f);
            Osc sour = new();
            return Wave(0.32f, Peak, t => thump(t) + (sour.Square(Glide(330f, 247f, t, 0.2f)) * Env(t, 0.003f, 12f) * 0.18f));
        }

        public static float[] PlayerDeath() => Wave(1.6f, Peak, t => Arpeggio(t, 0.22f, 392f, 329.63f, 277.18f, 220f) * 1.5f);

        public static float[] Heartbeat()
        {
            Osc beat = new();
            Osc overtone = new();
            return Wave(0.55f, Peak, t =>
            {
                float lub = Env(t, 0.004f, 22f);
                float dub = t > 0.18f ? Env(t - 0.18f, 0.004f, 26f) * 0.7f : 0f;
                float pitch = Glide(70f, 45f, t, 0.5f);
                return (beat.Sine(pitch) + (overtone.Sine(pitch * 3f) * 0.45f)) * (lub + dub);
            });
        }

        public static float[] Pickup() => Wave(0.09f, Peak, t => Bell(1568f, t, 45f) + (Bell(3136f, t, 70f) * 0.3f));

        public static float[] HeartPickup() => Wave(0.8f, Peak, t => Arpeggio(t, 0.09f, 587.33f, 880f) * 1.6f);

        public static float[] MagnetPickup()
        {
            Osc whirr = new();
            return Wave(0.55f, Peak, t => whirr.Triangle(Glide(200f, 1200f, t, 0.5f)) * (0.6f + (0.4f * Sine(28f, t))) * Window(t, 0.55f) * 0.6f);
        }

        public static float[] ChestOpen()
        {
            Random random = new(531);
            SweepFilter creak = new();
            return Wave(1.5f, Peak, t =>
            {
                float wood = creak.Next(Noise(random), Glide(300f, 700f, t, 0.3f) * (1f + (0.3f * Sine(35f, t)))) * Window(t, 0.32f) * 0.8f;
                return wood + (Arpeggio(t - 0.3f, 0.06f, 1046.5f, 1318.5f, 1568f, 2093f, 2637f) * 1.2f);
            });
        }

        public static float[] LevelUp()
        {
            Func<float, float> rush = Whoosh(541, 0.5f, 600f, 4500f);
            return Wave(1f, Peak, t => (Arpeggio(t, 0.05f, 523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f) * 1.3f) + (rush(t) * 0.3f));
        }

        public static float[] UpgradePick() => Wave(0.75f, Peak, t => Arpeggio(t, 0.05f, 783.99f, 1174.66f) * 1.5f);

        public static float[] Evolution()
        {
            Osc[] voices = { new(), new(), new(), new() };
            float[] chord = { 130.81f, 196f, 261.63f, 329.63f };
            LowPass warm = new();
            Func<float, float> boom = Boom(551, 70f, 35f, 3f, 900f);
            Func<float, float> sparkle = Sparkle(552, 1.6f, 12f, 1800f, 4200f);
            return Wave(2.2f, Peak, t =>
            {
                float sum = 0f;
                for (int i = 0; i < voices.Length; i++)
                    sum += voices[i].Saw(chord[i] * (1f + (0.002f * i)));

                float swell = Clamp01(t / 0.5f) * MathF.Exp(-MathF.Max(0f, t - 0.5f) * 1.4f);
                float rise = Arpeggio(t, 0.07f, 523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f, 1568f);
                return (warm.Next(sum, 400f + (2000f * swell)) * swell * 0.35f) + rise + (boom(t - 0.5f) * 0.6f) + (sparkle(t) * 0.6f);
            });
        }

        public static float[] WaveHorn()
        {
            Osc low = new();
            Osc high = new();
            LowPass brass = new();
            return Wave(1.9f, Peak, t =>
            {
                float second = t > 0.45f ? 1f : 0f;
                float pitch = second > 0f ? 146.83f : 110f;
                float envelope = second > 0f ? Env(t - 0.45f, 0.05f, 1.8f) : Env(t, 0.05f, 1f) * Clamp01((0.45f - t) / 0.03f);
                float sum = low.Saw(pitch) + (high.Saw(pitch * 1.5f) * 0.5f);
                return brass.Next(sum, 500f + (900f * envelope)) * envelope * 0.6f;
            });
        }

        public static float[] WaveEvent() => Wave(1.2f, Peak, t => Arpeggio(t, 0.08f, 880f, 1108.73f, 1318.5f, 1760f) * 1.4f);

        public static float[] Denied()
        {
            Osc buzz = new();
            LowPass soften = new();
            return Wave(0.2f, Peak, t =>
            {
                float gate = t < 0.08f || t > 0.11f ? 1f : 0f;
                return soften.Next(buzz.Square(146.83f), 900f) * gate * Window(t, 0.2f) * 0.7f;
            });
        }

        public static float[] ComboMilestone() => Wave(0.55f, Peak, t => (Bell(1568f, t, 6f) + (Bell(2349.3f, t - 0.04f, 7f) * 0.6f)) * 0.9f);

        public static float[] Victory() => Wave(2.6f, Peak, t => Arpeggio(t, 0.14f, 523.25f, 659.25f, 783.99f, 1046.5f, 783.99f, 1046.5f, 1318.5f) * 1.4f);

        public static float[] Defeat() => Wave(2.2f, Peak, t => Arpeggio(t, 0.28f, 440f, 415.3f, 349.23f, 293.66f, 220f) * 1.4f);

        private static List<(string Name, Func<float[]> Synthesize)> CreateSounds()
        {
            List<(string Name, Func<float[]> Synthesize)> sounds = new()
            {
                ("CastFire", CastFire),
                ("CastArcane", CastArcane),
                ("CastHex", CastHex),
                ("CastSlashLight", CastSlashLight),
                ("CastSlashHeavy", CastSlashHeavy),
                ("CastWhirl", CastWhirl),
                ("CastQuake", CastQuake),
                ("CastLeap", CastLeap),
                ("CastIce", CastIce),
                ("CastVoid", CastVoid),
                ("CastPoison", CastPoison),
                ("CastDash", CastDash),
                ("CastTeleport", CastTeleport),
                ("CastShadow", CastShadow),
                ("CastGrapple", CastGrapple),
                ("CastShield", CastShield),
                ("CastMend", CastMend),
                ("ShieldBreak", ShieldBreak),
                ("CastHaste", CastHaste),
                ("CastSlowTime", CastSlowTime),
                ("CastDecoy", CastDecoy),
                ("CastEcho", CastEcho),
                ("Drain", Drain),
                ("MeteorFall", MeteorFall),
                ("MeteorImpact", MeteorImpact),
                ("EnemyCritical", EnemyCritical),
                ("EnemyDeathBig", EnemyDeathBig),
                ("Telegraph", Telegraph),
                ("EnemyShot", EnemyShot),
                ("Explosion", Explosion),
                ("EnemyHeal", EnemyHeal),
                ("Summon", Summon),
                ("ShieldBlock", ShieldBlock),
                ("Blink", Blink),
                ("Lob", Lob),
                ("BossRoar", BossRoar),
                ("BossPhase", BossPhase),
                ("BossDeath", BossDeath),
                ("PlayerHurt", PlayerHurt),
                ("PlayerDeath", PlayerDeath),
                ("Heartbeat", Heartbeat),
                ("Pickup", Pickup),
                ("HeartPickup", HeartPickup),
                ("MagnetPickup", MagnetPickup),
                ("ChestOpen", ChestOpen),
                ("LevelUp", LevelUp),
                ("UpgradePick", UpgradePick),
                ("Evolution", Evolution),
                ("WaveHorn", WaveHorn),
                ("WaveEvent", WaveEvent),
                ("Denied", Denied),
                ("ComboMilestone", ComboMilestone),
                ("Victory", Victory),
                ("Defeat", Defeat),
            };

            for (int i = 0; i < sounds.Count; i++)
            {
                Func<float[]> synthesize = sounds[i].Synthesize;
                sounds[i] = (sounds[i].Name, () => Finish(synthesize()));
            }

            AddVariants(sounds, "ImpactFire", ImpactVariants, ImpactFire);
            AddVariants(sounds, "ImpactArcane", ImpactVariants, ImpactArcane);
            AddVariants(sounds, "ImpactBlade", ImpactVariants, ImpactBlade);
            AddVariants(sounds, "ImpactQuake", ImpactVariants, ImpactQuake);
            AddVariants(sounds, "ImpactIce", ImpactVariants, ImpactIce);
            AddVariants(sounds, "ImpactPoison", ImpactVariants, ImpactPoison);
            AddVariants(sounds, "Zap", ImpactVariants, Zap);
            AddVariants(sounds, "EnemyHit", HitVariants, EnemyHit);
            AddVariants(sounds, "EnemyDeath", DeathVariants, EnemyDeath);
            return sounds;
        }

        private static void AddVariants(List<(string Name, Func<float[]> Synthesize)> sounds, string name, int count, Func<int, float[]> synthesize)
        {
            for (int i = 0; i < count; i++)
            {
                int variant = i;
                sounds.Add(($"{name}{variant}", () => Finish(synthesize(variant))));
            }
        }

        private static float[] Finish(float[] samples)
        {
            HighPass dc = new();
            int fade = Count(FadeSeconds);
            float sum = 0f;
            float peak = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float value = dc.Next(samples[i], DcCutoff);
                if (i >= samples.Length - fade)
                    value *= (float)(samples.Length - 1 - i) / fade;

                samples[i] = value;
                sum += value * value;
                peak = MathF.Max(peak, MathF.Abs(value));
            }

            float rms = MathF.Sqrt(sum / Math.Max(1, samples.Length));
            if (peak <= 0f || rms <= 0f)
                return samples;

            float gain = MathF.Min(MaxPeak / peak, TargetRms / rms);
            for (int i = 0; i < samples.Length; i++)
                samples[i] *= gain;

            return samples;
        }

        private static float Semitones(float steps) => MathF.Pow(2f, steps / 12f);

        private static float Glide(float from, float to, float t, float length) => from * MathF.Pow(to / from, Clamp01(t / length));

        private static float Env(float t, float attack, float decay)
        {
            return t < 0f ? 0f : Clamp01(t / attack) * MathF.Exp(-MathF.Max(0f, t - attack) * decay);
        }

        private static float Window(float t, float length)
        {
            return t <= 0f || t >= length ? 0f : MathF.Pow(MathF.Sin(MathF.PI * t / length), 2f);
        }

        private static float Clip(float value) => MathF.Tanh(value);

        private static float Metal(float frequency, float t)
        {
            if (t < 0f)
                return 0f;

            return ((Sine(frequency, t) * 0.5f) + (Sine(frequency * 1.47f, t) * 0.3f) + (Sine(frequency * 2.09f, t) * 0.2f)) * Env(t, 0.0005f, 45f);
        }

        private static Func<float, float> Whoosh(int seed, float length, float from, float to)
        {
            Random random = new(seed);
            SweepFilter filter = new();
            return t => t >= length ? 0f : filter.Next(Noise(random), Glide(from, to, t, length)) * Window(t, length);
        }

        private static Func<float, float> Boom(int seed, float from, float to, float decay, float noiseCutoff)
        {
            Osc body = new();
            Random random = new(seed);
            LowPass rumble = new();
            return t =>
            {
                if (t < 0f)
                    return 0f;

                float cutoff = 80f + (noiseCutoff * MathF.Exp(-t * 6f));
                float noise = rumble.Next(Noise(random), cutoff) * 4f;
                return Clip((body.Sine(Glide(from, to, t, 0.3f)) + noise) * 1.3f) * Env(t, 0.002f, decay);
            };
        }

        private static Func<float, float> Crackle(int seed, float perSecond)
        {
            Random random = new(seed);
            HighPass filter = new();
            float spark = 0f;
            return _ =>
            {
                if (random.NextDouble() < perSecond / Rate)
                    spark = Noise(random);

                spark *= 0.88f;
                return filter.Next(spark, 1200f) * 2f;
            };
        }

        private static Func<float, float> Sparkle(int seed, float length, float perSecond, float low, float high)
        {
            Random random = new(seed);
            int count = Math.Max(1, (int)MathF.Round(length * perSecond));
            (float Start, float Frequency)[] notes = new (float, float)[count];
            for (int i = 0; i < count; i++)
                notes[i] = ((float)random.NextDouble() * length, low * MathF.Pow(high / low, (float)random.NextDouble()));

            return t =>
            {
                float sum = 0f;
                foreach ((float start, float frequency) in notes)
                {
                    if (t >= start)
                        sum += Bell(frequency, t - start, 18f);
                }

                return sum * 0.25f;
            };
        }

        private static Func<float, float> Bubbles(int seed, float length, float perSecond)
        {
            Random random = new(seed);
            int count = Math.Max(1, (int)MathF.Round(length * perSecond));
            (float Start, float Frequency)[] bubbles = new (float, float)[count];
            for (int i = 0; i < count; i++)
                bubbles[i] = ((float)random.NextDouble() * length * 0.85f, 180f + ((float)random.NextDouble() * 320f));

            return t =>
            {
                float sum = 0f;
                foreach ((float start, float frequency) in bubbles)
                {
                    float local = t - start;
                    if (local >= 0f && local < 0.06f)
                        sum += Sine(frequency * (1f + (local * 25f)), local) * Env(local, 0.002f, 60f);
                }

                return sum * 0.5f;
            };
        }

        private sealed class Osc
        {
            private float phase;

            public float Sine(float frequency) => MathF.Sin(2f * MathF.PI * Step(frequency));

            public float Saw(float frequency) => (2f * Step(frequency)) - 1f;

            public float Square(float frequency) => Step(frequency) < 0.5f ? 1f : -1f;

            public float Triangle(float frequency) => 1f - (4f * MathF.Abs(Step(frequency) - 0.5f));

            private float Step(float frequency)
            {
                phase += frequency / Rate;
                phase -= MathF.Floor(phase);
                return phase;
            }
        }

        private sealed class LowPass
        {
            private float state;

            public float Next(float input, float cutoff)
            {
                state += (1f - MathF.Exp(-2f * MathF.PI * cutoff / Rate)) * (input - state);
                return state;
            }
        }

        private sealed class HighPass
        {
            private readonly LowPass low = new();

            public float Next(float input, float cutoff) => input - low.Next(input, cutoff);
        }
    }
}
