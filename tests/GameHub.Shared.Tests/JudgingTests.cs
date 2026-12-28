namespace GameHub.Shared.Tests;

public class JudgingTests
{
    [Theory]
    [InlineData(0.0, Judgement.Perfect)]
    [InlineData(-0.035, Judgement.Perfect)]
    [InlineData(0.05, Judgement.Great)]
    [InlineData(-0.1, Judgement.Good)]
    [InlineData(0.15, Judgement.Meh)]
    public void HeadsAreJudgedByTheirDistanceToTheNote(double offset, Judgement expected)
    {
        Assert.Equal(expected, HitWindows.JudgeHead(offset));
    }

    [Fact]
    public void HeadsOutsideTheWindowsAreNotJudged()
    {
        Assert.Null(HitWindows.JudgeHead(0.151));
        Assert.Equal(Judgement.Miss, HitWindows.JudgeTail(0.3));
        Assert.Equal(Judgement.Perfect, HitWindows.JudgeTail(0.05));
    }

    [Fact]
    public void APressOnTimeIsPerfect()
    {
        NoteJudge judge = new();
        judge.Add(new NoteData(1, 1.0, 1.0, 5f));
        Lanes input = new();

        input.Press(1);
        judge.Tick(1.01, input, 1.0);

        JudgementEvent judged = Assert.Single(judge.FrameEvents);
        Assert.Equal(Judgement.Perfect, judged.Judgement);
        Assert.Equal(1, judged.Lane);
    }

    [Fact]
    public void ANoteNobodyPressesIsMissedAfterTheLastWindow()
    {
        NoteJudge judge = new();
        judge.Add(new NoteData(0, 1.0, 1.0, 5f));
        Lanes input = new();

        judge.Tick(1.1, input, 1.0);
        Assert.Empty(judge.FrameEvents);

        judge.Tick(1.2, input, 1.0);
        Assert.Equal(Judgement.Miss, Assert.Single(judge.FrameEvents).Judgement);
    }

    [Fact]
    public void ThePlaybackRateWidensTheWindows()
    {
        NoteJudge judge = new();
        judge.Add(new NoteData(2, 1.0, 1.0, 5f));
        Lanes input = new();

        input.Press(2);
        judge.Tick(1.06, input, 2.0);

        Assert.Equal(Judgement.Perfect, Assert.Single(judge.FrameEvents).Judgement);
    }

    [Fact]
    public void AHoldReleasedEarlyMissesItsTail()
    {
        NoteJudge judge = new();
        judge.Add(new NoteData(3, 1.0, 2.0, 5f));
        Lanes input = new();

        input.Press(3);
        judge.Tick(1.0, input, 1.0);
        input.Release(3);
        judge.Tick(1.5, input, 1.0);

        JudgementEvent tail = Assert.Single(judge.FrameEvents);
        Assert.True(tail.IsTail);
        Assert.Equal(Judgement.Miss, tail.Judgement);
    }

    [Fact]
    public void AHoldKeptToItsEndIsPerfect()
    {
        NoteJudge judge = new();
        judge.Add(new NoteData(3, 1.0, 2.0, 5f));
        Lanes input = new();

        input.Press(3);
        judge.Tick(1.0, input, 1.0);
        input.Clear();
        judge.Tick(2.0, input, 1.0);

        JudgementEvent tail = Assert.Single(judge.FrameEvents);
        Assert.True(tail.IsTail);
        Assert.Equal(Judgement.Perfect, tail.Judgement);
    }

    [Fact]
    public void AHoldNobodyPressesMissesItsHeadAndItsTail()
    {
        NoteJudge judge = new();
        judge.Add(new NoteData(0, 1.0, 2.0, 5f));
        judge.Tick(1.2, new Lanes(), 1.0);
        Assert.Equal(new[] { false, true }, judge.FrameEvents.Select(judged => judged.IsTail));
        Assert.All(judge.FrameEvents, judged => Assert.Equal(Judgement.Miss, judged.Judgement));
        Assert.Equal(new[] { true, false }, judge.FrameEvents.Select(judged => judged.DrainsHealth));
        judge.Tick(2.5, new Lanes(), 1.0);
        Assert.Empty(judge.FrameEvents);
    }

    [Fact]
    public void APressIgnoresOtherLanesAndNotesTooFarAhead()
    {
        NoteJudge judge = new();
        judge.Add(new NoteData(0, 1.0, 1.0, 5f));
        judge.Add(new NoteData(1, 1.1, 1.1, 5f));
        judge.Add(new NoteData(1, 3.0, 3.0, 5f));
        Lanes input = new();
        input.Press(1);
        judge.Tick(1.1, input, 1.0);
        Assert.Equal(1, Assert.Single(judge.FrameEvents).Lane);
        input.Press(1);
        judge.Tick(1.12, input, 1.0);
        Assert.Empty(judge.FrameEvents);
        input.Release(1);
        judge.Tick(1.13, input, 1.0);
        Assert.Empty(judge.FrameEvents);

        input.Clear();
        judge.Tick(2.5, input, 1.0);
        Assert.Equal(3.0, Assert.Single(judge.Notes).Time);
        judge.Clear();
        Assert.Empty(judge.Notes);
        Assert.Empty(judge.FrameEvents);
    }

    [Fact]
    public void ReleasingAHoldTooEarlyMissesItsTail()
    {
        NoteJudge judge = new();
        judge.Add(new NoteData(0, 1.0, 3.0, 5f));
        judge.Add(new NoteData(1, 1.0, 1.0, 5f));
        Lanes input = new();
        input.Press(0);
        judge.Tick(1.0, input, 1.0);
        input.Release(0);
        judge.Tick(1.5, input, 1.0);
        Assert.Contains(judge.FrameEvents, judged => judged is { IsTail: true, Judgement: Judgement.Miss });
    }

    private sealed class Lanes : ILaneInput
    {
        private readonly bool[] pressed = new bool[LaneMask.LaneCount];
        private readonly bool[] released = new bool[LaneMask.LaneCount];
        private readonly bool[] held = new bool[LaneMask.LaneCount];

        public void Press(int lane)
        {
            Clear();
            pressed[lane] = true;
            held[lane] = true;
        }

        public void Release(int lane)
        {
            Clear();
            released[lane] = true;
            held[lane] = false;
        }

        public void Clear()
        {
            Array.Clear(pressed);
            Array.Clear(released);
        }

        public bool IsHeld(int lane) => held[lane];

        public bool WasPressed(int lane) => pressed[lane];

        public bool WasReleased(int lane) => released[lane];
    }
}
