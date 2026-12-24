using GameHub.Car;
using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class GazeDrivingTests
{
    private const float Frame = 1f / 30f;

    private readonly FakeServices services = new();
    private readonly GazeDriving driving = new();

    public GazeDrivingTests()
    {
        Look(0.5f);
    }

    [Fact]
    public void BlinkingTwiceStopsTheCarUntilTheNextDoubleBlink()
    {
        DoubleBlink();
        Look(1f, x: 0.9f);
        Assert.True(driving.IsStopped);
        Assert.Equal(0f, driving.Throttle);
        Assert.Equal(0f, driving.Steering, 2);

        DoubleBlink();
        Look(1f, x: 0.9f);
        Assert.False(driving.IsStopped);
        Assert.Equal(GazeDriving.CruiseShare, driving.Throttle);
        Assert.Equal(1f, driving.Steering, 2);
    }

    [Fact]
    public void ANewDriveForgetsTheLastOne()
    {
        DoubleBlink();
        Assert.True(driving.IsStopped);

        driving.Reset();
        Assert.False(driving.IsStopped);
        Assert.Null(driving.Gaze);
        Assert.Equal(0f, driving.Throttle);
        Assert.Equal(0f, driving.ReverseProgress);
    }

    [Fact]
    public void SingleBlinksKeepDriving()
    {
        for (int i = 0; i < 4; i++)
        {
            Close(0.15f);
            Look(0.7f);
            Assert.False(driving.IsStopped);
            Assert.Equal(GazeDriving.CruiseShare, driving.Throttle);
        }
    }

    [Fact]
    public void ClosedEyesKeepDrivingUntilTheyPauseARoom()
    {
        Close(GazeMenuInput.BackSeconds - 0.1f);
        Assert.Equal(GazeDriving.CruiseShare, driving.Throttle);

        Close(0.2f);
        Assert.Equal(0f, driving.Throttle);
        Look(Frame);
        Assert.False(driving.IsStopped);
        Assert.Equal(GazeDriving.CruiseShare, driving.Throttle);
    }

    [Fact]
    public void LosingTheEyesReleasesTheCar()
    {
        Run(GazeDriving.LostSeconds + 0.1f, EyeState.None, 0f, 0f, 0f);

        Assert.Equal(0f, driving.Throttle);
        Assert.Null(driving.Gaze);
        Assert.False(driving.IsStopped);
    }

    [Fact]
    public void LookingDownBrakesThenReverses()
    {
        Look(0.5f, y: 0.8f);
        Assert.Equal(0f, driving.Throttle);
        Assert.InRange(driving.ReverseProgress, 0.3f, 0.5f);

        Look(1f, y: 0.8f);
        Assert.Equal(-GazeDriving.CruiseShare, driving.Throttle);
        Assert.Equal(0f, driving.ReverseProgress);
    }

    [Fact]
    public void AStoppedCarDoesNotReverse()
    {
        DoubleBlink();
        Look(2f, y: 0.8f);

        Assert.Equal(0f, driving.Throttle);
        Assert.Equal(0f, driving.ReverseProgress);
    }

    [Fact]
    public void ABlinkBeforeAMenuDoesNotCount()
    {
        Close(0.15f);
        Look(0.15f);
        driving.ForgetBlinks();
        Close(0.15f);
        Look(0.5f);

        Assert.False(driving.IsStopped);
    }

    private void DoubleBlink()
    {
        Close(0.15f);
        Look(0.15f);
        Close(0.15f);
        Look(0.15f);
    }

    private void Close(float seconds) => Run(seconds, EyeState.Tracked | EyeState.LeftClosed | EyeState.RightClosed, 0f, 0f, 0f);

    private void Look(float seconds, float x = 0f, float y = 0f) => Run(seconds, EyeState.Tracked, x, y, 1f);

    private void Run(float seconds, EyeState eyes, float x, float y, float openness)
    {
        services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, EyeTrackingDirection.None, x, y, openness, openness, eyes);
        for (float time = 0f; time < seconds - 1e-4f; time += Frame)
            driving.Tick(Frame);
    }
}
