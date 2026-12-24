using System;
using System.Collections.Generic;
using GameHub.Common.Synth;
using GameHub.Horror;
using static HorrorSignals;

public sealed class HorrorSessionTests
{
    private static readonly ScareKind[] AllKinds = { ScareKind.Sound, ScareKind.Lights, ScareKind.Apparition, ScareKind.Chase };

    [Fact]
    public void BreathingFollowsTheGuide()
    {
        BreathingGuide guide = new();
        Assert.Equal(0f, guide.Fill, 3);

        guide.Tick(BreathingGuide.InhaleTime - 0.001f);
        Assert.True(guide.IsInhaling);
        Assert.Equal(1f, guide.Fill, 2);

        guide.Tick(BreathingGuide.ExhaleTime + 0.01f);
        Assert.Equal(1, guide.Breaths);
    }

    [Fact]
    public void MeditationProgressesFasterWithEyesClosed()
    {
        MeditationSession open = new(30f, false);
        MeditationSession closed = new(30f, false);
        for (float t = 0f; t < 10f; t += Step)
        {
            open.Update(Affect(0.1f), false, Step);
            closed.Update(Affect(0.1f), true, Step);
        }

        Assert.Equal(closed.Progress, open.Progress * MeditationSession.EyesClosedBonus, 2);
    }

    [Fact]
    public void ACalmingPlayerProgressesEvenAboveTheCalmLevel()
    {
        MeditationSession session = new(30f, true);
        session.Update(Affect(0.6f, AffectMood.Afraid, MeditationSession.CalmingTrend), false, 1f);

        Assert.True(session.IsSettling);
        Assert.True(session.Progress > 0f);
    }

    [Fact]
    public void ARisingHeartGivesTheHidingPlaceAway()
    {
        MeditationSession session = new(30f, true);
        for (float t = 0f; t < MeditationSession.ExposeTime + 1f; t += Step)
            session.Update(Affect(0.5f, AffectMood.Uneasy, MeditationSession.RisingTrend), false, Step);

        Assert.True(session.IsExposed);
    }

    [Fact]
    public void AStartleCostsTheHidingPlaceSomeCover()
    {
        AffectState startled = new(0.2f, 0f, 0f, 1f, AffectMood.Calm, 0.2f, 0.9f, 0f, 0.8f, true);
        MeditationSession session = new(30f, true);
        session.Update(startled, false, Step);

        Assert.InRange(session.Exposure, MeditationSession.StartleExposure - 0.02f, MeditationSession.StartleExposure);
    }

    [Fact]
    public void AnUnhappyFaceChillsTheHouse()
    {
        HorrorAtmosphere neutral = AtmosphereMapper.Compose(new AffectState(0.1f, 0f, 0f, 1f, AffectMood.Calm, null, 0.1f, 0.3f), 0f, 70f);
        HorrorAtmosphere unhappy = AtmosphereMapper.Compose(new AffectState(0.1f, -0.5f, 0f, 1f, AffectMood.Calm, null, 0.1f, 0.3f), 0f, 70f);

        Assert.True(unhappy.LightColor.B > neutral.LightColor.B);
        Assert.True(unhappy.Desaturation > neutral.Desaturation);
        Assert.True(unhappy.StringsGain > neutral.StringsGain);
        Assert.Equal(neutral.HearingRadius, unhappy.HearingRadius);
    }

    [Fact]
    public void ThePrologueCapturesTheBaselineThenExplores()
    {
        SimulatedAffectSource source = new();
        HorrorSession session = new(source, new Random(1), AllKinds);
        Tick(session, HorrorSession.PrologueTime + 1f);

        Assert.Equal(HorrorStage.Explore, session.Stage);
        Assert.True(session.Baseline.IsCaptured);
        Assert.Equal(SimulatedAffectSource.RestingBpm, session.Baseline.RestingBpm);
    }

    [Fact]
    public void TheAtmosphereTurnsFromWarmToBloodRed()
    {
        SimulatedAffectSource source = new();
        HorrorSession session = new(source, new Random(1), AllKinds);
        Tick(session, HorrorSession.PrologueTime + 1f);
        HorrorAtmosphere calm = session.Atmosphere;

        source.Tension = 1f;
        Tick(session, 7f);
        HorrorAtmosphere scared = session.Atmosphere;

        Assert.True(calm.LightColor.B < calm.LightColor.R);
        Assert.True(scared.LightColor.R > 0.8f && scared.LightColor.G < 0.3f);
        Assert.True(scared.LanternRange < calm.LanternRange);
        Assert.True(scared.HearingRadius > calm.HearingRadius * 3f);
        Assert.True(scared.Bpm > calm.Bpm + 40f);
    }

    [Fact]
    public void ABoredPlayerGetsScaresThatAreMeasured()
    {
        SimulatedAffectSource source = new();
        HorrorSession session = new(source, new Random(1), AllKinds);
        List<ScareKind> requested = new();
        List<ScareResult> measured = new();
        session.ScareRequested += kind =>
        {
            requested.Add(kind);
            source.Startle();
        };
        session.ScareMeasured += measured.Add;
        session.EndPrologue();
        Tick(session, 120f);

        Assert.NotEmpty(requested);
        Assert.NotEmpty(measured);
        Assert.All(measured, result => Assert.True(result.Effect > 0f));
        Assert.Equal(requested.Count, session.Timeline.Events.Count);
    }

    [Fact]
    public void ThePeakBpmIsTheHighestReading()
    {
        AffectTimeline timeline = new();
        timeline.Record(0f, 70f, Affect(0.1f));
        timeline.Record(6f, 128f, Affect(0.9f));
        timeline.Record(30f, 90f, Affect(0.4f));

        TimelinePoint? peak = timeline.PeakBpm();
        Assert.Equal(128f, peak?.Bpm);
        Assert.Equal(6f, peak?.Time);
    }

    [Fact]
    public void TheHeartbeatHasTwoThumps()
    {
        float[] beat = HeartbeatSynth.Beat();
        int dub = ProceduralAudio.Count(HeartbeatSynth.DubDelay);

        Assert.Equal(ProceduralAudio.Count(HeartbeatSynth.Length), beat.Length);
        Assert.True(Peak(beat, 0, dub) > Peak(beat, dub, beat.Length));
        Assert.True(Peak(beat, dub, beat.Length) > 0.3f);
    }

    private static void Tick(HorrorSession session, float seconds)
    {
        for (float t = 0f; t < seconds; t += Step)
            session.Tick(Step);
    }

    private static float Peak(float[] samples, int from, int to)
    {
        float peak = 0f;
        for (int i = from; i < to; i++)
            peak = MathF.Max(peak, MathF.Abs(samples[i]));
        return peak;
    }
}
