using GameHub.Car;
using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class CarDrivingTests
{
    private const float Frame = 1f / 30f;
    private const float MaxSpeed = 20f;

    private readonly FakeServices services = new();
    private readonly FakeUiLayers layers = new();
    private readonly CarDriving car;

    public CarDrivingTests()
    {
        car = new CarDriving(layers, MaxSpeed, 30f);
        car.Start();
    }

    [Fact]
    public void TheKeysDriveTheCar()
    {
        Drive(0.1f, steering: 1f, throttle: 1f);
        Assert.Equal(1f, car.Wheels);
        Assert.Equal(30f * 0.3f * MathF.PI / 180f, car.TurnRate, 4);
        Assert.False(car.IsBraking);
        Assert.Equal(1, car.Push(10f));
        Assert.Equal(0, car.Push(20f));

        Drive(0.1f, steering: -1f, throttle: -1f);
        Assert.True(car.TurnRate < 0f);
        Assert.Equal(-1, car.Push(5f));
        Assert.Equal(0, car.Push(-10f));

        car.Stop();
        Assert.True(car.IsBraking);
        Assert.Equal(0f, car.Wheels);
    }

    [Fact]
    public void LookingAheadDrivesAndTheKeysWin()
    {
        Look(0.9f, 0f);
        Drive(1.5f);
        Assert.False(car.IsBraking);
        Assert.True(car.Wheels > 0.5f);

        Drive(0.1f, steering: -1f, throttle: -1f);
        Assert.Equal(-1f, car.Wheels);
        Assert.Equal(-1, car.Push(0f));
    }

    [Fact]
    public void LookingDownAnnouncesTheReverseGear()
    {
        Look(0f, 0.9f);
        Drive(GazeDriving.ReverseDelay * 0.6f);
        Assert.True(car.IsBraking);
        Assert.NotEqual(CarPath.StateColor(Gear.Stop), car.Path.Color);
        Drive(GazeDriving.ReverseDelay);
        Assert.Equal(-1, car.Push(0f));
    }

    [Fact]
    public void LookingUpOrDownShiftsInDirectionMode()
    {
        SwitchMode();
        Look(0f, 0f);
        Drive(0.5f);
        Assert.True(car.IsBraking);

        Look(0f, 0f, EyeTrackingDirection.Up);
        Drive(3f);
        Assert.Equal(1, car.Push(0f));

        Look(0f, 0f, EyeTrackingDirection.Right);
        Drive(0.5f);
        Assert.Equal(1f, car.Wheels);
        Look(0f, 0f, EyeTrackingDirection.Right, blinking: true);
        Drive(0.1f);
        Assert.Equal(0f, car.Wheels);
        Assert.Equal(1, car.Push(0f));

        Look(0f, 0f, EyeTrackingDirection.Down);
        Drive(6f);
        Assert.Equal(-1, car.Push(0f));

        SwitchMode();
        Assert.True(car.IsBraking);
    }

    [Fact]
    public void BlinksSeenInAMenuDoNotStopTheCar()
    {
        Look(0f, 0f);
        Drive(1f);
        for (int i = 0; i < 2; i++)
        {
            Look(0f, 0f, blinking: true);
            Drive(0.15f);
            car.Pause();
            Look(0f, 0f);
            Drive(0.15f);
        }

        Drive(0.5f);
        Assert.False(car.IsBraking);
    }

    [Fact]
    public void APausedCarIsNotDriven()
    {
        Drive(0.1f, steering: 1f, throttle: 1f);
        car.Pause();
        Assert.True(car.IsBraking);
        Assert.Equal(0f, car.TurnRate);
    }

    [Fact]
    public void TheEngineFollowsTheSpeed()
    {
        (float idle, float idlePitch) = car.EngineSound(0f);
        (float full, float fullPitch) = car.EngineSound(MaxSpeed);
        Assert.True(full > idle && fullPitch > idlePitch);
        Assert.Equal((full, fullPitch), car.EngineSound(MaxSpeed * 3f));
    }

    private void SwitchMode()
    {
        services.UFeel.EyeTracking = UFeelSnapshot.Initial.EyeTracking;
        services.Keys.Actions.Add(KeyAction.EyeDrivingMode);
        Drive(Frame);
        services.Keys.Actions.Clear();
    }

    private void Drive(float seconds, float steering = 0f, float throttle = 0f)
    {
        for (float time = 0f; time < seconds; time += Frame)
            car.Tick(steering, throttle, 0f, false, Frame);
    }

    private void Look(float x, float y, EyeTrackingDirection directions = EyeTrackingDirection.None, bool blinking = false)
    {
        float openness = blinking ? 0f : 1f;
        services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, directions, x, y, openness, openness, blinking ? EyeState.Tracked | EyeState.LeftClosed | EyeState.RightClosed : EyeState.Tracked);
    }
}
