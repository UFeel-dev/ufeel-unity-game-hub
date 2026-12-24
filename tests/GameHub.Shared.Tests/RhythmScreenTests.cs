using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class RhythmScreenTests
{
    private const float Frame = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly FakeUiLayers layers = new();

    [Fact]
    public void TheStageHidesTheFieldOutsideARun()
    {
        RhythmStage stage = new(layers);
        FakeUiLayer play = layers.Layers["RhythmPlay"];

        Assert.All(play.Nodes, node => Assert.False(node.Visible));

        stage.ShowGameplay(true);

        Assert.All(play.Nodes, node => Assert.True(node.Visible));
        Assert.Equal(RhythmSkin.Monitor, stage.Skin);
        Assert.True(layers.Layers["RhythmGrid"].Triangles > 0);

        RhythmSettings.ToggleSkin();
        RhythmSettings.StepNoteStyle(1);
        stage.ApplySettings();

        Assert.Equal(RhythmSkin.Standard, stage.Skin);
        Assert.Equal(NoteStyle.Arrows, stage.Playfield.Style);
        Assert.Equal(RhythmSkin.Standard, stage.Hud.Skin);
    }

    [Fact]
    public void TheOverlayFadesItsToastAndFlash()
    {
        RhythmStage stage = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmOverlay"];
        FakeUiNode flash = layer.Nodes[0];
        stage.Tick(Frame);
        Assert.Equal(0f, flash.Color.A);

        stage.Overlay.Toast("Offset 20 ms");
        stage.Overlay.Flash(new Rgba(1f, 0f, 0f, 0.8f), 1f);
        stage.Overlay.SetHeadline("3", UiPalette.Text);
        stage.Tick(0.5f);

        Assert.Equal(1f, layer.Labelled("Offset 20 ms").Alpha);
        Assert.Equal(0.4f, flash.Color.A, 3);
        Assert.Contains("3", layer.VisibleTexts);

        stage.Tick(5f);

        Assert.Equal(0f, layer.Labelled("Offset 20 ms").Alpha);
        Assert.Equal(0f, flash.Color.A);
    }

    [Fact]
    public void TheHudCountsTheRun()
    {
        RhythmStage stage = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmPlay"];
        ScoreKeeper keeper = new();
        stage.ShowGameplay(true);
        stage.Hud.ResetRun();
        stage.Hud.Tick(Frame, keeper);
        Assert.Contains("0", layer.Texts);
        Assert.Contains("100.00%", layer.Texts);

        Judge(stage.Hud, keeper, Judgement.Perfect, 0d);
        Judge(stage.Hud, keeper, Judgement.Great, 0.05);
        stage.Hud.Tick(Frame, keeper);

        Assert.Contains("2", layer.Texts);
        Assert.Contains("83.33%", layer.Texts);
        FakeUiNode judgement = layer.Labelled("Great");
        Assert.Equal(1f, judgement.Alpha);
        Assert.True(judgement.Scale > 1f);

        for (int i = 0; i < 180; i++)
            stage.Hud.Tick(Frame, keeper, true);
        Assert.Equal(1f, judgement.Alpha);

        for (int i = 0; i < 180; i++)
            stage.Hud.Tick(Frame, keeper);
        Assert.Equal(0f, judgement.Alpha);
        Assert.Equal(1f, judgement.Scale);

        Judge(stage.Hud, keeper, Judgement.Miss, 0.2);
        stage.Hud.Tick(Frame, keeper);
        Assert.DoesNotContain("2", layer.Texts);
        Assert.Contains("Miss", layer.Texts);
    }

    [Fact]
    public void TheHudShowsTheHeartTheLevelAndTheSpeed()
    {
        RhythmStage stage = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmPlay"];
        stage.ShowGameplay(true);

        stage.Hud.TickHeart(Frame, 0f, false, 0f, 4f, 0f, false);
        Assert.Contains("--", layer.Texts);
        Assert.Contains("Level 4.0", layer.Texts);
        Assert.DoesNotContain(layer.Texts, text => text.StartsWith("Speed"));

        stage.Hud.TickHeart(2f, 91.6f, true, 1f, 12.5f, 1.25f, false);
        stage.Hud.TickHeart(2f, 91.6f, true, 1f, 12.5f, 1.25f, false);
        Assert.Contains("92", layer.Texts);
        Assert.Contains("Level 12.5", layer.Texts);
        Assert.Contains("Speed x1.25", layer.Texts);

        stage.Hud.TickHeart(Frame, 91.6f, true, 1f, 12.5f, 0f, true);
        Assert.DoesNotContain(layer.Texts, text => text.StartsWith("Speed"));
    }

    [Fact]
    public void ARetryForgetsTheTimingOfThePreviousRun()
    {
        ScoreKeeper keeper = new();
        RhythmStage played = Stage();
        for (int i = 0; i < 3; i++)
            Judge(played.Hud, keeper, Judgement.Meh, 0.14);
        played.Hud.ResetRun();

        RhythmStage fresh = Stage();
        fresh.Hud.ResetRun();
        foreach (RhythmStage stage in new[] { played, fresh })
        {
            Judge(stage.Hud, keeper, Judgement.Great, -0.05);
            for (int i = 0; i < 600; i++)
                stage.Hud.Tick(Frame, keeper);
            stage.Hud.Draw();
        }

        Assert.Equal(Marker(fresh), Marker(played));
        Assert.True(Marker(played) < 960f);
    }

    [Fact]
    public void TheFieldDrawsOnlyTheNotesOnScreen()
    {
        RhythmStage stage = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmPlay"];
        stage.ShowGameplay(true);
        stage.Playfield.SetKeyLabels(new[] { "D", "F", "J", "K" }, true);
        SongAnalysis song = RhythmSongs.Varied(1);
        List<PlayableNote> none = new();
        int empty = Drawn(stage, layer, none, 4d, null);

        PlayableNote cleared = new(new NoteData(0, 4.1, 4.1, 5f));
        cleared.JudgeHead(Judgement.Perfect);
        PlayableNote gone = new(new NoteData(0, 1d, 1d, 5f));
        PlayableNote later = new(new NoteData(0, 9d, 9d, 5f));
        Assert.Equal(empty, Drawn(stage, layer, new() { gone, cleared, later }, 4d, null));

        PlayableNote tap = new(new NoteData(1, 4.2, 4.2, 5f));
        PlayableNote holding = new(new NoteData(2, 3.9, 4.6, 5f));
        holding.JudgeHead(Judgement.Great);
        PlayableNote broken = new(new NoteData(3, 3.95, 4.5, 5f));
        broken.JudgeHead(Judgement.Miss);
        PlayableNote waiting = new(new NoteData(0, 4.3, 4.7, 5f));
        int notes = Drawn(stage, layer, new() { holding, broken, tap, waiting }, 4d, null);
        Assert.True(notes > empty);

        Assert.True(Drawn(stage, layer, none, 4d, song) > empty);
        Assert.True(Drawn(stage, layer, none, 0d, song) >= empty);
        Assert.Contains("J", layer.VisibleTexts);
    }

    [Fact]
    public void TheFieldAnswersThePlayer()
    {
        RhythmStage stage = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmPlay"];
        stage.ShowGameplay(true);
        stage.Playfield.SetKeyLabels(new[] { "D", "F", "J", "K" }, false);
        HeldLanes keys = new() { Lane = 2 };
        int idle = Drawn(stage, layer, new(), 0d, null);

        stage.Playfield.Burst(1, UiPalette.Accent);
        stage.Playfield.SetProgress(0.5f);
        foreach (float health in new[] { 1f, 0.45f, 0.1f })
        {
            stage.Playfield.SetHealth(health);
            stage.Playfield.Tick(Frame, keys, 0.5f, UiPalette.Accent);
        }

        Assert.True(layer.Triangles > idle);
        Assert.Equal(0f, layer.Labelled("D").Alpha);

        stage.Playfield.ShowKeyLabels(true);
        stage.Playfield.Tick(10f, null, 0f, UiPalette.Accent);
        Assert.Equal(0.8f, layer.Labelled("D").Alpha, 3);

        stage.Playfield.ShowKeyLabels(false);
        stage.Playfield.SetProgress(0f);
        stage.Playfield.Tick(10f, null, 0f, UiPalette.Accent);
        Assert.Equal(0f, layer.Labelled("D").Alpha);
        Assert.Equal(idle, layer.Triangles);
    }

    [Theory]
    [InlineData(NoteStyle.Arrows)]
    [InlineData(NoteStyle.Circles)]
    [InlineData(NoteStyle.Hearts)]
    public void EveryNoteStyleDrawsInsideItsSize(NoteStyle style)
    {
        TextCanvas canvas = new();
        for (int lane = 0; lane < LaneMask.LaneCount; lane++)
        {
            canvas.Begin();
            RhythmShapes.Note(canvas, style, lane, new Vector2(100f, 100f), 50f, UiPalette.Text);
            canvas.End();

            Assert.NotEmpty(canvas.Points);
            Assert.All(canvas.Points, point => Assert.InRange(Vector2.Distance(point, new Vector2(100f, 100f)), 0f, 40f));
        }
    }

    [Fact]
    public void EveryLevelHasAColor()
    {
        Assert.Equal(UiPalette.Accent, RhythmColors.Level(0f));
        Assert.Equal(UiPalette.Warning, RhythmColors.Level(4.5f));
        Assert.Equal(RhythmColors.Level(16f), RhythmColors.Level(40f));
        Assert.NotEqual(RhythmColors.Level(6f), RhythmColors.Level(11f));
    }

    [Fact]
    public void ThePauseMenuListsItsChoices()
    {
        RhythmPause pause = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmPause"];
        Assert.Equal(RhythmPause.ResumeRow, pause.Selected);
        Assert.Equal(MenuAction.None, pause.Tick(Frame));

        layer.Menu.Confirm("Song list");

        Assert.Equal(MenuAction.Confirmed, pause.Tick(Frame));
        Assert.Equal(RhythmPause.SongListRow, pause.Selected);
        Assert.Equal("Retry", layer.Menu.Items[RhythmPause.RetryRow].Label);

        pause.Close();
        Assert.True(layer.IsClosed);
    }

    [Theory]
    [InlineData(RhythmSkin.Monitor)]
    [InlineData(RhythmSkin.Standard)]
    public void TheFailScreenFlattensThenOffersARetry(RhythmSkin skin)
    {
        RhythmFail fail = new(layers, skin);
        FakeUiLayer layer = layers.Layers["RhythmFail"];
        Assert.Equal(RhythmChoice.None, fail.Choice());

        fail.Tick(0.01f);
        int start = layer.Triangles;
        Assert.False(fail.Finished);
        while (!fail.Finished)
            fail.Tick(0.1f);
        Assert.True(layer.Triangles > start);

        fail.ShowSummary(Result(failed: true, progress: 0.42f));
        Assert.Contains("42% of Test song", layer.Texts);
        Assert.Equal(RhythmChoice.None, fail.Choice());

        layer.KeyBarWith("Retry").Click("Retry");
        Assert.Equal(RhythmChoice.Retry, fail.Choice());
        layer.KeyBarWith("Retry").Click("Song list");
        Assert.Equal(RhythmChoice.SongList, fail.Choice());
        Assert.Equal(RhythmChoice.Retry, With(MenuKey.Confirm, fail.Choice));
        Assert.Equal(RhythmChoice.Retry, With(MenuKey.Reset, fail.Choice));
        Assert.Equal(RhythmChoice.SongList, With(MenuKey.Back, fail.Choice));

        object owner = new();
        UiFocus.Capture(owner);
        Assert.Equal(RhythmChoice.None, With(MenuKey.Confirm, fail.Choice));
        UiFocus.Release(owner);

        fail.Close();
        Assert.True(layer.IsClosed);
    }

    [Theory]
    [InlineData(RhythmSkin.Monitor)]
    [InlineData(RhythmSkin.Standard)]
    public void TheResultsShowTheRun(RhythmSkin skin)
    {
        RhythmResults results = new(layers, Result(), true, skin);
        FakeUiLayer layer = layers.Layers["RhythmResults"];

        Assert.Contains("Test song", layer.Texts);
        Assert.Contains("New best", layer.Texts);
        Assert.Contains("Heart rate", layer.Texts);
        Assert.Contains("Miss", layer.Texts);
        Assert.Contains("Level up to 9.0", layer.Texts);
        Assert.Contains("Resting 70     Average 111     Peak 129", layer.Texts);
        Assert.True(layer.Triangles > 0);

        Assert.Equal(RhythmChoice.None, results.Tick());
        layer.KeyBarWith("Retry").Click("Retry");
        Assert.Equal(RhythmChoice.Retry, results.Tick());
        layer.KeyBarWith("Retry").Click("Continue");
        Assert.Equal(RhythmChoice.Continue, results.Tick());
        Assert.Equal(RhythmChoice.Retry, With(MenuKey.Reset, results.Tick));
        Assert.Equal(RhythmChoice.Continue, With(MenuKey.Confirm, results.Tick));
        Assert.Equal(RhythmChoice.Continue, With(MenuKey.Back, results.Tick));

        object owner = new();
        UiFocus.Capture(owner);
        Assert.Equal(RhythmChoice.None, With(MenuKey.Confirm, results.Tick));
        UiFocus.Release(owner);

        results.Close();
        Assert.True(layer.IsClosed);
    }

    [Fact]
    public void ARunWithoutAHeartRateSaysSo()
    {
        RhythmResults results = new(layers, new RunResult("id", "Test song", new ScoreKeeper(), new HeartRateStats(), new RunSettings(3f, 2f, 70f), false), false, RhythmSkin.Monitor);
        FakeUiLayer layer = layers.Layers["RhythmResults"];

        Assert.Equal(RhythmChoice.None, results.Tick());
        Assert.Contains("Heart rate - no reading", layer.Texts);
        Assert.Contains("Resting 70", layer.Texts);
        Assert.DoesNotContain("New best", layer.Texts);
        Assert.Equal(1, layer.Texts.Count(text => text == "Miss"));
    }

    [Fact]
    public void AVeryLongRunIsStillDrawn()
    {
        HeartRateStats heart = new();
        for (int i = 0; i < 700; i++)
            heart.Record(1f, 80f, true, 5f);

        _ = new RhythmResults(layers, new RunResult("id", "Test song", new ScoreKeeper(), heart, new RunSettings(3f, 2f, 70f), false), false, RhythmSkin.Standard);

        Assert.True(layers.Layers["RhythmResults"].Triangles > 700);
    }

    [Fact]
    public void TheCalibrationShowsTheTapsAndTheResult()
    {
        RhythmCalibration calibration = new(layers, 8, 0.3f);
        FakeUiLayer layer = layers.Layers["RhythmCalibration"];
        Assert.Same(layers.Pointer, calibration.Mouse);
        calibration.SetBeat(1f);
        calibration.Tick();
        int empty = layer.Triangles;

        calibration.AddTap(0.02);
        calibration.AddTap(-4d);
        calibration.Tick();
        Assert.True(layer.Triangles > empty);

        calibration.ShowResult(-25);
        calibration.Tick();
        Assert.Contains("-25 ms", layer.Texts);
        calibration.ShowResult(12);
        Assert.Contains("+12 ms", layer.Texts);

        calibration.Restart();
        calibration.Tick();
        Assert.DoesNotContain("+12 ms", layer.Texts);
        Assert.Equal(empty, layer.Triangles);

        calibration.Close();
        Assert.True(layer.IsClosed);
    }

    [Fact]
    public void TheKeysScreenListensToTheSelectedSlot()
    {
        RhythmKeys keys = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmKeys"];
        int slot = RhythmKeys.Index(2, 1);
        for (int i = 0; i < LaneMask.LaneCount; i++)
            keys.SetLabel(i, "DFJK"[i].ToString());

        Assert.Equal(4, layer.Texts.Count(text => text == "-"));
        keys.SetSelection(slot, true);
        keys.Tick(0.1f);
        FakeUiNode waiting = layer.Labelled("Press a key");
        Assert.NotEqual(1f, waiting.Alpha);

        keys.SetLabel(slot, "Space");
        keys.SetSelection(slot, false);
        keys.Tick(0.1f);
        Assert.Contains("Space", layer.Texts);
        Assert.Equal(1f, waiting.Alpha);

        layer.PointAt(waiting);
        Assert.Null(keys.PressedSlot());
        layers.Pointer.Pressed = true;
        Assert.Equal(slot, keys.PressedSlot());
        layers.Pointer.Screen = Vector2.Zero;
        Assert.Null(keys.PressedSlot());

        Assert.Same(layers.Pointer, keys.Mouse);
        keys.Close();
        Assert.True(layer.IsClosed);
    }

    [Fact]
    public void EveryOptionsTabHasItsPreview()
    {
        RhythmOptions options = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmOptions"];
        MenuEntry[] entries = { new("First"), new("Second") };

        foreach (NoteStyle style in Enum.GetValues<NoteStyle>())
        {
            options.SetGameplay(style, 900, new[] { "D", "F", "J" }, true);
            options.ShowTab(RhythmOptions.GameplayTab, entries, 1);
            for (int i = 0; i < 40; i++)
                options.Tick(0.05f);
        }

        Assert.Equal(1, options.Selected);
        Assert.Contains("J", layer.VisibleTexts);
        options.SetGameplay(NoteStyle.Hearts, 900, new[] { "D", "F", "J", "K" }, false);
        Assert.DoesNotContain("J", layer.VisibleTexts);

        options.ShowTab(RhythmOptions.TimingTab, entries, 0);
        options.SetOffset(40);
        options.Tick(Frame);
        Assert.Contains("Early", layer.VisibleTexts);

        options.ShowTab(RhythmOptions.DisplayTab, entries, 0);
        options.SetDisplay(RhythmSkin.Standard, 100);
        options.Tick(Frame);
        Assert.True(layer.Labelled("Standard").Bold);
        Assert.False(layer.Labelled("Monitor").Bold);
        options.SetDisplay(RhythmSkin.Monitor, 0);
        options.Tick(Frame);
        Assert.True(layer.Labelled("Monitor").Bold);
        Assert.DoesNotContain("Early", layer.VisibleTexts);

        options.ShowTab(RhythmOptions.HeartRateTab, entries, 0);
        options.SetHeartRate(80, 140, 65f, 0.5f, true);
        options.Tick(Frame);
        Assert.Contains("110%", layer.VisibleTexts);
        Assert.Contains("65", layer.VisibleTexts);
        Assert.Contains("115 BPM", layer.VisibleTexts);
        options.SetHeartRate(80, 200, 65f, 1f, false);
        options.Tick(Frame);
        Assert.DoesNotContain("200%", layer.VisibleTexts);

        options.Close();
        Assert.True(layer.IsClosed);
    }

    [Fact]
    public void TheOptionsAnswerTheMouseAndTheList()
    {
        RhythmOptions options = new(layers);
        FakeUiLayer layer = layers.Layers["RhythmOptions"];
        options.ShowTab(RhythmOptions.GameplayTab, new MenuEntry[] { new("First"), new("Second") }, 0);
        options.SetItem(1, new MenuEntry("Changed"));
        Assert.Equal("Changed", layer.Menu.Items[1].Label);
        layer.Menu.Press(1, MenuAction.Increase);
        Assert.Equal(MenuAction.Increase, options.HandleList(Frame));

        FakeUiNode display = layer.Labelled("Display");
        layer.PointAt(display);
        Assert.Null(options.PressedTab());
        layers.Pointer.Pressed = true;
        Assert.Equal(RhythmOptions.DisplayTab, options.PressedTab());
        Assert.Null(options.PressedSkin());

        options.ShowTab(RhythmOptions.DisplayTab, Array.Empty<MenuEntry>(), 0);
        Assert.Null(options.PressedSkin());
        layers.Pointer.Screen = layer.Labelled("Standard").Global.Position;
        Assert.Equal(RhythmSkin.Standard, options.PressedSkin());
        layers.Pointer.Screen = layer.Labelled("Monitor").Global.Position;
        Assert.Equal(RhythmSkin.Monitor, options.PressedSkin());
        Assert.Null(options.PressedTab());
        Assert.Same(layers.Pointer, options.Mouse);
    }

    [Fact]
    public void TheSongListWrapsAndScrolls()
    {
        RhythmSongSelect songs = new(layers);
        songs.SetVisible(true);
        FakeUiLayer layer = layers.Layers["RhythmSongs"];
        songs.SetSongs(Array.Empty<RhythmSongRow>(), 3);
        songs.ShowEmpty();
        songs.Tick();
        Assert.Contains("No songs", layer.VisibleTexts);
        Assert.False(songs.Step(1));

        SongRecord record = new(123456, 0.957f, Grade.S, 4f, 2.5f);
        RhythmSongRow[] rows = Enumerable.Range(0, 20).Select(i => new RhythmSongRow($"Song {i}", $"Artist {i}", 60 + i, i == 1 ? record : default)).ToArray();
        songs.SetSongs(rows, 0);
        Assert.Contains("Song 7", layer.VisibleTexts);
        Assert.DoesNotContain("Song 8", layer.VisibleTexts);
        Assert.Contains("1:07", layer.VisibleTexts);
        Assert.Contains("S", layer.VisibleTexts);

        Assert.True(songs.Step(-1));
        Assert.Equal(19, songs.Selected);
        Assert.Contains("Song 12", layer.VisibleTexts);
        Assert.DoesNotContain("Song 0", layer.VisibleTexts);
        Assert.True(songs.Step(1));
        Assert.Equal(0, songs.Selected);

        Assert.False(songs.Select(0));
        Assert.False(songs.Select(-1));
        Assert.False(songs.Select(20));
        Assert.True(songs.Select(10));

        layer.PointAt(layer.Labelled("Song 8"));
        Assert.Null(songs.PressedRow());
        layers.Pointer.Pressed = true;
        Assert.Equal(8, songs.PressedRow());
        layers.Pointer.Screen = Vector2.Zero;
        Assert.Null(songs.PressedRow());

        songs.SetSongs(rows[..1], 5);
        Assert.Equal(0, songs.Selected);
        Assert.False(songs.Step(1));
        songs.SetVisible(false);
        Assert.Empty(layer.VisibleTexts);
        songs.Tick();
        songs.Close();
        Assert.True(layer.IsClosed);
    }

    [Fact]
    public void TheSongPanelShowsTheBestRunAndTheDifficulty()
    {
        RhythmSongSelect songs = new(layers) { Skin = RhythmSkin.Standard };
        songs.SetVisible(true);
        FakeUiLayer layer = layers.Layers["RhythmSongs"];
        songs.ShowSong("Test song", "Someone", 125f, 128.4, new SongRecord(123456, 0.957f, Grade.S, 4f, 2.5f));

        Assert.Contains("2:05     128 BPM", layer.VisibleTexts);
        Assert.Contains("95.70%", layer.VisibleTexts);
        Assert.Contains("123,456", layer.VisibleTexts);
        Assert.Contains("at 4.0 / 2.5", layer.VisibleTexts);
        float size = layer.Labelled("Test song").FontSize;

        string longTitle = new('a', 90);
        songs.ShowSong(longTitle, "Someone", 125f, 128.4, default);
        Assert.True(layer.Labelled(longTitle).FontSize < size);
        Assert.DoesNotContain("Best", layer.VisibleTexts);

        songs.SetDifficulty(5f, 4f, 70f, 0.5f, true);
        Assert.Contains("7.0", layer.VisibleTexts);
        Assert.Contains("120 BPM", layer.VisibleTexts);
        songs.SetDensity(null, 5f, 4f, 0.5f);
        songs.SetFocus(true);
        songs.Tick();
        int analyzing = layer.Triangles;
        Assert.Contains(layer.VisibleTexts, text => text.StartsWith("Analyzing"));

        songs.SetDensity(RhythmSongs.Charts(1), 5f, 4f, 1f);
        songs.SetDifficulty(12f, 8f, 70f, 1f, false);
        songs.SetFocus(false);
        songs.Tick();
        Assert.True(layer.Triangles > analyzing);
        Assert.DoesNotContain(layer.VisibleTexts, text => text.StartsWith("Analyzing"));
    }

    [Fact]
    public void TheSongScreenFollowsTheHeart()
    {
        RhythmSongSelect songs = new(layers);
        songs.SetVisible(true);
        FakeUiLayer layer = layers.Layers["RhythmSongs"];

        songs.TickHeart(1f, 0f, false, 0f, 70f);
        songs.Tick();
        Assert.Contains("--", layer.VisibleTexts);
        Assert.Contains("Resting 70", layer.VisibleTexts);

        songs.TickHeart(3f, 88.4f, true, 1f, 62f);
        songs.Tick();
        Assert.Contains("88", layer.VisibleTexts);
        Assert.Contains("Resting 62", layer.VisibleTexts);
    }

    [Fact]
    public void TheSlidersFollowTheMouse()
    {
        RhythmSongSelect songs = new(layers);
        songs.SetVisible(true);
        FakeUiLayer layer = layers.Layers["RhythmSongs"];
        songs.SetDifficulty(1f, 0f, 70f, 0f, false);
        FakeUiPointer mouse = layers.Pointer;
        float y = layer.Nodes.First(node => node.Text == "Scaling").Global.Center.Y;
        Assert.Null(songs.Drag(true));

        mouse.Held = true;
        mouse.Pressed = true;
        mouse.Screen = Vector2.Zero;
        Assert.Null(songs.Drag(true));

        float x = Enumerable.Range(0, 1920).First(at => Grab(songs, mouse, at, y) is not null) + 16f;
        mouse.Pressed = false;
        mouse.Screen = new Vector2(x + 100f, 0f);
        Assert.Null(songs.Drag(false));
        Assert.InRange(songs.Drag(true)!.Value, 0.2f, 0.4f);
        mouse.Screen = new Vector2(5000f, 0f);
        Assert.Equal(1f, songs.Drag(true));

        mouse.Held = false;
        Assert.Null(songs.Drag(true));
        Assert.Same(mouse, songs.Mouse);
    }

    [Fact]
    public void TheHudLayoutIsMovedWithTheKeys()
    {
        RhythmStage stage = new(layers);
        RhythmHudLayoutEditor editor = new(stage, new HeartRateMonitor());
        Assert.True(editor.Tick(Frame));
        editor.Enter(new[] { "D", "F", "J", "K" });
        FakeUiLayer layer = layers.Layers["RhythmHudLayout"];
        Assert.Contains("Timing bar", layer.VisibleTexts);
        float start = HudLayout.Y(HudElement.Combo);

        Tick(editor, MenuKey.Up);
        Assert.Equal(start + 10f, HudLayout.Y(HudElement.Combo));
        Tick(editor, MenuKey.Down, MenuKey.Shift);
        Assert.Equal(start + 8f, HudLayout.Y(HudElement.Combo));

        services.Keys.HeldActions.Add(KeyAction.MoveForward);
        for (int i = 0; i < 60; i++)
            Assert.False(editor.Tick(Frame));
        Assert.True(HudLayout.Y(HudElement.Combo) > start + 100f);
        services.Keys.HeldActions.Clear();

        float moved = HudLayout.Y(HudElement.Combo);
        Tick(editor, MenuKey.Tab);
        Tick(editor, MenuKey.Up);
        Assert.Equal(moved, HudLayout.Y(HudElement.Combo));
        Assert.Equal(480f, HudLayout.Y(HudElement.Judgement));

        Tick(editor, MenuKey.Reset);
        Assert.Equal(start, HudLayout.Y(HudElement.Combo));

        Assert.True(With(MenuKey.Back, () => editor.Tick(Frame)));
        Assert.Contains(SoundCue.MenuBack, services.Sounds.Played);
        editor.Leave();
        Assert.True(layer.IsClosed);
        Assert.All(layers.Layers["RhythmPlay"].Nodes, node => Assert.False(node.Visible));
    }

    [Fact]
    public void TheHudLayoutIsMovedWithTheMouse()
    {
        RhythmStage stage = new(layers);
        RhythmHudLayoutEditor editor = new(stage, new HeartRateMonitor());
        editor.Enter(new[] { "D", "F", "J", "K" });
        FakeUiLayer layer = layers.Layers["RhythmHudLayout"];
        FakeUiPointer mouse = layers.Pointer;
        UiRect bar = stage.Hud.ElementRect(HudElement.TimingBar);
        mouse.Screen = bar.Center;
        mouse.Pressed = true;
        mouse.Held = true;
        editor.Tick(Frame);
        mouse.Pressed = false;
        mouse.Screen = bar.Center - new Vector2(0f, 60f);
        editor.Tick(Frame);

        Assert.Equal(390f, HudLayout.Y(HudElement.TimingBar), 2);
        Assert.Equal(bar.Y - 60f, stage.Hud.ElementRect(HudElement.TimingBar).Y, 2);

        mouse.Screen = new Vector2(960f, -4000f);
        editor.Tick(Frame);
        Assert.Equal(1000f, HudLayout.Y(HudElement.TimingBar));
        mouse.Held = false;
        mouse.Screen = bar.Center;
        editor.Tick(Frame);
        Assert.Equal(1000f, HudLayout.Y(HudElement.TimingBar));

        layer.KeyBarWith("Reset").Click("Reset");
        editor.Tick(Frame);
        Assert.Equal(330f, HudLayout.Y(HudElement.TimingBar));
        layer.KeyBarWith("Reset").Click("Next");
        Assert.False(editor.Tick(Frame));
        layer.KeyBarWith("Reset").Click("Done");
        Assert.True(editor.Tick(Frame));
    }

    [Fact]
    public void TheHudLayoutPlaysADemo()
    {
        RhythmStage stage = new(layers);
        RhythmHudLayoutEditor editor = new(stage, new HeartRateMonitor());
        editor.Enter(new[] { "D", "F", "J", "K" });

        HashSet<string> seen = new();
        for (int i = 0; i < 300; i++)
        {
            editor.Tick(Frame);
            seen.UnionWith(layers.Layers["RhythmPlay"].Texts);
        }

        Assert.Superset(new HashSet<string> { "Perfect", "Great", "Good", "10", "Level 6.0" }, seen);
    }

    private static float? Grab(RhythmSongSelect songs, FakeUiPointer mouse, float x, float y)
    {
        mouse.Screen = new Vector2(x, y);
        return songs.Drag(true);
    }

    private static void Judge(RhythmHud hud, ScoreKeeper keeper, Judgement judgement, double offset)
    {
        JudgementEvent judged = new(1, judgement, offset, false, true, 5f);
        keeper.Apply(judged);
        hud.ShowJudgement(judged);
    }

    private static float Marker(RhythmStage stage)
    {
        List<Vector2> points = ((FakeUiLayers)stage.Layers).Layers["RhythmPlay"].Nodes.OfType<FakeUiDrawing>().Last().Recorder.Points;
        return points.TakeLast(3).Average(point => point.X);
    }

    private static int Drawn(RhythmStage stage, FakeUiLayer layer, List<PlayableNote> notes, double time, SongAnalysis? song)
    {
        stage.Playfield.Render(time, notes, 0.9, song);
        stage.Playfield.Tick(Frame, null, 0f, UiPalette.Accent);
        return layer.Triangles;
    }

    private static RunResult Result(bool failed = false, float progress = 1f)
    {
        ScoreKeeper keeper = new();
        HeartRateStats heart = new();
        for (int i = 0; i < 40; i++)
        {
            bool reading = i is < 10 or > 14;
            heart.Record(1f, 90f + i, reading, 1f + (i % 9));
            Judgement judgement = i % 8 == 7 ? Judgement.Miss : Judgement.Perfect;
            keeper.Apply(new JudgementEvent(0, judgement, 0d, false, true, 5f));
            if (judgement == Judgement.Miss)
                heart.MarkMiss();
        }

        return new RunResult("id", "Test song", keeper, heart, new RunSettings(3f, 2f, 70f), failed, progress);
    }

    [Fact]
    public void TheGridFillsANewWindowSize()
    {
        FakeUiLayers layers = new();
        RhythmStage stage = new(layers);
        FakeUiLayer grid = layers.Layers["RhythmGrid"];
        grid.Size = new Vector2(2560f, 1080f);
        stage.Tick(Frame);

        FakeUiDrawing drawing = grid.Nodes.OfType<FakeUiDrawing>().Single();
        Assert.Equal(grid.Size, drawing.Rect.Size);
        Assert.Contains(drawing.Recorder.Points, point => point.X > 2400f);
    }

    private static RhythmStage Stage()
    {
        RhythmStage stage = new(new FakeUiLayers());
        stage.ShowGameplay(true);
        return stage;
    }

    private void Tick(RhythmHudLayoutEditor editor, params MenuKey[] keys)
    {
        services.Clock.Frame++;
        services.Keys.Down.UnionWith(keys);
        Assert.False(editor.Tick(Frame));
        services.Keys.Down.Clear();
    }

    private T With<T>(MenuKey key, Func<T> act)
    {
        services.Clock.Frame++;
        services.Keys.Down.Add(key);
        T result = act();
        services.Keys.Down.Remove(key);
        return result;
    }

    private sealed class HeldLanes : ILaneInput
    {
        public int Lane { get; init; }

        public bool IsHeld(int lane) => lane == Lane;

        public bool WasPressed(int lane) => false;

        public bool WasReleased(int lane) => false;
    }

    [Fact]
    public void TheRhythmHudFollowsAResizedWindow()
    {
        FakeUiLayers layers = new();
        RhythmStage stage = new(layers);
        stage.ShowGameplay(true);
        FakeUiLayer play = layers.Layers["RhythmPlay"];
        foreach (FakeUiLayer layer in layers.Layers.Values)
            layer.Size = new Vector2(1440f, 1080f);
        stage.Tick(0.016f);
        Assert.All(play.Nodes.Where(node => node.Text.Length > 0 || node.FontSize > 0f), node => Assert.True(node.Rect.End.X <= 1440f, $"{node.Text} {node.Rect.End.X}"));
        Assert.Equal(1440f / 2f, stage.Playfield.Left + (RhythmPlayfield.Width / 2f));
    }
}
