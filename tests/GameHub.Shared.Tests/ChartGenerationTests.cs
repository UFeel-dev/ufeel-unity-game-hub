namespace GameHub.Shared.Tests;

public class ChartGenerationTests
{
    private const int SampleRate = 44100;
    private const double Bpm = 120;
    private const double Length = 24;

    private static readonly Lazy<SongAnalysis> Analysis = new(AnalyzeClickTrack);

    [Fact]
    public void AClickTrackIsAnalyzedAtItsTempo()
    {
        Assert.Equal(Bpm, Analysis.Value.Bpm, 0);
        Assert.True(Analysis.Value.MeasureCount >= 10);
    }

    [Fact]
    public void TheSameSeedGivesTheSameChart()
    {
        ChartSet first = ChartSetBuilder.Build(Analysis.Value, PatternCatalogue.CreateDefault(), 7);
        ChartSet second = ChartSetBuilder.Build(Analysis.Value, PatternCatalogue.CreateDefault(), 7);

        ChartLayer a = first.LayerFor(5f);
        ChartLayer b = second.LayerFor(5f);
        Assert.Equal(a.NoteCount, b.NoteCount);
        for (int i = 0; i < a.NoteCount; i++)
            Assert.Equal(a.Note(i), b.Note(i));
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(5f)]
    [InlineData(10f)]
    public void ChartsArePlayable(float level)
    {
        ChartLayer layer = ChartSetBuilder.Build(Analysis.Value, PatternCatalogue.CreateDefault(), 3).LayerFor(level);
        Assert.True(layer.NoteCount > 0);

        double[] laneFree = new double[LaneMask.LaneCount];
        Array.Fill(laneFree, double.NegativeInfinity);
        double previous = double.NegativeInfinity;
        for (int i = 0; i < layer.NoteCount; i++)
        {
            NoteData note = layer.Note(i);
            Assert.InRange(note.Lane, 0, LaneMask.LaneCount - 1);
            Assert.True(note.Time >= previous, $"note {i} is out of order");
            Assert.True(note.EndTime >= note.Time);
            Assert.True(note.Time >= laneFree[note.Lane], $"note {i} overlaps a hold on lane {note.Lane}");
            Assert.InRange(note.Time, 0d, Length);
            previous = note.Time;
            laneFree[note.Lane] = note.EndTime;
        }
    }

    [Fact]
    public void HigherLevelsHaveMoreNotes()
    {
        ChartSet charts = ChartSetBuilder.Build(Analysis.Value, PatternCatalogue.CreateDefault(), 3);

        Assert.True(charts.LayerFor(10f).NoteCount > charts.LayerFor(1f).NoteCount);
    }

    private static SongAnalysis AnalyzeClickTrack()
    {
        int frames = (int)(Length * SampleRate);
        float[] samples = new float[frames];
        double beat = 60d / Bpm;
        for (double time = 0.5; time < Length; time += beat / 2)
        {
            bool onBeat = Math.Abs(Math.IEEERemainder(time - 0.5, beat)) < 1e-6;
            double frequency = onBeat ? 80 : 6000;
            float amplitude = onBeat ? 0.9f : 0.3f;
            int start = (int)(time * SampleRate);
            for (int i = 0; i < SampleRate / 20 && start + i < frames; i++)
            {
                double envelope = Math.Exp(-i / (SampleRate * 0.01));
                samples[start + i] += (float)(amplitude * envelope * Math.Sin(2 * Math.PI * frequency * i / SampleRate));
            }
        }

        OnsetCore core = new(SampleRate, frames);
        const int Chunk = 4096;
        for (int offset = 0; offset < frames; offset += Chunk)
        {
            int count = Math.Min(Chunk, frames - offset);
            core.Feed(samples[offset..(offset + count)], count, 1);
        }

        return core.Finish(new GridFit(Bpm, 0.5), Length);
    }
}
