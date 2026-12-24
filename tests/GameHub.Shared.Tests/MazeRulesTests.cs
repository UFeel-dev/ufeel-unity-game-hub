using System.Numerics;
using GameHub.Common;
using GameHub.Maze;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class MazeRulesTests
{
    private static readonly MazeEmotion Joy = new(EmotionType.Happy, new Rgba(1f, 0.8f, 0.2f));
    private static readonly MazeEmotion Anger = new(EmotionType.Angry, new Rgba(0.9f, 0.2f, 0.2f));
    private static readonly MazeEmotion Fear = new(EmotionType.Fearful, new Rgba(0.6f, 0.4f, 1f));

    private static readonly MazeRules FullRules = new()
    {
        LoopRatio = 0.5f,
        ClosingChance = 0.3f,
        OneWayChance = 0.7f,
        HintRooms = 3,
        TrapRooms = 2,
        BonusRooms = 2,
        RectangleWeight = 1f,
        CircleWeight = 1f,
        TriangleWeight = 1f,
    };

    private readonly FakeServices services = new();

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(10)]
    public void EveryRoomLeadsToTheExit(int size)
    {
        for (int seed = 0; seed < 40; seed++)
        {
            MazeGrid grid = Generate(FullRules, size, seed);
            Assert.NotEqual(grid.Start, grid.Exit);
            foreach (MazeRoom room in grid.Rooms())
            {
                List<MazeRoom> path = grid.PathToExit(room);
                MazeRoom from = room;
                foreach (MazeRoom to in path)
                {
                    Passage passage = grid.Passages.Single(other => (other.From == from && other.To == to) || (other.From == to && other.To == from));
                    Assert.True(passage.CanTraverseFrom(from));
                    from = to;
                }

                Assert.Equal(grid.Exit, from);
            }
        }
    }

    [Fact]
    public void TheExitHasNoWayToItself()
    {
        MazeGrid grid = Generate(new MazeRules(), 3, 1);
        Assert.Throws<InvalidOperationException>(() => grid.DirectionToExit(grid.Exit));
    }

    [Fact]
    public void SpecialRoomsFollowTheRules()
    {
        for (int seed = 0; seed < 40; seed++)
        {
            MazeGrid grid = Generate(FullRules, 7, seed);
            ILookup<RoomKind, MazeRoom> rooms = grid.Rooms().ToLookup(grid.KindOf);

            Assert.Equal(new[] { grid.Start }, rooms[RoomKind.Start]);
            Assert.Equal(new[] { grid.Exit }, rooms[RoomKind.Exit]);
            Assert.Equal(3, rooms[RoomKind.Hint].Count());
            Assert.Equal(2, rooms[RoomKind.Bonus].Count());
            Assert.InRange(rooms[RoomKind.Trap].Count(), 0, 2);
            Assert.All(rooms[RoomKind.Trap], room => Assert.Single(Doorways(grid, room)));
            Assert.All(grid.Rooms(), room => Assert.Equal(grid.KindOf(room) == RoomKind.Hint, grid.HintAt(room) != null));
        }
    }

    [Fact]
    public void ARoomWithSeveralDoorsAsksForSeveralEmotions()
    {
        for (int seed = 0; seed < 40; seed++)
        {
            MazeGrid grid = Generate(new MazeRules(), 2, seed);
            MazeRoom room = grid.Rooms().Last(other => Doorways(grid, other).Count > 1);
            Assert.True(Doorways(grid, room).Select(side => grid.PassageAt(room, side)!.Emotion).Distinct().Count() > 1);
        }
    }

    [Fact]
    public void ATriangleTurnsAWallToItsPoint()
    {
        MazeRules rules = new() { LoopRatio = 0.6f, SquareWeight = 0f, TriangleWeight = 1f };
        for (int seed = 0; seed < 20; seed++)
        {
            MazeGrid grid = Generate(rules, 6, seed);
            foreach (MazeRoom room in grid.Rooms())
            {
                RoomLayout layout = grid.LayoutOf(room);
                List<Direction> doorways = Doorways(grid, room);
                Assert.Equal(doorways.Count == 4 ? RoomShape.Square : RoomShape.Triangle, layout.Shape);
                if (layout.Shape == RoomShape.Triangle)
                    Assert.DoesNotContain(layout.Orientation, doorways);
            }
        }
    }

    [Fact]
    public void RoomsAreSquareWithoutAnyWeight()
    {
        MazeGrid grid = Generate(new MazeRules { SquareWeight = 0f }, 4, 1);
        Assert.All(grid.Rooms(), room => Assert.Equal(RoomShape.Square, grid.LayoutOf(room).Shape));
    }

    [Fact]
    public void ThePlayerIsAlwaysInsideARoom()
    {
        MazeGrid grid = Generate(new MazeRules(), 3, 1);
        Assert.Equal(new MazeRoom(1, 2), grid.RoomAt(new Vector2(28f, 33f)));
        Assert.Equal(new MazeRoom(0, 0), grid.RoomAt(new Vector2(-50f, -50f)));
        Assert.Equal(new MazeRoom(2, 2), grid.RoomAt(new Vector2(500f, 500f)));
        Assert.Equal(new Vector2(20f, 40f), new MazeRoom(1, 2).Center);
    }

    [Fact]
    public void AnEmotionIsPickedAmongTheOthers()
    {
        Random random = new(3);
        MazeEmotion[] both = { Joy, Anger };
        for (int i = 0; i < 20; i++)
            Assert.Same(Anger, MazeEmotion.PickExcept(both, EmotionType.Happy, random));

        Assert.Same(Joy, MazeEmotion.PickExcept(new[] { Joy }, EmotionType.Happy, random));
    }

    [Fact]
    public void RoomsCompareByPlace()
    {
        MazeRoom room = new(2, 3);
        Assert.True(room == new MazeRoom(1, 3).Next(Direction.East));
        Assert.True(room == new MazeRoom(3, 3).Next(Direction.West));
        Assert.True(room == new MazeRoom(2, 2).Next(Direction.North));
        Assert.True(room == new MazeRoom(2, 4).Next(Direction.South));
        Assert.True(room != new MazeRoom(2, 4));
        Assert.True(room.Equals((object)new MazeRoom(2, 3)));
        Assert.False(room.Equals("(2, 3)"));
        Assert.Equal("(2, 3)", room.ToString());
    }

    [Fact]
    public void EveryShapeKeepsItsCorridors()
    {
        foreach (RoomShape shape in Enum.GetValues<RoomShape>())
        {
            foreach (Direction orientation in MazeGrid.Directions)
            {
                RoomLayout layout = new(shape, orientation);
                Direction[] doorways = MazeGrid.Directions.Where(side => shape != RoomShape.Triangle || side != orientation).ToArray();
                List<RoomBlock> blocks = RoomWalls.Build(layout, doorways);

                foreach (Direction side in doorways)
                {
                    Vector2 forward = RoomGeometry.Forward(side);
                    for (float distance = 0f; distance <= RoomGeometry.CellHalf; distance += 0.25f)
                    {
                        foreach (float lane in new[] { -1.9f, 0f, 1.9f })
                            Assert.DoesNotContain(blocks, block => IsInside(block, (forward * distance) + (RoomGeometry.Lateral(side) * lane)));
                    }
                }
            }
        }
    }

    [Fact]
    public void ARoomWithoutDoorsIsClosed()
    {
        foreach (RoomShape shape in Enum.GetValues<RoomShape>())
        {
            List<RoomBlock> blocks = RoomWalls.Build(new RoomLayout(shape, Direction.East), Array.Empty<Direction>());
            for (float angle = 0f; angle < 2f * MathF.PI; angle += 0.05f)
            {
                Vector2 forward = new(MathF.Cos(angle), MathF.Sin(angle));
                Assert.Contains(Enumerable.Range(0, 300), step => blocks.Exists(block => IsInside(block, forward * step * 0.05f)));
            }
        }
    }

    [Fact]
    public void AWallAsNarrowAsTheDoorIsRemoved()
    {
        List<(Vector2 A, Vector2 B)> segments = new()
        {
            (new Vector2(1f, 5f), new Vector2(1f, 9f)),
            (new Vector2(1f, -9f), new Vector2(1f, -5f)),
            (new Vector2(5f, 5f), new Vector2(5f, 9f)),
        };
        RoomGeometry.CutDoorway(segments, Direction.North, 2f);
        Assert.Equal(new[] { new Vector2(1f, -9f), new Vector2(5f, 5f) }, segments.Select(segment => segment.A));
    }

    [Fact]
    public void ProgressIsSaved()
    {
        Assert.Equal(1, MazeSave.UnlockedLevels);
        Assert.Null(MazeSave.BestTime(0));

        MazeSave.CompleteLevel(1);
        MazeSave.CompleteLevel(0);
        MazeSave.RecordTime(1, 40f);
        MazeSave.RecordTime(1, 50f);
        MazeSave.RecordUnlimited(3);
        MazeSave.RecordUnlimited(2);
        Assert.Equal(3, MazeSave.UnlockedLevels);
        Assert.Equal(40f, MazeSave.BestTime(1));
        Assert.Equal(3, MazeSave.UnlimitedBest);

        MazeSave.RecordTime(1, 30f);
        Assert.Equal(30f, MazeSave.BestTime(1));

        MazeSave.Reset();
        Assert.Equal(1, MazeSave.UnlockedLevels);
        Assert.Equal(0, MazeSave.UnlimitedBest);
        Assert.Null(MazeSave.BestTime(1));
    }

    [Fact]
    public void LevelsShowTheirNewEmotionAndBestTime()
    {
        MazeSave.RecordTime(1, 12f);
        MazeLevels levels = Levels(new[] { EmotionType.Happy }, new[] { EmotionType.Happy, EmotionType.Angry });
        List<MazeLevelInfo> infos = levels.Infos();

        Assert.Equal(3, infos.Count);
        Assert.Null(infos[0].NewEmotion);
        Assert.Equal("Angry", infos[1].NewEmotion!.Value.Name);
        Assert.Equal(12f, infos[1].BestSeconds);
        Assert.Null(infos[2].NewEmotion);
        Assert.Null(infos[2].BestSeconds);
    }

    [Fact]
    public void ALevelWithoutAKnownEmotionUsesTheFirst()
    {
        MazeLevels levels = Levels(new[] { EmotionType.Sad });
        Assert.Equal(new[] { Joy }, levels.EmotionsOf(levels.RulesOf(MazeRun.Level(0))));
        Assert.Single(services.Log.Failures);
    }

    [Fact]
    public void UnlimitedMazesGrowUpToTheirLimit()
    {
        MazeLevels levels = Levels(new[] { EmotionType.Happy });
        Assert.Equal(new[] { 4, 5, 6, 6 }, Enumerable.Range(0, 4).Select(round => levels.SizeOf(MazeRun.Unlimited(round))));
        Assert.Equal(3, levels.SizeOf(MazeRun.Level(0)));
    }

    [Fact]
    public void TheMapLearnsRoomsAsThePlayerWalks()
    {
        MazeGrid grid = Generate(new MazeRules { HintRooms = 2, TrapRooms = 1 }, 4, 5);
        MazeMap map = new(grid);
        Rgba hidden = map.ColorOf(grid.Start);
        Assert.All(grid.Rooms(), room => Assert.Equal(RoomSight.Hidden, map.SightOf(room)));
        Assert.Empty(map.KnownKinds());

        map.Visit(grid.Start);
        Assert.Equal(RoomSight.Visited, map.SightOf(grid.Start));
        Assert.NotEqual(hidden, map.ColorOf(grid.Start));
        Assert.Contains(RoomKind.Start, map.KnownKinds());
        foreach (Passage passage in grid.Passages)
        {
            bool nearby = passage.From == grid.Start || passage.To == grid.Start;
            Assert.Equal(nearby, map.IsKnown(passage));
            if (nearby)
                Assert.Equal(RoomSight.Glimpsed, map.SightOf(passage.Other(grid.Start)));
        }

        map.ShowRoute(new[] { grid.Exit, grid.Start });
        Assert.Equal(RoomSight.Mapped, map.SightOf(grid.Exit));
        Assert.Equal(RoomKindStyle.ColorOf(RoomKind.Hint)!.Value.R, map.ColorOf(grid.Exit).R);
        Assert.Equal(RoomSight.Visited, map.SightOf(grid.Start));

        map.Reveal(grid.Start, grid.Size);
        Assert.All(grid.Rooms(), room => Assert.True(map.IsKindKnown(room)));
        Assert.Equal(MazeMap.LegendKinds.Where(kind => kind != RoomKind.Bonus && grid.Rooms().Any(room => grid.KindOf(room) == kind)), map.KnownKinds());
        MazeRoom mapped = grid.Rooms().First(room => map.SightOf(room) == RoomSight.Mapped && room != grid.Exit);
        Assert.NotEqual(hidden, map.ColorOf(mapped));
    }

    [Fact]
    public void AGlimpsedExitIsRecognised()
    {
        MazeGrid grid = Generate(new MazeRules(), 2, 1);
        MazeMap map = new(grid);
        MazeRoom beforeExit = grid.Rooms().First(room => room != grid.Exit && grid.PathToExit(room).Count == 1);
        map.Visit(beforeExit);
        Assert.Equal(RoomSight.Glimpsed, map.SightOf(grid.Exit));
        Assert.True(map.IsKindKnown(grid.Exit));
    }

    [Fact]
    public void EverySpecialRoomHasAColorAndALabel()
    {
        foreach (RoomKind kind in MazeMap.LegendKinds)
        {
            Assert.NotNull(RoomKindStyle.ColorOf(kind));
            Assert.NotEmpty(RoomKindStyle.LabelOf(kind));
        }

        Assert.Null(RoomKindStyle.ColorOf(RoomKind.Normal));
        Assert.Empty(RoomKindStyle.LabelOf(RoomKind.Normal));
    }

    private static MazeGrid Generate(MazeRules rules, int size, int seed) => MazeGrid.Generate(rules, size, new[] { Joy, Anger, Fear }, new Random(seed));

    private static MazeLevels Levels(params EmotionType[][] emotions) => new(
        emotions.Select(used => new MazeRules { Emotions = used }).ToArray(),
        new MazeRules { Emotions = new[] { EmotionType.Happy, EmotionType.Fearful } },
        new[] { Joy, Anger, Fear, Joy },
        4,
        6);

    private static List<Direction> Doorways(MazeGrid grid, MazeRoom room) => MazeGrid.Directions.Where(side => grid.PassageAt(room, side) != null).ToList();

    private static bool IsInside(RoomBlock block, Vector2 point)
    {
        Vector2 along = new(MathF.Cos(block.Angle), MathF.Sin(block.Angle));
        Vector2 offset = point - block.Center;
        return MathF.Abs(Vector2.Dot(offset, along)) <= block.Length / 2f && MathF.Abs((offset.X * along.Y) - (offset.Y * along.X)) <= block.Depth / 2f;
    }
}
