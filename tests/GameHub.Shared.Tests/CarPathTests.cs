using System.Linq;
using GameHub.Car;
using GameHub.Common;

namespace GameHub.Shared.Tests;

public class CarPathTests
{
    private static CarPath Settled(Gear gear, float speed, float turnRate, Gear? next = null, float progress = 0f)
    {
        CarPath path = new();
        for (int i = 0; i < 120; i++)
            path.Update(gear, next ?? gear, progress, speed, turnRate, 2f, 1f / 30f);

        return path;
    }

    [Theory]
    [InlineData(Gear.Drive)]
    [InlineData(Gear.Stop)]
    [InlineData(Gear.Reverse)]
    public void ColorShowsWhatTheCarDoes(Gear gear)
    {
        Assert.Equal(CarPath.StateColor(gear), Settled(gear, 4f, 0f).Color);
    }

    [Fact]
    public void ColorBlendsTowardThePendingGear()
    {
        Rgba color = Settled(Gear.Stop, 0f, 0f, Gear.Reverse, 0.5f).Color;

        Assert.Equal(UiPalette.Warning.Lerp(UiPalette.Danger, 0.5f), color);
    }

    [Fact]
    public void BrakingEndsOnAStopLineAtTheStoppingDistance()
    {
        CarPath path = Settled(Gear.Stop, 10f, 0f);
        CarPathStroke stopLine = path.Strokes[^1];

        Assert.Equal(5f, path.Length, 1);
        Assert.Equal(CarPath.Start + 5f, stopLine.From.Y, 1);
        Assert.True(stopLine.To.X - stopLine.From.X > CarPath.HalfWidth * 2f);
    }

    [Fact]
    public void ChevronsPointAheadWhenDrivingAndBackWhenReversing()
    {
        CarPathStroke forward = Settled(Gear.Drive, 4f, 0f).Strokes.First(stroke => stroke.From.X < -0.3f && stroke.To.X == 0f);
        CarPathStroke backward = Settled(Gear.Reverse, -4f, 0f).Strokes.First(stroke => stroke.From.X < -0.3f && stroke.To.X == 0f);

        Assert.True(forward.To.Y > forward.From.Y);
        Assert.True(backward.To.Y < backward.From.Y);
    }

    [Fact]
    public void PathBendsTheWayTheCarTurns()
    {
        CarPath right = Settled(Gear.Drive, 5f, 0.3f);
        CarPath left = Settled(Gear.Drive, 5f, -0.3f);

        Assert.True(right.Strokes.Max(stroke => stroke.To.X) > CarPath.HalfWidth + 1f);
        Assert.True(left.Strokes.Min(stroke => stroke.To.X) < -CarPath.HalfWidth - 1f);
    }

    [Fact]
    public void SteerZoneIgnoresTheMiddleOfTheScreen()
    {
        Assert.Equal(0f, CarHud.SteerZone(0.4f));
        Assert.Equal(1f, CarHud.SteerZone(0.9f));
        Assert.Equal(-1f, CarHud.SteerZone(-0.9f));
    }
}
