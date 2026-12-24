using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Horror;

public class HushGameTests
{
    private const float Step = 0.1f;

    [Fact]
    public void TheHouseHasEveryProp()
    {
        HushLevel house = HushLevel.House;

        Assert.Equal(HorrorSession.FuseCount, house.Props.Count(prop => prop.Kind == HushInteraction.Fuse));
        Assert.Equal(3, house.Props.Count(prop => prop.Kind == HushInteraction.Wardrobe));
        Assert.Single(house.Props, prop => prop.Kind == HushInteraction.FuseBox);
        Assert.Single(house.Props, prop => prop.Kind == HushInteraction.Exit);
        Assert.All(house.RoamPoints.Append(house.Spawn), point => Assert.True(Inside(point)));
    }

    [Fact]
    public void WardrobesOpenTowardsTheRoom()
    {
        foreach (HushProp wardrobe in HushLevel.House.Props.Where(prop => prop.Kind == HushInteraction.Wardrobe))
        {
            Assert.True(Inside(wardrobe.Local(new Vector3(0f, 0f, HushGame.WalkPastDistance))), wardrobe.Name);
            Assert.False(Inside(wardrobe.Local(new Vector3(0f, 0f, -0.6f))), wardrobe.Name);
        }
    }

    [Fact]
    public void ThePromptNamesTheFuseInFront()
    {
        (HushGame game, FakeHushStage stage) = Start();
        game.Session.EndPrologue();
        HushProp fuse = Prop(game, "FuseKitchen");
        stage.StandBefore(fuse);

        game.Tick(Step, false);

        Assert.Same(fuse, game.Focus);
        Assert.Equal("E Take", game.Prompt("E"));
        Assert.Equal("Fuses 0/3", game.Objective());

        stage.Yaw += MathF.PI;
        game.Tick(Step, false);
        Assert.Null(game.Focus);
    }

    [Fact]
    public void TheFirstFuseWakesTheMonsterFarAway()
    {
        (HushGame game, FakeHushStage stage) = Start();
        HushProp fuse = Prop(game, "FuseKitchen");
        stage.StandBefore(fuse);

        game.Tick(Step, true);

        Assert.Equal(1, game.Session.Fuses);
        Assert.Contains(fuse, stage.Removed);
        Assert.DoesNotContain(fuse, game.Props);
        Assert.True(game.Brain.IsAwake);
        Assert.Equal(HushLevel.House.RoamPoints.Max(point => Vector3.Distance(point, stage.PlayerFeet)), Vector3.Distance(stage.MonsterFeet, stage.PlayerFeet), 3);
    }

    [Fact]
    public void TheMonsterIgnoresThePlayerWhileWaking()
    {
        (HushGame game, FakeHushStage stage) = Start();
        stage.StandBefore(Prop(game, "FuseKitchen"));
        game.Tick(Step, true);
        stage.Sees = true;

        game.TickMonster(Step);
        Assert.False(game.MonsterSees);

        for (float t = 0f; t < HushGame.WakeGrace; t += Step)
            game.TickMonster(Step);
        stage.MonsterFeet = stage.PlayerFeet + new Vector3(5f, 0f, 0f);
        game.TickMonster(Step);

        Assert.True(game.MonsterSees);
        Assert.Equal(MonsterState.Chase, game.Brain.State);
    }

    [Fact]
    public void HidingTurnsThePlayerToTheSlatsAndLeavingStepsOut()
    {
        (HushGame game, FakeHushStage stage) = Start();
        HushProp wardrobe = Prop(game, "WardrobeWest");
        stage.StandBefore(wardrobe);

        game.Tick(Step, true);

        Assert.Same(wardrobe, game.HidingIn);
        Assert.True(stage.Frozen);
        Assert.Equal(wardrobe.Position, stage.PlayerFeet);
        Vector3 facing = HushLevel.Forward(stage.Yaw);
        Assert.Equal(1f, Vector3.Dot(facing, HushLevel.Rotate(Vector3.UnitZ, wardrobe.Yaw)), 3);
        Assert.NotNull(game.Session.Hiding);
        Assert.Equal("Close your eyes | E Leave", game.Prompt("E"));

        game.Tick(Step, true);

        Assert.Null(game.HidingIn);
        Assert.False(stage.Frozen);
        Assert.Equal(HushGame.LeaveDistance, Vector3.Distance(wardrobe.Position, stage.PlayerFeet), 3);
    }

    [Fact]
    public void BeingCaughtSendsThePlayerBackAndTheMonsterAway()
    {
        (HushGame game, FakeHushStage stage) = Start();
        stage.StandBefore(Prop(game, "FuseKitchen"));
        game.Tick(Step, true);
        int caught = 0;
        game.Caught += () => caught++;
        for (float t = 0f; t < HushGame.WakeGrace; t += Step)
            game.TickMonster(Step);

        stage.Sees = true;
        stage.MonsterFeet = stage.PlayerFeet + new Vector3(0.5f, 0f, 0f);
        for (int tick = 0; tick < 20 && caught == 0; tick++)
            game.TickMonster(Step);

        Assert.Equal(1, caught);
        Assert.Equal(1, game.Session.TimesCaught);
        Assert.Equal(HushLevel.House.Spawn, stage.PlayerFeet);
        Assert.Equal(MonsterState.Retreat, game.Brain.State);
    }

    [Fact]
    public void AnUnseenPlayerIsNeverCaught()
    {
        (HushGame game, FakeHushStage stage) = Start();
        stage.StandBefore(Prop(game, "FuseKitchen"));
        game.Tick(Step, true);
        game.Unseen = true;
        for (float t = 0f; t < HushGame.WakeGrace; t += Step)
            game.TickMonster(Step);

        stage.Sees = true;
        stage.MonsterFeet = stage.PlayerFeet + new Vector3(0.5f, 0f, 0f);
        for (int tick = 0; tick < 40; tick++)
            game.TickMonster(Step);

        Assert.Equal(0, game.Session.TimesCaught);
        Assert.NotEqual(MonsterState.Chase, game.Brain.State);
    }

    [Fact]
    public void DebugKeysStayOffAndMoodsWrap()
    {
        (HushGame game, _) = Start();
        SimulatedAffectSource simulated = new();
        HushDebugTools tools = new(game, simulated, game.Session.Source);

        Assert.False(tools.KeysEnabled);
        tools.SetMood(-1);

        Assert.Equal("Amused", tools.MoodName);
        Assert.Same(simulated, game.Session.Source);
        Assert.Equal(HushDebugTools.Moods[^1].Valence, simulated.Valence);
    }

    [Fact]
    public void AllFusesPowerTheBoxAndOpenTheExit()
    {
        (HushGame game, FakeHushStage stage) = Start();
        foreach (HushProp fuse in game.Props.Where(prop => prop.Kind == HushInteraction.Fuse).ToList())
        {
            stage.StandBefore(fuse);
            game.Tick(Step, true);
        }

        HushProp exit = Prop(game, "ExitSwitch");
        stage.StandBefore(exit);
        game.Tick(Step, false);
        Assert.Equal("Locked", game.Prompt("E"));

        HushProp box = Prop(game, "FuseBoxSwitch");
        stage.StandBefore(box);
        game.Tick(Step, false);
        Assert.Equal("E Power on", game.Prompt("E"));
        game.Tick(Step, true);
        Assert.True(stage.Powered);
        Assert.Equal("Exit", game.Objective());

        stage.StandBefore(exit);
        game.Tick(Step, true);
        Assert.True(game.IsOver);
        Assert.True(stage.Frozen);
    }

    [Fact]
    public void LaughingMakesTheHouseAngrier()
    {
        AffectState calm = HorrorSignals.Affect(0.4f, AffectMood.Uneasy);
        AffectState amused = HorrorSignals.Affect(0.4f, AffectMood.Amused);
        TensionDirector plain = new();
        TensionDirector taunted = new();
        plain.Update(calm, Step);
        taunted.Update(amused, Step);

        Assert.True(taunted.Aggression > plain.Aggression);
        Assert.True(AtmosphereMapper.Compose(amused, 0f, 70f).LightColor.R > AtmosphereMapper.Compose(calm, 0f, 70f).LightColor.R - 0.01f);
        Assert.True(AtmosphereMapper.Compose(amused, 0f, 70f).LightColor.B < AtmosphereMapper.Compose(calm, 0f, 70f).LightColor.B);
    }

    [Fact]
    public void TheChartKeepsAtMostItsColumns()
    {
        AffectTimeline timeline = new();
        for (int second = 0; second < 600; second++)
            timeline.Record(second, 70f + (second % 10), HorrorSignals.Affect(0.2f));

        IReadOnlyList<(float Time, float Bpm, AffectMood Mood)> columns = HushTimelineChart.Columns(timeline, HushTimelineChart.MaxColumns);

        Assert.InRange(columns.Count, HushTimelineChart.MaxColumns / 2, HushTimelineChart.MaxColumns);
        Assert.All(columns, column => Assert.InRange(column.Bpm, 70f, 79f));
    }

    [Fact]
    public void ThePrologueKeepsTheAtmosphereSteady()
    {
        SimulatedAffectSource source = new() { Tension = 1f, Valence = -1f };
        HorrorSession session = new(source, new Random(1), new[] { ScareKind.Sound });
        for (float t = 0f; t < 20f; t += Step)
            session.Tick(Step);

        HorrorAtmosphere calm = session.Atmosphere;
        Assert.Equal(1f, calm.LightLevel);
        Assert.Equal(0f, calm.Flicker);
        Assert.Equal(0f, calm.Vignette);
        Assert.Equal(0f, calm.Desaturation);
        Assert.Equal(0f, calm.HeartbeatGain);
        Assert.Equal(AtmosphereMapper.Warm, calm.LightColor);

        session.EndPrologue();
        session.Tick(Step);
        Assert.True(session.Atmosphere.Vignette > 0.3f);
    }

    [Fact]
    public void TheMonsterFitsUnderTheDoorwaysInEveryPose()
    {
        HushFigureAnimator animator = new(new Random(5));
        MonsterState[] states = { MonsterState.Roam, MonsterState.Investigate, MonsterState.Search, MonsterState.Chase };
        foreach (MonsterState state in states)
        {
            float speed = state == MonsterState.Chase ? MonsterBrain.FastestChase : MonsterBrain.RoamSpeed;
            for (int frame = 0; frame < 300; frame++)
            {
                animator.Update(1f / 60f, speed, state, frame * 0.05f);
                AssertFits(animator.Pose);
            }
        }

        AssertFits(HushFigureAnimator.Apparition());
    }

    [Fact]
    public void FigureJointsComeAfterTheirParents()
    {
        for (int joint = 0; joint < HushFigure.JointCount; joint++)
            Assert.True(HushFigure.Joints[joint].Parent < joint, HushFigure.Joints[joint].Name);
        Assert.All(HushFigure.Parts, part => Assert.InRange(part.Joint, 0, HushFigure.JointCount - 1));
        Assert.Contains(HushFigure.Parts, part => part.Material == HushFigureMaterial.Eyes);
    }

    [Fact]
    public void TheMonsterIsPosedAndBreathesOnceAwake()
    {
        (HushGame game, FakeHushStage stage) = Start();
        game.Tick(Step, false);
        Assert.Equal(0, stage.Poses);

        stage.StandBefore(Prop(game, "FuseKitchen"));
        game.Tick(Step, true);
        game.Tick(Step, false);

        Assert.True(stage.Poses > 0);
        Assert.True(stage.Breath > 0f);
    }

    [Fact]
    public void DreadGrowsAsTheMonsterComesClose()
    {
        (HushGame game, FakeHushStage stage) = Start();
        stage.StandBefore(Prop(game, "FuseKitchen"));
        game.Tick(Step, true);
        game.Tick(Step, false);
        float far = game.Dread;

        stage.MonsterFeet = stage.PlayerFeet + new Vector3(HushGame.DreadNear, 0f, 0f);
        game.Tick(Step, false);

        Assert.Equal(0f, far);
        Assert.Equal(1f, game.Dread, 3);
    }

    [Fact]
    public void SkipWalksThroughTheDemo()
    {
        (HushGame game, FakeHushStage stage) = Start();

        game.Skip();
        Assert.Equal(HorrorStage.Explore, game.Session.Stage);
        for (int fuse = 0; fuse < HorrorSession.FuseCount; fuse++)
            game.Skip();
        Assert.Equal(HorrorSession.FuseCount, game.Session.Fuses);
        Assert.True(game.Brain.IsAwake);

        game.Skip();
        Assert.Equal(HorrorStage.Escape, game.Session.Stage);
        Assert.True(stage.Powered);
    }

    [Fact]
    public void AFrozenMonsterStaysPut()
    {
        (HushGame game, FakeHushStage stage) = Start();
        game.Skip();
        game.Skip();
        game.MonsterFrozen = true;

        game.TickMonster(Step);

        Assert.Equal(0f, stage.LastSpeed);
    }

    [Fact]
    public void ForcedScaresAreMarkedAndPlayed()
    {
        (HushGame game, FakeHushStage stage) = Start();
        game.Session.EndPrologue();

        game.Session.ForceScare(ScareKind.Sound);
        game.Session.ForceScare(ScareKind.Apparition);

        Assert.Contains(game.Session.Timeline.Events, marked => marked.Label == HorrorSession.ScareLabel(ScareKind.Sound));
        Assert.True(stage.Sounds > 0);
        Assert.True(stage.ApparitionPosed);
    }

    private static void AssertFits(IReadOnlyList<Vector3> pose)
    {
        float crown = HushFigure.Point(pose, HushFigure.Head, HushFigure.CrownOffset).Y;
        Assert.InRange(crown, 1.6f, 2.15f);
        foreach (int knee in new[] { HushFigure.KneeLeft, HushFigure.KneeRight })
            Assert.True(HushFigure.Point(pose, knee, new Vector3(0f, -0.49f, 0f)).Y > -0.05f);
    }

    [Theory]
    [InlineData(HushGame.GaspRange - 2f, MonsterState.Investigate)]
    [InlineData(HushGame.GaspRange + 2f, MonsterState.Roam)]
    public void AGaspDrawsAMonsterThatIsClose(float distance, MonsterState expected)
    {
        (HushGame game, FakeHushStage stage) = Start();
        SimulatedAffectSource source = (SimulatedAffectSource)game.Session.Source;
        stage.StandBefore(Prop(game, "FuseKitchen"));
        game.Tick(Step, true);
        stage.MonsterFeet = stage.PlayerFeet + new Vector3(distance, 0f, 0f);
        for (float t = 0f; t < HushGame.WakeGrace + 1f; t += Step)
        {
            game.Tick(Step, false);
            game.TickMonster(Step);
        }

        Assert.Equal(MonsterState.Roam, game.Brain.State);
        source.Startle();
        game.Tick(Step, false);

        Assert.Equal(1, game.Session.TimesStartled);
        Assert.Equal(expected, game.Brain.State);
    }

    private static bool Inside(Vector3 point) => point.X > -7.9f && point.X < 7.9f && point.Z > -7.9f && point.Z < 3.9f;

    private static HushProp Prop(HushGame game, string name) => game.Props.Single(prop => prop.Name == name);

    private static (HushGame Game, FakeHushStage Stage) Start()
    {
        FakeHushStage stage = new();
        HushGame game = new(stage, HushLevel.House, new SimulatedAffectSource(), new Random(3));
        return (game, stage);
    }

    private sealed class FakeHushStage : IHushStage
    {
        public Vector3 PlayerFeet { get; set; } = HushLevel.House.Spawn;

        public float Yaw { get; set; }

        public float PlayerYaw => Yaw;

        public Vector3 MonsterFeet { get; set; }

        public bool Sees { get; set; }

        public bool Frozen { get; private set; }

        public bool Powered { get; private set; }

        public List<HushProp> Removed { get; } = new();

        public void StandBefore(HushProp prop)
        {
            Vector3 front = HushLevel.Rotate(Vector3.UnitZ, prop.Yaw);
            PlayerFeet = new Vector3(prop.Position.X, 0f, prop.Position.Z) + front;
            Yaw = prop.Yaw;
        }

        public bool MonsterSeesPlayer() => Sees;

        public float ClearDistanceAhead(float maxDistance) => maxDistance;

        public void MovePlayer(Vector3 feet, float yaw)
        {
            PlayerFeet = feet;
            Yaw = yaw;
        }

        public void FreezePlayer(bool frozen) => Frozen = frozen;

        public void PlaceMonster(Vector3 feet) => MonsterFeet = feet;

        public void DriveMonster(Vector3 target, float speed, float deltaTime) => LastSpeed = speed;

        public void ShowApparition(Vector3 feet, bool visible)
        {
        }

        public void RemoveProp(HushProp prop) => Removed.Add(prop);

        public void Play(string cue, float volume = 1f)
        {
        }

        public void PlayAt(string cue, Vector3 position, float volume = 1f) => Sounds++;

        public void Growl(float volume)
        {
        }

        public void Blackout(float seconds)
        {
        }

        public void PowerOn() => Powered = true;

        public int Poses { get; private set; }

        public float Breath { get; private set; }

        public float LastSpeed { get; private set; } = -1f;

        public int Sounds { get; private set; }

        public bool ApparitionPosed { get; private set; }

        public void PoseMonster(IReadOnlyList<Vector3> pose) => Poses++;

        public void PoseApparition(IReadOnlyList<Vector3> pose) => ApparitionPosed = true;

        public void MonsterBreath(float volume) => Breath = volume;
    }
}
