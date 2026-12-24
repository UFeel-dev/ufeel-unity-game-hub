namespace GameHub.Shared.Tests;

public class RhythmChartTests
{
    private const int Rate = 22050;

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void EveryLayerOfAVariedSongIsPlayable(int seed)
    {
        ChartSet charts = RhythmSongs.Charts(seed);

        for (int i = 0; i < DifficultySettings.LayerCount; i++)
        {
            ChartLayer layer = charts.Layer(i);
            Assert.Equal(DifficultySettings.LayerLevel(i), layer.Level, 3);
            AssertPlayable(Enumerable.Range(0, layer.NoteCount).Select(layer.Note), layer.Parameters);
        }

        Assert.True(charts.Layer(20).NoteCount > charts.Layer(4).NoteCount);
        Assert.Contains(Enumerable.Range(0, charts.Layer(20).NoteCount), i => charts.Layer(20).Note(i).IsHold);
    }

    [Fact]
    public void TheNotesOfALayerAreFiledByMeasure()
    {
        ChartSet charts = RhythmSongs.Charts(5);
        ChartLayer layer = charts.LayerFor(9f);

        int counted = 0;
        for (int measure = 0; measure < charts.Analysis.MeasureCount; measure++)
        {
            Assert.Equal(layer.MeasureEnd(measure) - layer.MeasureStart(measure), layer.NotesInMeasure(measure));
            counted += layer.NotesInMeasure(measure);
            for (int i = layer.MeasureStart(measure); i < layer.MeasureEnd(measure); i++)
                Assert.Equal(measure, charts.Analysis.MeasureAt(layer.Note(i).Time + 1e-6));
            if (charts.Analysis.Measure(measure).IsSilent)
                Assert.Equal(0, layer.NotesInMeasure(measure));
        }

        Assert.Equal(layer.NoteCount, counted);
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(0.5f)]
    [InlineData(1.6f)]
    public void AFasterSongIsPlayedWithAnEasierChart(float rate)
    {
        ChartSet charts = RhythmSongs.Charts(3);

        float equivalent = charts.EquivalentLevel(8f, rate);

        Assert.InRange(equivalent, DifficultySettings.MinLevel, DifficultySettings.MaxLevel);
        if (rate == 1f)
            Assert.Equal(8f, equivalent);
        else if (rate > 1f)
            Assert.True(equivalent < 8f, $"{equivalent}");
        else
            Assert.True(equivalent > 8f, $"{equivalent}");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void TheLiveChartFollowsTheLevelAndStaysPlayable(int seed)
    {
        ChartSet charts = RhythmSongs.Charts(seed);
        LiveChart live = new(charts);
        List<NoteData> notes = new();
        double length = charts.Analysis.Length;

        for (double time = 0d; time < length + 1d; time += 0.5)
        {
            float swing = (float)Math.Sin(time * 0.7);
            live.ScheduleUntil(time, 8f + (7f * swing), 1f + (0.5f * swing), notes);
            Assert.All(notes, note => Assert.True(note.Time < time + charts.Analysis.MeasureDuration + 0.01));
        }

        Assert.True(live.IsComplete);
        Assert.Equal(notes.Max(note => note.EndTime), live.LastNoteEnd);
        Assert.All(notes, note => Assert.InRange(note.Level, DifficultySettings.MinLevel, DifficultySettings.MaxLevel));
        AssertPlayable(notes, null);

        int count = notes.Count;
        live.ScheduleUntil(length * 2d, 8f, 1f, notes);
        Assert.Equal(count, notes.Count);
    }

    [Fact]
    public void ASmallChangeOfLevelKeepsTheLayer()
    {
        ChartSet charts = RhythmSongs.Charts(1);
        List<NoteData> steady = new();
        List<NoteData> wobbling = new();
        LiveChart first = new(charts);
        LiveChart second = new(charts);

        for (int measure = 1; measure <= charts.Analysis.MeasureCount; measure++)
        {
            double horizon = charts.Analysis.MeasureTime(measure);
            first.ScheduleUntil(horizon, 6f, 1f, steady);
            second.ScheduleUntil(horizon, measure % 2 == 0 ? 6.3f : 6f, 1f, wobbling);
        }

        Assert.Equal(steady.Select(note => (note.Lane, note.Time)), wobbling.Select(note => (note.Lane, note.Time)));
    }

    [Fact]
    public void APatternNeedsStepsOfFourColumns()
    {
        Assert.Throws<FormatException>(() => Pattern(""));
        Assert.Throws<FormatException>(() => Pattern("100"));
        Assert.Throws<FormatException>(() => Pattern("1020"));
        Assert.Throws<FormatException>(() => Pattern("1000 0000"));

        PatternDefinition pattern = Pattern("1000 1100");
        Assert.Equal("Test", pattern.Name);
        Assert.Equal(2, pattern.MaxStepSize);
        Assert.True(pattern.HasJacks);
        Assert.Equal(pattern.Step(0), pattern.Step(2));
    }

    [Fact]
    public void TheClosestPatternOfTheFamilyFitsTheSpeed()
    {
        PatternCatalogue catalogue = PatternCatalogue.CreateDefault();

        Assert.Equal("Snake", catalogue.ClosestInFamily(PatternFamily.Roll, 2, 10f, 6f)!.Name);
        Assert.Equal("Bounce stair", catalogue.ClosestInFamily(PatternFamily.Roll, 2, 10f, 2f)!.Name);
        Assert.Equal("Stair", catalogue.ClosestInFamily(PatternFamily.Roll, 3, 1f, 3f)!.Name);
        Assert.Null(catalogue.ClosestInFamily(PatternFamily.Hand, 0, 1f, 5f));
    }

    [Fact]
    public void ACatalogueWithOnlyWidePatternsStillGivesNarrowSteps()
    {
        PatternCatalogue catalogue = new(new[] { Pattern("1100 0011") });
        PatternComposer composer = new(catalogue);
        SeededRandom random = new(4);
        DifficultyParameters easy = DifficultyTable.At(1f);

        Assert.Equal(0, composer.LaneMaskFor(0, 1));
        Assert.Equal(0, composer.BurstMaskFor(0, 1));

        composer.BeginMeasure(0, new MeasureShape(4, 2f, 0f, 0.5), easy, random);
        composer.BeginBurst(easy, random);
        composer.Commit(0);

        Assert.Equal(1, LaneMask.Count(composer.LaneMaskFor(0, 1)));
        Assert.Equal(3, LaneMask.Count(composer.LaneMaskFor(1, 3)));
        Assert.Equal(LaneMask.Full, composer.BurstMaskFor(0, 9));
    }

    [Fact]
    public void TheGuardGivesNothingWhenEveryLaneIsHeld()
    {
        PlayabilityGuard guard = new();
        guard.Commit(LaneMask.Full, LaneMask.Full, 0d, 2d, 0.1);

        Assert.Equal(0, guard.Resolve(1, 1d, 0.1, 8));
        Assert.Equal(0, guard.Resolve(1, 1d, 0.1, 4));
        Assert.Equal(1, guard.Resolve(1, 3d, 0.1, 4));
        Assert.Equal(0, PlayabilityGuard.HoldLane(0));
    }

    [Fact]
    public void TheGuardMovesANoteOffABusyLane()
    {
        PlayabilityGuard guard = new();
        guard.Commit(0b0011, 0b0001, 0d, 2d, 0.1);

        int moved = guard.Resolve(0b0001, 1d, 0.1, 4);
        int narrowed = guard.Resolve(LaneMask.Full, 1d, 0.1, 4);

        Assert.Equal(1, LaneMask.Count(moved));
        Assert.False(LaneMask.Contains(moved, 0));
        Assert.Equal(0b1110, narrowed);
        Assert.Equal(2, LaneMask.Count(guard.Resolve(LaneMask.Full, 1d, 0.1, 3)));
    }

    [Fact]
    public void AnEmptySongHasNoMeasures()
    {
        SongAnalysis empty = new(0d, Array.Empty<double>(), new SlotData(0), Array.Empty<MeasureInfo>());

        Assert.Equal(0, empty.MeasureCount);
        Assert.Equal(0d, empty.FirstBeatTime);
        Assert.Equal(0.05, empty.SlotTime(5), 6);
        Assert.Equal(0, empty.MeasureAt(0d));
        Assert.Equal(0f, empty.Strength(0));
        Assert.Equal(OnsetBand.None, empty.Band(-1));
        Assert.Equal(0, empty.SustainSlots(3));
        Assert.Equal(0, ChartSetBuilder.Build(empty, PatternCatalogue.CreateDefault(), 1).LayerFor(5f).NoteCount);
    }

    [Fact]
    public void TheMeasuresContinueBeforeAndAfterTheSong()
    {
        SongAnalysis song = RhythmSongs.Varied(1, 120, 4);

        Assert.Equal(song.FirstBeatTime - song.SlotDuration, song.SlotTime(-1), 6);
        Assert.Equal(song.SlotTime(song.SlotCount - 1) + song.SlotDuration, song.SlotTime(song.SlotCount), 6);
        Assert.Equal(-1, song.MeasureAt(song.FirstBeatTime - 0.1));
        Assert.Equal(5, song.MeasureAt(song.MeasureTime(5) + 0.1));
        for (int measure = 0; measure < 4; measure++)
            Assert.Equal(measure, song.MeasureAt(song.MeasureTime(measure) + 0.1));
    }

    [Theory]
    [InlineData(100)]
    [InlineData(128)]
    [InlineData(150)]
    public void TheTempoAndThePreviewAreFound(double bpm)
    {
        const double length = 50d;
        float[] samples = RhythmSongs.Clicks(bpm, length, Rate, time => time > 25d ? 1f : 0.3f);

        SongDetection song = SongDetector.Detect(RhythmSongs.Listen(samples, Rate).Curves(), length);

        Assert.Equal(bpm, song.Bpm, 0);
        double beat = 60d / bpm;
        Assert.InRange(Math.Abs(Math.IEEERemainder(song.FirstBeat - 0.5, beat)), 0d, 0.03);
        Assert.InRange(song.PreviewStart, 20d, 31d);
    }

    [Fact]
    public void AShortSongIsPreviewedFromItsStart()
    {
        float[] samples = RhythmSongs.Clicks(120, 8d, Rate, _ => 1f);

        Assert.Equal(0d, SongDetector.Detect(RhythmSongs.Listen(samples, Rate).Curves(), 8d).PreviewStart);
    }

    [Fact]
    public void ASongThatStartsMidMeasureIsAlignedOnItsStrongBeat()
    {
        const double length = 24d;
        float[] samples = RhythmSongs.Clicks(120, length, Rate, _ => 1f);

        SongAnalysis song = RhythmSongs.Listen(samples, Rate).Finish(new GridFit(120, 0.5), length);

        double strong = 0.5 + 1d;
        Assert.InRange(Math.Abs(Math.IEEERemainder(song.MeasureTime(1) - strong, 2d)), 0d, 0.03);
    }

    [Fact]
    public void AFewBeatsAreNotAligned()
    {
        double[] beats = { 0.5, 1d, 1.5 };
        float[] flat = new float[10];

        Assert.Same(beats, DownbeatFinder.Align(beats, new OnsetCurves(0.5, flat, flat, flat, flat, flat, flat)));
    }

    [Fact]
    public void FinerSlotsWeighNothing()
    {
        Assert.Equal(0f, BeatGrid.MetricWeight(1));
        Assert.Equal(1f, BeatGrid.MetricWeight(-BeatGrid.SlotsPerMeasure));
        Assert.True(BeatGrid.Fits(6, true));
        Assert.False(BeatGrid.Fits(3, false));
    }

    private static PatternDefinition Pattern(string layout) => new("Test", PatternFamily.Jump, 0, 1f, 0f, 99f, PatternTransforms.None, layout);

    private static void AssertPlayable(IEnumerable<NoteData> notes, DifficultyParameters? parameters)
    {
        double[] free = Enumerable.Repeat(double.NegativeInfinity, LaneMask.LaneCount).ToArray();
        double[] last = free.ToArray();
        double previous = double.NegativeInfinity;
        foreach (NoteData note in notes)
        {
            Assert.InRange(note.Lane, 0, LaneMask.LaneCount - 1);
            Assert.True(note.Time >= previous, $"{note.Time} comes after {previous}");
            Assert.True(note.Time > free[note.Lane], $"The note at {note.Time} overlaps lane {note.Lane}");
            if (parameters != null)
            {
                Assert.True(note.Time - last[note.Lane] >= parameters.MinJack - 1e-6, $"Lane {note.Lane} repeats too fast at {note.Time}");
                Assert.True(free.Count(end => end > note.Time) < parameters.MaxChord, $"Too many holds at {note.Time}");
            }

            previous = note.Time;
            free[note.Lane] = note.EndTime;
            last[note.Lane] = note.EndTime;
        }
    }
}
