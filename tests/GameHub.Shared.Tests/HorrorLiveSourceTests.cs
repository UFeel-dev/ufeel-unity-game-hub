using GameHub.Horror;
using GameHub.Shared.Tests;
using UFeel;

public sealed class HorrorLiveSourceTests
{
    [Fact]
    public void NoReadingGivesAnEmptySample()
    {
        AffectSample sample = new LiveAffectSource(new FakeUFeel()).Read(0.1f);

        Assert.Null(sample.Bpm);
        Assert.Null(sample.Stress);
        Assert.Null(sample.Face);
        Assert.False(sample.EyesClosed);
    }

    [Fact]
    public void ReadsHeartFaceAndEyes()
    {
        Dictionary<string, float> probabilities = new() { ["fearful"] = 0.6f, ["happy"] = 0.1f, ["neutral"] = 0.3f };
        FakeUFeel ufeel = new()
        {
            HeartRate = 104,
            HeartRateStress = 0.4f,
            Emotions = new EmotionResult(EmotionStatus.Valid, probabilities, probabilities),
            EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, EyeTrackingDirection.None, eyeState: EyeState.Tracked | EyeState.LeftClosed | EyeState.RightClosed),
        };

        AffectSample sample = new LiveAffectSource(ufeel).Read(0.1f);

        Assert.Equal(104f, sample.Bpm);
        Assert.Equal(0.4f, sample.Stress);
        Assert.Equal(0.6f, sample.Face?.Fearful);
        Assert.Equal(0.1f, sample.Face?.Happy);
        Assert.True(sample.EyesClosed);
    }

    [Fact]
    public void ReadsValenceAndArousal()
    {
        Dictionary<string, float> probabilities = new() { ["neutral"] = 1f };
        FakeUFeel ufeel = new()
        {
            Emotions = new EmotionResult(EmotionStatus.Valid, probabilities, probabilities, affect: new Affect(-0.3f, 0.5f, AffectSource.Model)),
        };

        FaceReading? face = new LiveAffectSource(ufeel).Read(0.1f).Face;

        Assert.Equal(-0.3f, face?.Valence);
        Assert.Equal(0.5f, face?.Arousal);
    }

    [Fact]
    public void IgnoresTheFaceWhileCalibrating()
    {
        Dictionary<string, float> probabilities = new() { ["fearful"] = 0.9f };
        FakeUFeel ufeel = new() { Emotions = new EmotionResult(EmotionStatus.Calibrating, probabilities, probabilities) };

        Assert.Null(new LiveAffectSource(ufeel).Read(0.1f).Face);
    }
}
