namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class RhythmSettingsTests
{
    private readonly FakeServices services = new();

    [Theory]
    [InlineData(52u)]
    [InlineData(190u)]
    public void TheMonitorPreservesReadingsOutsideTheTempoRange(uint bpm)
    {
        services.UFeel.HeartRate = bpm;
        HeartRateMonitor monitor = new();
        monitor.Tick(0.25f);

        Assert.True(monitor.HasReading);
        Assert.Equal((float)bpm, monitor.SmoothedBpm);
    }

    [Fact]
    public void TheMonitorSmoothsTheHeartRate()
    {
        HeartRateMonitor monitor = new();
        monitor.Tick(0.1f);
        Assert.False(monitor.HasReading);
        Assert.Equal(0f, monitor.Exertion(70f));
        Assert.InRange(monitor.Pulse, 0f, 1f);

        services.UFeel.HeartRate = 80;
        monitor.Tick(0.25f);
        Assert.True(monitor.HasReading);
        Assert.Equal(80f, monitor.SmoothedBpm);

        services.UFeel.HeartRate = 120;
        monitor.Tick(0.25f);
        Assert.InRange(monitor.SmoothedBpm, 81f, 100f);
        for (int i = 0; i < 100; i++)
            monitor.Tick(0.25f);
        Assert.Equal(120f, monitor.SmoothedBpm, 1);
        Assert.Equal(1f, monitor.Exertion(70f), 2);

        services.UFeel.HeartRate = 0;
        monitor.Tick(0.25f);
        Assert.False(monitor.HasReading);
    }

    [Fact]
    public void ThePulseBeatsAtTheHeartRate()
    {
        services.UFeel.HeartRate = 120;
        HeartRateMonitor monitor = new();
        int beats = 0;
        float previous = 0f;
        for (int i = 0; i < 1000; i++)
        {
            monitor.Tick(0.01f);
            if (monitor.Pulse > previous && i > 0)
                beats++;
            previous = monitor.Pulse;
        }

        Assert.InRange(beats, 19, 21);
    }

    [Fact]
    public void TheStatsAverageOnlyTheReadings()
    {
        HeartRateStats stats = new();
        Assert.False(stats.HasReadings);
        Assert.Equal(0f, stats.AverageBpm);

        stats.Record(1f, 0f, false, 3f);
        stats.Record(1f, 100f, true, 4f);
        stats.Record(0.5f, 160f, true, 5f);
        stats.MarkMiss();

        Assert.Equal(120f, stats.AverageBpm, 3);
        Assert.Equal(160f, stats.PeakBpm);
        Assert.Equal(new[] { float.NaN, 100f, 160f }, stats.BpmSeries);
        Assert.Equal(new[] { 3f, 4f, 5f }, stats.LevelSeries);
        Assert.Equal(new[] { 2.5f }, stats.MissTimes);
    }

    [Fact]
    public void TheRestingRateIsTheLowerPartOfTheReadings()
    {
        RestingRate resting = new();
        HeartRateMonitor monitor = new();
        Assert.Equal(DifficultySettings.DefaultRestingBpm, resting.Bpm);
        Observe(resting, monitor, 0, 40);
        Assert.Equal(DifficultySettings.DefaultRestingBpm, resting.Bpm);

        Observe(resting, monitor, 82, 14);
        Assert.Equal(DifficultySettings.DefaultRestingBpm, resting.Bpm);
        Observe(resting, monitor, 82, 1);
        Assert.Equal(82f, resting.Bpm, 1);

        Observe(resting, monitor, 110, 60);
        Assert.Equal(82f, resting.Bpm, 1);
        Observe(resting, monitor, 52, 60);
        Assert.Equal(52f, resting.Bpm, 1);
    }

    [Fact]
    public void TheRestingRateIsSavedOnlyOnceKnown()
    {
        RestingRate resting = new();
        resting.Observe(0.2f, new HeartRateMonitor());
        resting.Save();
        Assert.Equal(DifficultySettings.DefaultRestingBpm, new RestingRate().Bpm);
        Assert.False(services.Preferences.Has("GameHub.RhythmGame.RestingBpm"));

        resting.Adjust(-1, false);
        resting.Adjust(2, true);
        resting.Save();
        Assert.Equal(67f, resting.Bpm);
        Assert.Equal(67f, new RestingRate().Bpm);

        resting.Adjust(100, false);
        Assert.Equal(120f, resting.Bpm);

        resting.Reset();
        Assert.Equal(DifficultySettings.DefaultRestingBpm, resting.Bpm);
        Assert.False(services.Preferences.Has("GameHub.RhythmGame.RestingBpm"));
    }

    [Fact]
    public void TheOptionsStayInTheirRange()
    {
        Assert.Equal(950, RhythmSettings.AdjustScroll(1, false));
        Assert.Equal(951, RhythmSettings.AdjustScroll(1, true));
        Assert.Equal(RhythmSettings.MinScrollTimeMs, RhythmSettings.AdjustScroll(-100, false));
        Assert.Equal(5, RhythmSettings.AdjustOffset(1, false));
        Assert.Equal(4, RhythmSettings.AdjustOffset(-1, true));
        RhythmSettings.SetAudioOffset(-4000);
        Assert.Equal(-RhythmSettings.MaxAudioOffsetMs, RhythmSettings.AudioOffsetMs);
        Assert.Equal(90, RhythmSettings.AdjustFlash(-1, false));
        Assert.Equal(91, RhythmSettings.AdjustFlash(1, true));
        Assert.Equal(NoteStyle.Circles, RhythmSettings.StepNoteStyle(-1));
        Assert.Equal(NoteStyle.Arrows, RhythmSettings.StepNoteStyle(2));
        RhythmSettings.ToggleShowKeys();
        Assert.False(RhythmSettings.ShowKeys);
        RhythmSettings.ToggleShowKeys();
        Assert.True(RhythmSettings.ShowKeys);
        Assert.Equal(RhythmSkin.Standard, RhythmSettings.ToggleSkin());
        Assert.Equal(RhythmSkin.Monitor, RhythmSettings.ToggleSkin());

        RhythmSettings.ResetDefaults();

        Assert.Equal(900, RhythmSettings.ScrollTimeMs);
        Assert.Equal(0, RhythmSettings.AudioOffsetMs);
        Assert.Equal(100, RhythmSettings.FlashPercent);
        Assert.Equal(NoteStyle.Hearts, RhythmSettings.NoteStyle);
    }

    [Fact]
    public void TheSpeedFollowsTheExertion()
    {
        Assert.False(TempoSettings.IsActive);
        Assert.Equal(1f, TempoSettings.Rate(0.5f));

        Assert.Equal(90, TempoSettings.AdjustRest(-2, false));
        Assert.True(TempoSettings.IsActive);
        Assert.Equal(TempoSettings.MaxPercent, TempoSettings.AdjustPeak(400, true));
        Assert.Equal(0.9f, TempoSettings.Rate(-1f), 3);
        Assert.Equal(1.45f, TempoSettings.Rate(0.5f), 3);
        Assert.Equal(2f, TempoSettings.Rate(3f), 3);

        TempoSettings.ResetDefaults();
        TempoSettings.AdjustPeak(1, false);
        Assert.True(TempoSettings.IsActive);
        Assert.Equal(100, TempoSettings.RestPercent);
    }

    [Fact]
    public void OnlyABetterRunReplacesTheRecord()
    {
        Assert.False(SongRecords.Load("song").HasRecord);
        Assert.False(SongRecords.TrySaveBest(Run(5, true)));
        Assert.True(SongRecords.TrySaveBest(Run(5, false)));
        Assert.False(SongRecords.TrySaveBest(Run(5, false)));
        Assert.True(SongRecords.TrySaveBest(Run(9, false)));

        SongRecord record = SongRecords.Load("song");
        Assert.True(record.HasRecord);
        Assert.Equal(Run(9, false).Score, record.Score);
        Assert.Equal(1f, record.Accuracy);
        Assert.Equal(Grade.SS, record.Grade);
        Assert.Equal(4f, record.Base);
        Assert.Equal(2f, record.Scaling);
        Assert.False(SongRecords.Load("other").HasRecord);
    }

    [Fact]
    public void TheResultKeepsTheCountsOfTheRun()
    {
        RunResult result = Run(6, false);

        Assert.Equal(6, result.Count(Judgement.Perfect));
        Assert.Equal(0, result.Count(Judgement.Miss));
        Assert.Equal(6, result.MaxCombo);
        Assert.Equal("Song", result.SongTitle);
        Assert.Equal(5f, new RunSettings(4f, 2f, 70f).Level(0.5f));
    }

    private static RunResult Run(int notes, bool failed)
    {
        ScoreKeeper keeper = new();
        for (int i = 0; i < notes; i++)
            keeper.Apply(new JudgementEvent(0, Judgement.Perfect, 0d, false, true, 4f));
        return new RunResult("song", "Song", keeper, new HeartRateStats(), new RunSettings(4f, 2f, 70f), failed);
    }

    private void Observe(RestingRate resting, HeartRateMonitor monitor, uint bpm, int seconds)
    {
        services.UFeel.HeartRate = bpm;
        monitor.Tick(0.3f);
        for (int i = 0; i < 60; i++)
            monitor.Tick(0.3f);
        for (int i = 0; i < seconds; i++)
            resting.Observe(1f, monitor);
    }
}
