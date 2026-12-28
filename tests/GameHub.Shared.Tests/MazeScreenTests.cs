using System.Numerics;
using GameHub.Common;
using GameHub.Maze;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class MazeScreenTests
{
    private const float Frame = 1f / 30f;
    private const int LevelCount = 4;

    private static readonly Rgba Joy = new(1f, 0.9f, 0.2f);
    private static readonly Rgba Anger = new(0.9f, 0.1f, 0.1f);

    private readonly FakeServices services = new();
    private readonly FakeUiLayers layers = new();

    [Fact]
    public void TheMenuOpensOnTheLastUnlockedLevel()
    {
        MazeLevelMenu menu = Menu(unlocked: 2);
        menu.Tick(Frame);

        Assert.Contains("Level 2", Levels.VisibleTexts);
        Assert.Contains("Anger", Levels.VisibleTexts);
        Assert.Contains("new", Levels.VisibleTexts);
        Assert.Contains("?", Levels.VisibleTexts);
        Assert.True(Levels.Triangles > 0);
    }

    [Fact]
    public void ArrowsChooseAnUnlockedLevel()
    {
        MazeLevelMenu menu = Menu(unlocked: 3);
        Press(menu, MenuKey.Left);
        Assert.Contains("Level 2", Levels.VisibleTexts);
        Assert.Contains("Best 1:05", Levels.VisibleTexts);
        Assert.Equal(new[] { SoundCue.MenuMove }, services.Sounds.Played);

        Press(menu, MenuKey.Right);
        Press(menu, MenuKey.Right);
        Assert.Contains("Level 3", Levels.VisibleTexts);
        Assert.Equal(2, services.Sounds.Played.Count);
    }

    [Fact]
    public void TheMarkerWalksToTheChosenLevel()
    {
        MazeLevelMenu menu = Menu(unlocked: 5);
        menu.Tick(Frame);
        Assert.DoesNotContain("?", Levels.VisibleTexts);

        for (int i = 0; i < LevelCount; i++)
            Press(menu, MenuKey.Left);
        Assert.Contains("Level 1", Levels.VisibleTexts);

        Run(menu, 3f);
        Assert.Contains("?", Levels.VisibleTexts);
        Assert.DoesNotContain("1", Levels.VisibleTexts);
    }

    [Fact]
    public void ConfirmPlaysTheChosenLevel()
    {
        MazeLevelMenu menu = Menu(unlocked: 3);
        Press(menu, MenuKey.Left);
        MazeMenuChoice choice = Press(menu, MenuKey.Confirm)!.Value;

        Assert.Equal(1, choice.Level);
        Assert.False(choice.IsHub);
        Assert.False(choice.IsReset);
        Assert.Equal(SoundCue.MenuConfirm, services.Sounds.Played[^1]);
    }

    [Fact]
    public void TheMouseChoosesALevelThenPlaysIt()
    {
        MazeLevelMenu menu = Menu(unlocked: 3);
        menu.Tick(Frame);
        Vector2 first = StopNamed("1");
        Vector2 locked = StopNamed("4");

        Assert.Null(Click(menu, first));
        Assert.Contains("Level 1", Levels.VisibleTexts);
        Assert.Equal(0, Click(menu, first)!.Value.Level);

        Assert.Null(Click(menu, locked));
        Assert.Contains("Level 1", Levels.VisibleTexts);
        Assert.Null(Click(menu, new Vector2(5f, 5f)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheMenuLeavesForTheLobby(bool click)
    {
        MazeLevelMenu menu = Menu(unlocked: 1);
        if (click)
            Keys.Click("Lobby");
        else
            services.Keys.Down.Add(MenuKey.Back);

        Assert.True(menu.Tick(Frame)!.Value.IsHub);
        Assert.Contains(SoundCue.MenuBack, services.Sounds.Played);
    }

    [Fact]
    public void ResetNeedsASecondPress()
    {
        MazeLevelMenu menu = Menu(unlocked: 3);
        Assert.Null(Press(menu, MenuKey.Reset));
        Assert.Contains("Press R again to erase all progress", Levels.VisibleTexts);

        Run(menu, 3.5f);
        Assert.Equal(0f, Levels.Labelled("Press R again to erase all progress").Alpha);
        Assert.Null(Press(menu, MenuKey.Reset));

        Keys.Click("Reset progress");
        Assert.True(menu.Tick(Frame)!.Value.IsReset);
        Assert.Contains("Progress erased", Levels.VisibleTexts);

        menu.SetProgress(Infos(), 1, 0);
        menu.Tick(Frame);
        Assert.Contains("Level 1", Levels.VisibleTexts);
    }

    [Fact]
    public void TheMenuWaitsUnderAnotherScreen()
    {
        MazeLevelMenu menu = Menu(unlocked: 3);
        UiFocus.Capture(this);
        Assert.Null(Press(menu, MenuKey.Confirm));

        menu.ShowCleared(0, 10f);
        Run(menu, 10f);
        Assert.Contains("Level 1 cleared", Levels.VisibleTexts);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(1, "Best 1 maze")]
    [InlineData(12, "Best 12 mazes")]
    public void UnlimitedShowsItsRecord(int best, string? record)
    {
        MazeLevelMenu menu = Menu(unlocked: 9, best);
        menu.Tick(Frame);

        Assert.Contains("Unlimited", Levels.VisibleTexts);
        Assert.DoesNotContain("new", Levels.VisibleTexts);
        Assert.Equal(record, Levels.VisibleTexts.FirstOrDefault(text => text.StartsWith("Best", StringComparison.Ordinal)));
    }

    [Fact]
    public void AClearedLevelLeadsToTheNextOne()
    {
        MazeLevelMenu menu = Menu(unlocked: 3);
        menu.ShowCleared(1, 65f);
        menu.Tick(Frame);
        Assert.Contains("Level 2 cleared", Levels.VisibleTexts);
        Assert.Contains("1:05", Levels.VisibleTexts);
        Assert.Equal("Skip", Assert.Single(Keys.Hints).Label);

        MazeMenuChoice? choice = null;
        float time = 0f;
        for (; choice == null && time < 10f; time += Frame)
            choice = menu.Tick(Frame);

        Assert.Equal(2, choice!.Value.Level);
        Assert.InRange(time, 3f, 5f);
        Assert.Contains("Level 3", Levels.VisibleTexts);
        Assert.Contains(SoundCue.MenuMove, services.Sounds.Played);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheWalkToTheNextLevelCanBeSkipped(bool click)
    {
        MazeLevelMenu menu = Menu(unlocked: 2);
        menu.ShowCleared(0, 20f);
        menu.Tick(Frame);
        if (click)
            Keys.Click("Skip");
        else
            services.Keys.Down.Add(MenuKey.Confirm);

        Assert.Equal(1, menu.Tick(Frame)!.Value.Level);
    }

    [Fact]
    public void TheLastLevelLeadsToTheChoiceOfUnlimited()
    {
        MazeLevelMenu menu = Menu(unlocked: 5);
        menu.ShowCleared(LevelCount - 1, 20f);
        Run(menu, 8f);

        Assert.Contains("Unlimited", Levels.VisibleTexts);
        Assert.Contains(Keys.Hints, hint => hint.Label == "Play");
        Assert.Equal(LevelCount, Press(menu, MenuKey.Confirm)!.Value.Level);
        menu.Close();
        Assert.True(Levels.IsClosed);
    }

    [Fact]
    public void TheHudIntroducesTheEmotionsThenFades()
    {
        MazeHud hud = new(layers);
        hud.ShowIntro("Level 2", new[] { new MazeEmotionChip("Joy", Joy, false), new MazeEmotionChip("Anger", Anger, true) }, "Find the doors");
        hud.Tick(1f);

        Assert.Contains("Level 2", Hud.VisibleTexts);
        Assert.True(Hud.Labelled("Anger").Bold);
        Assert.False(Hud.Labelled("Joy").Bold);
        Assert.DoesNotContain("Find the doors", Hud.VisibleTexts);
        Assert.True(Hud.Labelled("Joy").Rect.X < Hud.Labelled("Anger").Rect.X);
        Assert.Equal(1f, Hud.Labelled("Level 2").Alpha);
        Assert.True(Hud.Triangles > 0);

        hud.Tick(3f);
        Assert.Equal(0f, Hud.Labelled("Level 2").Alpha);
        Assert.Equal(0, Hud.Triangles);
    }

    [Fact]
    public void TheResultStaysOnScreen()
    {
        MazeHud hud = new(layers);
        hud.ShowResult("Maze 4", "Best 6 mazes");
        for (int i = 0; i < 20; i++)
            hud.Tick(1f);

        Assert.Equal(1f, Hud.Labelled("Maze 4").Alpha);
        Assert.Equal(1f, Hud.Labelled("Best 6 mazes").Alpha);
        hud.Close();
        Assert.True(Hud.IsClosed);
    }

    [Fact]
    public void ANoticeFades()
    {
        MazeHud hud = new(layers);
        hud.Notify("Wrong door");
        hud.Tick(Frame);
        Assert.Equal(1f, Hud.Labelled("Wrong door").Alpha);

        hud.Tick(4f);
        Assert.Equal(0f, Hud.Labelled("Wrong door").Alpha);
    }

    [Fact]
    public void DoorsOutOfViewAreNamedAtTheEdges()
    {
        MazeHud hud = new(layers);
        hud.SetDoors(new[] { Door(-60f, "Joy", 0f), Door(70f, "Anger", 0.5f), Door(170f, "Fear", 1f), new MazeDoorView(Vector2.Zero, true, 0f, "Here", Joy, 0f) });
        hud.Tick(Frame);

        Assert.DoesNotContain("Here", Hud.VisibleTexts);
        Assert.Equal(TextAlign.Left, Hud.Labelled("Joy").Align);
        Assert.Equal(TextAlign.Right, Hud.Labelled("Anger").Align);
        Assert.Equal(TextAlign.Center, Hud.Labelled("Fear").Align);
        Assert.True(Hud.Labelled("Joy").Rect.X < 200f);
        Assert.True(Hud.Labelled("Anger").Rect.End.X > 1700f);
        Assert.True(Hud.Labelled("Fear").Rect.Y > 900f);

        hud.ShowIntro("Level 1", Array.Empty<MazeEmotionChip>(), "Look around");
        hud.Tick(1f);
        Assert.Contains("Look around", Hud.VisibleTexts);
        Assert.DoesNotContain("Joy", Hud.VisibleTexts);
    }

    [Fact]
    public void ARunIsALevelOrAnUnlimitedRound()
    {
        Assert.Equal((2, 0, false), (MazeRun.Level(2).LevelIndex, MazeRun.Level(2).Round, MazeRun.Level(2).IsUnlimited));
        Assert.Equal((3, true), (MazeRun.Unlimited(3).Round, MazeRun.Unlimited(3).IsUnlimited));
    }

    [Theory]
    [InlineData(1, 0, Direction.East)]
    [InlineData(-1, 0, Direction.West)]
    [InlineData(0, 1, Direction.North)]
    [InlineData(0, -1, Direction.South)]
    public void HeadingPointsAtTheNextRoom(int x, int y, Direction heading)
    {
        Assert.Equal(heading, MazeRoute.Heading(new MazeRouteCell(3, 3, -1, 1), new MazeRouteCell(3 + x, 3 + y, -1, 1)));
    }

    [Fact]
    public void ARouteNeedsALevel()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MazeRoute.Build(0));
    }

    private static MazeDoorView Door(float angle, string name, float progress) => new(Vector2.Zero, false, angle, name, Anger, progress);

    private static MazeLevelInfo[] Infos()
    {
        MazeEmotionChip joy = new("Joy", Joy, false);
        return new[]
        {
            new MazeLevelInfo(new[] { new MazeEmotionChip("Joy", Joy, true) }, 30f),
            new MazeLevelInfo(new[] { joy, new MazeEmotionChip("Anger", Anger, true) }, 65f),
            new MazeLevelInfo(new[] { joy }, null),
            new MazeLevelInfo(new[] { joy }, null),
            new MazeLevelInfo(new[] { new MazeEmotionChip("Joy", Joy, true) }, null),
        };
    }

    private FakeUiLayer Levels => layers.Layers["MazeLevels"];

    private FakeUiLayer Hud => layers.Layers["MazeHud"];

    private FakeKeyBar Keys => Levels.KeyBars[^1];

    private MazeLevelMenu Menu(int unlocked, int best = 0) => new(layers, Infos(), unlocked, best);

    private void Run(MazeLevelMenu menu, float seconds)
    {
        for (float time = 0f; time < seconds; time += Frame)
            menu.Tick(Frame);
    }

    private MazeMenuChoice? Press(MazeLevelMenu menu, MenuKey key)
    {
        services.Clock.Frame++;
        services.Keys.Down.Add(key);
        MazeMenuChoice? choice = menu.Tick(Frame);
        services.Keys.Down.Clear();
        return choice;
    }

    private MazeMenuChoice? Click(MazeLevelMenu menu, Vector2 point)
    {
        layers.Pointer.Screen = point;
        layers.Pointer.Pressed = true;
        MazeMenuChoice? choice = menu.Tick(Frame);
        layers.Pointer.Pressed = false;
        return choice;
    }

    private Vector2 StopNamed(string name)
    {
        MazeRoute route = MazeRoute.Build(LevelCount);
        MazeRouteCell cell = route.Cells[route.CellOf(int.Parse(name) - 1)];
        float pitch = MathF.Min(1920f * 0.56f / MazeRoute.Columns, 1080f * 0.62f / MazeRoute.Rows);
        Vector2 origin = new(UiType.Margin + 24f, ((1080f - (pitch * MazeRoute.Rows)) / 2f) - 24f);
        return origin + new Vector2((cell.X + 0.5f) * pitch, (MazeRoute.Rows - cell.Y - 0.5f) * pitch);
    }
}
