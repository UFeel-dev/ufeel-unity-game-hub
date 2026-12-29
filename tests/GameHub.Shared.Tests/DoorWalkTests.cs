using System.Numerics;
using GameHub.Hub;

namespace GameHub.Shared.Tests;

public sealed class DoorWalkTests
{
    private const float Frame = 1f / 30f;
    private const float Speed = 3.5f;
    private const float Threshold = 20.6f;

    private readonly DoorWalk walk = new();
    private Vector2 position;
    private bool blocked;
    private bool roomOpens = true;
    private Vector2? arrival;
    private float waitForStairs;
    private int asked;
    private float nearest = float.MaxValue;

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(-6f, -8f)]
    [InlineData(1f, 15f)]
    [InlineData(-3f, 18f)]
    [InlineData(0.2f, 14f)]
    public void ThePlayerWalksInFromAnywhereInTheHub(float x, float depth)
    {
        position = new Vector2(x, depth);
        waitForStairs = 4f;
        Run(20f);

        Assert.Equal(1, asked);
        Assert.False(walk.IsWalking);
        Assert.InRange(position.Y, DoorWalk.Inside - 0.3f, DoorWalk.Inside + 0.3f);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(0.4f, 1f)]
    [InlineData(-0.2f, -6f)]
    [InlineData(-2f, 1f)]
    public void ThePlayerWalksAroundTheConsole(float x, float depth)
    {
        position = new Vector2(x, depth);
        Run(20f);

        Assert.Equal(1, asked);
        Assert.True(nearest > 1.1f, $"{nearest} m from the console");
    }

    [Fact]
    public void ThePlayerGoesOnToTheArrivalPoint()
    {
        arrival = new Vector2(2f, 10f);
        Run(20f);

        Assert.True(Vector2.Distance(arrival.Value, position) < 0.3f);
    }

    [Fact]
    public void ABlockedPlayerGivesUp()
    {
        blocked = true;
        Run(4f);

        Assert.False(walk.IsWalking);
    }

    [Fact]
    public void ARoomThatDoesNotOpenEndsTheWalk()
    {
        roomOpens = false;
        Run(20f);

        Assert.Equal(1, asked);
        Assert.False(walk.IsWalking);
    }

    [Fact]
    public void ThePlayerWaitsWhileTheRoomLoads()
    {
        walk.Start();
        Assert.Equal(Vector2.Zero, walk.Tick(Frame, new DoorWalkView { Room = RoomState.Loading }, out bool openDoor));
        Assert.False(openDoor);
        Assert.True(walk.IsWalking);
    }

    [Fact]
    public void ThePlayerWaitsForTheStairs()
    {
        walk.Start();
        Assert.Equal(Vector2.Zero, walk.Tick(Frame, new DoorWalkView { Climbed = true, Position = new Vector2(0f, 12f) }, out _));
        Assert.True(walk.IsWalking);
        Assert.NotEqual(Vector2.Zero, walk.Tick(Frame, new DoorWalkView { Climbed = true, StairsReady = true, Position = new Vector2(0f, 12f) }, out _));
    }

    [Fact]
    public void AStoppedWalkLeavesThePlayerAlone()
    {
        walk.Start();
        walk.Stop();
        Assert.Equal(Vector2.Zero, walk.Tick(Frame, new DoorWalkView { Room = RoomState.Open, Climbed = true }, out _));
    }

    [Fact]
    public void AnOpenRoomIsReachedByTheStairs()
    {
        walk.Start();
        Vector2 way = walk.Tick(Frame, new DoorWalkView { Position = new Vector2(0f, 4f), Room = RoomState.Open, StairsReady = true }, out _);
        Assert.Equal(new Vector2(0f, 1f), way);
        Assert.Equal("Games", new DoorCategory<int>("Games") { Doors = { 1 } }.Name);
    }

    private void Run(float seconds)
    {
        walk.Start();
        RoomState room = RoomState.Closed;
        bool entered = false;
        for (float time = 0f; time < seconds && walk.IsWalking; time += Frame)
        {
            bool ready = time >= waitForStairs;
            bool onStairs = ready && MathF.Abs(position.X) < 0.8f && position.Y > 11.5f;
            entered |= position.Y > Threshold + 1.2f;
            DoorWalkView view = new()
            {
                Position = position,
                Climbed = onStairs,
                StairsReady = ready,
                AtDoor = position.Y > 18.3f,
                Room = room,
                Entered = entered,
                Arrival = arrival,
            };
            Vector2 way = walk.Tick(Frame, view, out bool openDoor);
            if (openDoor)
            {
                asked++;
                room = roomOpens ? RoomState.Open : RoomState.Closed;
            }

            if (!blocked)
                position += way * Speed * Frame;
            nearest = MathF.Min(nearest, Vector2.Distance(position, new Vector2(0f, DoorWalk.ConsoleDepth)));
        }
    }
}
