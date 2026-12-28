using GameHub.Common;

namespace GameHub.Shared.Tests;

public class DoubleBlinkTests
{
    private const float Step = 0.05f;

    [Theory]
    [InlineData("1 0 1 0 1", true)]
    [InlineData("1 0.4 0.2 0 1 0.4 0 1", true)]
    [InlineData("1 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 1 0 1", false)]
    [InlineData("1 0 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 0 1", false)]
    [InlineData("1 0 1", false)]
    public void TwoQuickBlinksCount(string openness, bool expected)
    {
        DoubleBlink blink = new();
        bool seen = false;
        foreach (string value in openness.Split(' '))
            seen |= blink.Tick(float.Parse(value, System.Globalization.CultureInfo.InvariantCulture), Step);

        Assert.Equal(expected, seen);
    }
}
