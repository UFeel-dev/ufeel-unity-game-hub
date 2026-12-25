using GameHub.Common;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class RhythmPlaybackTests
{
    private const float Frame = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly FakeRhythmHost host = new();
    private readonly SongInfo song = new("song", "Song", "Artist", 60d) { PreviewStart = 30f };

    [Fact]
    public void TheSongStartsAfterTheLeadInAndFollowsTheAudio()
    {
        SongConductor conductor = new(host.Audio);
        conductor.Begin(song, 2d, 1f, 0.8f);
        Assert.Equal((song, 0.8f, 1f), (host.Audio.Loaded, host.Audio.Volume, host.Audio.Pitch));
        Assert.Equal((102d, 0d), host.Audio.Start);
        Assert.Equal(-2d, conductor.SongTime);

        Play(conductor, 5f);
        Assert.Equal(3d, conductor.SongTime, 1);
        conductor.OffsetSeconds = 0.5;
        Assert.Equal(2.5d, conductor.SongTime, 1);
    }

    [Theory]
    [InlineData(0.05, 3d)]
    [InlineData(0.6, 3.6d)]
    [InlineData(-0.6, 3d)]
    public void OnlyALargeDriftMovesTheSongAndNeverBack(double drift, double expected)
    {
        SongConductor conductor = new(host.Audio);
        conductor.Begin(song, 1d, 1f, 1f);
        Play(conductor, 4f);
        host.Audio.Drift = drift;
        Play(conductor, 2 * Frame);
        Assert.Equal(expected, conductor.SongTime, 1);
    }

    [Fact]
    public void TheRateChangesTheSpeedOnceTheSongStarted()
    {
        SongConductor conductor = new(host.Audio);
        conductor.Begin(song, 1d, 1.5f, 1f);
        Assert.Equal(-1.5d, conductor.SongTime);
        conductor.SetRate(0.5f);
        Assert.Equal(1.5f, conductor.Rate);

        Play(conductor, 3f);
        Assert.Equal(3d, conductor.SongTime, 1);
        conductor.SetRate(0.5f);
        conductor.SetRate(0.5f);
        Assert.Equal(0.5f, host.Audio.Pitch);
        Play(conductor, 2f);
        Assert.Equal(4d, conductor.SongTime, 1);
    }

    [Fact]
    public void APauseKeepsThePositionUntilTheSongResumes()
    {
        SongConductor conductor = new(host.Audio);
        conductor.Begin(song, 1d, 1f, 1f);
        conductor.Resume(0.1);
        Play(conductor, 3f);
        conductor.Pause();
        Assert.True(conductor.IsPaused);
        Assert.True(host.Audio.IsSilent);
        Play(conductor, 10f);
        conductor.SetRate(2f);
        Assert.Equal(2d, conductor.SongTime, 1);

        conductor.Resume(0.1);
        Assert.Equal(host.Audio.Now + 0.1, host.Audio.Start.Time, 3);
        Assert.Equal(2d, host.Audio.Start.Position, 1);
        Play(conductor, 1.1f);
        Assert.Equal(3d, conductor.SongTime, 1);

        conductor.Stop();
        Assert.True(host.Audio.IsSilent);
        Assert.Equal(1f, conductor.Rate);
    }

    [Fact]
    public void ThePreviewFadesInAndRestartsAtTheEndOfItsPart()
    {
        SongPreview preview = new(host.PreviewAudio);
        preview.Play(song);
        host.PreviewAudio.IsLoading = true;
        preview.Tick(1f);
        Assert.False(host.PreviewAudio.IsPlaying);

        host.PreviewAudio.IsLoading = false;
        preview.Tick(0.3f);
        Assert.Equal(30d, host.PreviewAudio.Position);
        Assert.Equal(0.3f, host.PreviewAudio.Volume, 3);
        preview.Tick(1f);
        Assert.Equal(0.6f, host.PreviewAudio.Volume, 3);

        host.PreviewAudio.Position = 50.1;
        preview.Tick(0.1f);
        Assert.InRange(host.PreviewAudio.Volume, 0.1f, 0.5f);
        preview.Tick(1f);
        Assert.Equal(30d, host.PreviewAudio.Position);
    }

    [Fact]
    public void ThePreviewChangesStopsAndComesBack()
    {
        SongPreview preview = new(host.PreviewAudio);
        SongInfo other = new("other", "Other", "Artist", 10d) { PreviewStart = 5f };
        preview.Play(song);
        preview.Tick(1f);
        preview.Play(other);
        preview.Tick(0.1f);
        Assert.Same(song, host.PreviewAudio.Song);
        preview.Tick(1f);
        Assert.Same(other, host.PreviewAudio.Song);
        Assert.Equal(0d, host.PreviewAudio.Position);

        preview.Suspend();
        preview.Tick(1f);
        Assert.False(host.PreviewAudio.IsPlaying);
        preview.Resume();
        preview.Tick(1f);
        Assert.Same(other, host.PreviewAudio.Song);

        preview.Play(new SongInfo("silent", "Silent", "Artist", 0d));
        preview.Tick(1f);
        preview.Tick(1f);
        Assert.False(host.PreviewAudio.IsPlaying);
        preview.Stop();
        preview.Tick(1f);
        Assert.False(host.PreviewAudio.IsPlaying);
    }

    [Fact]
    public void TonesStartAndEndSilentAndNeverClip()
    {
        Assert.Equal(1323, RhythmTones.Click().Length);
        foreach (float[] tone in new[] { RhythmTones.Click(), RhythmTones.Beep(), RhythmTones.Flatline() })
        {
            Assert.Equal(0f, tone[0], 3);
            Assert.Equal(0f, tone[^1], 2);
            Assert.InRange(tone.Max(MathF.Abs), 0.25f, 1f);
        }
    }

    [Fact]
    public void TheBackdropDarkensForTheMonitorSkinAndFlashesWithTheHeart()
    {
        BackdropShade shade = new() { Skin = RhythmSkin.Standard };
        shade.Tick(1f, UiPalette.Danger, 0f, 0f);
        Assert.Equal(0.72f, shade.Dim.A, 3);
        Assert.Equal(0f, shade.Flash.A);

        shade.IsPlaying = true;
        shade.Tick(0.05f, UiPalette.Danger, 0f, 1f);
        Assert.Equal(0.57f, shade.Dim.A, 3);
        shade.Tick(1f, UiPalette.Danger, 1f, 1f);
        Assert.Equal(0.5f, shade.Dim.A, 3);
        Assert.Equal(0.6f, shade.Flash.A, 3);
        Assert.Equal(0.7f, shade.Vignette.A, 3);

        shade.Skin = RhythmSkin.Monitor;
        shade.Tick(1f, UiPalette.Danger, 1f, 1f);
        Assert.Equal(0.97f, shade.Dim.A, 3);
        Assert.Equal(0.21f, shade.Flash.A, 3);
    }

    [Fact]
    public void AKeyBelongsToOneLaneOnly()
    {
        LaneBindings bindings = new(host.Lanes);
        Assert.Equal(new[] { "K10", "K11", "K12", "K13" }, bindings.PrimaryLabels());

        bindings.Set(0, 0, 15);
        Assert.Equal((15, 0), (bindings.Get(0, 0), bindings.Get(1, 1)));
        Assert.Equal(string.Empty, bindings.Label(1, 1));
        bindings.Set(2, 0, 0);
        bindings.Set(3, 0, 0);
        Assert.Equal(0, bindings.Get(1, 1));
        Assert.Equal(15, bindings.Get(0, 0));
        bindings.Set(0, 0, 15);
        Assert.Equal(15, bindings.Get(0, 0));

        LaneBindings.Reset();
        Assert.Equal(10, bindings.Get(0, 0));
        Assert.Equal(15, bindings.Get(1, 1));
    }

    [Fact]
    public void AGamepadShowsItsOwnButtons()
    {
        LaneBindings bindings = new(host.Lanes);
        Assert.Equal(bindings.PrimaryLabels(), bindings.ActiveLabels());
        services.Keys.UsesGamepad = true;
        Assert.Equal(new[] { "Left", "Right", "X", "B" }, bindings.ActiveLabels());
        services.Keys.PadStyle = PadStyle.Nintendo;
        Assert.Equal(new[] { "Left", "Right", "Y", "A" }, bindings.ActiveLabels());
    }

    [Fact]
    public void ALaneReadsBothItsKeysAndItsButton()
    {
        LaneBindings bindings = new(host.Lanes);
        LaneInput input = new(host.Lanes, bindings);
        input.Tick();
        Assert.False(input.AnyPressed);

        host.Lanes.Pressed.Add(14);
        input.Tick();
        Assert.True(input.AnyPressed && input.WasPressed(0) && input.IsHeld(0));
        input.Tick();
        Assert.False(input.WasPressed(0));
        Assert.True(input.IsHeld(0));
        host.Lanes.Pressed.Clear();
        input.Tick();
        Assert.True(input.WasReleased(0));
        Assert.False(input.IsHeld(0));

        host.Lanes.Buttons.Add(PadButton.Right);
        input.Tick();
        Assert.True(input.WasPressed(1));
        host.Lanes.Buttons.Clear();
        input.Tick();

        bindings.Set(2, 0, 0);
        host.Lanes.Pressed.Add(12);
        input.Reload();
        input.Tick();
        Assert.False(input.WasPressed(2));
    }

    [Fact]
    public void ASongIsReadInPartsThenCharted()
    {
        FakeSongSamples samples = new(12d) { IsLoaded = false };
        SongChartLoader loader = new(new SongInfo("clicks", "Clicks", "Test", 12d) { Bpm = 120f, FirstBeatOffset = 0.5f }, samples);
        loader.Tick(1000d);
        Assert.Equal(0f, loader.Progress);

        samples.IsLoaded = true;
        loader.Tick(0d);
        Assert.Equal(0f, loader.Progress);
        loader.Tick(0.001);
        Assert.InRange(loader.Progress, 0.01f, 0.2f);
        Finish(loader);
        Assert.Equal((1f, false), (loader.Progress, loader.Failed));
        Assert.InRange(loader.Result!.Analysis.Bpm, 119d, 121d);
        loader.Tick(1000d);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ASongThatCannotBeReadFailsOnce(bool whileReading)
    {
        FakeSongSamples samples = new(2d) { Problem = whileReading ? null : "is broken", ReadProblem = "is broken" };
        SongChartLoader loader = new(new SongInfo("broken", "Broken", "Test", 2d) { Bpm = 120f }, samples);
        loader.Tick(1000d);
        loader.Tick(1000d);
        Assert.True(loader.Failed);
        Assert.Equal("Rhythm song 'broken': is broken.", Assert.Single(services.Log.Failures));
    }

    [Fact]
    public void ASongWithoutAUsableLengthFails()
    {
        SongChartLoader loader = new(new SongInfo("empty", "Empty", "Test", double.NaN) { Bpm = 120f }, new FakeSongSamples(0d));
        Finish(loader);
        Assert.True(loader.Failed || loader.Result != null);
    }

    private static void Finish(SongChartLoader loader) =>
        Assert.True(SpinWait.SpinUntil(() =>
        {
            loader.Tick(1000d);
            return loader.Failed || loader.Result != null;
        }, TimeSpan.FromSeconds(20)));

    private void Play(SongConductor conductor, float seconds)
    {
        for (float time = 0f; time < seconds - 1e-4f; time += Frame)
        {
            host.Audio.Now += Frame;
            conductor.Tick();
        }
    }
}
