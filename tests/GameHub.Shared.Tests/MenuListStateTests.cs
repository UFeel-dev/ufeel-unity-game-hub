using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class MenuListStateTests : IMenuListView
{
    private const float Frame = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly FakePointer mouse = new();
    private readonly MenuListState list;
    private float[] distances = { 9f, 9f, 9f };
    private (bool Above, bool Below) beyond;
    private bool isUnder;
    private int snaps;

    public MenuListStateTests()
    {
        EyeControl.Reset();
        list = new MenuListState(this, 3);
        list.SetItems(Entries(5), 0);
    }

    public void Refresh(bool snap) => snaps += snap ? 1 : 0;

    public bool IsUnder(IPointer mouse) => isUnder;

    public float DistanceTo(int row, IPointer mouse) => distances[row];

    public (bool Above, bool Below) PointsBeyond(IPointer mouse) => beyond;

    [Fact]
    public void TheWindowFollowsTheSelection()
    {
        list.Select(3);
        Assert.Equal((3, 1), (list.Selected, list.First));
        list.Select(2);
        Assert.Equal(1, list.First);
        list.Select(0);
        Assert.Equal(0, list.First);
        list.Select(99);
        Assert.Equal((4, 2), (list.Selected, list.First));
        Assert.Equal("4", list.EntryAt(2)!.Value.Label);
        Assert.Equal(1, snaps);

        list.SetItems(Entries(2), 9);
        Assert.Equal((1, 0, 2), (list.Selected, list.First, snaps));
        Assert.Null(list.EntryAt(2));
        list.SetItem(1, new MenuEntry("new"));
        Assert.Equal("new", list.EntryAt(1)!.Value.Label);
    }

    [Fact]
    public void SteppingWrapsAround()
    {
        Assert.Equal(MenuAction.Moved, list.Step(-1));
        Assert.Equal(4, list.Selected);
        list.Step(1);
        Assert.Equal(0, list.Selected);

        list.SetItems(Entries(1), 0);
        Assert.Equal(MenuAction.None, list.Step(1));
        Assert.Equal(new[] { SoundCue.MenuMove, SoundCue.MenuMove }, services.Sounds.Played);
    }

    [Theory]
    [InlineData(MenuKey.Down, MenuAction.Moved)]
    [InlineData(MenuKey.Up, MenuAction.Moved)]
    [InlineData(MenuKey.Left, MenuAction.Decrease)]
    [InlineData(MenuKey.Right, MenuAction.Increase)]
    public void AHeldArrowRepeatsAfterADelay(MenuKey key, MenuAction action)
    {
        Assert.Equal(MenuAction.None, Tick());
        services.Keys.Down.Add(key);
        Assert.Equal(action, Tick());
        Assert.Equal(0, Count(action, 0.3f));
        Assert.InRange(Count(action, 0.75f), 8, 11);

        services.Keys.Down.Clear();
        Assert.Equal(MenuAction.None, Tick());
        services.Keys.Down.Add(key);
        Assert.Equal(action, Tick());
    }

    [Fact]
    public void ChangingArrowsActsAtOnce()
    {
        services.Keys.Down.Add(MenuKey.Down);
        Tick();
        services.Keys.Down.Clear();
        services.Keys.Down.Add(MenuKey.Right);
        Assert.Equal(MenuAction.Increase, Tick());
    }

    [Fact]
    public void VerticalKeysCanBeLeftToThePlayer()
    {
        list.UseVerticalKeys = false;
        services.Keys.Down.Add(MenuKey.Down);
        services.Keys.Down.Add(MenuKey.Up);
        Assert.Equal(MenuAction.None, Tick());
    }

    [Theory]
    [InlineData(MenuKey.Confirm)]
    [InlineData(MenuKey.Space)]
    public void ConfirmNeedsAnItem(MenuKey key)
    {
        services.Keys.Down.Add(key);
        Assert.Equal(MenuAction.Confirmed, Tick());
        list.SetItems(Entries(0), 0);
        Assert.Equal(MenuAction.None, Tick());
        Assert.Equal(new[] { SoundCue.MenuConfirm }, services.Sounds.Played);
    }

    [Fact]
    public void BackCanBeTurnedOff()
    {
        services.Keys.Down.Add(MenuKey.Back);
        Assert.Equal(MenuAction.Back, Tick());
        Assert.Equal(new[] { SoundCue.MenuBack }, services.Sounds.Played);
        list.AllowBack = false;
        Assert.Equal(MenuAction.None, Tick());
    }

    [Fact]
    public void AMutedListPlaysNothing()
    {
        list.PlaysSounds = false;
        list.Step(1);
        Assert.Empty(services.Sounds.Played);
    }

    [Fact]
    public void TheMouseSelectsWhenItMovesAndConfirmsWhenPressed()
    {
        list.Select(3);
        distances = new[] { 9f, 0f, 9f };
        Assert.Equal(MenuAction.None, Tick());

        mouse.Moved = true;
        Assert.Equal(MenuAction.Moved, Tick());
        Assert.Equal(2, list.Selected);
        Assert.Equal(MenuAction.None, Tick());

        mouse.Pressed = true;
        distances = new[] { 0f, 9f, 9f };
        Assert.Equal(MenuAction.Confirmed, Tick());
        Assert.Equal(1, list.Selected);
    }

    [Fact]
    public void EmptyRowsCannotBePicked()
    {
        list.SetItems(Entries(2), 0);
        distances = new[] { 9f, 9f, 0f };
        mouse.Pressed = true;
        Assert.Equal(MenuAction.None, Tick());
    }

    [Fact]
    public void TheWheelScrollsOnlyAboveTheList()
    {
        mouse.Scroll = -1f;
        Assert.Equal(MenuAction.None, Tick());
        isUnder = true;
        Assert.Equal(MenuAction.Moved, Tick());
        Assert.Equal(1, list.Selected);
        mouse.Scroll = 1f;
        Tick();
        Assert.Equal(0, list.Selected);
    }

    [Fact]
    public void AHandPastTheRowsScrollsUntilTheEnd()
    {
        HandControl.Require(this);
        for (int i = 0; i < 30; i++)
            MoveHand();
        beyond = (false, true);
        distances = new[] { 99f, 99f, 99f };
        int moves = 0;
        for (int i = 0; i < 240; i++)
        {
            MoveHand();
            moves += list.HandlePointerInput(Frame, mouse) == MenuAction.Moved ? 1 : 0;
        }

        Assert.Equal((2, 4, 2), (moves, list.Selected, list.First));
        beyond = (true, false);
        for (int i = 0; i < 240; i++)
        {
            MoveHand();
            list.HandlePointerInput(Frame, mouse);
        }

        Assert.Equal((0, 0), (list.Selected, list.First));
    }

    [Fact]
    public void GesturesGoBackInBothHandsFreeModes()
    {
        GameSettings.ToggleEyeControl();
        Assert.Equal(1, CloseEyes(() => list.HandleGazeInput()));
        Assert.Equal(1, CloseEyes(() =>
        {
            EyeControl.Listen();
            return list.HandlePointerInput(Frame, mouse);
        }));
        list.AllowBack = false;
        Assert.Equal(0, CloseEyes(() => list.HandleGazeInput()));
    }

    [Theory]
    [InlineData(0.9f, MenuAction.Moved, 1)]
    [InlineData(-0.9f, MenuAction.Moved, 4)]
    public void AGlanceSteps(float side, MenuAction expected, int selected)
    {
        GameSettings.ToggleEyeControl();
        Look(0f, 1f);
        Look(side, 0.4f);
        Assert.Contains(expected, Look(0f, 1f));
        Assert.Equal(selected, list.Selected);
    }

    [Theory]
    [InlineData(5, true)]
    [InlineData(0, false)]
    public void ADoubleBlinkConfirmsAnItem(int count, bool confirms)
    {
        list.SetItems(Entries(count), 0);
        GameSettings.ToggleEyeControl();
        Look(0f, 1f);
        Look(0f, 0.15f, true);
        Look(0f, 0.15f);
        Look(0f, 0.15f, true);
        Assert.Equal(confirms, Look(0f, 0.1f).Contains(MenuAction.Confirmed));
    }

    [Fact]
    public void AListWithoutGazeIgnoresTheEyes()
    {
        list.UseGaze = false;
        GameSettings.ToggleEyeControl();
        Look(0f, 1f, input: Tick);
        Look(0.9f, 0.4f, input: Tick);
        Assert.DoesNotContain(MenuAction.Moved, Look(0f, 1f, input: Tick));
    }

    private static MenuEntry[] Entries(int count) => Enumerable.Range(0, count).Select(i => new MenuEntry($"{i}")).ToArray();

    private int CloseEyes(Func<MenuAction> input)
    {
        Look(0f, 1f, input: input);
        int backs = Look(0f, 3f, true, input).Count(action => action == MenuAction.Back);
        Look(0f, 1f, input: input);
        return backs;
    }

    private List<MenuAction> Look(float x, float seconds, bool closed = false, Func<MenuAction>? input = null)
    {
        float open = closed ? 0f : 1f;
        EyeState eyes = closed ? EyeState.Tracked | EyeState.LeftClosed | EyeState.RightClosed : EyeState.Tracked;
        services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, EyeTrackingDirection.None, x, 0f, open, open, eyes);
        List<MenuAction> actions = new();
        for (float time = 0f; time < seconds - 1e-4f; time += Frame)
        {
            services.Clock.Frame++;
            services.Clock.UnscaledTime += Frame;
            actions.Add((input ?? list.HandleGazeInput)());
            _ = EyeControl.Current;
        }

        return actions;
    }

    private int Count(MenuAction action, float seconds)
    {
        int count = 0;
        for (float time = 0f; time < seconds; time += Frame)
            count += Tick() == action ? 1 : 0;
        return count;
    }

    private MenuAction Tick()
    {
        services.Clock.Frame++;
        return list.HandleInput(Frame, mouse);
    }

    private void MoveHand()
    {
        services.Clock.Frame++;
        services.Clock.UnscaledTime += 1f / 30f;
        services.UFeel.HandTracking = TestHands.Of(TestHands.Hand(gesture: HandGesture.OpenPalm));
        HandControl.Listen();
        _ = HandControl.Current;
    }
}
