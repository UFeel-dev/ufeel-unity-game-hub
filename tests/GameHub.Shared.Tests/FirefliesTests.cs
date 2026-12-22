using System.Numerics;
using GameHub.Common;
using GameHub.Fireflies;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class FirefliesTests
{
    private const float Frame = 1f / 60f;
    private static readonly Vector2 Size = new(1920f, 1080f);

    private readonly FakeServices services = new();
    private readonly Pond pond = new(Size, 1);

    [Fact]
    public void AFireflyGoesHomeInItsLantern()
    {
        Firefly firefly = pond.Fireflies[0];
        Catch(1, firefly);
        Assert.Same(firefly, pond.Carried(1));

        Drop(1, Lantern(firefly.Kind).Position);

        Assert.Equal(1, pond.Score);
        Assert.Equal(1, Lantern(firefly.Kind).Fireflies);
        Assert.DoesNotContain(firefly, pond.Fireflies);
        Assert.Contains(pond.Events, happened => happened.Kind == PondEventKind.Home);
    }

    [Fact]
    public void AnotherLanternRefusesIt()
    {
        Firefly firefly = pond.Fireflies[0];
        Catch(1, firefly);
        Vector2 wrong = pond.Lanterns.First(lantern => lantern.Kind != firefly.Kind).Position;
        Drop(1, wrong);
        Assert.NotNull(pond.Carried(1));

        for (int i = 0; i < 60 && pond.Carried(1) != null; i++)
            pond.Tick(Frame, new[] { At(1, wrong) });
        Assert.Contains(pond.Events, happened => happened.Kind == PondEventKind.Refused);
        Assert.Equal(0, pond.Score);
        Assert.Contains(firefly, pond.Fireflies);
    }

    [Fact]
    public void EachHandCarriesItsOwn()
    {
        Firefly first = pond.Fireflies[0];
        Firefly second = pond.Fireflies[1];
        pond.Tick(Frame, new[] { At(1, first.Position), At(2, second.Position) });
        pond.Tick(Frame, new[] { At(1, first.Position, true), At(2, second.Position, true) });

        Assert.NotNull(pond.Carried(1));
        Assert.NotNull(pond.Carried(2));
        Assert.NotSame(pond.Carried(1), pond.Carried(2));
    }

    [Fact]
    public void AClosedHandCatchesWhatItReaches()
    {
        pond.Tick(Frame, new[] { At(1, new Vector2(10f, 1070f), true) });
        Assert.Null(pond.Carried(1));

        Firefly firefly = pond.Fireflies[0];
        pond.Tick(Frame, new[] { At(1, firefly.Position + new Vector2(0f, 5f), true) });
        Assert.NotNull(pond.Carried(1));
    }

    [Fact]
    public void ASlippingPinchKeepsTheFirefly()
    {
        Catch(1, pond.Fireflies[0]);
        Vector2 open = new(960f, 400f);
        Hold(0.2f, At(1, open));
        Assert.NotNull(pond.Carried(1));

        pond.Tick(Frame, new[] { At(1, open, true) });
        Hold(0.2f, At(1, open));
        Assert.NotNull(pond.Carried(1));

        Hold(0.1f, At(1, open));
        Assert.Null(pond.Carried(1));
        Assert.Equal(0, pond.Score);
    }

    [Fact]
    public void ALostHandLetsGoAndTheRoundWaits()
    {
        Catch(1, pond.Fireflies[0]);
        Run(0.4f);
        Assert.NotNull(pond.Carried(1));

        Run(0.4f);
        Assert.Null(pond.Carried(1));

        Run(2f);
        Assert.True(pond.IsWaiting);
        float left = pond.TimeLeft;
        Run(5f);
        Assert.Equal(left, pond.TimeLeft);
    }

    [Fact]
    public void MothsDarkenALanternUntilAWave()
    {
        PlayerHand idle = At(1, Size / 2f);
        for (int i = 0; i < 60 * 40 && !pond.Lanterns.Any(lantern => lantern.IsDark); i++)
            pond.Tick(Frame, new[] { idle });

        Lantern dark = pond.Lanterns.First(lantern => lantern.IsDark);
        Firefly firefly = pond.Fireflies.First(candidate => candidate.Kind == dark.Kind);
        Catch(1, firefly);
        Drop(1, dark.Position);
        Assert.Equal(0, dark.Fireflies);

        bool chased = false;
        for (float x = -300f; x <= 300f; x += 40f)
        {
            pond.Tick(Frame, new[] { At(2, dark.Position + new Vector2(x, 60f)) });
            chased |= pond.Events.Any(happened => happened.Kind == PondEventKind.MothChased);
        }

        Assert.True(chased);
        for (int i = 0; i < 60; i++)
            pond.Tick(Frame, new[] { idle });
        Assert.False(dark.IsDark);
    }

    [Fact]
    public void AHandRestingOnAMothChasesIt()
    {
        for (int i = 0; i < 60 * 40 && !pond.Moths.Any(moth => moth.IsSettled); i++)
            pond.Tick(Frame, new[] { At(1, new Vector2(10f, 10f)) });

        Moth settled = pond.Moths.First(moth => moth.IsSettled);
        Hold(0.2f, At(2, settled.Position + new Vector2(50f, 0f)));
        Assert.False(settled.IsChased);

        Hold(0.6f, At(2, settled.Position + new Vector2(50f, 0f)));
        Assert.True(settled.IsChased);
        Assert.True(settled.Velocity.X < 0f);
    }

    [Theory]
    [InlineData(1200f, false)]
    [InlineData(1700f, true)]
    public void OnlyAQuickMoveIsAWave(float speed, bool expected)
    {
        HandTrail trail = new();
        bool waved = false;
        for (float x = 0f; x < 500f; x += speed * Frame)
        {
            trail.Age(Frame);
            trail.Follow(new Vector2(x, 0f));
            waved |= trail.Wave() != null;
        }

        Assert.Equal(expected, waved);
    }

    [Fact]
    public void AHandStaysThroughAShortGap()
    {
        PlayerHands hands = new();
        hands.Read(TestHands.Of(TestHands.Hand(x: 0.5f)), Size, Frame);
        Assert.Equal(Size.X / 2f, Assert.Single(hands.Read(TestHands.None, Size, 0.1f)).Position.X, 1f);

        float back = Assert.Single(hands.Read(TestHands.Of(TestHands.Hand(x: 0.8f)), Size, Frame)).Position.X;
        Assert.InRange(back, Size.X * 0.5f, Size.X * 0.65f);
        Assert.Empty(hands.Read(TestHands.None, Size, 0.3f));
    }

    [Fact]
    public void ASlowHandIsNoWave()
    {
        HandTrail trail = new();
        for (int i = 0; i < 120; i++)
        {
            trail.Age(Frame);
            trail.Follow(new Vector2(i * 10f, 0f));
            Assert.Null(trail.Wave());
        }

        trail.Age(0.4f);
        trail.Follow(new Vector2(1500f, 0f));
        Assert.Null(trail.Wave());
    }

    [Theory]
    [InlineData(3)]
    [InlineData(17)]
    public void FirefliesStayInReachForAWholeRound(int seed)
    {
        Pond round = new(Size, seed);
        PlayerHand idle = At(1, new Vector2(10f, 10f));
        int most = 0;
        while (!round.IsOver)
        {
            round.Tick(Frame, new[] { idle });
            most = Math.Max(most, round.Fireflies.Count);
            Assert.All(round.Fireflies, firefly =>
            {
                Assert.InRange(firefly.Position.X, 0f, Size.X);
                Assert.InRange(firefly.Position.Y, 60f, Size.Y * 0.72f);
            });
        }

        Assert.InRange(most, 9, 10);
    }

    [Fact]
    public void LeavingForTheHubStopsDrawing()
    {
        FakeUiLayers layers = new();
        FirefliesGame game = new(layers, _ => { }, 1);
        services.Flow.HubLoading = game.Close;

        layers.Layers["StepsMenu"].Menu.Confirm(1);
        game.Tick(Frame, Frame);

        Assert.All(layers.Layers.Values, layer => Assert.True(layer.IsClosed));
    }

    [Fact]
    public void ARoundRunsFromTheTitleToTheResults()
    {
        FakeUiLayers layers = new();
        List<bool> cursor = new();
        FirefliesGame game = new(layers, cursor.Add, 1);
        Assert.Contains("Pinch to catch", layers.Layers["StepsMenu"].Texts);

        layers.Layers["StepsMenu"].Menu.Confirm(0);
        game.Tick(Frame, Frame);
        Assert.True(game.IsPlaying);
        Assert.Equal(new[] { true, false }, cursor);

        services.UFeel.HandTracking = TestHands.Of(TestHands.Hand(x: 0.9f, y: 0.05f, feedback: HandFeedback.TopEdge));
        game.Tick(Frame, Frame);
        Assert.Contains("1:30", layers.Layers["Fireflies"].Texts);

        services.UFeel.HandTracking = TestHands.None;
        for (int i = 0; i < 90; i++)
            game.Tick(Frame, Frame);
        Assert.Contains("Show your hands", layers.Layers["Fireflies"].Texts);

        services.UFeel.HandTracking = TestHands.Of(TestHands.Hand(x: 0.9f, y: 0.05f));
        for (int i = 0; i < 60 * 95 && game.IsPlaying; i++)
            game.Tick(Frame, Frame);
        Assert.False(game.IsPlaying);
        Assert.Contains("0 fireflies", layers.Layers["StepsMenu"].Texts);
        Assert.Contains(SoundCue.Win, services.Sounds.Played);

        game.Close();
        Assert.False(HandControl.IsOn);
        Assert.All(layers.Layers.Values, layer => Assert.True(layer.IsClosed));
    }

    [Fact]
    public void TheMousePlaysWithoutAHand()
    {
        FirefliesMouse mouse = new();
        FakeUiPointer pointer = new() { Screen = new Vector2(500f, 500f), Moved = true, Pressed = true, Held = true };
        mouse.Tick(pointer);
        Assert.True(mouse.IsUsed);
        Assert.True(mouse.Hand.IsPinching);
        Assert.Equal(pointer.Screen, mouse.Hand.Position);

        pointer.Held = false;
        mouse.Tick(pointer);
        Assert.False(mouse.Hand.IsPinching);
    }

    private static PlayerHand At(int id, Vector2 position, bool pinching = false) => new(id, position, pinching ? 1f : 0f, pinching);

    private Lantern Lantern(FireflyKind kind) => pond.Lanterns.First(lantern => lantern.Kind == kind);

    private void Catch(int id, Firefly firefly)
    {
        pond.Tick(Frame, new[] { At(id, firefly.Position) });
        pond.Tick(Frame, new[] { At(id, firefly.Position, true) });
    }

    private void Drop(int id, Vector2 position)
    {
        pond.Tick(Frame, new[] { At(id, position, true) });
        pond.Tick(Frame, new[] { At(id, position) });
    }

    private void Hold(float seconds, PlayerHand hand)
    {
        for (float time = 0f; time < seconds; time += Frame)
            pond.Tick(Frame, new[] { hand });
    }

    private void Run(float seconds)
    {
        for (float time = 0f; time < seconds; time += Frame)
            pond.Tick(Frame, Array.Empty<PlayerHand>());
    }
}
