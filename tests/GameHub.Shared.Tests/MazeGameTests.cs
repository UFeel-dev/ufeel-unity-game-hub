using System.Numerics;
using GameHub.Common;
using GameHub.Maze;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class MazeGameTests
{
    private const float Frame = 0.1f;

    private readonly FakeServices services = new();
    private readonly FakeUiLayers layers = new();
    private readonly Stage stage = new();

    private IEnumerable<string> Hud => layers.Layers["MazeHud"].VisibleTexts;

    private MazeGrid Grid => stage.Map!.Grid;

    [Fact]
    public void TheMenuHoldsThePlayer()
    {
        MazeGame game = Game(new MazeRules { Emotions = Both });
        Assert.False(stage.IsWalking);
        game.Tick(Frame);
        Assert.Equal(2, stage.CursorsShown);

        UiFocus.Capture(this);
        game.Tick(Frame);
        Assert.Equal(2, stage.CursorsShown);
        game.Close();
        game.Tick(Frame);
        Assert.True(layers.Layers.Values.All(layer => layer.IsClosed));
    }

    [Fact]
    public void TheMenuGoesBackToTheHub()
    {
        bool left = false;
        services.Flow.HubLoading = () => left = true;
        MazeGame game = Game(new MazeRules { Emotions = Both });
        Press(game, MenuKey.Back);
        Assert.True(left);
    }

    [Fact]
    public void ResettingForgetsTheProgress()
    {
        MazeSave.CompleteLevel(0);
        MazeGame game = Game(new MazeRules { Emotions = Both });
        for (int i = 0; i < 3 && MazeSave.UnlockedLevels > 1; i++)
        {
            Press(game, MenuKey.Reset);
            game.Tick(Frame);
        }

        Assert.Equal(1, MazeSave.UnlockedLevels);
    }

    [Fact]
    public void ALevelIsWonByFeelingTheWayOut()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both });
        Assert.True(stage.IsWalking);
        Assert.Equal(Grid.Start.Center, stage.PlayerPosition);
        Assert.Contains("Level 1", Hud);

        WalkToTheExit(game);
        Assert.Contains(MazeCue.Win, stage.Cues);
        Assert.Equal(2, MazeSave.UnlockedLevels);
        Assert.True(MazeSave.BestTime(0) > 2f);

        Run(game, 1.2f);
        Assert.Null(stage.Map);
        Assert.False(stage.IsWalking);
        Assert.Contains("Level 1 cleared", layers.Layers.Values.SelectMany(layer => layer.VisibleTexts));
    }

    [Fact]
    public void UnlimitedMazesFollowEachOther()
    {
        MazeSave.CompleteLevel(0);
        MazeGame game = Start(new MazeRules { Emotions = Both });
        Assert.Contains("Maze 1", Hud);
        Assert.Equal(2, Grid.Size);

        WalkToTheExit(game);
        game.Tick(Frame);
        Assert.Contains("Maze 1 cleared", Hud);
        Assert.Contains("Next: Maze 2", Hud);
        Assert.Equal(1, MazeSave.UnlimitedBest);
        Run(game, 4.2f);
        Assert.Equal(3, Grid.Size);
        Assert.Contains("Maze 2", Hud);
    }

    [Fact]
    public void LeavingAsksTwice()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both });
        Press(game, KeyAction.LevelSelect);
        Assert.NotNull(stage.Map);
        Assert.Contains($"Press {KeyAction.LevelSelect} again to leave the level", Hud);

        Run(game, 3.2f);
        Press(game, KeyAction.LevelSelect);
        Assert.NotNull(stage.Map);
        Press(game, KeyAction.LevelSelect);
        Assert.Null(stage.Map);
        Assert.False(stage.IsWalking);
    }

    [Fact]
    public void ADoorChargesThenOpens()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both });
        (MazeRoom room, Direction side) = (Grid.Start, Grid.DirectionToExit(Grid.Start));
        Feel(Grid.PassageAt(room, side)!.Emotion.Type);
        Run(game, 1f);
        Assert.InRange(stage.Progress[(room, side)], 0.4f, 0.6f);
        Assert.InRange(stage.ChargeLevel, 0.4f, 0.6f);

        Feel(null);
        game.Tick(Frame);
        float kept = stage.Progress[(room, side)];
        Feel(EmotionType.Disgusted);
        Run(game, 0.5f);
        Assert.True(stage.Progress[(room, side)] < kept);

        Feel(Grid.PassageAt(room, side)!.Emotion.Type);
        Run(game, 2.2f);
        Assert.True(stage.Opened[(room, side)]);
        Assert.Contains((room, side), stage.DoorsOpened);
        Assert.Equal(0f, stage.Progress[(room, side)]);
    }

    [Fact]
    public void DoorMarkersPointAtTheDoors()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both });
        Direction side = Grid.DirectionToExit(Grid.Start);
        stage.ViewDirection = RoomGeometry.Forward(side);
        stage.OnScreen = new Vector2(0.5f, 0.5f);
        game.Tick(Frame);
        Assert.Contains(Grid.PassageAt(Grid.Start, side)!.Emotion.Name, Hud);

        stage.ViewDirection = -RoomGeometry.Forward(side);
        stage.OnScreen = new Vector2(0.99f, 0.5f);
        game.Tick(Frame);
        Assert.Contains(Grid.PassageAt(Grid.Start, side)!.Emotion.Name, Hud);
    }

    [Fact]
    public void APassageClosesBehindThePlayer()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both, ClosingChance = 1f }, size: 3);
        MazeRoom start = Grid.Start;
        Direction side = Grid.DirectionToExit(start);
        Passage passage = Grid.PassageAt(start, side)!;
        Open(game, side);

        stage.PlayerPosition = passage.Doorway + RoomGeometry.Forward(side);
        game.Tick(Frame);
        Assert.True(passage.IsOpen);
        stage.PlayerPosition = passage.Other(start).Center;
        game.Tick(Frame);
        Assert.False(passage.IsOpen);
        Assert.Equal(passage, Assert.Single(stage.DoorsClosed));
        Assert.False(stage.Opened[(start, side)]);
    }

    [Fact]
    public void AHintRoomShowsTheWayOut()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both, HintRooms = 14 }, size: 4);
        MazeRoom room = Grid.Rooms().First(other => Grid.KindOf(other) == RoomKind.Hint && Grid.PathToExit(other).Count > 3);
        MazeEmotion hint = Grid.HintAt(room)!;
        Enter(game, room);
        Assert.Contains($"Hint room: feel {hint.Name} to reveal the way out", Hud);

        Feel(hint.Type);
        Run(game, 2.2f);
        Direction side = Grid.DirectionToExit(room);
        Assert.Contains((room, side), stage.Hinted);
        Assert.Single(stage.Cues, MazeCue.Hint);
        Assert.Contains($"The way out is through the {Grid.PassageAt(room, side)!.Emotion.Name} door", Hud);
        Assert.Equal(RoomSight.Mapped, stage.Map!.SightOf(Grid.Exit));

        Enter(game, Grid.PassageAt(room, side)!.Other(room));
        Assert.DoesNotContain((room, side), stage.Hinted);
    }

    [Fact]
    public void AHintTellsWhenTheWayOutIsBehind()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both, HintRooms = 14 }, size: 4);
        MazeRoom room = Grid.Rooms().First(other => Grid.KindOf(other) == RoomKind.Hint && Grid.PathToExit(other).Count > 1);
        Enter(game, Grid.PassageAt(room, Grid.DirectionToExit(room))!.Other(room));
        Enter(game, room);
        Feel(Grid.HintAt(room)!.Type);
        Run(game, 2.2f);
        Assert.Contains(Hud, text => text.StartsWith("The way out is behind you", StringComparison.Ordinal));
    }

    [Fact]
    public void ATrapSendsThePlayerBack()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both, TrapRooms = 5 }, size: 5);
        MazeRoom trap = Grid.Rooms().First(room => Grid.KindOf(room) == RoomKind.Trap);
        Enter(game, trap);
        Assert.Equal(Grid.Start.Center, stage.PlayerPosition);
        Assert.Contains((trap, RoomKind.Trap), stage.Kinds);
        Assert.Contains("A trap! Back to the start", Hud);
        Assert.Equal(new[] { MazeCue.Trap }, stage.Cues);
        Assert.True(stage.Map!.IsKindKnown(trap));
    }

    [Fact]
    public void ABonusRoomRevealsTheMapOnce()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both, BonusRooms = 20 }, size: 5);
        MazeRoom bonus = Grid.Rooms().First(room => Grid.KindOf(room) == RoomKind.Bonus);
        Enter(game, bonus);
        Assert.Contains("Bonus room: the map around you is revealed", Hud);
        Assert.All(Grid.Rooms().Where(room => Math.Abs(room.X - bonus.X) <= 2 && Math.Abs(room.Y - bonus.Y) <= 2), room => Assert.True(stage.Map!.IsKindKnown(room)));

        Enter(game, Grid.Start);
        Enter(game, bonus);
        Assert.Single(stage.Cues, MazeCue.Bonus);
    }

    [Fact]
    public void AOneWayPassageCannotBeCharged()
    {
        MazeGame game = Start(new MazeRules { Emotions = Both, LoopRatio = 1f, OneWayChance = 1f }, size: 4);
        Passage oneWay = Grid.Passages.First(passage => passage.Kind == PassageKind.OneWay && passage.To != Grid.Exit);
        Enter(game, oneWay.To);
        Feel(oneWay.Emotion.Type);
        Run(game, 3f);
        Assert.False(oneWay.IsOpen);
        Assert.Equal(0f, stage.Progress[(oneWay.To, MazeGrid.Opposite(oneWay.Side))]);
    }

    private static EmotionType[] Both => new[] { EmotionType.Happy, EmotionType.Angry };

    private MazeGame Game(MazeRules rules) => new(stage, layers, new MazeLevels(
        new[] { rules },
        rules,
        new[] { new MazeEmotion(EmotionType.Happy, Rgba.White), new MazeEmotion(EmotionType.Angry, Rgba.Black) },
        2,
        4), new Random(4));

    private MazeGame Start(MazeRules rules, int size = 2)
    {
        MazeGame game = Game(new MazeRules
        {
            Size = size,
            Emotions = rules.Emotions,
            ClosingChance = rules.ClosingChance,
            LoopRatio = rules.LoopRatio,
            OneWayChance = rules.OneWayChance,
            HintRooms = rules.HintRooms,
            TrapRooms = rules.TrapRooms,
            BonusRooms = rules.BonusRooms,
        });
        game.Tick(Frame);
        Press(game, MenuKey.Confirm);
        game.Tick(Frame);
        return game;
    }

    private void Feel(EmotionType? emotion) => services.UFeel.Emotions = emotion is EmotionType felt ? TestEmotions.Felt(felt) : EmotionResult.Unavailable(EmotionStatus.FaceUnavailable);

    private void Open(MazeGame game, Direction side)
    {
        MazeRoom room = Grid.RoomAt(stage.PlayerPosition);
        Passage passage = Grid.PassageAt(room, side)!;
        stage.PlayerPosition = room.Center + (RoomGeometry.Forward(side) * 7f);
        for (int i = 0; i < 100 && !passage.IsOpen; i++)
        {
            Feel(passage.Emotion.Type);
            game.Tick(Frame);
        }

        Feel(null);
        Assert.True(passage.IsOpen);
    }

    private void WalkToTheExit(MazeGame game)
    {
        foreach (MazeRoom next in Grid.PathToExit(Grid.Start))
        {
            Open(game, Grid.DirectionToExit(Grid.RoomAt(stage.PlayerPosition)));
            Enter(game, next);
        }
    }

    private void Enter(MazeGame game, MazeRoom room)
    {
        stage.PlayerPosition = room.Center;
        game.Tick(Frame);
    }

    private void Press(MazeGame game, MenuKey key)
    {
        services.Clock.Frame++;
        services.Keys.Down.Add(key);
        game.Tick(Frame);
        services.Keys.Down.Clear();
    }

    private void Press(MazeGame game, KeyAction action)
    {
        services.Clock.Frame++;
        services.Keys.Actions.Add(action);
        game.Tick(Frame);
        services.Keys.Actions.Clear();
    }

    private static void Run(MazeGame game, float seconds)
    {
        for (float time = 0f; time < seconds; time += Frame)
            game.Tick(Frame);
    }

    private sealed class Stage : IMazeStage
    {
        public Vector2 PlayerPosition { get; set; }

        public Vector2 ViewDirection { get; set; } = Vector2.UnitY;

        public Vector2? OnScreen { get; set; }

        public MazeMap? Map { get; private set; }

        public bool IsWalking { get; private set; } = true;

        public int CursorsShown { get; private set; }

        public float ChargeLevel { get; private set; }

        public Dictionary<(MazeRoom Room, Direction Side), float> Progress { get; } = new();

        public Dictionary<(MazeRoom Room, Direction Side), bool> Opened { get; } = new();

        public HashSet<(MazeRoom Room, Direction Side)> Hinted { get; } = new();

        public List<(MazeRoom Room, RoomKind Kind)> Kinds { get; } = new();

        public List<(MazeRoom Room, Direction Side)> DoorsOpened { get; } = new();

        public List<Passage> DoorsClosed { get; } = new();

        public List<MazeCue> Cues { get; } = new();

        public Vector2? Project(MazeRoom room, Direction side) => OnScreen;

        public void ShowCursor() => CursorsShown++;

        public void SetWalking(bool walking) => IsWalking = walking;

        public void Teleport(Vector2 position) => PlayerPosition = position;

        public void Build(MazeMap map) => Map = map;

        public void Clear() => Map = null;

        public void RefreshMap()
        {
        }

        public void ShowKind(MazeRoom room, RoomKind kind) => Kinds.Add((room, kind));

        public void SetProgress(MazeRoom room, Direction side, float progress) => Progress[(room, side)] = progress;

        public void SetHint(MazeRoom room, Direction side, bool shown)
        {
            if (shown)
                Hinted.Add((room, side));
            else
                Hinted.Remove((room, side));
        }

        public void SetOpen(MazeRoom room, Direction side, bool open) => Opened[(room, side)] = open;

        public void Charge(MazeRoom room, Direction side, float progress) => ChargeLevel = progress;

        public void StopCharge() => ChargeLevel = 0f;

        public void PlayDoorOpened(MazeRoom room, Direction side) => DoorsOpened.Add((room, side));

        public void PlayDoorClosed(Passage passage) => DoorsClosed.Add(passage);

        public void Play(MazeCue cue) => Cues.Add(cue);
    }
}
