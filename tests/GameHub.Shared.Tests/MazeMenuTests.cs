using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.Maze;

namespace GameHub.Shared.Tests;

public class MazeMenuTests
{
    [Fact]
    public void RouteStepsOneRoomAtATimeInsideTheGrid()
    {
        MazeRoute route = MazeRoute.Build(7);
        for (int i = 0; i < route.Cells.Count; i++)
        {
            MazeRouteCell cell = route.Cells[i];
            Assert.InRange(cell.X, 0, MazeRoute.Columns - 1);
            Assert.InRange(cell.Y, 0, MazeRoute.Rows - 1);
            if (i > 0)
                Assert.Equal(1, System.Math.Abs(cell.X - route.Cells[i - 1].X) + System.Math.Abs(cell.Y - route.Cells[i - 1].Y));
        }

        Assert.Equal(route.Cells.Count, route.Cells.Select(cell => (cell.X, cell.Y)).Distinct().Count());
    }

    [Fact]
    public void EveryLevelAndUnlimitedHasAStopWithCorridorsBetween()
    {
        MazeRoute route = MazeRoute.Build(7);
        for (int stop = 0; stop <= route.LevelCount; stop++)
        {
            MazeRouteCell cell = route.Cells[route.CellOf(stop)];
            Assert.Equal(stop, cell.Stop);
            if (stop > 0)
                Assert.False(route.Cells[route.CellOf(stop) - 1].IsStop);
        }

        Assert.Equal(route.LevelCount, route.Cells[^1].Stop);
    }

    [Fact]
    public void RouteRejectsMoreLevelsThanItHolds()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(() => MazeRoute.Build(9));
    }

    [Theory]
    [InlineData(10f, MazeEdge.Right)]
    [InlineData(60f, MazeEdge.Right)]
    [InlineData(-60f, MazeEdge.Left)]
    [InlineData(150f, MazeEdge.Bottom)]
    [InlineData(-170f, MazeEdge.Bottom)]
    public void DoorMarkersGoOnTheEdgeTheyAreBehind(float angle, MazeEdge edge)
    {
        Assert.Equal(edge, MazeDoorMarkers.EdgeOf(angle));
    }

    [Fact]
    public void OnScreenDoorsGetNoMarker()
    {
        List<MazeDoorView> doors = new() { Door(10f, true), Door(80f, false) };
        var placed = MazeDoorMarkers.Place(doors, new Vector2(1920f, 1080f));
        Assert.Single(placed);
        Assert.Equal(1, placed[0].Index);
    }

    [Fact]
    public void MarkersOnOneEdgeStackInTheOrderTheyAreAround()
    {
        List<MazeDoorView> doors = new() { Door(95f, false), Door(60f, false), Door(-140f, false), Door(160f, false) };
        var placed = MazeDoorMarkers.Place(doors, new Vector2(1920f, 1080f));
        var right = placed.Where(item => item.Edge == MazeEdge.Right).ToList();
        Assert.Equal(new[] { 1, 0 }, right.Select(item => item.Index));
        Assert.True(right[0].Position.Y < right[1].Position.Y);
        var bottom = placed.Where(item => item.Edge == MazeEdge.Bottom).OrderBy(item => item.Position.X).ToList();
        Assert.Equal(new[] { 2, 3 }, bottom.Select(item => item.Index));
    }

    [Theory]
    [InlineData(0f, "0:00")]
    [InlineData(95.4f, "1:35")]
    [InlineData(600f, "10:00")]
    public void ClockShowsMinutesAndSeconds(float seconds, string text)
    {
        Assert.Equal(text, MazeClock.Format(seconds));
    }

    private static MazeDoorView Door(float angle, bool onScreen) => new(Vector2.Zero, onScreen, angle, "Happy", UiPalette.Accent, 0.5f);
}
