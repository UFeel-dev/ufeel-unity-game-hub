using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class RhythmFlowTests
{
    private const float Frame = 1f / 60f;
    private const double Length = 12d;

    private static readonly FakeSongSamples Clicks = new(Length);

    private readonly FakeServices services = new();
    private readonly FakeRhythmHost host = new();
    private readonly RhythmFlow flow;
    private bool mashes;

    public RhythmFlowTests()
    {
        EyeControl.Reset();
        host.Songs["a"] = Clicks;
        host.Songs["b"] = Clicks;
        host.Songs["broken"] = new FakeSongSamples(1d) { Problem = "is broken" };
        flow = Create(Song("a"), Song("b"), Song("broken"), new SongInfo("silent", "Silent", "Test", 0d));
    }

    private FakeUiMenuList Rows => host.Ui.Layers["RhythmOptions"].Menu;

    [Fact]
    public void TheSongListOpensFirst()
    {
        Tick();
        Assert.Equal(RhythmState.SongSelect, flow.State);
        Assert.Contains("Song a", Texts("RhythmSongs"));
        Assert.True(host.CursorShown);
        Assert.Equal("a", host.PreviewAudio.Song!.Id);
    }

    [Fact]
    public void AnEmptyLibraryHasNothingToPlay()
    {
        RhythmFlow empty = Create();
        host.Bar.Click("Play");
        empty.Tick(Frame);
        Assert.Equal(RhythmState.SongSelect, empty.State);
        Assert.Equal("back", host.Sounds.Single());
    }

    [Fact]
    public void TabAndTheKeyBarChangeTheSong()
    {
        Press(MenuKey.Tab);
        Wait(1f);
        Assert.Equal("b", host.PreviewAudio.Song!.Id);
        Press(MenuKey.PreviousTab);
        Wait(1f);
        Assert.Equal("a", host.PreviewAudio.Song!.Id);
        Click("Song");
        Wait(1f);
        Assert.Equal("b", host.PreviewAudio.Song!.Id);
        Assert.All(host.Sounds, sound => Assert.Equal("move", sound));
    }

    [Fact]
    public void TheDifficultyFollowsTheArrowsAndIsSavedForEachSong()
    {
        float start = SongPreferences.Base("a");
        Press(MenuKey.Right);
        Press(MenuKey.Left);
        Press(MenuKey.Right);
        Press(MenuKey.Down);
        Press(MenuKey.Down);
        Press(MenuKey.Left);
        Press(MenuKey.Tab);
        Assert.Equal(start + DifficultySettings.SliderStep, SongPreferences.Base("a"), 3);
        Assert.True(SongPreferences.Scaling("a") < DifficultySettings.ScalingDefault);
        Assert.Equal(start, SongPreferences.Base("b"));

        Press(MenuKey.Up);
        services.Keys.Down.Add(MenuKey.Left);
        services.Keys.Down.Add(MenuKey.Shift);
        Wait(2f);
        services.Keys.Down.Clear();
        Press(MenuKey.PreviousTab);
        Assert.True(SongPreferences.Base("b") < start);
    }

    [Fact]
    public void ASlowSongStartsWhenItsChartIsReadyUnlessCancelled()
    {
        FakeSongSamples slow = new(Length) { IsLoaded = false };
        host.Songs["slow"] = slow;
        RhythmFlow other = Create(Song("slow"));
        Click("Play", other);
        Tick(other);
        Assert.Equal(RhythmState.SongSelect, other.State);
        Press(MenuKey.Back, other);
        slow.IsLoaded = true;
        for (int i = 0; i < 100; i++)
            Tick(other);
        Assert.Equal(RhythmState.SongSelect, other.State);

        Click("Play", other);
        WaitForChart(other);
    }

    [Fact]
    public void ABrokenSongIsRefused()
    {
        Click("Song");
        Click("Song");
        Click("Play");
        Wait(0.1f);
        host.Sounds.Clear();
        Click("Play");
        Click("Song");
        Click("Play");
        Assert.Equal(new[] { "back", "move", "back" }, host.Sounds);
        Assert.Equal(RhythmState.SongSelect, flow.State);
    }

    [Fact]
    public void TheMousePicksASongThenPlaysIt()
    {
        for (float y = 0f; y < 1080f && host.Sounds.Count == 0; y += 10f)
            ClickAt(new Vector2(200f, y));
        ClickAt(host.Ui.Pointer.Screen);
        WaitForChart(flow);
    }

    [Fact]
    public void TheMouseDragsBothSliders()
    {
        List<(float, float)> seen = new();
        for (float y = 0f; y < 700f; y += 12f)
        {
            host.Ui.Pointer.Held = true;
            ClickAt(new Vector2(1400f, y));
            host.Ui.Pointer.Held = false;
            Tick();
            if (flow.State != RhythmState.SongSelect)
                break;
            Press(MenuKey.Tab);
            Press(MenuKey.PreviousTab);
            seen.Add((SongPreferences.Base("a"), SongPreferences.Scaling("a")));
        }

        Assert.True(seen.Select(pair => pair.Item1).Distinct().Count() > 1);
        Assert.True(seen.Select(pair => pair.Item2).Distinct().Count() > 1);
    }

    [Fact]
    public void ARunWithoutHitsFailsAndCanBeRetried()
    {
        StartRun();
        Assert.False(host.CursorShown);
        Wait(0.5f);
        Assert.False(host.PreviewAudio.IsPlaying);
        Until(RhythmState.Flatline);
        Assert.Contains("flatline", host.Sounds);
        Wait(1f);
        Assert.InRange(host.Audio.Pitch, 0.3f, 0.6f);
        Until(RhythmState.Results);
        Assert.True(host.CursorShown);
        Assert.Equal(1f, host.Audio.Pitch);

        Press(MenuKey.Reset);
        Assert.Equal(RhythmState.Playing, flow.State);
        Assert.Equal(0.85f, host.Audio.Volume);
        Assert.False(SongRecords.Load("a").HasRecord);
    }

    [Fact]
    public void AFinishedRunIsScoredAndSaved()
    {
        SongPreferences.Save("a", DifficultySettings.BaseMin, DifficultySettings.ScalingMin);
        Press(MenuKey.Tab);
        SongPreferences.Save("a", DifficultySettings.BaseMin, DifficultySettings.ScalingMin);
        Press(MenuKey.PreviousTab);
        mashes = true;
        StartRun();
        Until(RhythmState.Results);
        mashes = false;
        Assert.True(SongRecords.Load("a").HasRecord);
        Assert.Contains("RhythmResults", host.Ui.Layers.Keys);

        Press(MenuKey.Confirm);
        Assert.Equal(RhythmState.SongSelect, flow.State);
        Assert.True(host.Ui.Layers["RhythmResults"].IsClosed);
    }

    [Fact]
    public void LeavingTheResultsGoesToTheSongList()
    {
        StartRun();
        Until(RhythmState.Results);
        Press(MenuKey.Back);
        Assert.Equal(RhythmState.SongSelect, flow.State);
        Assert.Equal("back", host.Sounds[^1]);
    }

    [Fact]
    public void APauseStopsTheSongAndCountsDownBeforeItGoesOn()
    {
        StartRun();
        Wait(3f);
        Press(MenuKey.Pause);
        Assert.Equal(RhythmState.Paused, flow.State);
        Assert.True(host.Audio.IsSilent && host.CursorShown);
        Wait(2f);
        Assert.Equal(RhythmState.Paused, flow.State);

        PauseRow(RhythmPause.ResumeRow);
        Assert.Equal(RhythmState.Resuming, flow.State);
        Tick();
        Assert.Contains("2", Texts("RhythmOverlay"));
        Assert.True(host.Audio.IsSilent);
        Press(MenuKey.Pause);
        Assert.Equal(RhythmState.Paused, flow.State);

        host.Ui.Layers["RhythmPause"].Menu.Press(0, MenuAction.Back);
        Tick();
        Wait(1.6f);
        Assert.Equal(RhythmState.Playing, flow.State);
        Assert.False(host.Audio.IsSilent || host.CursorShown);
    }

    [Theory]
    [InlineData(RhythmPause.RetryRow, RhythmState.Playing)]
    [InlineData(RhythmPause.SongListRow, RhythmState.SongSelect)]
    public void ThePauseMenuRestartsOrLeaves(int row, RhythmState expected)
    {
        StartRun();
        Wait(3f);
        Press(MenuKey.Pause);
        PauseRow(row);
        Assert.Equal(expected, flow.State);
        Assert.True(host.Ui.Layers["RhythmPause"].IsClosed);
    }

    [Fact]
    public void AMenuOverTheGamePausesTheRun()
    {
        flow.LoseFocus();
        Assert.Equal(RhythmState.SongSelect, flow.State);
        StartRun();
        UiFocus.Capture(this);
        Tick();
        Assert.Equal(RhythmState.Paused, flow.State);
        UiFocus.Release(this);
        Tick();
        Tick();
        Assert.True(host.CursorShown);
    }

    [Fact]
    public void TheHotkeysChangeTheScrollAndTheOffsetDuringARun()
    {
        StartRun();
        (int scroll, int offset) = (RhythmSettings.ScrollTimeMs, RhythmSettings.AudioOffsetMs);
        Press(MenuKey.PageDown);
        Assert.NotEqual(scroll, RhythmSettings.ScrollTimeMs);
        Assert.Contains(Texts("RhythmOverlay"), text => text.Contains("Scroll speed"));
        Press(MenuKey.PageUp);
        Assert.Equal(scroll, RhythmSettings.ScrollTimeMs);
        Press(MenuKey.Plus);
        Assert.True(RhythmSettings.AudioOffsetMs > offset);
        Press(MenuKey.Minus);
        Assert.Equal(offset, RhythmSettings.AudioOffsetMs);
    }

    [Fact]
    public void TheLaneLabelsFollowTheDevice()
    {
        StartRun();
        Tick();
        Assert.Contains("K10", Texts("RhythmPlay"));
        services.Keys.UsesGamepad = true;
        Tick();
        Assert.DoesNotContain("K10", Texts("RhythmPlay"));
    }

    [Fact]
    public void AFastHeartSpeedsTheSongUpOnceItStarted()
    {
        TempoSettings.AdjustPeak(10, false);
        StartRun();
        services.UFeel.HeartRate = 180;
        Wait(1.5f);
        Assert.Equal(1f, host.Audio.Pitch);
        Wait(2f);
        Assert.InRange(host.Audio.Pitch, 1.01f, 1.2f);
    }

    [Fact]
    public void EveryOptionChangesItsSetting()
    {
        OpenOptions();
        Adjust("Scroll speed", () => RhythmSettings.ScrollTimeMs);
        Adjust("Note style", () => RhythmSettings.NoteStyle);
        Adjust("Show keys", () => RhythmSettings.ShowKeys);
        Press(MenuKey.Tab);
        Adjust("Audio offset", () => RhythmSettings.AudioOffsetMs);
        Press(MenuKey.Tab);
        Adjust("Skin", () => RhythmSettings.Skin);
        Row("Heart flash", MenuAction.Decrease);
        Row("Heart flash", MenuAction.Decrease);
        Adjust("Heart flash", () => RhythmSettings.FlashPercent);
        Press(MenuKey.Tab);
        Adjust("Speed at peak", () => TempoSettings.PeakPercent);
        Adjust("Speed at rest", () => TempoSettings.RestPercent);
        Adjust("Resting heart rate", () => Rows.Items[Rows.Row("Resting heart rate")].Detail);
        Press(MenuKey.Tab);
        Assert.Contains(Rows.Items, item => item.Label == "Keys");
        Press(MenuKey.PreviousTab);
        Assert.Contains(Rows.Items, item => item.Label == "Speed at rest");
    }

    [Fact]
    public void ResettingTheOptionsNeedsASecondPress()
    {
        OpenOptions();
        Row("Scroll speed", MenuAction.Increase);
        int changed = RhythmSettings.ScrollTimeMs;
        Row("Reset to defaults", MenuAction.Confirmed);
        Assert.Equal("Press again to confirm", Rows.Items[Rows.Row("Reset to defaults")].Caption);
        Row("Show keys", MenuAction.Moved);
        Assert.NotEqual("Press again to confirm", Rows.Items[Rows.Row("Reset to defaults")].Caption);
        Row("Reset to defaults", MenuAction.Decrease);
        Row("Keys", MenuAction.Increase);
        Assert.Equal(changed, RhythmSettings.ScrollTimeMs);

        Row("Reset to defaults", MenuAction.Confirmed);
        Row("Reset to defaults", MenuAction.Confirmed);
        Assert.NotEqual(changed, RhythmSettings.ScrollTimeMs);
        Assert.Contains("Options reset to defaults", Texts("RhythmOverlay"));
    }

    [Fact]
    public void TheMousePicksASkinAndACategory()
    {
        OpenOptions();
        Press(MenuKey.Tab);
        Press(MenuKey.Tab);
        RhythmSkin skin = RhythmSettings.Skin;
        for (float x = 0f; x < 1920f && RhythmSettings.Skin == skin; x += 40f)
        {
            for (float y = 300f; y < 1000f && RhythmSettings.Skin == skin; y += 40f)
                ClickAt(new Vector2(x, y));
        }

        Assert.NotEqual(skin, RhythmSettings.Skin);
        for (float x = 0f; x < 1920f && Rows.Row("Skin") >= 0; x += 20f)
        {
            for (float y = 0f; y < 300f && Rows.Row("Skin") >= 0; y += 20f)
                ClickAt(new Vector2(x, y));
        }

        Assert.Equal(-1, Rows.Row("Skin"));
    }

    [Fact]
    public void OptionsKeepTheirRowAndLeadBackToTheSongs()
    {
        OpenOptions();
        Press(MenuKey.PageDown);
        Row("Keys", MenuAction.Confirmed);
        Assert.Equal(RhythmState.Keys, flow.State);
        Press(MenuKey.Back);
        Assert.Equal(RhythmState.Options, flow.State);
        Row("Keys", MenuAction.Back);
        Assert.Equal(RhythmState.SongSelect, flow.State);
        Click("Options");
        Click("Back");
        Assert.Equal(RhythmState.SongSelect, flow.State);
    }

    [Fact]
    public void AKeyIsChangedClearedAndReset()
    {
        LaneBindings bindings = new(host.Lanes);
        OpenOptions();
        Row("Keys", MenuAction.Confirmed);
        Press(MenuKey.Right);
        Press(MenuKey.Down);
        Press(MenuKey.Confirm);
        Tick();
        host.Lanes.PressedKey = 77;
        Tick();
        host.Lanes.PressedKey = 0;
        Assert.Equal(77, bindings.Get(1, 1));

        Press(MenuKey.Clear);
        Assert.Equal(0, bindings.Get(1, 1));
        Press(MenuKey.Up);
        Press(MenuKey.Left);
        Press(MenuKey.Left);
        Click("Clear");
        Assert.Equal(0, bindings.Get(3, 0));
        Press(MenuKey.Reset);
        Assert.Equal(13, bindings.Get(3, 0));
        Click("Clear");
        Click("Defaults");
        Assert.Equal(13, bindings.Get(3, 0));

        Press(MenuKey.Confirm);
        Tick();
        Press(MenuKey.Back);
        Assert.Equal(RhythmState.Keys, flow.State);
        Assert.Contains(host.Bar.Hints, hint => hint.Label == "Defaults");
        Click("Back");
        Assert.Equal(RhythmState.Options, flow.State);
    }

    [Fact]
    public void AClickedKeySlotWaitsForAKey()
    {
        OpenOptions();
        Row("Keys", MenuAction.Confirmed);
        for (float x = 0f; x < 1920f && !IsListening(); x += 40f)
        {
            for (float y = 0f; y < 1080f && !IsListening(); y += 40f)
                ClickAt(new Vector2(x, y));
        }

        Assert.True(IsListening());
        Tick();
        Click("Cancel");
        Assert.False(IsListening());
    }

    [Fact]
    public void TappingLateOnEveryClickGivesTheOffset()
    {
        OpenCalibration();
        Assert.Equal(RhythmState.OffsetCalibration, flow.State);
        Assert.Equal((51d, 0.5d), (host.Clicks.FirstClick, host.Clicks.Interval));
        host.Bar.Click("Cancel");
        Tick();
        Assert.Equal(RhythmState.Options, flow.State);

        Row("Calibrate offset", MenuAction.Confirmed);
        TapAll(0.04);
        Assert.False(host.Clicks.IsPlaying);
        Click("Apply");
        Assert.Equal(40, RhythmSettings.AudioOffsetMs);
        Assert.Equal(RhythmState.Options, flow.State);
        Assert.Contains("Audio offset +40 ms", Texts("RhythmOverlay"));
    }

    [Fact]
    public void CalibrationCanStartAgainAndKeepsTheOffsetWhenLeft()
    {
        OpenCalibration();
        TapAll(0.04);
        Press(MenuKey.Reset);
        Assert.True(host.Clicks.IsPlaying);
        TapAll(-0.02);
        Click("Again");
        TapAll(0.24);
        Assert.True(host.Clicks.IsPlaying);
        Press(MenuKey.Pause);
        Assert.False(host.Clicks.IsPlaying);
        Assert.Equal((RhythmState.Options, 0), (flow.State, RhythmSettings.AudioOffsetMs));
        Wait(2f);
        Assert.Equal("a", host.PreviewAudio.Song!.Id);
    }

    [Fact]
    public void TheHudEditorOpensAndCloses()
    {
        OpenOptions();
        Press(MenuKey.Tab);
        Press(MenuKey.Tab);
        Row("HUD layout", MenuAction.Confirmed);
        Assert.Equal(RhythmState.HudLayout, flow.State);
        Tick();
        Assert.False(host.Bar.IsVisible);
        Assert.True(host.Backdrop.Flash.A > 0f);
        Press(MenuKey.Back);
        Assert.Equal(RhythmState.Options, flow.State);
    }

    private static SongInfo Song(string id) => new(id, $"Song {id}", "Test", Length) { Bpm = 120f, FirstBeatOffset = 0.5f };

    private RhythmFlow Create(params SongInfo[] songs) => new(host, songs);

    private IEnumerable<string> Texts(string layer) => host.Ui.Layers[layer].VisibleTexts;

    private bool IsListening() => host.Bar.Hints.Any(hint => hint.Label == "Cancel");

    private void StartRun()
    {
        Click("Play");
        WaitForChart(flow);
    }

    private void WaitForChart(RhythmFlow target)
    {
        for (int i = 0; i < 5000 && target.State != RhythmState.Playing; i++)
        {
            Tick(target);
            Thread.Sleep(1);
        }

        Assert.Equal(RhythmState.Playing, target.State);
    }

    private void OpenOptions()
    {
        Press(MenuKey.Options);
        Assert.Equal(RhythmState.Options, flow.State);
    }

    private void OpenCalibration()
    {
        OpenOptions();
        Press(MenuKey.Tab);
        Row("Calibrate offset", MenuAction.Confirmed);
    }

    private void TapAll(double late)
    {
        double first = host.Clicks.FirstClick;
        for (int i = 0; i < 18; i++)
        {
            host.Clicks.Now = first + (i * 0.5) + late;
            host.Lanes.Pressed.Add(10);
            Tick();
            host.Lanes.Pressed.Clear();
            Tick();
        }
    }

    private void Row(string label, MenuAction action)
    {
        Assert.True(Rows.Row(label) >= 0, $"No row {label}");
        Rows.Press(Rows.Row(label), action);
        Tick();
    }

    private void Adjust<T>(string label, Func<T> read)
    {
        foreach (MenuAction action in new[] { MenuAction.Increase, MenuAction.Decrease, MenuAction.Confirmed })
        {
            T before = read();
            Row(label, action);
            Assert.NotEqual(before, read());
        }
    }

    private void PauseRow(int row)
    {
        host.Ui.Layers["RhythmPause"].Menu.Confirm(row);
        Tick();
    }

    private void Press(MenuKey key, RhythmFlow? target = null)
    {
        services.Keys.Down.Add(key);
        Tick(target);
        services.Keys.Down.Remove(key);
        Tick(target);
    }

    private void Click(string hint, RhythmFlow? target = null)
    {
        host.Bar.Click(hint);
        Tick(target);
    }

    private void ClickAt(Vector2 point)
    {
        host.Ui.Pointer.Screen = point;
        host.Ui.Pointer.Pressed = true;
        Tick();
        host.Ui.Pointer.Pressed = false;
    }

    private void Wait(float seconds)
    {
        for (float time = 0f; time < seconds; time += Frame)
            Tick();
    }

    private void Until(RhythmState state)
    {
        for (int i = 0; i < 1800 && flow.State != state; i++)
            Tick();
        Assert.Equal(state, flow.State);
    }

    private void Tick(RhythmFlow? target = null)
    {
        services.Clock.Frame++;
        services.Clock.UnscaledTime += Frame;
        host.Audio.Now += Frame;
        host.PreviewAudio.Position += Frame;
        if (mashes && services.Clock.Frame % 2 == 0)
            host.Lanes.Pressed.UnionWith(new[] { 10, 11, 12, 13 });
        else if (mashes)
            host.Lanes.Pressed.Clear();
        (target ?? flow).Tick(Frame);
    }
}
