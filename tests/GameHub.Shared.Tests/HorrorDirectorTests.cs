using System;
using GameHub.Horror;
using static HorrorSignals;

public sealed class HorrorDirectorTests
{
    [Fact]
    public void TheFirstScareWaitsForItsDelay()
    {
        TensionDirector director = new();

        Assert.Equal(-1f, FirstScare(director, Affect(0f), TensionDirector.FirstScareDelay - 1f));
    }

    [Fact]
    public void AnUnderStimulatedPlayerGetsScared()
    {
        float at = FirstScare(new TensionDirector(), Affect(0f), 60f);

        Assert.InRange(at, TensionDirector.FirstScareDelay - 0.01f, TensionDirector.FirstScareDelay + Step);
    }

    [Fact]
    public void APlayerAboveTheTargetIsLeftAlone()
    {
        Assert.Equal(-1f, FirstScare(new TensionDirector(), Affect(0.7f, AffectMood.Afraid), TensionDirector.BuildTime - 1f));
    }

    [Fact]
    public void AggressionFollowsArousalAndPhase()
    {
        TensionDirector director = new();
        director.Update(Affect(0.5f), Step);
        Assert.Equal(0.5f * TensionDirector.BuildAggression, director.Aggression, 3);

        director.ForceRelief();
        director.Update(Affect(0.5f), Step);
        Assert.Equal(0.5f * TensionDirector.ReliefAggression, director.Aggression, 3);
    }

    [Fact]
    public void ALongPanicForcesRelief()
    {
        TensionDirector director = new();
        for (float t = 0f; t < TensionDirector.PanicLimit + 1f; t += Step)
            director.Update(Affect(0.95f, AffectMood.Panicked), Step);

        Assert.Equal(TensionPhase.Relief, director.Phase);
    }

    [Fact]
    public void ReliefWaitsForThePlayerToCalmDown()
    {
        TensionDirector director = new();
        director.ForceRelief();
        for (float t = 0f; t < TensionDirector.ReliefTime + 5f; t += Step)
            director.Update(Affect(0.7f, AffectMood.Afraid), Step);
        Assert.Equal(TensionPhase.Relief, director.Phase);

        director.Update(Affect(0.3f), Step);
        Assert.Equal(TensionPhase.Build, director.Phase);
    }

    [Fact]
    public void TheSelectorTriesEveryKindFirst()
    {
        ScareSelector selector = new(new Random(1), new[] { ScareKind.Sound, ScareKind.Lights, ScareKind.Apparition });
        for (int i = 0; i < 3; i++)
        {
            selector.Fired(selector.Choose()!.Value, 0f);
            selector.Observe(0f, ScareSelector.Window);
        }

        Assert.All(selector.Kinds, kind => Assert.Equal(1, selector.Uses(kind)));
    }

    [Fact]
    public void TheSelectorLearnsWhatScaresThePlayer()
    {
        ScareSelector selector = new(new Random(7), new[] { ScareKind.Sound, ScareKind.Lights });
        for (int i = 0; i < 40; i++)
        {
            ScareKind kind = selector.Choose()!.Value;
            selector.Fired(kind, 0.2f);
            ScareResult? result = selector.Observe(kind == ScareKind.Lights ? 0.8f : 0.25f, ScareSelector.Window);
            Assert.Equal(kind, result?.Kind);
        }

        Assert.True(selector.Effect(ScareKind.Lights) > selector.Effect(ScareKind.Sound));
        Assert.True(selector.Uses(ScareKind.Lights) > selector.Uses(ScareKind.Sound) * 2);
    }

    [Fact]
    public void TheSelectorOnlyUsesTheKindsItWasGiven()
    {
        ScareSelector selector = new(new Random(3), new[] { ScareKind.Lights });
        for (int i = 0; i < 10; i++)
            Assert.Equal(ScareKind.Lights, selector.Choose());
    }

    [Fact]
    public void UnavailableScaresAreNeverChosen()
    {
        ScareSelector selector = new(new Random(5), new[] { ScareKind.Lights, ScareKind.Chase });
        selector.SetAvailable(ScareKind.Chase, false);
        for (int i = 0; i < 20; i++)
        {
            ScareKind kind = selector.Choose()!.Value;
            Assert.Equal(ScareKind.Lights, kind);
            selector.Fired(kind, 0f);
            selector.Observe(0f, ScareSelector.Window);
        }

        selector.SetAvailable(ScareKind.Lights, false);
        Assert.Null(selector.Choose());
    }

    private static float FirstScare(TensionDirector director, AffectState affect, float seconds)
    {
        for (float t = 0f; t < seconds; t += Step)
        {
            if (director.Update(affect, Step))
                return t + Step;
        }

        return -1f;
    }
}
