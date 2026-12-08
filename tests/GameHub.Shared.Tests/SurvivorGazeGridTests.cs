using GameHub.Survivor;
using Xunit;

public class SurvivorGazeGridTests
{
    [Fact]
    public void CenterStandsStill()
    {
        SurvivorGazeGrid grid = new();
        grid.Tick(0.04f, -0.05f, 1f);
        Assert.Equal((0f, 0f), grid.Direction);
    }

    [Fact]
    public void LookingSlightlyAwayFromThePlayerMoves()
    {
        SurvivorGazeGrid grid = new();
        grid.Tick(0.15f, -0.05f, 1f);
        Assert.Equal((1, 0), (grid.Column, grid.Row));
    }

    [Fact]
    public void OuterCellMovesAfterTheHold()
    {
        SurvivorGazeGrid grid = new();
        grid.Tick(0.9f, 0f, 0.05f);
        Assert.Equal(0, grid.Column);
        grid.Tick(0.9f, 0f, 0.06f);
        Assert.Equal(1, grid.Column);
        Assert.Equal((1f, 0f), grid.Direction);
    }

    [Fact]
    public void JitterAcrossTheBoundaryKeepsTheCell()
    {
        SurvivorGazeGrid grid = new();
        grid.Tick(0.6f, 0f, 0.2f);
        Assert.Equal((1, 0), (grid.Column, grid.Row));
        grid.Tick(0.6f, 0.3f, 0.5f);
        Assert.Equal((1, 0), (grid.Column, grid.Row));
        grid.Tick(0.6f, 0.45f, 0.2f);
        Assert.Equal((1, 1), (grid.Column, grid.Row));
    }

    [Fact]
    public void ShortGlanceIsIgnored()
    {
        SurvivorGazeGrid grid = new();
        grid.Tick(-0.9f, 0.9f, 0.05f);
        grid.Tick(0f, 0f, 0.05f);
        grid.Tick(-0.9f, 0.9f, 0.05f);
        Assert.Equal((0, 0), (grid.Column, grid.Row));
    }

    [Fact]
    public void DiagonalIsNormalized()
    {
        SurvivorGazeGrid grid = new();
        grid.Tick(-0.9f, 0.9f, 0.2f);
        (float x, float y) = grid.Direction;
        Assert.Equal(1f, (x * x) + (y * y), 3);
        Assert.True(x < 0f && y > 0f);
    }
}
