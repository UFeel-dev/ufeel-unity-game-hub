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
        Assert.Empty(hands.Read(TestHands.None, Size, 0.5f));
    }

    [Fact]
    public void AFastHandFoundAgainIsTheSameHand()
    {
        PlayerHands hands = new();
        int id = Assert.Single(hands.Read(TestHands.Of(TestHands.Hand(1, x: 0.2f)), Size, Frame)).Id;
        hands.Read(TestHands.None, Size, Frame);

        PlayerHand back = Assert.Single(hands.Read(TestHands.Of(TestHands.Hand(2, x: 0.8f)), Size, Frame));

        Assert.Equal(id, back.Id);
        Assert.InRange(back.Position.X, Size.X * 0.2f, Size.X * 0.4f);
    }

    [Fact]
    public void AHandGlidesOnBetweenTwoPictures()
    {
        PlayerHands hands = new();
        HandTrackingResult picture = TestHands.Of(TestHands.Hand(x: 0.5f, speedX: 1f));
        float last = Assert.Single(hands.Read(picture, Size, Frame)).Position.X;
        for (int i = 0; i < 4; i++)
        {
            float next = Assert.Single(hands.Read(picture, Size, Frame)).Position.X;
            Assert.True(next > last, $"{next} after {last}");
            last = next;
        }

        for (int i = 0; i < 20; i++)
            last = Assert.Single(hands.Read(TestHands.None, Size, Frame)).Position.X;
        Assert.InRange(last, Size.X * 0.5f, Size.X * 0.6f);
    }

    [Fact]
    public void AHeldFistPausesARound()
    {
        FakeUiLayers layers = new();
        FirefliesGame game = new(layers, _ => { }, 1);
        layers.Layers["StepsMenu"].Menu.Confirm("Play");
        game.Tick(Frame, Frame);
        Assert.True(game.IsPlaying);
        services.UFeel.HandTracking = TestHands.Of(TestHands.Hand(1, gesture: HandGesture.OpenPalm), TestHands.Hand(2, gesture: HandGesture.Fist));

        int pauses = 0;
        for (float time = 0f; time < 3f; time += Frame)
        {
            services.Clock.Frame++;
            services.Clock.UnscaledTime += Frame;
            pauses += MenuKeys.PauseGesture() ? 1 : 0;
            Assert.True(pauses == 0 || time > 0.9f);
        }

        game.Close();
        Assert.Equal(1, pauses);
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
    public void TheMouseSavesFirefliesAndTheBestScoreIsKept()
    {
        FakeUiLayers layers = new();
        FirefliesGame game = Play(layers);
        Pond twin = new(Size, 1);

        void Move(Vector2 position, bool held)
        {
            layers.Pointer.Screen = position;
            layers.Pointer.Moved = true;
            layers.Pointer.Held = held;
            game.Tick(Frame, Frame);
            twin.Tick(Frame, new[] { new PlayerHand(PlayerHand.MouseId, position, held ? 1f : 0f, held) });
        }

        void Carry(Func<Firefly, Lantern> target)
        {
            Firefly firefly = twin.Fireflies.First(other => twin.LanternAt(other.Position) == null);
            Move(firefly.Position, false);
            Move(firefly.Position, true);
            Firefly caught = twin.Carried(PlayerHand.MouseId)!;
            Vector2 lantern = target(caught).Position;
            for (int i = 0; i < 20; i++)
                Move(lantern, true);
            for (int i = 0; i < 30; i++)
                Move(lantern, false);
        }

        Carry(firefly => twin.Lanterns.First(lantern => lantern.Kind != firefly.Kind));
        Assert.Contains(SoundCue.Fail, services.Sounds.Played);
        Assert.Equal(0, twin.Score);

        Carry(firefly => twin.Lanterns.First(lantern => lantern.Kind == firefly.Kind));
        Assert.Contains(SoundCue.MenuMove, services.Sounds.Played);
        Assert.Contains(SoundCue.Success, services.Sounds.Played);
        Assert.Equal(1, twin.Score);
        Assert.Contains("1", layers.Layers["Fireflies"].Texts);

        for (int i = 0; i < 60 * 30 && !services.Sounds.Played.Contains(SoundCue.Hurt); i++)
            Move(new Vector2(5f, 5f), false);
        Assert.Contains(SoundCue.Hurt, services.Sounds.Played);

        Moth moth = twin.Moths.First(other => other.IsSettled);
        for (int i = 0; i < 60 && !moth.IsChased; i++)
            Move(moth.Position, false);
        Assert.Contains(SoundCue.Hit, services.Sounds.Played);

        while (game.IsPlaying)
            Move(new Vector2(5f, 5f), false);
        Assert.DoesNotContain(moth, twin.Moths);
        Assert.Equal(1, FirefliesGame.Best);
        Assert.Contains("1 firefly", layers.Layers["StepsMenu"].Texts);
        Assert.Contains("New best", layers.Layers["StepsMenu"].Texts);

        layers.Layers["StepsMenu"].Menu.Confirm(0);
        game.Tick(Frame, Frame);
        Assert.True(game.IsPlaying);
        game.Close();
        FirefliesGame again = new(layers, _ => { }, 1);
        Assert.Contains("Best 1", layers.Layers["StepsMenu"].Texts);
        again.Close();
    }

    [Fact]
    public void ALowerScoreKeepsTheBest()
    {
        services.Preferences.SetInt(FirefliesGame.BestKey, 7);
        FakeUiLayers layers = new();
        FirefliesGame game = Play(layers);
        services.UFeel.HandTracking = TestHands.Of(TestHands.Hand(x: 0.9f, y: 0.05f));
        while (game.IsPlaying)
            game.Tick(0.1f, 0.1f);

        Assert.Equal(7, FirefliesGame.Best);
        Assert.Contains("Best 7", layers.Layers["StepsMenu"].Texts);
        game.Close();
    }

    [Fact]
    public void ThePauseStopsTheRound()
    {
        FakeUiLayers layers = new();
        FirefliesGame game = Play(layers);
        services.UFeel.HandTracking = TestHands.Of(TestHands.Hand(x: 0.9f, y: 0.05f));
        game.Tick(1f, 1f);
        game.Tick(0f, 1f);
        Assert.Contains("1:29", layers.Layers["Fireflies"].Texts);
        game.Close();
        Assert.Contains(SoundCue.Start, services.Sounds.Played);
    }

    [Fact]
    public void ANewWindowSizeKeepsTheRound()
    {
        FakeUiLayers layers = new();
        FirefliesGame game = Play(layers);
        FakeUiLayer layer = layers.Layers["Fireflies"];
        layer.Size = new Vector2(2560f, 1080f);
        game.Tick(Frame, Frame);

        FakeUiDrawing drawing = layer.Nodes.OfType<FakeUiDrawing>().Single();
        Assert.Equal(layer.Size, drawing.Rect.Size);
        Assert.True(game.IsPlaying);
        Assert.Contains("0", layer.Texts);
        game.Close();
    }

    [Fact]
    public void ThePondSpreadsOverANewSize()
    {
        Vector2 firefly = pond.Fireflies[0].Position;
        pond.Resize(Size * new Vector2(1.5f, 1f));

        Assert.Equal(Size.X * 1.5f, pond.Size.X);
        Assert.Equal(firefly.X * 1.5f, pond.Fireflies[0].Position.X, 2);
        Assert.Equal(Size.X * 1.5f * 0.5f, Lantern(FireflyKind.Teal).Position.X, 2);
        Hold(20f, At(1, Vector2.Zero));
        Vector2? moth = pond.Moths.Count > 0 ? pond.Moths[0].Position : null;
        pond.Resize(Size);
        Assert.Equal(moth?.X / 1.5f ?? 0f, pond.Moths.Count > 0 ? pond.Moths[0].Position.X : 0f, 1);
    }

    private static FirefliesGame Play(FakeUiLayers layers)
    {
        FirefliesGame game = new(layers, _ => { }, 1);
        layers.Layers["StepsMenu"].Menu.Confirm(0);
        game.Tick(Frame, Frame);
        return game;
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

    [Fact]
    public void TheStepsMenuFollowsAResizedWindow()
    {
        FakeUiLayers layers = new();
        FirefliesGame game = new(layers, _ => { }, 1);
        game.Tick(0.016f, 0.016f);
        foreach (FakeUiLayer layer in layers.Layers.Values)
            layer.Size = new Vector2(1440f, 1080f);
        services.Clock.Frame++;
        game.Tick(0.016f, 0.016f);
        FakeUiNode title = layers.Layers["StepsMenu"].Nodes.First(node => node.Text == "Fireflies");
        game.Close();
        Assert.Equal(720f, title.Rect.Center.X);
    }
}
