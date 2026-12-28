using GameHub.Common.Synth;
using GameHub.Horror;
using static HorrorSignals;

public sealed class HorrorRunTests
{
    private static readonly ScareKind[] AllKinds = { ScareKind.Sound, ScareKind.Lights, ScareKind.Apparition, ScareKind.Chase };

    [Fact]
    public void TheFirstFuseWakesTheHuntAndAllowsChases()
    {
        HorrorSession session = Exploring();
        Assert.False(session.Scares.IsAvailable(ScareKind.Chase));

        session.CollectFuse();

        Assert.Equal(HorrorStage.Hunt, session.Stage);
        Assert.True(session.Scares.IsAvailable(ScareKind.Chase));
    }

    [Fact]
    public void PowerNeedsEveryFuseThenTheDoorOpens()
    {
        HorrorSession session = Exploring();
        session.CollectFuse();
        session.CollectFuse();
        Assert.False(session.RestorePower());

        session.CollectFuse();
        session.CollectFuse();
        Assert.Equal(HorrorSession.FuseCount, session.Fuses);
        Assert.True(session.RestorePower());
        Assert.Equal(HorrorStage.Escape, session.Stage);

        session.Escape();
        Assert.Equal(HorrorStage.Ended, session.Stage);
        Assert.False(session.IsPlaying);
    }

    [Fact]
    public void AFuseTakenDuringThePrologueEndsIt()
    {
        HorrorSession session = new(new SimulatedAffectSource(), new Random(1), AllKinds);
        session.CollectFuse();

        Assert.Equal(HorrorStage.Hunt, session.Stage);
    }

    [Fact]
    public void ACalmHiderStaysConcealedAndANervousOneIsExposed()
    {
        SimulatedAffectSource calm = new();
        HorrorSession calmSession = Hiding(calm);
        Tick(calmSession, HorrorSession.HideTime);
        Assert.True(calmSession.IsConcealed);
        Assert.True(calmSession.Hiding!.IsComplete);

        SimulatedAffectSource nervous = new();
        HorrorSession nervousSession = Hiding(nervous);
        nervous.Tension = 1f;
        Tick(nervousSession, 15f);
        Assert.True(nervousSession.Hiding!.IsExposed);
        Assert.False(nervousSession.IsConcealed);
    }

    [Fact]
    public void NoScareInterruptsAHidingPlayer()
    {
        SimulatedAffectSource source = new();
        HorrorSession session = Hiding(source);
        int scares = 0;
        session.ScareRequested += _ => scares++;
        Tick(session, 90f);

        Assert.Equal(0, scares);
    }

    [Fact]
    public void BeingCaughtEndsHidingAndGivesRelief()
    {
        HorrorSession session = Hiding(new SimulatedAffectSource());
        session.MarkCaught();

        Assert.Null(session.Hiding);
        Assert.Equal(1, session.TimesCaught);
        Assert.Equal(TensionPhase.Relief, session.Director.Phase);
        Assert.Equal("Caught", session.Timeline.Events[^1].Label);
    }

    [Fact]
    public void TheReportSumsUpTheRun()
    {
        SimulatedAffectSource source = new();
        HorrorSession session = new(source, new Random(1), AllKinds);
        Tick(session, HorrorSession.PrologueTime + 1f);
        session.CollectFuse();
        source.Tension = 1f;
        Tick(session, 8f);
        source.Tension = 0f;
        Tick(session, 30f);
        session.MarkCaught();

        HorrorReport report = HorrorReport.From(session);

        Assert.True(report.PeakBpm > 110f);
        Assert.Equal(session.Time, report.Duration);
        Assert.Equal(1, report.TimesCaught);
        Assert.InRange(report.FearShare, 0.01f, 0.5f);
    }

    [Fact]
    public void StemsLoopAndSoundsFit()
    {
        foreach ((string name, Func<float[]> synthesize) in HorrorSynth.Stems)
        {
            float[] stem = synthesize();
            Assert.Equal(ProceduralAudio.Count(HorrorSynth.LoopSeconds), stem.Length);
            Assert.True(MathF.Abs(stem[0] - stem[^1]) < 0.05f, name);
            Assert.Equal(HorrorSynth.StemPeak, stem.Max(MathF.Abs), 3);
        }

        foreach ((string name, Func<float[]> synthesize) in HorrorSynth.Sounds)
        {
            float[] sound = synthesize();
            Assert.True(sound.Length < ProceduralAudio.Count(4.5f), name);
            Assert.Equal(HorrorSynth.SoundPeak, sound.Max(MathF.Abs), 3);
            Assert.True(MathF.Abs(sound[^1]) < 0.01f, name);
        }
    }

    [Fact]
    public void LoopsAreSeamless()
    {
        foreach ((string name, Func<float[]> synthesize) in HorrorSynth.Loops)
        {
            float[] loop = synthesize();
            Assert.True(loop.Length >= ProceduralAudio.Count(HorrorSynth.BreathSeconds), name);
            Assert.True(MathF.Abs(loop[0] - loop[^1]) < 0.1f, name);
            Assert.Equal(HorrorSynth.SoundPeak, loop.Max(MathF.Abs), 3);
        }
    }

    [Fact]
    public void SeamlessBlendsTheTailIntoTheHead()
    {
        float[] ramp = { 0f, 1f, 2f, 3f, 4f, 5f };
        float[] loop = HorrorSynth.Seamless(ramp, 2);

        Assert.Equal(new[] { 4f, 3f, 2f, 3f }, loop);
    }

    private static HorrorSession Exploring()
    {
        HorrorSession session = new(new SimulatedAffectSource(), new Random(1), AllKinds);
        session.EndPrologue();
        return session;
    }

    private static HorrorSession Hiding(SimulatedAffectSource source)
    {
        HorrorSession session = new(source, new Random(1), AllKinds);
        session.CollectFuse();
        session.BeginHiding();
        return session;
    }

    private static void Tick(HorrorSession session, float seconds)
    {
        for (float t = 0f; t < seconds; t += Step)
            session.Tick(Step);
    }
}
