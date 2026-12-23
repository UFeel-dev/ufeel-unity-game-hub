using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class EyeControlTests
{
    private const float Frame = 1f / 30f;

    private readonly FakeServices services = new();

    public EyeControlTests()
    {
        EyeControl.Reset();
        GameSettings.ToggleEyeControl();
    }

    [Fact]
    public void AMenuTakesEachActionOnce()
    {
        Run(1f, false, EyeControl.Listen);
        Run(1.5f, true, EyeControl.Listen);
        Run(Frame, false, EyeControl.Listen);

        Assert.Equal(GazeAction.Open, EyeControl.Take());
        Assert.Equal(GazeAction.None, EyeControl.Take());
        Assert.Contains(SoundCue.MenuMove, services.Sounds.Played);
    }

    [Fact]
    public void ClosedEyesPauseARoomAndNeverPickInTheMenuItOpens()
    {
        int pauses = 0;
        Run(1f, false, () => pauses += MenuKeys.PauseGesture() ? 1 : 0);
        Run(3.5f, true, () => pauses += MenuKeys.PauseGesture() ? 1 : 0);
        Assert.Equal(1, pauses);

        Run(2f, true, () => Listen(GazeAction.None));
        Run(1f, false, () => Listen(GazeAction.None));
    }

    [Fact]
    public void AGameUsingClosedEyesTurnsThePauseGestureOff()
    {
        EyeControl.Reserve(this);
        Run(5f, true, () => Assert.False(MenuKeys.PauseGesture()));
    }

    [Fact]
    public void NothingIsReadWhileOff()
    {
        GameSettings.ToggleEyeControl();
        Run(1.5f, true, () => Listen(GazeAction.None));
        Run(1f, false, () => Listen(GazeAction.None));
    }

    private static void Listen(GazeAction expected)
    {
        EyeControl.Listen();
        Assert.Equal(expected, EyeControl.Take());
    }

    private void Run(float seconds, bool closed, Action tick)
    {
        EyeState eyes = closed ? EyeState.Tracked | EyeState.LeftClosed | EyeState.RightClosed : EyeState.Tracked;
        services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, EyeTrackingDirection.None, 0f, 0f, eyeState: eyes);
        for (float time = 0f; time < seconds - 1e-4f; time += Frame)
        {
            services.Clock.Frame++;
            services.Clock.UnscaledTime += Frame;
            tick();
            _ = EyeControl.Current;
        }
    }
}
