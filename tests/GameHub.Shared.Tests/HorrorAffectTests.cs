using GameHub.Horror;
using static HorrorSignals;

public sealed class HorrorAffectTests
{
    [Fact]
    public void BaselineIsTheMedianOfTheSettledHalf()
    {
        HeartBaseline baseline = new();
        baseline.BeginCapture();
        for (int i = 0; i < 30; i++)
            baseline.Observe(i < 15 ? 95f : 64f + (i % 3), 1f);

        Assert.True(baseline.FinishCapture());
        Assert.Equal(65f, baseline.RestingBpm);
    }

    [Fact]
    public void BaselineKeepsTheDefaultWithoutEnoughReadings()
    {
        HeartBaseline baseline = new();
        baseline.BeginCapture();
        baseline.Observe(80f, 1f);
        baseline.Observe(null, 1f);

        Assert.False(baseline.FinishCapture());
        Assert.Equal(HeartBaseline.DefaultRestingBpm, baseline.RestingBpm);
    }

    [Fact]
    public void HeartRateAboveRestReadsAsArousal()
    {
        AffectModel model = new(new HeartBaseline());

        AffectState rest = Run(model, Heart(HeartBaseline.DefaultRestingBpm), 10f);
        Assert.Equal(AffectMood.Calm, rest.Mood);
        Assert.True(rest.Arousal < 0.05f);

        AffectState racing = Run(model, Heart(HeartBaseline.DefaultRestingBpm + AffectModel.HeartRange), 10f);
        Assert.True(racing.Arousal > 0.95f);
        Assert.Equal(AffectMood.Panicked, racing.Mood);
    }

    [Fact]
    public void ArousalRisesFasterThanItFalls()
    {
        AffectModel model = new(new HeartBaseline());
        float high = HeartBaseline.DefaultRestingBpm + AffectModel.HeartRange;

        float afterRise = Run(model, Heart(high), 2f).Arousal;
        Run(model, Heart(high), 20f);
        float afterFall = 1f - Run(model, Heart(HeartBaseline.DefaultRestingBpm), 2f).Arousal;

        Assert.True(afterRise > afterFall * 3f);
    }

    [Fact]
    public void ANeutralFaceDoesNotLowerTheHeartReading()
    {
        float bpm = HeartBaseline.DefaultRestingBpm + (AffectModel.HeartRange / 2f);
        float heartOnly = Run(new AffectModel(new HeartBaseline()), Heart(bpm), 15f).Arousal;
        float withFace = Run(new AffectModel(new HeartBaseline()), Heart(bpm, NeutralFace), 15f).Arousal;

        Assert.Equal(heartOnly, withFace, 3);
    }

    [Fact]
    public void AFearfulFaceRaisesACalmHeartReading()
    {
        FaceReading fearful = new(0f, 0f, 0.9f, 0f, 0f, 0f);
        float calm = Run(new AffectModel(new HeartBaseline()), Heart(HeartBaseline.DefaultRestingBpm), 5f).Arousal;
        float scared = Run(new AffectModel(new HeartBaseline()), Heart(HeartBaseline.DefaultRestingBpm, fearful), 5f).Arousal;

        Assert.True(scared > calm + 0.2f);
    }

    [Fact]
    public void TheFaceAloneDrivesArousalWithoutAHeartRate()
    {
        FaceReading fearful = new(0f, 0.2f, 0.6f, 0f, 0f, 0f);
        AffectState state = Run(new AffectModel(new HeartBaseline()), FaceOnly(fearful), 10f);

        Assert.True(state.Arousal > 0.7f);
        Assert.Null(state.HeartArousal);
        Assert.True(state.Confidence < 0.5f);
    }

    [Fact]
    public void ADarkCameraSilencesTheFace()
    {
        FaceReading fearful = new(0f, 0f, 0.9f, 0f, 0f, 0f);
        AffectSample dark = new(HeartBaseline.DefaultRestingBpm, null, fearful, 0.02f, false);
        AffectState state = Run(new AffectModel(new HeartBaseline()), dark, 5f);

        Assert.True(state.Arousal < 0.05f);
        Assert.Equal(0f, state.FaceWeight);
    }

    [Fact]
    public void ASurprisedFaceStartlesAtOnce()
    {
        FaceReading surprised = new(0f, 1f, 0f, 0f, 0f, 0f);
        AffectModel model = new(new HeartBaseline());
        Run(model, Heart(HeartBaseline.DefaultRestingBpm, NeutralFace), 5f);

        AffectState state = Run(model, Heart(HeartBaseline.DefaultRestingBpm, surprised), 1.5f);

        Assert.True(state.Arousal > 0.6f);
        Assert.True(state.Trend > 0f);
    }

    [Fact]
    public void GapsBetweenWatchReadingsAreBridged()
    {
        AffectModel model = new(new HeartBaseline());
        Run(model, Heart(100f), 5f);

        Run(model, AffectSample.Empty, AffectModel.HeartHoldTime - 1f);
        Assert.Equal(100f, model.Bpm);

        Run(model, AffectSample.Empty, 2f);
        Assert.Null(model.Bpm);
    }

    [Fact]
    public void StressRaisesTheHeartReading()
    {
        AffectSample stressed = new(HeartBaseline.DefaultRestingBpm, 1f, null, -1f, false);
        AffectState state = Run(new AffectModel(new HeartBaseline()), stressed, 10f);

        Assert.Equal(AffectModel.StressWeight, state.Arousal, 2);
    }

    [Fact]
    public void SmilingWhileAgitatedIsAmused()
    {
        FaceReading laughing = new(0.9f, 0f, 0f, 0f, 0f, 0f);
        float bpm = HeartBaseline.DefaultRestingBpm + (AffectModel.HeartRange * 0.6f);
        AffectState state = Run(new AffectModel(new HeartBaseline()), Heart(bpm, laughing), 10f);

        Assert.Equal(AffectMood.Amused, state.Mood);
    }

    [Fact]
    public void TheFaceIsReadFromItsRestingLevel()
    {
        FaceBaseline rest = new();
        for (int i = 0; i < 2 * FaceBaseline.MinSamples; i++)
            rest.Observe(Face(-0.15f, 0.25f), FaceBaseline.SampleInterval);

        AffectState resting = Run(new AffectModel(new HeartBaseline(), rest), FaceOnly(Face(-0.15f, 0.25f)), 10f);
        AffectState tense = Run(new AffectModel(new HeartBaseline(), rest), FaceOnly(Face(-0.15f, 0.7f)), 10f);

        Assert.Equal(0f, resting.Arousal, 3);
        Assert.Equal(0f, resting.Valence, 3);
        Assert.True(tense.Arousal > 0.6f);
    }

    [Fact]
    public void AnExtremeRestingFaceIsLimited()
    {
        FaceBaseline rest = new();
        for (int i = 0; i < FaceBaseline.MinSamples; i++)
            rest.Observe(Face(0.9f, 0.9f), FaceBaseline.SampleInterval);

        Assert.Equal(FaceBaseline.MaxRest, rest.RestingValence);
        Assert.Equal(FaceBaseline.MaxRest, rest.RestingArousal);
    }

    [Fact]
    public void AStartleIsReportedOnceBeforeTheHeartReacts()
    {
        AffectModel model = new(new HeartBaseline());
        AffectSample calm = Heart(HeartBaseline.DefaultRestingBpm, Face(0f, 0f));
        AffectSample scared = Heart(HeartBaseline.DefaultRestingBpm, Face(-0.1f, 0.7f));
        Run(model, calm, 5f);

        int startles = 0;
        for (float t = 0f; t < 1f; t += Step)
            startles += model.Update(scared, Step).Startled ? 1 : 0;

        Assert.Equal(1, startles);
        Assert.True(model.State.Arousal > 0.6f);
        Assert.True(model.State.Fear > 0.6f);
    }

    [Fact]
    public void ALaughIsAmusedAndNeitherFearNorAStartle()
    {
        AffectModel model = new(new HeartBaseline());
        Run(model, FaceOnly(Face(0f, 0f)), 5f);

        bool startled = false;
        for (float t = 0f; t < 4f; t += Step)
            startled |= model.Update(FaceOnly(Face(0.7f, 0.6f)), Step).Startled;

        Assert.False(startled);
        Assert.Equal(AffectMood.Amused, model.State.Mood);
        Assert.True(model.State.Fear < 0.1f);
    }

    [Fact]
    public void ASmileDoesNotHideARacingHeart()
    {
        AffectSample racing = Heart(HeartBaseline.DefaultRestingBpm + AffectModel.HeartRange, Face(0.7f, 0.3f));

        Assert.Equal(AffectMood.Panicked, Run(new AffectModel(new HeartBaseline()), racing, 10f).Mood);
    }

    [Fact]
    public void AFaceComingBackIsNotAStartle()
    {
        AffectModel model = new(new HeartBaseline());
        Run(model, FaceOnly(Face(0f, 0f)), 5f);
        Run(model, AffectSample.Empty, AffectModel.FaceGapTime + 1f);

        Assert.False(model.Update(FaceOnly(Face(0f, 0.7f)), Step).Startled);
    }

    [Fact]
    public void ALongCalmBecomesBored()
    {
        AffectModel model = new(new HeartBaseline());

        Assert.Equal(AffectMood.Calm, Run(model, Heart(HeartBaseline.DefaultRestingBpm), AffectModel.BoredDelay - 1f).Mood);
        Assert.Equal(AffectMood.Bored, Run(model, Heart(HeartBaseline.DefaultRestingBpm), 2f).Mood);
    }

    [Fact]
    public void AShortSpikeDoesNotFlipTheMood()
    {
        AffectModel model = new(new HeartBaseline());
        Run(model, Heart(HeartBaseline.DefaultRestingBpm), 5f);
        float uneasy = HeartBaseline.DefaultRestingBpm + (AffectModel.HeartRange * 0.45f);

        Assert.Equal(AffectMood.Calm, Run(model, Heart(uneasy), 0.6f).Mood);
        Assert.Equal(AffectMood.Uneasy, Run(model, Heart(uneasy), 3f).Mood);
    }
}
