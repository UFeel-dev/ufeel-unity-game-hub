using System.Numerics;
using GameHub.Common;
using GameHub.Hub;
using GameHub.Platform;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class HubConsoleTests : IDoorMenuView
{
    private static readonly Rgba Red = new(1f, 0f, 0f);

    private readonly FakeUiLayer layer = new() { Size = HubConsole.ScreenSize };
    private readonly List<string> events = new();
    private readonly DoorMenu menu;
    private readonly HubConsole console;

    public HubConsoleTests()
    {
        _ = new FakeServices();
        menu = new DoorMenu(this, Doors(), (door, _) => events.Add($"call {door.Number}"), door => events.Add($"enter {door.Number}"));
        console = new HubConsole(layer, menu);
        console.Tick(null, false);
    }

    public int Selected { get; private set; }

    public void Show(string title, IReadOnlyList<MenuEntry> entries, int selected) => Selected = selected;

    public void SelectRow(int index) => Selected = index;

    public void ShowNumber(string number, bool isMissing)
    {
    }

    [Fact]
    public void EveryRoomIsListedOnTheScreenWithoutOverlap()
    {
        foreach (HubDoor door in Doors().Where(door => door.HasRoom))
            Assert.Contains(door.Room, layer.VisibleTexts);

        UiRect screen = new(Vector2.Zero, HubConsole.ScreenSize);
        FakeUiNode[] texts = layer.Nodes.Where(node => node.Text.Length > 0 && node.IsShown).ToArray();
        Assert.All(texts, node => Assert.True(screen.Contains(node.Rect.Position) && screen.Contains(node.Rect.End), node.Text));
        foreach (FakeUiNode first in texts)
            Assert.DoesNotContain(texts, second => second != first && second.Rect.Contains(first.Rect.Center));
    }

    [Fact]
    public void PressingARoomCallsItsDoor()
    {
        Press("Car");
        Assert.Equal(new[] { "call 19" }, events);
        Assert.Contains("Eye tracking", layer.VisibleTexts);
        Assert.Equal("Call Car", console.Hint);

        Press("Enter now");
        Assert.Equal(new[] { "call 19", "enter 19" }, events);
    }

    [Fact]
    public void ANumberTypedOnTheKeysIsCalledOrEntered()
    {
        Press("1");
        Press("9");
        Assert.Empty(events);
        Press("Call door");
        Press("4");
        Press("2");
        Press("Enter now");
        Assert.Equal(new[] { "call 19", "enter 42" }, events);

        Press("9");
        Press("9");
        Assert.Contains("No door 99", layer.VisibleTexts);
        Press("Call door");
        Press("Enter now");
        Assert.Equal(2, events.Count);
        Press("Erase");
        Assert.Equal("9", menu.Typed);
    }

    [Fact]
    public void AnUnfinishedRoomIsNotEntered()
    {
        Press("Runner");
        Assert.Contains("In progress", layer.VisibleTexts);
        Press("Enter now");
        Assert.Null(console.Hint);
        Assert.Equal(new[] { "call 20" }, events);

        Press("5");
        Assert.Contains("No room", layer.VisibleTexts);
    }

    [Fact]
    public void TheScreenIsDrawnOnlyWhenItChanges()
    {
        Assert.False(console.Tick(null, false));
        Assert.True(console.Tick(new Vector2(5f, 5f), false));
        Assert.Null(console.Hint);
        Assert.False(console.Tick(new Vector2(5f, 5f), false));
        menu.Type(4);
        Assert.True(console.Tick(new Vector2(5f, 5f), false));
        Assert.True(console.Tick(null, false));
    }

    [Fact]
    public void TheAimFollowsTheTiltedScreen()
    {
        Vector3 eye = new(0f, 1.3f, 2.2f);
        Vector2 center = ConsoleModel.Aim(eye, ConsoleModel.ScreenCenter - eye)!.Value;
        Assert.True(Vector2.Distance(HubConsole.ScreenSize / 2f, center) < 0.1f);

        Vector2 upperRight = ConsoleModel.Aim(eye, ConsoleModel.ScreenCenter + new Vector3(0.5f, 0.1f, -0.1f) - eye)!.Value;
        Assert.True(upperRight.X > center.X && upperRight.Y < center.Y);

        Assert.Null(ConsoleModel.Aim(eye, new Vector3(0f, 0f, 1f)));
        Assert.Null(ConsoleModel.Aim(eye, new Vector3(0f, 1f, -1f)));
        Assert.Null(ConsoleModel.Aim(eye + new Vector3(0f, 0f, 3f), ConsoleModel.ScreenCenter - eye - new Vector3(0f, 0f, 3f)));
        Assert.Null(ConsoleModel.Aim(new Vector3(0f, 1.3f, -2f), new Vector3(0f, -0.4f, 2f)));
    }

    [Fact]
    public void TheScreenLiesOnTheFrontOfTheBody()
    {
        SolidMesh body = ConsoleModel.Body();
        Assert.All(body.Vertices, vertex => Assert.InRange(vertex.Y, 0f, ConsoleModel.BodySize.Y));
        Assert.All(body.Vertices, vertex => Assert.InRange(MathF.Abs(vertex.X), 0f, ConsoleModel.BodySize.X / 2f));
        Vector3 middle = Vector3.Zero;
        foreach (Vector3 vertex in body.Vertices)
            middle += vertex / body.Vertices.Count;
        for (int i = 0; i < 24; i++)
            Assert.True(Vector3.Dot(body.Normals[i], body.Vertices[i] - ConsoleModel.ScreenCenter + new Vector3(0f, 0.026f, 0.026f)) > 0f, $"{i}");
    }

    [Fact]
    public void ASkipCoversTheScreenThenPlacesThePlayer()
    {
        DoorSkip skip = new();
        Assert.Equal(DoorSkipStep.None, skip.Tick(0.1f, RoomState.Closed));
        skip.Start();
        Assert.Equal(DoorSkipStep.BringDoor, Until(skip, RoomState.Closed));
        Assert.Equal(1f, skip.Cover);
        Assert.Equal(DoorSkipStep.Open, skip.Tick(0.1f, RoomState.Closed));
        Assert.Equal(DoorSkipStep.None, skip.Tick(0.1f, RoomState.Loading));
        Assert.Equal(DoorSkipStep.Place, skip.Tick(0.1f, RoomState.Open));
        Assert.Equal(DoorSkipStep.None, Until(skip, RoomState.Open));
        Assert.False(skip.IsActive);
        Assert.Equal(0f, skip.Cover);
    }

    [Fact]
    public void ASkipUsesAnOpenRoomAndGivesUpOnAMissingOne()
    {
        DoorSkip skip = new();
        skip.Start();
        Assert.Equal(DoorSkipStep.BringDoor, Until(skip, RoomState.Open));
        Assert.Equal(DoorSkipStep.Place, skip.Tick(0.1f, RoomState.Open));

        skip.Start();
        Assert.Equal(DoorSkipStep.BringDoor, Until(skip, RoomState.Closed));
        Assert.Equal(DoorSkipStep.Open, Until(skip, RoomState.Closed));
        Assert.Equal(DoorSkipStep.None, Until(skip, RoomState.Closed));
        Assert.False(skip.IsActive);

        skip.Start();
        skip.Tick(1f, RoomState.Closed);
        skip.Cancel();
        Assert.Equal((false, 0f), (skip.IsActive, skip.Cover));
    }

    [Fact]
    public void ASkipWaitsForTheOtherRoomToClose()
    {
        DoorSkip skip = new();
        skip.Start();
        Assert.Equal(DoorSkipStep.BringDoor, Until(skip, RoomState.Loading));
        Assert.Equal(DoorSkipStep.None, skip.Tick(0.1f, RoomState.Loading));
        Assert.Equal(DoorSkipStep.Open, skip.Tick(0.1f, RoomState.Closed));
    }

    private static DoorSkipStep Until(DoorSkip skip, RoomState room)
    {
        for (int i = 0; i < 120; i++)
        {
            if (skip.Tick(1f / 30f, room) is var step and not DoorSkipStep.None)
                return step;
        }

        return DoorSkipStep.None;
    }

    private static HubDoor Door(int number, string name, bool isInProgress = false) => new(number - 1, number, name, Red, isInProgress);

    private static HubDoor[] Doors() => new[]
    {
        Door(1, "Emotions - Maze"), Door(2, "Emotions - Animals"), Door(3, "Emotions - Environment", true), Door(5, string.Empty),
        Door(11, "Hand tracking - Fireflies"), Door(12, "Body tracking - Semaphore"), Door(19, "Eye tracking - Car"), Door(20, "Eye tracking - Runner", true),
        Door(28, "Speech to text - Escape Room"), Door(29, "Speech to text - Unlock World", true), Door(39, "Heart rate - Rhythm"),
        Door(42, "Mixed - Survivor"), Door(43, "Mixed - Hush"),
    };

    private void Press(string text)
    {
        FakeUiNode node = layer.Nodes.First(node => node.Text == text && node.IsShown && node.Rect.Width > 50f && node.Rect.Y > 40f);
        console.Tick(node.Rect.Center, true);
        console.Tick(node.Rect.Center, false);
    }
}
