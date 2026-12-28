using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class HandControlTests
{
    private const float Frame = 1f / 30f;

    private readonly FakeServices services = new();

    public HandControlTests()
    {
        GameSettings.ToggleHandControl();
    }

    [Fact]
    public void ARaisedHandAloneDoesNothing()
    {
        Show(3f, TestHands.Hand(pinching: true, pinches: 1));

        Assert.False(HandControl.IsAwake);
        Assert.Null(HandControl.Point);
        Assert.False(HandControl.Pressed);
    }

    [Fact]
    public void AnOpenPalmWakesAfterTheHold()
    {
        Show(0.5f, TestHands.Hand(gesture: HandGesture.OpenPalm));
        Assert.False(HandControl.IsAwake);
        Assert.InRange(HandControl.Current.WakeProgress, 0.7f, 0.95f);

        Show(0.2f, TestHands.Hand(gesture: HandGesture.OpenPalm));
        Assert.True(HandControl.IsAwake);
        Assert.Equal((0.5f, 0.5f), HandControl.Point);
    }

    [Fact]
    public void APinchPressesOnceWhereTheFingersStartedToClose()
    {
        Wake();
        Show(1f, TestHands.Hand(x: 0.3f));
        Show(Frame, TestHands.Hand(x: 0.31f, pinch: 0.7f));
        Show(Frame, TestHands.Hand(x: 0.32f, pinch: 1f, pinching: true, pinches: 1));

        Assert.True(HandControl.Pressed);
        Assert.True(HandControl.Held);
        Assert.Equal(0.3f, HandControl.Point!.Value.X, 3);

        Show(Frame, TestHands.Hand(x: 0.32f, pinch: 1f, pinching: true, pinches: 1));
        Assert.False(HandControl.Pressed);
        Assert.True(HandControl.Held);
    }

    [Fact]
    public void AHandShiftingAsItPinchesStillPressesWhereItAimed()
    {
        Wake();
        Show(1f, TestHands.Hand(y: 0.65f));
        Show(Frame, TestHands.Hand(y: 0.7f, pinch: 1f, pinching: true, pinches: 1));

        Assert.True(HandControl.Pressed);
        Assert.Equal(0.65f, HandControl.Point!.Value.Y, 3);

        Show(1f, TestHands.Hand(y: 0.8f, pinch: 1f, pinching: true, pinches: 1));
        Assert.Equal(0.75f, HandControl.Point!.Value.Y, 3);
    }

    [Fact]
    public void ThePointerGlidesToWhereTheHandMoved()
    {
        Wake();
        Show(Frame, TestHands.Hand(x: 0.7f));
        Assert.InRange(HandControl.Point!.Value.X, 0.52f, 0.68f);

        Show(0.5f, TestHands.Hand(x: 0.7f));
        Assert.Equal(0.7f, HandControl.Point!.Value.X, 3);
    }

    [Fact]
    public void AFistNeverHoldsThePointerBack()
    {
        Wake();
        Show(0.2f, TestHands.Hand(x: 0.6f, pinch: 0.8f, gesture: HandGesture.Fist));
        Assert.InRange(HandControl.Point!.Value.X, 0.58f, 0.6f);
    }

    [Fact]
    public void ThePointerCatchesUpGentlyAfterAnAlmostPinch()
    {
        Wake();
        Show(0.2f, TestHands.Hand(x: 0.7f, pinch: 0.8f));
        Assert.Equal(0.5f, HandControl.Point!.Value.X, 3);

        Show(Frame, TestHands.Hand(x: 0.7f));
        Assert.InRange(HandControl.Point!.Value.X, 0.5f, 0.56f);
        Show(1f, TestHands.Hand(x: 0.7f));
        Assert.Equal(0.7f, HandControl.Point!.Value.X, 3);
    }

    [Fact]
    public void AShortGapKeepsThePointerOnTheSameHand()
    {
        Wake();
        Show(0.1f, TestHands.Hand(id: 2, x: 0.9f));
        Assert.Equal(0.5f, HandControl.Point!.Value.X, 3);

        Show(0.4f, TestHands.Hand(id: 2, x: 0.9f));
        Assert.Equal(0.9f, HandControl.Point!.Value.X, 3);
    }

    [Fact]
    public void APinchBetweenTwoReadsStillPresses()
    {
        Wake();
        Show(Frame, TestHands.Hand(pinches: 1));

        Assert.True(HandControl.Pressed);
        Assert.False(HandControl.Held);
    }

    [Fact]
    public void DraggingWhilePinchingSteps()
    {
        Wake();
        Show(Frame, TestHands.Hand(x: 0.5f, pinching: true, pinches: 1));
        Show(Frame, TestHands.Hand(x: 0.41f, pinching: true, pinches: 1));
        Assert.Equal(-2, HandControl.DragSteps);

        Show(Frame, TestHands.Hand(x: 0.41f, pinching: true, pinches: 1));
        Assert.Equal(0, HandControl.DragSteps);

        Show(1f, TestHands.Hand(x: 0.41f, pinching: true, pinches: 1));
        Assert.Equal(0.41f, HandControl.Point!.Value.X, 3);
    }

    [Fact]
    public void AHeldFistGoesBackOnce()
    {
        Wake();
        Assert.Equal(0, CountBacks(0.7f));
        Show(Frame, TestHands.Hand());
        Assert.Equal(1, CountBacks(3f));
    }

    [Fact]
    public void TheHandSleepsOnceOutOfView()
    {
        Wake();
        Show(2.5f);
        Assert.True(HandControl.IsAwake);
        Assert.Null(HandControl.Point);

        Show(Frame, TestHands.Hand(id: 2, x: 0.7f));
        Assert.Equal(0.7f, HandControl.Point!.Value.X);

        Show(3.2f);
        Assert.False(HandControl.IsAwake);
    }

    [Fact]
    public void TheMouseTakesOverForASecond()
    {
        Wake();
        HandControl.YieldToMouse();
        Show(0.5f, TestHands.Hand());
        Assert.Null(HandControl.Point);

        Show(0.6f, TestHands.Hand());
        Assert.NotNull(HandControl.Point);
    }

    [Fact]
    public void NothingIsReadOffOrOutsideMenus()
    {
        Wake();
        GameSettings.ToggleHandControl();
        Show(Frame, TestHands.Hand(pinching: true, pinches: 1));
        Assert.False(HandControl.IsAwake);
        Assert.False(HandControl.Pressed);

        object game = new();
        HandControl.Require(game);
        Wake();
        Assert.True(HandControl.IsAwake);
        services.Clock.Frame += 5;
        Assert.False(HandControl.IsAwake);
        HandControl.Release(game);
        Assert.False(HandControl.IsOn);
    }

    [Theory]
    [InlineData(true, UFeelStatus.CameraUnavailable, false, HandFeedback.None, "No camera")]
    [InlineData(true, UFeelStatus.Ok, false, HandFeedback.None, "Show an open hand")]
    [InlineData(true, UFeelStatus.Ok, true, HandFeedback.TooFar, "Come closer")]
    [InlineData(true, UFeelStatus.Ok, true, HandFeedback.TooClose, "Move back")]
    [InlineData(true, UFeelStatus.Ok, true, HandFeedback.None, "Open your hand")]
    [InlineData(false, UFeelStatus.Ok, false, HandFeedback.None, "No camera")]
    public void TheCornerViewSaysWhatToDo(bool available, UFeelStatus status, bool shown, HandFeedback feedback, string expected)
    {
        services.UFeel.IsAvailable = available;
        services.UFeel.FrameStatus = status;
        FakeUiLayer layer = new();
        HandControlView view = new(layer);
        Show(Frame, shown ? new[] { TestHands.Hand(feedback: feedback) } : Array.Empty<Hand>());
        view.Tick();

        Assert.Equal(new[] { expected }, layer.Texts);
    }

    [Fact]
    public void TheCornerViewIsHiddenOutsideMenus()
    {
        FakeUiLayer layer = new();
        HandControlView view = new(layer);
        services.Clock.Frame += 5;
        view.Tick();

        Assert.False(layer.Nodes.Single().Visible);
    }

    [Fact]
    public void PointingBesideAListScrollsIt()
    {
        HandListScroll scroll = new();
        Assert.Equal(0, scroll.Tick(1f, false, true));

        Wake();
        Assert.Equal(0, scroll.Tick(0.2f, false, true));
        Assert.Equal(1, scroll.Tick(0.2f, false, true));
        Assert.Equal(0, scroll.Tick(0.2f, false, false));
        Assert.Equal(-1, scroll.Tick(0.4f, true, false));
    }

    [Fact]
    public void AFistPausesARoomWithoutMovingAPointer()
    {
        int pauses = Watch(1f, HandGesture.OpenPalm);
        Assert.Null(HandControl.Point);
        Assert.False(HandControl.IsAwake);
        pauses += Watch(3f, HandGesture.Fist);

        Assert.Equal(1, pauses);
    }

    [Fact]
    public void AGameUsingTheHandsTurnsThePauseGestureOff()
    {
        HandControl.Reserve(this);
        Assert.Equal(0, Watch(1f, HandGesture.OpenPalm) + Watch(3f, HandGesture.Fist));

        HandControl.Unreserve(this);
        Assert.Equal(1, Watch(1f, HandGesture.OpenPalm) + Watch(3f, HandGesture.Fist));
    }

    private int Watch(float seconds, HandGesture gesture)
    {
        services.UFeel.HandTracking = TestHands.Of(TestHands.Hand(gesture: gesture));
        int pauses = 0;
        for (float time = 0f; time < seconds; time += Frame)
        {
            services.Clock.Frame++;
            services.Clock.UnscaledTime += Frame;
            if (MenuKeys.PauseGesture())
                pauses++;
        }

        return pauses;
    }

    private int CountBacks(float seconds)
    {
        int backs = 0;
        for (float time = 0f; time < seconds; time += Frame)
        {
            Show(Frame, TestHands.Hand(gesture: HandGesture.Fist));
            if (MenuKeys.Back())
                backs++;
        }

        return backs;
    }

    private void Wake() => Show(0.8f, TestHands.Hand(gesture: HandGesture.OpenPalm));

    private void Show(float seconds, params Hand[] hands)
    {
        services.UFeel.HandTracking = hands.Length > 0 ? TestHands.Of(hands) : TestHands.None;
        for (float time = 0f; time < seconds - 1e-4f; time += Frame)
        {
            services.Clock.Frame++;
            services.Clock.UnscaledTime += Frame;
            HandControl.Listen();
            _ = HandControl.Current;
        }
    }
}
