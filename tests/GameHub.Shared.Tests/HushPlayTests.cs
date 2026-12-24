using System.Numerics;
using GameHub.Common;
using GameHub.Horror;
using GameHub.Platform;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class HushPlayTests : IDisposable
{
    private const float Step = 0.1f;

    private readonly FakeServices services = new();
    private readonly FakeUiLayers layers = new();
    private readonly FakeHushStage stage = new();
    private readonly SimulatedAffectSource live = new();
    private HushPlay? play;

    public HushPlayTests()
    {
        EyeControl.Reset();
        PlayerScene.Reset();
    }

    private FakeUiLayer Hud => layers.Layers["HushHud"];

    private FakeUiLayer End => layers.Layers["HushEnd"];

    private FakeUiLayer Debug => layers.Layers["HushDebug"];

    private FakeListScreen Options => layers.Layers["HushOptions"].HubUi.Screens["HushOptions"];

    public void Dispose()
    {
        play?.Close();
        PlayerScene.Reset();
    }

    [Fact]
    public void ARunGoesFromThePrologueToTheEndScreen()
    {
        HushPlay hush = Start();
        Update();
        Assert.Contains("Breathe in", layers.Layers["HushBreathing"].VisibleTexts);
        Run(5f);
        Assert.Contains("Breathe out", layers.Layers["HushBreathing"].VisibleTexts);
        Assert.Equal(HorrorStage.Prologue, hush.Game.Session.Stage);

        hush.Game.Skip();
        Run(6f);
        Assert.Empty(layers.Layers["HushBreathing"].VisibleTexts);

        foreach (string fuse in new[] { "FuseKitchen", "FuseStore", "FuseHall" })
        {
            Face(fuse);
            Assert.Contains("Take", Hud.VisibleTexts);
            Assert.Contains("Interact", Hud.VisibleTexts);
            Interact();
        }

        Assert.Contains("Fuse box", Hud.VisibleTexts);
        Assert.True(hush.Atmosphere.HearingRadius > 0f);
        Face("FuseBoxSwitch");
        Interact();
        Assert.Contains("Exit", Hud.VisibleTexts);
        Face("ExitSwitch");
        Interact();

        Assert.True(hush.IsOver);
        Assert.Equal(0f, hush.Dread);
        Assert.Equal(0f, stage.Breath);
        Assert.Empty(Hud.VisibleTexts);
        Assert.Contains("You escaped", End.VisibleTexts);
        Assert.Contains("times caught", End.VisibleTexts);
        Assert.Contains(End.VisibleTexts, text => text.EndsWith(" bpm"));

        bool left = false;
        services.Flow.HubLoading = () => left = true;
        Update();
        Assert.False(left);
        Press(MenuKey.Confirm);
        Assert.True(left);
    }

    [Fact]
    public void HidingShowsTheSlatsTheBreathingAndTheEyes()
    {
        HushPlay hush = Start();
        hush.Game.Skip();
        Run(6f);
        Assert.Empty(ShownIn("HushHiding"));
        Face("WardrobeWest");
        Interact();
        Run(1f);
        Assert.Contains("Close your eyes", Hud.VisibleTexts);
        Assert.Contains("Leave", Hud.VisibleTexts);
        Assert.NotEmpty(layers.Layers["HushBreathing"].VisibleTexts);
        int calm = ShownIn("HushHiding").Count();

        live.EyesClosed = true;
        live.Tension = 1f;
        Run(3f);
        Assert.True(ShownIn("HushHiding").Count() > calm);

        Interact();
        live.EyesClosed = false;
        Run(6f);
        Assert.Empty(ShownIn("HushHiding"));
    }

    [Fact]
    public void BeingCaughtFlashesTheScreen()
    {
        HushPlay hush = Start();
        hush.Game.Skip();
        hush.Game.Skip();
        for (float time = 0f; time < HushGame.WakeGrace + 1f; time += Step)
        {
            stage.MonsterFeet = new Vector3(100f, 0f, 0f);
            hush.Update(Step);
            hush.UpdatePhysics(Step);
        }

        stage.MonsterFeet = stage.PlayerFeet;
        hush.UpdatePhysics(Step);
        hush.Update(Step);

        Assert.Equal(1, hush.Game.Session.TimesCaught);
        FakeUiNode flash = Hud.Nodes[0];
        Assert.True(flash.IsShown);
        Run(8f);
        Assert.False(flash.IsShown);
    }

    [Fact]
    public void TheDebugKeysAreOffInAReleaseBuild()
    {
        HushPlay hush = Start();
        PressAction(KeyAction.DebugOptions);
        Press(MenuKey.Debug);

        Assert.False(Options.IsVisible);
        Assert.Empty(Debug.VisibleTexts);
        Assert.False(hush.Game.Session.Source.IsSimulated && hush.Game.Session.Source != live);
    }

    [Fact]
    public void TheDebugOptionsPauseAndChangeTheGame()
    {
        HushPlay hush = Start(true);
        PressAction(KeyAction.DebugOptions);
        Assert.True(Options.IsVisible);
        Assert.Equal(0f, services.Clock.TimeScale);
        stage.MonsterFeet = Vector3.One;
        hush.UpdatePhysics(Step);
        Assert.Equal(-1f, stage.LastSpeed);

        Choose("Debug keys");
        Assert.Equal("On", Options.Entry("Debug keys").Detail);
        Choose("Unseen");
        Assert.True(hush.Game.Unseen);
        Choose("Freeze monster");
        Assert.True(hush.Game.MonsterFrozen);
        Choose("Simulated mood");
        Assert.Equal("Uneasy", Options.Entry("Simulated mood").Detail);
        Assert.Equal("Simulated", Options.Entry("Signals").Detail);
        Choose("Simulated mood", MenuAction.Decrease);
        Choose("Simulated mood", MenuAction.Decrease);
        Assert.Equal("Amused", Options.Entry("Simulated mood").Detail);
        Choose("Signals");
        Assert.Same(live, hush.Game.Session.Source);
        Choose("Simulated eyes");
        Assert.Equal("Closed", Options.Entry("Simulated eyes").Detail);
        Choose("Simulated heart");
        Assert.Equal("Off", Options.Entry("Simulated heart").Detail);
        Choose("Simulated face");
        Assert.Equal("Off", Options.Entry("Simulated face").Detail);

        Choose("Close");
        Assert.False(Options.IsVisible);
        Assert.Equal(1f, services.Clock.TimeScale);
    }

    [Theory]
    [InlineData("Scare: noise")]
    [InlineData("Scare: lights out")]
    [InlineData("Scare: apparition")]
    [InlineData("Scare: chase")]
    public void AScareRunsOnceTheOptionsAreClosed(string row)
    {
        HushPlay hush = Start(true);
        PressAction(KeyAction.DebugOptions);

        Choose(row);

        Assert.False(Options.IsVisible);
        Assert.Single(hush.Game.Session.Timeline.Events);
    }

    [Fact]
    public void TheNextStepIsOneOfTheOptions()
    {
        HushPlay hush = Start(true);
        PressAction(KeyAction.DebugOptions);
        Choose("Next step");

        Assert.Equal(HorrorStage.Explore, hush.Game.Session.Stage);
    }

    [Fact]
    public void TheOptionsOpenTheKeyBindingsAndCloseWithBack()
    {
        Start(true);
        PressAction(KeyAction.DebugOptions);
        FakeHubUi ui = layers.Layers["HushOptions"].HubUi;
        Choose("Key bindings");
        Update();
        FakeListScreen bindings = ui.Screens.Values.Single(screen => screen != Options);
        Assert.True(bindings.IsVisible);
        Assert.False(Options.IsVisible);

        bindings.Menu.Back();
        Update();
        Update();
        Assert.True(Options.IsVisible);

        Options.Menu.Back();
        Update();
        Assert.False(Options.IsVisible);

        PressAction(KeyAction.DebugOptions);
        Assert.True(Options.IsVisible);
        ui.Click("Close");
        Update();
        Assert.False(Options.IsVisible);
        Assert.False(ui.CursorCaptured);
    }

    [Fact]
    public void TheDebugKeysActOnTheGame()
    {
        HushPlay hush = Start(false, HushPlay.DebugArgument, HushPlay.SimulateArgument);
        PressAction(KeyAction.HushSkip);
        Assert.Equal(HorrorStage.Prologue, hush.Game.Session.Stage);
        PressAction(KeyAction.DebugOptions);
        Choose("Debug keys");
        Choose("Close");
        Update();

        PressAction(KeyAction.HushSkip);
        Assert.Equal(HorrorStage.Explore, hush.Game.Session.Stage);
        PressAction(KeyAction.HushFreeze);
        Assert.True(hush.Game.MonsterFrozen);
        foreach (KeyAction key in new[] { KeyAction.HushScareNoise, KeyAction.HushScareLights, KeyAction.HushScareApparition, KeyAction.HushScareChase })
            PressAction(key);
        Assert.Equal(4, hush.Game.Session.Timeline.Events.Count);
        for (int i = 0; i < 4; i++)
            PressAction(KeyAction.HushPreset);
        Run(20f);
        Assert.Equal(AffectMood.Amused, hush.Game.Session.State.Mood);

        PressAction(KeyAction.HushPreset);
        Run(60f);
        int startled = hush.Game.Session.TimesStartled;
        PressAction(KeyAction.HushStartle);
        Assert.Equal(startled + 1, hush.Game.Session.TimesStartled);
    }

    [Fact]
    public void TheDebugViewFollowsTheWholeRun()
    {
        HushPlay hush = Start(true);
        Press(MenuKey.Debug);
        Run(0.5f);
        Assert.Contains("asleep", Debug.VisibleTexts);
        Assert.Contains("waiting", Debug.VisibleTexts);
        Assert.Contains("DebugOptions Options", Debug.VisibleTexts);
        Assert.Contains(Debug.VisibleTexts, text => text.EndsWith("rest 70?"));

        PressAction(KeyAction.DebugOptions);
        Choose("Debug keys");
        Choose("Close");
        hush.Game.Skip();
        hush.Game.Skip();
        hush.Game.Unseen = true;
        hush.Game.MonsterFrozen = true;
        stage.MonsterFeet = stage.PlayerFeet + new Vector3(3f, 0f, 0f);
        Run(8f);
        Assert.Contains(Debug.VisibleTexts, text => text.Contains("FROZEN"));
        Assert.Contains(Debug.VisibleTexts, text => text.Contains("UNSEEN"));
        Assert.Contains(Debug.VisibleTexts, text => text.Contains("HushFreeze Freeze"));

        hush.Game.Unseen = false;
        hush.Game.MonsterFrozen = false;
        stage.Sees = true;
        for (float time = 0f; time < HushGame.WakeGrace + 2f && !hush.Game.MonsterSees; time += Step)
        {
            hush.Update(Step);
            hush.UpdatePhysics(Step);
        }

        Run(0.3f);
        Assert.Contains(Debug.VisibleTexts, text => text.Contains("sees you"));
        Run(TensionDirector.BuildTime + TensionDirector.PeakTime);

        hush.Game.Session.ForceScare(ScareKind.Sound);
        live.Tension = 1f;
        Run(20f);
        Assert.Contains(Debug.VisibleTexts, text => text.StartsWith("Last: "));

        Face("WardrobeWest");
        Interact();
        Run(0.5f);
        Assert.Contains(Debug.VisibleTexts, text => text.Contains("exposed"));

        live.HasHeart = false;
        live.HasFace = false;
        live.EyesClosed = true;
        Run(30f);
        Assert.Contains("no HRV", Debug.VisibleTexts);
        Assert.Contains("no face", Debug.VisibleTexts);
        Assert.Contains("closed", Debug.VisibleTexts);
        Assert.Contains(Debug.VisibleTexts, text => text.StartsWith("no signal"));

        Press(MenuKey.Debug);
        Assert.Empty(Debug.VisibleTexts);
    }

    [Theory]
    [InlineData("end", "You escaped")]
    [InlineData("hiding", "Close your eyes")]
    [InlineData("fuse-box", "Fuse box")]
    [InlineData("prompt", "Take")]
    public void APreviewShowsOneScreen(string screen, string expected)
    {
        HushPlay hush = Start(false, HushPreview.Argument + screen);

        Run(2f);
        hush.UpdatePhysics(Step);

        Assert.Contains(expected, layers.Layers.Values.SelectMany(layer => layer.VisibleTexts));
        Assert.Equal(0f, hush.Game.Session.Time);
    }

    [Fact]
    public void TheEndScreenSaysWhenThereWasNoHeartRate()
    {
        HushEndScreen end = new(layers);
        Assert.False(end.Update());

        end.Show(new AffectTimeline(), 70f, 0f, 0f, 1, 1, string.Empty);
        Assert.Contains("No heart rate", End.VisibleTexts);
        Assert.Contains("time startled", End.VisibleTexts);
        Assert.Contains("time caught", End.VisibleTexts);
        Assert.DoesNotContain("scared you most", End.VisibleTexts);

        AffectTimeline timeline = new();
        timeline.Record(0f, 60f, HorrorSignals.Affect(0f));
        timeline.Record(65f, 90f, HorrorSignals.Affect(1f, AffectMood.Panicked));
        timeline.Mark(30f, "Chase");
        end.Show(timeline, 70f, 65f, 0.5f, 0, 0, "Chase");
        Assert.DoesNotContain("No heart rate", End.VisibleTexts);
        Assert.Contains("scared you most", End.VisibleTexts);
        Assert.Contains("90 bpm", End.VisibleTexts);
        Assert.Contains("1:05", End.VisibleTexts);

        End.KeyBarWith("Lobby").Click("Lobby");
        Assert.True(end.Update());
        end.Close();
    }

    [Fact]
    public void EveryMaterialMoodAndSurfaceHasItsColor()
    {
        Assert.Equal(HushPalette.Eyes, HushPalette.Figure(HushFigureMaterial.Eyes));
        Assert.Equal(Enum.GetValues<HushFigureMaterial>().Length, Enum.GetValues<HushFigureMaterial>().Select(HushPalette.Figure).Distinct().Count());
        Assert.Equal(Enum.GetValues<HushSurface>().Length, Enum.GetValues<HushSurface>().Select(HushPalette.Surface).Distinct().Count());
        Assert.Equal(Enum.GetValues<AffectMood>().Length, Enum.GetValues<AffectMood>().Select(HushColors.Mood).Distinct().Count());
        Assert.Equal(4, Enum.GetValues<AffectMood>().Select(HushColors.Heat).Distinct().Count());
    }

    private HushPlay Start(bool debugBuild = false, params string[] arguments) => play = new HushPlay(stage, layers, live, arguments, debugBuild);

    private IEnumerable<FakeUiNode> ShownIn(string layer) => layers.Layers[layer].Nodes.Where(node => node.IsShown);

    private void Update(float deltaTime = Step)
    {
        services.Clock.Frame++;
        services.Clock.UnscaledTime += deltaTime;
        play!.Update(deltaTime);
    }

    private void Run(float seconds)
    {
        for (float time = 0f; time < seconds; time += Step)
            Update();
    }

    private void Face(string prop)
    {
        stage.StandBefore(play!.Game.Props.Single(item => item.Name == prop));
        Update();
    }

    private void Interact() => PressAction(KeyAction.Interact);

    private void PressAction(KeyAction action)
    {
        services.Keys.Actions.Add(action);
        Update();
        services.Keys.Actions.Remove(action);
    }

    private void Press(MenuKey key)
    {
        services.Keys.Down.Add(key);
        Update();
        services.Keys.Down.Remove(key);
    }

    private void Choose(string row, MenuAction action = MenuAction.Confirmed)
    {
        Options.Menu.Press(Options.Row(row), action);
        Update();
    }

    [Fact]
    public void ConfirmInThePauseMenuKeepsTheHushEndScreen()
    {
        EyeControl.Reset();
        PlayerScene.Reset();
        PlayerScene.Active = "Horror";
        bool left = false;
        services.Flow.HubLoading = () => left = true;
        FakeUiLayers layers = new();
        FakeHushStage stage = new();
        HushPlay play = new(stage, layers, new SimulatedAffectSource(), Array.Empty<string>(), false);
        FakeHubUi ui = new();
        PauseScreen pause = new(ui);
        FakePointer mouse = new();
        void Tick()
        {
            services.Clock.Frame++;
            services.Clock.UnscaledTime += 0.1f;
            play.Update(0.1f * services.Clock.TimeScale);
            pause.Tick(0.1f, mouse);
        }

        Tick();
        for (int i = 0; i < 5; i++)
            play.Game.Skip();
        stage.StandBefore(play.Game.Props.Single(prop => prop.Name == "ExitSwitch"));
        services.Keys.Actions.Add(KeyAction.Interact);
        Tick();
        services.Keys.Actions.Clear();
        Assert.True(play.IsOver);
        services.Keys.Down.Add(MenuKey.Pause);
        Tick();
        services.Keys.Down.Clear();
        Tick();
        Assert.True(ui.Screens["Pause"].IsVisible);
        services.Keys.Down.Add(MenuKey.Confirm);
        ui.Screens["Pause"].Menu.Confirm(ui.Screens["Pause"].Row("Settings"));
        Tick();
        services.Keys.Down.Clear();
        play.Close();
        pause.Close();
        PlayerScene.Reset();
        Assert.False(left);
    }
}
