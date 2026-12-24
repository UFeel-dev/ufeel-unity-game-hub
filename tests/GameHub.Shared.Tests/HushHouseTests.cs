using System.Numerics;
using GameHub.Horror;

namespace GameHub.Shared.Tests;

public class HushHouseTests
{
    private const float Step = 0.1f;

    private readonly FakeHushStage stage = new();
    private readonly SimulatedAffectSource signals = new();

    [Fact]
    public void ThePromptFollowsTheProgress()
    {
        HushGame game = Start();
        Assert.Equal(string.Empty, game.Objective());
        Assert.Same(HushPrompt.None, game.CurrentPrompt());
        Assert.Equal(string.Empty, game.Prompt("E"));

        Face(game, "WardrobeWest");
        Assert.Equal("E Hide", game.Prompt("E"));
        Face(game, "ExitSwitch");
        Assert.Equal("Locked", game.Prompt("E"));
        Face(game, "FuseBoxSwitch");
        Assert.Same(HushPrompt.None, game.CurrentPrompt());

        game.Skip();
        for (int i = 0; i < HorrorSession.FuseCount; i++)
            game.Skip();
        Assert.Equal("Fuse box", game.Objective());
        Face(game, "FuseBoxSwitch");
        Assert.Equal("E Power on", game.Prompt("E"));

        game.Tick(Step, true);
        Assert.Equal("Exit", game.Objective());
        Face(game, "FuseBoxSwitch");
        Assert.Same(HushPrompt.None, game.CurrentPrompt());
        game.Skip();
        Assert.Equal(HorrorStage.Escape, game.Session.Stage);
        Face(game, "ExitSwitch");
        Assert.Equal("E Escape", game.Prompt("E"));

        game.Tick(Step, true);
        game.Tick(Step, false);
        game.TickMonster(Step);
        Assert.Null(game.Focus);
        Assert.Equal(0f, game.Dread);
        Assert.Equal(0f, stage.Breath);
        Assert.Equal(string.Empty, game.Objective());
    }

    [Fact]
    public void AskingForCalmHidesTheEyesHintOnceClosed()
    {
        HushGame game = Start();
        game.Session.EndPrologue();
        Face(game, "WardrobeWest");
        game.Tick(Step, true);
        Assert.Equal("Close your eyes | E Leave", game.Prompt("E"));

        signals.EyesClosed = true;
        game.Tick(Step, false);

        Assert.Equal("E Leave", game.Prompt("E"));
    }

    [Fact]
    public void StayingCalmInAWardrobeSendsTheMonsterAway()
    {
        HushGame game = Awake();
        Face(game, "WardrobeWest");
        game.Tick(Step, true);
        Assert.Equal(MonsterState.Investigate, game.Brain.State);
        Assert.NotNull(game.HidingIn);

        signals.EyesClosed = true;
        Run(game, HorrorSession.HideTime, () => game.Session.Hiding!.IsComplete);

        Assert.True(game.Session.Hiding!.IsComplete);
        Assert.Equal(MonsterState.Retreat, game.Brain.State);
    }

    [Fact]
    public void PanicInAWardrobeCallsTheMonster()
    {
        HushGame game = Awake();
        Face(game, "WardrobeWest");
        game.Tick(Step, true);
        Vector3 wardrobe = game.HidingIn!.Position;
        int growls = stage.Growls;

        signals.Tension = 1f;
        Run(game, 40f, () => game.Session.Hiding is not { IsExposed: false });

        Assert.True(game.Session.Hiding!.IsExposed);
        Assert.False(game.Session.IsConcealed);
        Assert.True(stage.Growls > growls);
        game.TickMonster(Step);
        Assert.Equal(new Vector3(wardrobe.X, 0f, wardrobe.Z), stage.LastTarget);

        stage.MonsterFeet = stage.PlayerFeet;
        Run(game, 1f, () => game.Session.TimesCaught > 0);
        Assert.Null(game.HidingIn);
        Assert.False(stage.Frozen);
        Assert.Equal(HushLevel.House.Spawn, stage.PlayerFeet);
    }

    [Fact]
    public void TheMonsterChasesWhatItSeesAndCatchesIt()
    {
        HushGame game = Awake();
        int caught = 0;
        game.Caught += () => caught++;
        stage.MonsterFeet = stage.PlayerFeet + new Vector3(5f, 0f, 0f);
        Run(game, HushGame.WakeGrace + 0.5f, () => false);

        stage.Sees = true;
        Run(game, 1f, () => false);
        Assert.True(game.MonsterSees);
        Assert.Equal(MonsterState.Chase, game.Brain.State);
        Assert.InRange(stage.LastSpeed, MonsterBrain.SlowestChase, MonsterBrain.FastestChase);
        Assert.Equal(1f, stage.Breath);

        stage.MonsterFeet = stage.PlayerFeet + new Vector3(1f, 0f, 0f);
        game.TickMonster(Step);

        Assert.Equal(1, caught);
        Assert.Contains(HushCue.Caught, stage.Played);
        Assert.Equal(1, stage.Blackouts);
        Assert.Equal(1, game.Session.TimesCaught);
        Assert.Equal(MonsterState.Retreat, game.Brain.State);
        game.Tick(Step, false);
        Assert.Equal(0.35f, stage.Breath);
    }

    [Fact]
    public void AnUnseenPlayerIsNeverCaught()
    {
        HushGame game = Awake();
        game.Unseen = true;
        stage.Sees = true;
        stage.MonsterFeet = stage.PlayerFeet;

        Run(game, HushGame.WakeGrace + 5f, () => false);

        Assert.Equal(0, game.Session.TimesCaught);
        Assert.False(game.MonsterSees);
    }

    [Fact]
    public void TheMonsterSearchesThenWalksAgain()
    {
        HushGame game = Awake();
        HashSet<MonsterState> seen = new();
        stage.MonsterFeet = new Vector3(100f, 0f, 100f);
        game.Session.ForceScare(ScareKind.Chase);
        Assert.Equal(MonsterState.Investigate, game.Brain.State);
        stage.MonsterFeet = stage.PlayerFeet + new Vector3(0f, 0f, 1.45f);
        Vector3 player = stage.PlayerFeet;
        stage.PlayerFeet = new Vector3(100f, 0f, 100f);
        stage.MonsterFeet = player;

        Run(game, MonsterBrain.SearchTime + 1f, () => !seen.Add(game.Brain.State) && false);

        Assert.Superset(new HashSet<MonsterState> { MonsterState.Search, MonsterState.Roam }, seen);
    }

    [Fact]
    public void TheMonsterStopsNowAndThenOnItsWay()
    {
        HushGame game = Awake();
        List<float> speeds = new();
        stage.MonsterFeet = new Vector3(100f, 0f, 100f);

        Run(game, 40f, () =>
        {
            speeds.Add(stage.LastSpeed);
            return false;
        });

        Assert.Contains(0f, speeds);
        Assert.Contains(MonsterBrain.RoamSpeed, speeds);
    }

    [Fact]
    public void TheHouseMakesNoisesWhilePlaying()
    {
        HushGame game = Start();
        game.Session.EndPrologue();

        for (float time = 0f; time < HushGame.LongestAmbient + 1f; time += Step)
            game.Tick(Step, false);

        Assert.Contains(stage.Placed, sound => HushLevel.House.RoamPoints.Any(point => point.X == sound.Position.X && point.Z == sound.Position.Z));
    }

    [Fact]
    public void ASoundScareComesFromBehindOrTheSide()
    {
        HushGame game = Start();
        game.Session.EndPrologue();
        for (int i = 0; i < 60; i++)
            game.Session.ForceScare(ScareKind.Sound);

        Vector3 forward = HushLevel.Forward(stage.PlayerYaw);
        Assert.Equal(5, stage.Placed.Select(sound => sound.Cue).Distinct().Count());
        foreach ((string cue, Vector3 position) in stage.Placed)
        {
            float ahead = Vector3.Dot(position - stage.PlayerFeet, forward);
            if (cue == HushCue.Scrape)
                Assert.Equal(0f, ahead, 3);
            else
                Assert.True(ahead < -1f, $"{cue} at {ahead}");
        }
    }

    [Fact]
    public void LightsOutBlacksOutAndWhispers()
    {
        HushGame game = Start();
        for (int i = 0; i < 20; i++)
            game.Session.ForceScare(ScareKind.Lights);

        Assert.Equal(20, stage.Blackouts);
        Assert.Equal(new[] { HushCue.Creak, HushCue.Whisper }, stage.Placed.Select(sound => sound.Cue).Distinct().Order());
    }

    [Fact]
    public void TheApparitionStandsInFrontOfTheWallAndLeaves()
    {
        HushGame game = Start();
        stage.ClearDistance = 5f;

        game.Session.ForceScare(ScareKind.Apparition);
        Assert.True(stage.ApparitionShown);
        Assert.Equal(5f - HushGame.ApparitionBackoff, Vector3.Distance(stage.PlayerFeet, stage.ApparitionFeet), 3);

        for (float time = 0f; time < HushGame.ApparitionTime + Step; time += Step)
            game.Tick(Step, false);
        Assert.False(stage.ApparitionShown);
    }

    [Fact]
    public void WithoutRoomTheApparitionWhispersInstead()
    {
        HushGame game = Start();
        stage.ClearDistance = 2f;

        game.Session.ForceScare(ScareKind.Apparition);

        Assert.False(stage.ApparitionShown);
        Assert.Equal(HushCue.Whisper, Assert.Single(stage.Placed).Cue);
    }

    [Fact]
    public void TheMonsterWakesFarFromThePlayer()
    {
        HushGame game = Start();
        stage.PlayerFeet = HushLevel.House.MonsterHome;

        game.Skip();
        game.Skip();

        Assert.True(Vector3.Distance(stage.MonsterFeet, stage.PlayerFeet) > 10f);
    }

    [Fact]
    public void TheSessionIgnoresStepsOutOfOrder()
    {
        HorrorSession session = new(signals, new Random(1), new[] { ScareKind.Sound, ScareKind.Chase });
        Assert.False(session.RestorePower());
        session.Escape();
        Assert.Equal(HorrorStage.Prologue, session.Stage);
        for (int i = 0; i < HorrorSession.FuseCount + 1; i++)
            session.CollectFuse();
        session.EndPrologue();
        Assert.Equal(HorrorSession.FuseCount, session.Fuses);
        Assert.Equal(HorrorStage.Hunt, session.Stage);

        session.BeginHiding();
        MeditationSession? hiding = session.Hiding;
        session.BeginHiding();
        Assert.Same(hiding, session.Hiding);

        List<ScareKind> asked = new();
        session.ScareRequested += asked.Add;
        Assert.True(session.RestorePower());
        session.Escape();
        session.ForceScare(ScareKind.Sound);
        Assert.Empty(asked);
        Assert.Null(session.Hiding);
    }

    [Fact]
    public void EveryScareIsMeasuredAndReported()
    {
        HorrorSession session = new(signals, new Random(1), new[] { ScareKind.Sound, ScareKind.Lights });
        List<ScareResult> results = new();
        session.ScareMeasured += results.Add;
        session.EndPrologue();
        session.ForceScare(ScareKind.Sound);
        session.ForceScare(ScareKind.Lights);
        Assert.Equal(ScareKind.Sound, Assert.Single(results).Kind);

        signals.Tension = 1f;
        signals.Valence = -1f;
        for (int i = 0; i < 300; i++)
            session.Tick(Step);

        Assert.True(results.Count >= 2);
        HorrorReport report = HorrorReport.From(session);
        Assert.NotNull(report.StrongestScare);
        Assert.InRange(report.FearShare, 0.1f, 1f);
        Assert.Equal(session.Time, report.Duration);
        Assert.Equal("Chase", HorrorSession.ScareLabel(ScareKind.Chase));
    }

    [Fact]
    public void AnEmptySessionHasNoFear()
    {
        HorrorReport report = HorrorReport.From(new HorrorSession(signals, new Random(1), new[] { ScareKind.Sound }));

        Assert.Equal(0f, report.FearShare);
        Assert.Null(report.PeakBpm);
        Assert.Null(report.StrongestScare);
    }

    [Fact]
    public void ScaresAndRoamPointsAreRequired()
    {
        Assert.Throws<ArgumentException>(() => new ScareSelector(new Random(1), Array.Empty<ScareKind>()));
        Assert.Throws<ArgumentException>(() => new MonsterBrain(Array.Empty<Vector3>(), new Random(1)));
    }

    [Fact]
    public void ADormantMonsterIgnoresEverything()
    {
        MonsterBrain brain = new(HushLevel.House.RoamPoints, new Random(1));
        brain.Alert(Vector3.One);
        brain.Retreat(Vector3.One);
        Assert.Equal(MonsterState.Dormant, brain.State);

        brain.Wake();
        brain.Retreat(Vector3.Zero);
        brain.Alert(Vector3.One);
        brain.Wake();
        Assert.Equal(MonsterState.Retreat, brain.State);

        Vector3 far = new(200f, 0f, 0f);
        for (float time = 0f; time < MonsterBrain.RetreatTime + Step; time += Step)
            brain.Update(new MonsterSenses(Vector3.Zero, far, false, false, 0f), 0f, Step);
        Assert.Equal(MonsterState.Roam, brain.State);
    }

    [Fact]
    public void AHeardPlayerKeepsTheChaseGoing()
    {
        MonsterBrain brain = new(HushLevel.House.RoamPoints, new Random(1));
        brain.Wake();
        Vector3 player = new(6f, 0f, 0f);
        brain.Update(new MonsterSenses(Vector3.Zero, player, true, false, 10f), 0.5f, Step);
        Assert.Equal(MonsterState.Chase, brain.State);
        for (float time = 0f; time < MonsterBrain.LoseTime * 2f; time += Step)
            brain.Update(new MonsterSenses(Vector3.Zero, player, false, false, 10f), 0.5f, Step);
        Assert.Equal(MonsterState.Chase, brain.State);

        for (float time = 0f; time < MonsterBrain.LoseTime + Step; time += Step)
            brain.Update(new MonsterSenses(Vector3.Zero, player, false, false, 0f), 0.5f, Step);
        Assert.Equal(MonsterState.Investigate, brain.State);
    }

    private HushGame Start() => new(stage, HushLevel.House, signals, new Random(3));

    private HushGame Awake()
    {
        HushGame game = Start();
        game.Skip();
        game.Skip();
        return game;
    }

    private void Face(HushGame game, string prop)
    {
        stage.StandBefore(game.Props.Single(item => item.Name == prop));
        game.Tick(Step, false);
    }

    private static void Run(HushGame game, float seconds, Func<bool> until)
    {
        for (float time = 0f; time < seconds && !until(); time += Step)
        {
            game.Tick(Step, false);
            game.TickMonster(Step);
        }
    }
}
