using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class GazeMenuTests
{
    private const float Frame = 0.05f;
    private const float Left = -0.7f;
    private const float Right = 0.7f;
    private const float Middle = 0.1f;

    private readonly FakeServices services = new();
    private readonly GazeMenuInput gaze = new();

    public GazeMenuTests()
    {
        gaze.Toggle();
    }

    [Fact]
    public void LookingToASideStepsThenRepeatsWhileHeld()
    {
        Assert.Equal(new[] { GazeAction.Previous }, Look(Left, 0.5f));
        Assert.Equal(new[] { GazeAction.Previous }, Look(Left, 1f));
        Assert.Equal(new[] { GazeAction.Next }, Look(Right, 0.5f));
    }

    [Fact]
    public void LookingAtTheMiddleOpensOnceTheRingIsFull()
    {
        Assert.Empty(Look(Middle, GazeMenuInput.OpenSeconds - Frame));
        Assert.Equal(new[] { GazeAction.Open }, Look(Middle, 2 * Frame));
    }

    [Fact]
    public void LookingToASideEmptiesTheRing()
    {
        Look(Middle, GazeMenuInput.OpenSeconds - (2 * Frame));
        Look(Right, Frame);

        Assert.Equal(0f, gaze.OpenProgress);
        Assert.Empty(Look(Middle, GazeMenuInput.OpenSeconds - Frame));
    }

    [Fact]
    public void ABlinkKeepsTheRingButClosedEyesEmptyIt()
    {
        Look(Middle, 1f);
        Look(Middle, GazeMenuInput.BlinkSeconds - Frame, closed: true);
        Assert.Equal(new[] { GazeAction.Open }, Look(Middle, GazeMenuInput.OpenSeconds - 1f + Frame));

        Look(Middle, 1.5f);
        Look(Middle, GazeMenuInput.BlinkSeconds + Frame, closed: true);
        Assert.Equal(0f, gaze.OpenProgress);
    }

    [Fact]
    public void TheNextListWaitsBeforeFillingTheRing()
    {
        Assert.Equal(new[] { GazeAction.Open }, Look(Middle, GazeMenuInput.OpenSeconds + Frame));
        Assert.Empty(Look(Middle, GazeMenuInput.RestSeconds + GazeMenuInput.OpenSeconds - (2 * Frame)));
        Assert.Equal(new[] { GazeAction.Open }, Look(Middle, 3 * Frame));
    }

    [Fact]
    public void ThePointShowsTheGazeTheMenuFollows()
    {
        Look(-0.5f, Frame, y: 0.2f);
        Assert.Equal((0.25f, 0.6f), gaze.Point);

        Look(Middle, Frame, closed: true);
        Assert.Null(gaze.Point);

        gaze.Toggle();
        Assert.Null(gaze.Point);
        Assert.Empty(Look(Left, 3f));
    }

    private List<GazeAction> Look(float x, float seconds, float y = 0f, bool closed = false)
    {
        EyeState eyes = closed ? EyeState.Tracked | EyeState.LeftClosed | EyeState.RightClosed : EyeState.Tracked;
        services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, EyeTrackingDirection.None, x, y, eyeState: eyes);
        List<GazeAction> actions = new();
        for (float time = 0f; time < seconds - 1e-4f; time += Frame)
        {
            GazeAction action = gaze.Tick(Frame);
            if (action != GazeAction.None)
                actions.Add(action);
        }

        return actions;
    }
}
