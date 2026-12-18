using GameHub.Survivor;
using Xunit;

namespace GameHub.Shared.Tests;

public sealed class SurvivorSecretCodeTests
{
    private static readonly SurvivorCodeKey[] Code =
    {
        SurvivorCodeKey.Up, SurvivorCodeKey.Up, SurvivorCodeKey.Down, SurvivorCodeKey.Down,
        SurvivorCodeKey.Left, SurvivorCodeKey.Right, SurvivorCodeKey.Left, SurvivorCodeKey.Right,
        SurvivorCodeKey.B, SurvivorCodeKey.A,
    };

    [Fact]
    public void FullSequenceTriggersOnTheLastKey()
    {
        SurvivorSecretCode code = new();
        for (int i = 0; i < Code.Length - 1; i++)
            Assert.False(code.Feed(Code[i]));

        Assert.True(code.Feed(Code[^1]));
    }

    [Fact]
    public void WrongKeyStartsOver()
    {
        SurvivorSecretCode code = new();
        foreach (SurvivorCodeKey key in new[] { SurvivorCodeKey.Up, SurvivorCodeKey.Up, SurvivorCodeKey.Down, SurvivorCodeKey.A })
            code.Feed(key);

        for (int i = 0; i < Code.Length - 1; i++)
            Assert.False(code.Feed(Code[i]));

        Assert.True(code.Feed(Code[^1]));
    }

    [Fact]
    public void ExtraUpPressesStillCount()
    {
        SurvivorSecretCode code = new();
        code.Feed(SurvivorCodeKey.Up);
        code.Feed(SurvivorCodeKey.Up);
        bool triggered = false;
        foreach (SurvivorCodeKey key in Code)
            triggered = code.Feed(key);

        Assert.True(triggered);
    }

    [Fact]
    public void TriggersAgainAfterCompleting()
    {
        SurvivorSecretCode code = new();
        foreach (SurvivorCodeKey key in Code)
            code.Feed(key);

        bool triggered = false;
        foreach (SurvivorCodeKey key in Code)
            triggered = code.Feed(key);

        Assert.True(triggered);
    }
}
