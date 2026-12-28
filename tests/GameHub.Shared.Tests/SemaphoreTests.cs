using System.Numerics;
using GameHub.Common;
using GameHub.Semaphore;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class SemaphoreTests
{
    private const float Frame = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly Harbour harbour = new(1);

    [Fact]
    public void EveryLetterLooksDifferent()
    {
        char[] letters = Enumerable.Range('A', 26).Select(code => (char)code).Where(Signal.Has).ToArray();
        foreach (char letter in letters)
        {
            foreach (char other in letters)
                Assert.Equal(letter == other, Signal.Of(letter).Held(Signal.Of(other).Arms) == (true, true));
        }
    }

    [Fact]
    public void LoweredArmsAreNoLetter()
    {
        foreach (char letter in Enumerable.Range('A', 26).Select(code => (char)code).Where(Signal.Has))
            Assert.NotEqual((true, true), Signal.Of(letter).Held(default));
    }

    [Fact]
    public void FlagsSwingToTheArms()
    {
        Flags flags = new();
        Wave(flags, 0.1f, 20f);
        Wave(flags, Frame, 90f);
        Assert.InRange(flags.Arms.Left, 20f, 45f);

        Wave(flags, 1f, 90f);
        Assert.Equal(90f, flags.Arms.Left, 1f);
    }

    [Fact]
    public void FlagsStayUpWhileAnArmIsBrieflyHidden()
    {
        Flags flags = new();
        Wave(flags, 1f, 90f);
        Wave(flags, 0.2f, 90f, 0.1f);
        Assert.Equal(90f, flags.Arms.Left, 1f);

        Wave(flags, 1.5f, 90f, 0.1f);
        Assert.Equal(0f, flags.Arms.Left, 1f);
    }

    [Fact]
    public void FlagsTakeTheShortWayAround()
    {
        Flags flags = new();
        Wave(flags, 1f, 170f);
        for (int i = 0; i < 60; i++)
        {
            Wave(flags, Frame, -170f);
            Assert.InRange(flags.Arms.Left, 169f, 191f);
        }
    }

    [Fact]
    public void EitherArmMayHoldAFlag()
    {
        Assert.Equal((true, true), Signal.Of('D').Held(new Arms(180f, 0f)));
        Assert.Equal((true, true), Signal.Of('D').Held(new Arms(0f, -175f)));
        Assert.Equal((true, true), Signal.Of('R').Held(new Arms(70f, 110f)));
        Assert.Equal((true, false), Signal.Of('R').Held(new Arms(90f, 20f)));
    }

    [Fact]
    public void WordsCanBeSignalled()
    {
        Assert.All(SignalWords.All, word =>
        {
            Assert.All(word, letter => Assert.True(Signal.Has(letter), $"{letter} in {word}"));
            Assert.DoesNotContain(word.Zip(word.Skip(1)), pair => pair.First == pair.Second);
            Assert.InRange(word.Length, 3, SignalWords.Longest);
        });
        Assert.Equal(SignalWords.All.Count, SignalWords.All.Distinct().Count());
    }

    [Fact]
    public void WordsGrowAndDoNotRepeat()
    {
        SignalWords words = new(new Random(5));
        Assert.All(Enumerable.Range(0, 3).Select(words.Next), word => Assert.Equal(3, word.Length));
        Assert.All(Enumerable.Range(7, 5).Select(words.Next), word => Assert.InRange(word.Length, 4, 5));
        List<string> late = Enumerable.Range(12, 40).Select(words.Next).ToList();
        Assert.Contains(late, word => word.Length >= 6);
        for (int i = 1; i < late.Count; i++)
            Assert.DoesNotContain(late[i], late.Skip(Math.Max(0, i - 6)).Take(Math.Min(6, i)));
    }

    [Fact]
    public void AShipDocksWhenItsWordIsSignalled()
    {
        List<HarbourEvent> events = SignalOneShip();

        Assert.Equal(1, harbour.Docked);
        Assert.Equal(3, events.Count(happened => happened == HarbourEvent.LetterSent));
        Assert.Equal(HarbourEvent.ShipDocked, events[^1]);
        Assert.Equal(ShipState.Docking, harbour.Ships[0].State);
    }

    [Fact]
    public void AShortGestureSendsNothing()
    {
        Arrive();
        Arms arms = harbour.Target!.Value.Arms;
        Run(Harbour.HoldSeconds * 0.6f, arms);
        Assert.InRange(harbour.Hold, 0.4f, 0.8f);

        Run(0.5f, new Arms(-60f, -60f));
        Assert.Equal(0f, harbour.Hold);
        Assert.Equal(0, harbour.Active!.Sent);
    }

    [Fact]
    public void ThreeShipsOnTheRocksEndTheRound()
    {
        int lost = 0;
        for (int i = 0; i < 60 * 200 && !harbour.IsOver; i++)
        {
            harbour.Tick(Frame, default(Arms));
            lost += harbour.Events.Count(happened => happened == HarbourEvent.ShipLost);
        }

        Assert.True(harbour.IsOver);
        Assert.Equal(Harbour.MaxLosses, lost);
        Assert.Equal(Harbour.MaxLosses, harbour.Losses);
    }

    [Fact]
    public void TimeStopsWithoutAPlayer()
    {
        Assert.True(harbour.IsWaiting);
        Arrive();
        Run(1.1f, null);
        Assert.True(harbour.IsWaiting);

        float left = harbour.Active!.TimeLeft;
        Run(5f, null);
        Assert.Equal(left, harbour.Active!.TimeLeft);

        Run(0.1f, default(Arms));
        Assert.False(harbour.IsWaiting);
        Assert.True(harbour.Active!.TimeLeft < left);
    }

    [Fact]
    public void TheFlagsShowLaterWithEachShip()
    {
        Assert.Equal(0f, harbour.HintDelay);
        for (int i = 0; i < 4; i++)
            SignalOneShip();

        Arrive();
        Assert.True(harbour.HintDelay > 0f);
        Assert.False(harbour.ShowsHint);
        Run(harbour.HintDelay + 0.1f, default(Arms));
        Assert.True(harbour.ShowsHint);
    }

    [Fact]
    public void AHiddenArmCountsAsLowered()
    {
        Body body = TestBodies.Of(90f, 120f, visibility: 0.2f).Body!;
        Arms arms = Arms.From(body);
        Assert.True(Arms.Hidden(body));
        Assert.Equal(0f, arms.Left);
        Assert.Equal(0f, arms.Right);
    }

    [Fact]
    public void TheMouseMovesTheArmOnItsSide()
    {
        SignallerMouse mouse = new();
        Vector2 chest = new(960f, 640f);
        mouse.Tick(new FakeUiPointer { Screen = chest + new Vector2(300f, 0f), Moved = true }, chest);
        mouse.Tick(new FakeUiPointer { Screen = chest + new Vector2(-SignalDrawing.ShoulderReach, -300f), Moved = true }, chest);

        Assert.True(mouse.IsUsed);
        Assert.Equal(180f, mouse.Arms.Left, 3);
        Assert.Equal(90f, mouse.Arms.Right, 3);
    }

    [Fact]
    public void LeavingForTheHubStopsDrawing()
    {
        FakeUiLayers layers = new();
        SemaphoreGame game = new(layers, _ => { }, 1);
        services.Flow.HubLoading = game.Close;

        layers.Layers["StepsMenu"].Menu.Confirm(1);
        game.Tick(Frame, Frame);

        Assert.All(layers.Layers.Values, layer => Assert.True(layer.IsClosed));
    }

    [Fact]
    public void ANewWindowSizeKeepsTheRound()
    {
        FakeUiLayers layers = new();
        SemaphoreGame game = new(layers, _ => { }, 1);
        layers.Layers["StepsMenu"].Menu.Confirm(0);
        game.Tick(Frame, Frame);
        FakeUiLayer layer = layers.Layers["Semaphore"];
        layer.Size = new Vector2(2560f, 1080f);
        game.Tick(Frame, Frame);

        Assert.Equal(layer.Size, layer.Nodes.OfType<FakeUiDrawing>().Single().Rect.Size);
        Assert.True(game.IsPlaying);
        game.Close();
    }

    [Fact]
    public void ARoundRunsFromTheTitleToTheResults()
    {
        FakeUiLayers layers = new();
        List<bool> cursor = new();
        SemaphoreGame game = new(layers, cursor.Add, 1);
        Assert.Contains("Copy the flags", layers.Layers["StepsMenu"].Texts);
        Assert.True(HandControl.IsOn);

        layers.Layers["StepsMenu"].Menu.Confirm(0);
        game.Tick(Frame, Frame);
        Assert.True(game.IsPlaying);
        Assert.False(HandControl.IsOn);
        Assert.Equal(new[] { true, false }, cursor);
        game.Tick(Frame, Frame);
        Assert.Contains("Step into view", layers.Layers["Semaphore"].Texts);

        services.UFeel.BodyTracking = TestBodies.Of(0f, 0f, feedback: BodyFeedback.TooClose);
        game.Tick(Frame, Frame);
        Assert.Contains("Step back", layers.Layers["Semaphore"].Texts);

        services.UFeel.BodyTracking = TestBodies.Of(0f, 0f);
        for (int i = 0; i < 60 * 200 && game.IsPlaying; i++)
            game.Tick(Frame, Frame);
        Assert.False(game.IsPlaying);
        Assert.Contains("0 ships saved", layers.Layers["StepsMenu"].Texts);
        Assert.Contains(SoundCue.Win, services.Sounds.Played);
        Assert.True(HandControl.IsOn);

        game.Close();
        Assert.False(HandControl.IsOn);
        Assert.All(layers.Layers.Values, layer => Assert.True(layer.IsClosed));
    }

    [Fact]
    public void ASavedShipIsKeptAsTheBest()
    {
        FakeUiLayers layers = new();
        SemaphoreGame game = new(layers, _ => { }, 1);
        layers.Layers["StepsMenu"].Menu.Confirm(0);
        game.Tick(Frame, Frame);

        FakeUiLayer screen = layers.Layers["Semaphore"];
        for (int i = 0; i < 60 * 30 && harbour.Docked == 0; i++)
        {
            Arms arms = harbour.Target?.Arms ?? default;
            services.UFeel.BodyTracking = TestBodies.Of(arms.Left, arms.Right);
            game.Tick(Frame, Frame);
            harbour.Tick(Frame, arms);
        }

        Assert.Equal(1, harbour.Docked);
        Assert.Equal(3, services.Sounds.Played.Count(cue => cue == SoundCue.MenuConfirm));
        Assert.Contains(SoundCue.Success, services.Sounds.Played);
        Assert.Contains("ship", screen.Texts);
        Assert.Contains("1", screen.Texts);

        services.UFeel.BodyTracking = TestBodies.Of(0f, 0f);
        for (int i = 0; i < 60 * 200 && game.IsPlaying; i++)
            game.Tick(Frame, Frame);
        Assert.Contains(SoundCue.Hurt, services.Sounds.Played);
        Assert.Equal(1, SemaphoreGame.Best);
        Assert.Contains("1 ship saved", layers.Layers["StepsMenu"].Texts);
        Assert.Contains("New best", layers.Layers["StepsMenu"].Texts);
        game.Close();

        SemaphoreGame again = new(layers, _ => { }, 1);
        Assert.Contains("Best 1", layers.Layers["StepsMenu"].Texts);
        again.Tick(Frame, Frame);
        again.Close();
    }

    [Fact]
    public void TheMouseSignalsWithoutACamera()
    {
        services.Preferences.SetInt(SemaphoreGame.BestKey, 4);
        FakeUiLayers layers = new();
        SemaphoreGame game = new(layers, _ => { }, 1);
        layers.Layers["StepsMenu"].Menu.Confirm(0);
        game.Tick(Frame, Frame);
        layers.Pointer.Moved = true;
        layers.Pointer.Screen = new Vector2(1300f, 640f);
        game.Tick(Frame, Frame);
        Assert.DoesNotContain("Step into view", layers.Layers["Semaphore"].Texts);

        game.Tick(0f, Frame);
        for (int i = 0; i < 60 * 200 && game.IsPlaying; i++)
            game.Tick(Frame, Frame);
        Assert.Equal(4, SemaphoreGame.Best);
        Assert.Contains("Best 4", layers.Layers["StepsMenu"].Texts);
        game.Close();
    }

    [Fact]
    public void FlagsWithoutABodyGoDown()
    {
        Flags flags = new();
        flags.Tick(1f, new Arms(90f, 45f), null);
        Assert.Equal(90f, flags.Arms.Left, 1f);

        flags.Tick(2f, null, null);
        flags.Tick(2f, null, null);
        Assert.Equal(0f, flags.Arms.Left, 1f);
    }

    private static void Wave(Flags flags, float seconds, float angle, float visibility = 1f)
    {
        Body body = TestBodies.Of(angle, angle, visibility).Body!;
        for (float time = 0f; time < seconds - 1e-4f; time += Frame)
            flags.Tick(Frame, Arms.From(body), body);
    }

    private List<HarbourEvent> SignalOneShip()
    {
        Arrive();
        List<HarbourEvent> events = new();
        for (int i = 0; i < 60 * 20 && harbour.Active != null; i++)
        {
            harbour.Tick(Frame, harbour.Target!.Value.Arms);
            events.AddRange(harbour.Events);
        }

        return events;
    }

    private void Arrive()
    {
        for (int i = 0; i < 300 && harbour.Active == null; i++)
            harbour.Tick(Frame, default(Arms));
        Assert.NotNull(harbour.Active);
    }

    private void Run(float seconds, Arms? arms)
    {
        for (int i = 0; i < (int)MathF.Round(seconds / Frame); i++)
            harbour.Tick(Frame, arms);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(0.1f)]
    [InlineData(0.5f)]
    [InlineData(0.95f)]
    public void ASavedShipPassesInFrontOfTheLighthouseRocks(float approach)
    {
        Vector2 size = new(1920f, 1080f);
        const float rocksLeft = 1460f;
        for (float progress = 0f; progress <= 1f; progress += 0.02f)
        {
            (Vector2 position, float scale, _) = ShipCourse.Leaving(size, approach, progress);
            if (position.X + (142f * scale) >= rocksLeft)
                Assert.True(position.Y > 712f, $"{approach} {progress} {position}");
        }

        (Vector2 end, float endScale, float heading) = ShipCourse.Leaving(size, approach, 1f);
        Assert.True(end.X - (126f * endScale) > size.X);
        Assert.Equal(1f, heading);
    }
}
