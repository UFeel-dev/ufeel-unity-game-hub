using System.Numerics;
using GameHub.Common;
using GameHub.Hub;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class HubMotionTests : IDoorStage
{
    private const float Frame = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly List<string> events = new();
    private readonly DoorSelection selection;

    public HubMotionTests()
    {
        selection = new DoorSelection(this);
    }

    public bool IsRotating { get; private set; }

    public bool AreStairsHidden { get; private set; } = true;

    public bool AreStairsRaised { get; private set; }

    public void RotateTo(int door)
    {
        events.Add($"rotate {door}");
        IsRotating = true;
    }

    public void Lower(int door) => events.Add($"lower {door}");

    public void Lift(int door) => events.Add($"lift {door}");

    public void MoveStairs(bool up)
    {
        events.Add(up ? "stairs up" : "stairs down");
        AreStairsHidden = false;
        AreStairsRaised = false;
    }

    public void Place(int door) => events.Add($"place {door}");

    public void UnloadRoom() => events.Add("unload");

    [Fact]
    public void TheFirstDoorTurnsToTheFrontThenLowers()
    {
        selection.Tick();
        selection.Select(3);
        selection.Tick();
        Expect("rotate 3");
        Assert.False(selection.IsReady(3));

        IsRotating = false;
        selection.Tick();
        Expect("lower 3", "stairs up");
        Assert.False(selection.IsReady(3));
        AreStairsRaised = true;
        Assert.True(selection.IsReady(3));
        Assert.False(selection.IsReady(2));
        selection.Tick();
        Expect();
    }

    [Fact]
    public void AnotherDoorWaitsForTheStairsToGoDown()
    {
        Open(3);
        selection.Select(5);
        Expect("lift 3", "unload", "stairs down");
        selection.Tick();
        Expect();

        AreStairsHidden = true;
        selection.Tick();
        Expect("rotate 5");
    }

    [Fact]
    public void ChangingDoorsWhileTheStairsSinkStillWaits()
    {
        Open(3);
        selection.Select(5);
        events.Clear();
        selection.Select(6);
        Expect();

        AreStairsHidden = true;
        selection.Tick();
        IsRotating = false;
        selection.Tick();
        Expect("rotate 6", "lower 6", "stairs up");
    }

    [Fact]
    public void ChangingDoorsWhileTheCarouselTurnsGoesToTheLastOne()
    {
        selection.Select(3);
        selection.Select(4);
        IsRotating = false;
        selection.Tick();
        Expect("rotate 3", "rotate 4", "lower 4", "stairs up");
    }

    [Fact]
    public void TheOpenDoorStaysWhenItIsChosenAgain()
    {
        Open(3);
        selection.Select(3);
        IsRotating = false;
        selection.Tick();
        Expect("rotate 3", "lower 3", "stairs up");
    }

    [Fact]
    public void APlacedDoorIsThereAtOnce()
    {
        selection.Select(2);
        selection.Place(3);
        Expect("rotate 2", "place 3");
        IsRotating = false;
        AreStairsRaised = true;
        selection.Tick();
        Expect();
        Assert.True(selection.IsReady(3));

        selection.Place(3);
        Expect("place 3");
        selection.Place(4);
        Expect("lift 3", "unload", "place 4");
    }

    [Fact]
    public void TheCarouselAndTheStairsCanBePlaced()
    {
        CarouselMotion carousel = new(8, 0.5f, 30f, true);
        carousel.Place(7);
        Assert.Equal(0f, MathF.IEEERemainder(carousel.AngleOf(7), 360f), 3);
        Assert.True(carousel.Tick(Frame));
        Assert.False(carousel.IsRotatingToDoor);

        StairsMotion stairs = new(new[] { (1f, 0.2f), (1.2f, 0.4f), (1.4f, 0.6f) });
        stairs.Place();
        Assert.True(stairs.Tick(Frame));
        Assert.True(stairs.IsRaised);
    }

    [Fact]
    public void TheCarouselTurnsUntilADoorIsChosen()
    {
        CarouselMotion carousel = new(8, 0.5f, 30f, true);
        Assert.Equal(90f, carousel.AngleOf(2));
        for (int i = 0; i < 600; i++)
            Assert.True(carousel.Tick(Frame));
        Assert.Equal(90f, carousel.AngleOf(0), 1f);

        carousel.RotateTo(7);
        Assert.Equal(45f / 30f, SecondsToTurn(carousel), 1);
        Assert.Equal(0f, MathF.IEEERemainder(carousel.AngleOf(7), 360f), 3);
        Assert.False(carousel.Tick(Frame));
    }

    [Fact]
    public void TheFastKeySpeedsUpTheChosenDoor()
    {
        CarouselMotion carousel = new(4, 0.5f, 30f, false);
        Assert.False(carousel.Tick(Frame));
        services.Keys.Actions.Add(KeyAction.FastCarousel);
        carousel.Tick(Frame);
        services.Keys.Actions.Clear();

        carousel.RotateTo(1);
        Assert.Equal(90f / 150f, SecondsToTurn(carousel), 1);
        services.Keys.Actions.Add(KeyAction.FastCarousel);
        carousel.Tick(Frame);
        services.Keys.Actions.Clear();
        carousel.RotateTo(0);
        Assert.Equal(90f / 30f, SecondsToTurn(carousel), 1);
    }

    [Fact]
    public void TheStairsRiseOneStepAfterTheOtherAndSinkBack()
    {
        StairsMotion stairs = new(new[] { (1f, 0.2f), (1.2f, 0.4f), (1.4f, 0.6f) });
        Assert.True(stairs.IsHidden);
        Assert.False(stairs.Tick(Frame));
        Assert.False(stairs.IsShown(0));
        Assert.Equal(new[] { 0.75f, 0.75f, 0.75f }, Heights(stairs));

        stairs.Rise();
        Assert.True(stairs.Tick(0.04f));
        Assert.True(stairs.IsShown(0));
        Assert.False(stairs.IsShown(1));
        Assert.False(stairs.IsRaised);

        stairs.Tick(1f);
        Assert.True(stairs.IsRaised);
        Assert.Equal(new[] { 1f, 1.2f, 1.4f }, Heights(stairs));

        stairs.Sink();
        Assert.False(stairs.IsRaised);
        stairs.Tick(0.2f);
        Assert.InRange(stairs.HeightOf(0), 0.76f, 0.99f);
        stairs.Tick(1f);
        Assert.True(stairs.IsHidden);
    }

    [Fact]
    public void ARisingStepCarriesTheRiderStandingOnIt()
    {
        StairsBox[] steps = { Step(0f, 0.3f), Step(1f, 0.5f), Step(5f, 0.9f), Step(0f, 0.9f) };
        float[] tops = { 0.2f, 0.35f, 0.5f, 0.7f };

        Assert.Equal(0.2f, StairsMotion.Lift(Rider(0.5f, 0.3f), steps, tops), 3);
        Assert.Equal(0f, StairsMotion.Lift(Rider(3f, 0.3f), steps, tops));
        Assert.Equal(0f, StairsMotion.Lift(Rider(1f, 1.5f), steps, tops));
        Assert.Equal(0f, StairsMotion.Lift(new StairsBox(new Vector3(0f, 0.8f, 3f), new Vector3(0.5f, 1f, 0.5f)), steps, tops));
    }

    private static StairsBox Step(float x, float top) => new(new Vector3(x, top - 0.1f, 0f), new Vector3(1f, 0.2f, 1f));

    private static StairsBox Rider(float x, float foot) => new(new Vector3(x, foot + 0.5f, 0f), new Vector3(0.5f, 1f, 0.5f));

    private static float[] Heights(StairsMotion stairs) => Enumerable.Range(0, 3).Select(step => MathF.Round(stairs.HeightOf(step), 3)).ToArray();

    private static float SecondsToTurn(CarouselMotion carousel)
    {
        float seconds = 0f;
        while (carousel.IsRotatingToDoor && seconds < 60f)
        {
            Assert.True(carousel.Tick(Frame));
            seconds += Frame;
        }

        return seconds;
    }

    private void Open(int door)
    {
        selection.Select(door);
        IsRotating = false;
        selection.Tick();
        AreStairsRaised = true;
        events.Clear();
    }

    private void Expect(params string[] expected)
    {
        Assert.Equal(expected, events);
        events.Clear();
    }
}
