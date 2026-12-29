using GameHub.Common;
using GameHub.Hub;

namespace GameHub.Shared.Tests;

public sealed class DoorMenuTests : IDoorMenuView
{
    private static readonly Rgba Red = new(1f, 0f, 0f);

    private readonly List<(HubDoor Door, bool WalkIn)> chosen = new();
    private readonly List<HubDoor> entered = new();
    private readonly DoorMenu menu;
    private IReadOnlyList<MenuEntry> entries = Array.Empty<MenuEntry>();
    private string title = string.Empty;
    private (string Number, bool IsMissing) shownNumber;

    public DoorMenuTests()
    {
        menu = new DoorMenu(this, Doors(), (door, walkIn) => chosen.Add((door, walkIn)), entered.Add);
    }

    public int Selected { get; private set; }

    public void Show(string title, IReadOnlyList<MenuEntry> entries, int selected)
    {
        this.title = title;
        this.entries = entries;
        Selected = selected;
    }

    public void SelectRow(int index) => Selected = index;

    public void ShowNumber(string number, bool isMissing) => shownNumber = (number, isMissing);

    [Fact]
    public void TheRootListsTheCategoriesInDoorOrderWithTheirRooms()
    {
        Assert.Equal("Rooms", title);
        Assert.Equal(new[] { "Eyes", "Voice", "Other" }, entries.Select(entry => entry.Label));
        Assert.Equal("Car      Fireflies", entries[0].Caption);
        Assert.False(menu.CanGoBack);
    }

    [Fact]
    public void TheLongestListSetsTheRows()
    {
        Assert.Equal(3, DoorMenu.RowsFor(Doors()));
        Assert.Equal(4, DoorMenu.RowsFor(new[] { Door(0, "Eyes - A"), Door(1, "Eyes - B"), Door(2, "Eyes - C") }));
        Assert.Equal(0, DoorMenu.RowsFor(new[] { Door(0, string.Empty) }));
    }

    [Theory]
    [InlineData(MenuAction.Confirmed)]
    [InlineData(MenuAction.Increase)]
    public void OpeningACategoryListsItsDoorsAndAWayBack(MenuAction open)
    {
        menu.Handle(open, false);

        Assert.True(menu.IsInCategory);
        Assert.Equal("Eyes", title);
        Assert.Equal(new[] { "Car", "Fireflies", "Back" }, entries.Select(entry => entry.Label));
        Assert.Equal(new[] { "1", "5" }, entries.Take(2).Select(entry => entry.Detail));
        Assert.Equal(new[] { string.Empty, "In progress" }, entries.Take(2).Select(entry => entry.Caption));
        Assert.Equal(new Rgba[] { Red, Red.WithAlpha(0.4f) }, entries.Take(2).Select(entry => entry.Plate!.Value));
        Assert.Empty(chosen);
    }

    [Theory]
    [InlineData(MenuAction.Back, 0)]
    [InlineData(MenuAction.Decrease, 0)]
    [InlineData(MenuAction.Confirmed, 1)]
    public void ACategoryClosesOnItsOwnRow(MenuAction close, int row)
    {
        Selected = 1;
        menu.Handle(MenuAction.Confirmed, false);
        Selected = row;
        menu.Handle(close, false);

        Assert.Equal("Rooms", title);
        Assert.Equal(1, Selected);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ConfirmingADoorGoesToIt(bool handsFree)
    {
        menu.Handle(MenuAction.Confirmed, false);
        Selected = 1;
        menu.Handle(MenuAction.Increase, handsFree);
        Assert.Empty(chosen);

        menu.Handle(MenuAction.Confirmed, handsFree);
        Assert.Equal((4, handsFree), (chosen.Single().Door.Id, chosen.Single().WalkIn));
    }

    [Fact]
    public void TypingADoorNumberShowsAndOpensIt()
    {
        menu.Type(2);
        Assert.Equal(("2", false), shownNumber);
        Assert.Equal(("Voice", 0), (title, Selected));

        menu.Erase();
        menu.Type(1);
        menu.Erase();
        menu.Type(5);
        Assert.Equal(("Eyes", 1), (title, Selected));
        menu.Erase();
        menu.Type(1);
        Assert.Equal(("Eyes", 0), (title, Selected));

        menu.Handle(MenuAction.Confirmed, true);
        Assert.Equal((0, false), (chosen.Single().Door.Id, chosen.Single().WalkIn));
        Assert.Equal((string.Empty, false), shownNumber);
        Assert.False(menu.IsTyping);
    }

    [Fact]
    public void ANumberStopsAtThreeDigits()
    {
        for (int i = 0; i < 5; i++)
            menu.Type(9);
        Assert.Equal(("999", false), shownNumber);

        menu.Handle(MenuAction.Confirmed, false);
        Assert.Equal(("999", true), shownNumber);
        Assert.Empty(chosen);
    }

    [Fact]
    public void BackClearsTheNumberBeforeClosingTheCategory()
    {
        menu.Type(5);
        Assert.True(menu.CanGoBack);
        menu.Handle(MenuAction.Back, false);
        Assert.False(menu.IsTyping);
        Assert.True(menu.IsInCategory);

        menu.Erase();
        Assert.Equal((string.Empty, false), shownNumber);
        menu.Handle(MenuAction.Back, false);
        Assert.False(menu.CanGoBack);
        menu.Handle(MenuAction.Back, false);
        menu.Handle(MenuAction.Moved, false);
        Assert.Equal("Rooms", title);
    }

    [Fact]
    public void AHubWithoutRoomsHasNothingToOpen()
    {
        DoorMenu empty = new(this, new[] { Door(0, string.Empty) }, (door, walkIn) => chosen.Add((door, walkIn)), entered.Add);
        empty.Handle(MenuAction.Confirmed, false);
        Assert.False(empty.IsInCategory);
        Assert.Empty(entries);

        empty.Type(1);
        empty.Handle(MenuAction.Confirmed, false);
        Assert.False(chosen.Single().Door.HasRoom);
    }

    [Fact]
    public void TheTargetIsTheTypedDoorThenTheLastOne()
    {
        Assert.Null(menu.Target);
        menu.Call();
        Assert.Empty(chosen);

        menu.Type(2);
        Assert.Equal(1, menu.Target!.Id);
        menu.Call();
        Assert.Equal(1, menu.Target!.Id);
        Assert.False(menu.IsTyping);

        menu.Type(8);
        Assert.Null(menu.Target);
        menu.Go(Door(0, "Eyes - Car"));
        Assert.Equal((0, string.Empty), (menu.Target!.Id, menu.Typed));
        menu.Call();
        Assert.Equal(new[] { 1, 0, 0 }, chosen.Select(choice => choice.Door.Id));
    }

    [Fact]
    public void OnlyAFinishedRoomIsEnteredRightAway()
    {
        Assert.Null(menu.Highlighted);
        menu.Handle(MenuAction.Confirmed, false);
        Assert.Equal(0, menu.Highlighted!.Id);
        Selected = 2;
        Assert.Null(menu.Highlighted);

        menu.Enter(null);
        menu.Enter(Door(4, "Eyes - Fireflies", true));
        menu.Enter(Door(2, string.Empty));
        Assert.Empty(entered);

        menu.Type(1);
        menu.Enter(menu.Target);
        Assert.Equal(0, entered.Single().Id);
        Assert.Equal((0, false), (menu.Target!.Id, menu.IsTyping));
        Assert.Empty(chosen);
        Assert.Equal("Enter Car now", menu.Target.SkipLabel);
        Assert.Null(Door(0, "Eyes - Car", true).SkipLabel);
    }

    [Fact]
    public void ADoorNamesTheRoomItEnters()
    {
        Assert.Equal("Enter Car", Door(0, "Eyes - Car").EnterLabel);
        Assert.Equal("Enter Lobby", Door(0, "Lobby").EnterLabel);
        Assert.Equal("Enter", Door(0, string.Empty).EnterLabel);
        Assert.Null(Door(0, "Eyes - Car", true).EnterLabel);
    }

    [Fact]
    public void TheKeyBarFollowsWhatThePlayerCanDo()
    {
        Assert.Equal(
            new[] { "Use the menu", "Door number", "Eye control off", "Hand control off", "Pause" },
            Hints(false, false, false, false, null));
        Assert.Equal(
            new[] { "Enter Car", "Select", "Open", "Look around", "Door number", "Eye control ON", "Hand control off", "Pause" },
            Hints(true, false, true, false, "Enter Car"));
        Assert.Equal(new[] { "Enter Car", "Enter Voice now" }, DoorHints.Build(false, false, false, false, "Enter Car", "Enter Voice now", "ON").Take(2).Select(hint => hint.Label));
        Assert.Equal(
            new[] { "Select", "Go", "Back", "Look around", "Door number", "Eye control off", "Hand control ON", "Pause" },
            Hints(true, true, false, true, null));
    }

    private static IEnumerable<string> Hints(bool usingMenu, bool inCategory, bool eyes, bool hands, string? enter) =>
        DoorHints.Build(usingMenu, inCategory, eyes, hands, enter, null, "ON").Select(hint => hint.Label);

    private static HubDoor Door(int id, string name, bool isInProgress = false) => new(id, id + 1, name, Red, isInProgress);

    private static HubDoor[] Doors() => new[]
    {
        Door(4, "Eyes - Fireflies", true), Door(2, string.Empty), Door(1, "Voice - Escape room"), Door(0, "Eyes - Car"), Door(3, "Lobby"),
    };
}
