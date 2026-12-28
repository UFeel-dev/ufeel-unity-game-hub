namespace GameHub.Shared.Tests;

public static class RhythmSongs
{
    private const int Profiles = 6;

    public static SongAnalysis Varied(int seed, double bpm = 128, int measures = 32)
    {
        Random random = new(seed);
        SlotData slots = new(measures * BeatGrid.SlotsPerMeasure);
        for (int measure = 0; measure < measures; measure++)
            Fill(slots, measure, measure % Profiles, new Random(seed + (measure % (Profiles + 1))), random);

        double slot = 60d / bpm / BeatGrid.SlotsPerBeat;
        double[] times = Enumerable.Range(0, slots.Count).Select(i => 0.3 + (i * slot)).ToArray();
        return new SongAnalysis(times[^1] + 0.2, times, slots, MeasureAnalyzer.Analyze(slots));
    }

    public static ChartSet Charts(int seed) => ChartSetBuilder.Build(Varied(seed), PatternCatalogue.CreateDefault(), seed);

    public static float[] Clicks(double bpm, double length, int sampleRate, Func<double, float> volume, double offset = 0.5)
    {
        float[] samples = new float[(int)(length * sampleRate)];
        double beat = 60d / bpm;
        int index = 0;
        for (double time = offset; time < length; time += beat / 2, index++)
        {
            bool onBeat = index % 2 == 0;
            double frequency = onBeat ? 80 : 2000;
            float amplitude = (index % 8 == 4 ? 0.9f : onBeat ? 0.6f : 0.2f) * volume(time);
            int start = (int)(time * sampleRate);
            for (int i = 0; i < sampleRate / 20 && start + i < samples.Length; i++)
                samples[start + i] += (float)(amplitude * Math.Exp(-i / (sampleRate * 0.01)) * Math.Sin(2 * Math.PI * frequency * i / sampleRate));
        }

        return samples;
    }

    public static OnsetCore Listen(float[] samples, int sampleRate)
    {
        OnsetCore core = new(sampleRate, samples.Length);
        core.Feed(samples, samples.Length, 1);
        return core;
    }

    private static void Fill(SlotData slots, int measure, int profile, Random content, Random noise)
    {
        for (int offset = 0; offset < BeatGrid.SlotsPerMeasure; offset++)
        {
            int slot = (measure * BeatGrid.SlotsPerMeasure) + offset;
            int divisor = BeatGrid.DivisorOf(slot);
            slots.Intensity[slot] = profile == 0 ? 0f : 0.3f + (0.14f * profile) + (0.01f * noise.NextSingle());
            bool played = profile switch
            {
                0 => false,
                1 => divisor <= 2,
                2 => BeatGrid.IsTernary(divisor) || divisor == 1,
                3 => divisor is 1 or 2 or 4 || (divisor == 3 && content.Next(4) == 0),
                4 => divisor <= 8 && !BeatGrid.IsTernary(divisor),
                _ => divisor == 1,
            };
            if (!played || content.Next(6) == 0)
                continue;

            slots.Strength[slot] = 0.2f + (0.8f * content.NextSingle());
            slots.Bands[slot] = (OnsetBand)content.Next(1, 4);
            slots.Sustain[slot] = content.Next(0, 80);
        }
    }
}
