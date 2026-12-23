using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class GazeMenuTests
{
    private const float Frame = 1f / 30f;
    private const float Rest = 0.1f;

    private readonly FakeServices services = new();
    private readonly GazeMenuInput gaze = new();

    public GazeMenuTests()
    {
        Look(Rest, 1f);
    }

    [Fact]
    public void AGlanceToASideAndBackStepsOnce()
    {
        Assert.Empty(Look(0.9f, 0.4f));
        Assert.Equal(new[] { GazeAction.Next }, Look(Rest, 1f));
        Assert.Empty(Look(-0.7f, 0.4f));
        Assert.Equal(new[] { GazeAction.Previous }, Look(Rest, 1f));
    }

    [Fact]
    public void ASmallLookAsideDoesNotStep()
    {
        Assert.Empty(Look(Rest + 0.45f, 0.4f));
        Assert.Empty(Look(Rest, 1f));
    }

    [Fact]
    public void SlowDriftNeverSteps()
    {
        List<GazeAction> actions = new();
        for (int i = 1; i <= 100; i++)
            actions.AddRange(Look(Rest + (0.8f * i / 100f), 0.1f));

        Assert.Empty(actions);
    }

    [Fact]
    public void HoldingASideAndComingBackNeverSteps()
    {
        Assert.Empty(Look(0.9f, 3f));
        Assert.Empty(Look(Rest, 3f));
    }

    [Fact]
    public void TheOvershootAfterAGlanceDoesNotStepBack()
    {
        Look(0.9f, 0.4f);

        Assert.Equal(new[] { GazeAction.Next }, Look(-0.4f, 0.2f));
        Assert.Empty(Look(Rest, 2f));
    }

    [Fact]
    public void ClosedEyesOpenOnceTheyReopenAndBlinksDoNothing()
    {
        Assert.Empty(Look(Rest, 0.3f, closed: true));
        Assert.Empty(Look(Rest, 0.5f));
        Assert.Empty(Look(Rest, 1.5f, closed: true));
        Assert.Equal(1f, gaze.CloseProgress);
        Assert.Equal(new[] { GazeAction.Open }, Look(Rest, 1f));
        Assert.Equal(0f, gaze.CloseProgress);
    }

    [Fact]
    public void ADoubleBlinkOpensOnce()
    {
        Assert.Empty(Blink());
        Assert.Equal(new[] { GazeAction.Open }, Blink());
        Assert.Empty(Blink());
        Assert.Empty(Look(Rest, 1f));
    }

    [Fact]
    public void TheEyesNeedNotReopenFullyBetweenTwoBlinks()
    {
        Look(Rest, 0.1f, closed: true, openness: 0.3f);
        Look(Rest, 0.1f, closed: true, openness: 0.6f);
        Look(Rest, 0.1f, closed: true, openness: 0.3f);

        Assert.Equal(new[] { GazeAction.Open }, Look(Rest, 1f));
    }

    [Fact]
    public void BlinksFarApartDoNothing()
    {
        for (int i = 0; i < 4; i++)
        {
            Assert.Empty(Blink());
            Assert.Empty(Look(Rest, 0.6f));
        }
    }

    [Fact]
    public void ABlinkBeforeClosingTheEyesDoesNotOpenTwice()
    {
        Assert.Empty(Blink());
        Assert.Equal(new[] { GazeAction.Back }, Look(Rest, 4f, closed: true));
        Assert.Empty(Look(Rest, 1f));
    }

    [Fact]
    public void ABlinkBeforeAMenuOpensDoesNotCount()
    {
        Blink();
        gaze.Rest();

        Assert.Empty(Blink());
    }

    [Fact]
    public void EyesClosedLongerGoBackOnceWithoutOpening()
    {
        Assert.Equal(new[] { GazeAction.Back }, Look(Rest, 5f, closed: true));
        Assert.Empty(Look(Rest, 1f));
    }

    [Fact]
    public void EyesClosedBeforeAMenuOpensDoNothing()
    {
        gaze.Rest();
        Assert.Empty(Look(Rest, 5f, closed: true));
        Assert.Empty(Look(Rest, 1f));
        Look(Rest, 1.5f, closed: true);
        Assert.Equal(new[] { GazeAction.Open }, Look(Rest, 1f));
    }

    [Fact]
    public void ClosingTheEyesCancelsAGlanceAndReopeningSettlesFirst()
    {
        Look(0.9f, 0.3f);
        Look(0.9f, 0.3f, closed: true);

        Assert.Empty(Look(0.9f, GazeMenuInput.SettleSeconds));
        Assert.Empty(Look(Rest, 1f));
    }

    [Fact]
    public void ThePointRestsAtTheCenterAndFollowsAGlance()
    {
        Look(Rest, Frame, y: 0.2f);
        Assert.Equal((0.5f, 0.6f), gaze.Point);

        Look(Rest + 0.6f, Frame, y: 0.2f);
        Assert.Equal(0.8f, gaze.Point!.Value.X, 3);

        Look(Rest, Frame, tracked: false);
        Assert.Null(gaze.Point);
    }

    private List<GazeAction> Blink()
    {
        List<GazeAction> actions = Look(Rest, 0.15f, closed: true);
        actions.AddRange(Look(Rest, 0.15f));
        return actions;
    }

    private List<GazeAction> Look(float x, float seconds, float y = 0f, bool closed = false, bool tracked = true, float? openness = null)
    {
        float open = openness ?? (closed ? 0f : 1f);
        EyeState eyes = !tracked ? EyeState.None : closed ? EyeState.Tracked | EyeState.LeftClosed | EyeState.RightClosed : EyeState.Tracked;
        services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, EyeTrackingDirection.None, x, y, open, open, eyes);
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
