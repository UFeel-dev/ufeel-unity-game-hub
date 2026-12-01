namespace GameHub.Shared.Tests;

public class ScoringTests
{
    [Theory]
    [InlineData(1.0, Grade.SS)]
    [InlineData(0.95, Grade.S)]
    [InlineData(0.9, Grade.A)]
    [InlineData(0.8, Grade.B)]
    [InlineData(0.7, Grade.C)]
    [InlineData(0.2, Grade.D)]
    public void AccuracyGivesTheGrade(double accuracy, Grade expected)
    {
        Assert.Equal(expected, GradeCalculator.From(accuracy, false));
    }

    [Fact]
    public void AFailedRunIsF()
    {
        Assert.Equal(Grade.F, GradeCalculator.From(1.0, true));
        Assert.Equal("F", GradeCalculator.Label(Grade.F));
        Assert.Equal("SS", GradeCalculator.Label(Grade.SS));
    }

    [Fact]
    public void AMissBreaksTheComboAndDrainsHealth()
    {
        ScoreKeeper score = new();
        for (int i = 0; i < 30; i++)
            score.Apply(Event(Judgement.Perfect));

        Assert.Equal(30, score.Combo);
        long beforeMiss = score.Score;

        score.Apply(Event(Judgement.Miss));

        Assert.Equal(0, score.Combo);
        Assert.Equal(30, score.MaxCombo);
        Assert.Equal(beforeMiss, score.Score);
        Assert.True(score.Health < 1f);
        Assert.Equal(30d / 31d, score.Accuracy, 6);
        Assert.Equal(1, score.Count(Judgement.Miss));
    }

    [Fact]
    public void RepeatedMissesKillThePlayer()
    {
        ScoreKeeper score = new();
        while (!score.IsDead)
            score.Apply(Event(Judgement.Miss));

        Assert.Equal(0f, score.Health);
        Assert.Equal(0d, score.Accuracy);
    }

    [Fact]
    public void LongCombosScoreMorePerNote()
    {
        ScoreKeeper score = new();
        score.Apply(Event(Judgement.Perfect));
        long first = score.Score;
        for (int i = 0; i < 100; i++)
            score.Apply(Event(Judgement.Perfect));
        long before = score.Score;
        score.Apply(Event(Judgement.Perfect));

        Assert.True(score.Score - before > first);
    }

    private static JudgementEvent Event(Judgement judgement)
    {
        return new JudgementEvent(0, judgement, 0d, false, true, 5f);
    }
}
