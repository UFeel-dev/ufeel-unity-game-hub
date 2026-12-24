using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using GameHub.Survivor;
using UFeel;

namespace GameHub.Shared.Tests;

public sealed class SurvivorPlay
{
    public const float Step = 1f / 60f;

    public SurvivorPlay(string[]? arguments = null, bool debug = true, int seed = 5, Func<double>? milliseconds = null)
    {
        SurvivorMetaProgress.Reset();
        Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.English).Wait();
        World = new SurvivorWorld(Audio, Input, seed);
        Ui = new SurvivorUi(Backend, World.Sounds);
        SurvivorLaunch launch = new(arguments ?? Array.Empty<string>(), debug, false);
        if (milliseconds != null)
            launch = new SurvivorLaunch(launch.Arguments, debug, false) { Milliseconds = milliseconds };

        Game = World.Add(new SurvivorGameManager(launch, Ui));
        Tick(Step);
    }

    public FakeServices Services { get; } = new();

    public FakeSurvivorUiBackend Backend { get; } = new();

    public FakeSurvivorInput Input { get; } = new();

    public RecordingSurvivorAudio Audio { get; } = new();

    public SurvivorWorld World { get; }

    public SurvivorUi Ui { get; }

    public SurvivorGameManager Game { get; }

    public TextCanvas Canvas { get; } = new();

    public FakeUiLayer Hud => Backend.Layers["SurvivorHud"];

    public FakeUiLayer Shown(string layer)
    {
        Assert.True(Backend.Layers.TryGetValue(layer, out FakeUiLayer? found) && !found.IsClosed, $"{layer} is not open, there is {string.Join(", ", Backend.Layers.Where(entry => !entry.Value.IsClosed).Select(entry => entry.Key))}");
        return found;
    }

    public bool IsOpen(string layer) => Backend.Layers.TryGetValue(layer, out FakeUiLayer? found) && !found.IsClosed;

    public void Press(params MenuKey[] keys)
    {
        foreach (MenuKey key in keys)
            Hold(Step, key);
    }

    public void Hold(float seconds, params MenuKey[] keys)
    {
        foreach (MenuKey key in keys)
            Services.Keys.Down.Add(key);

        Tick(seconds);
        foreach (MenuKey key in keys)
            Services.Keys.Down.Remove(key);

        Tick(Step);
    }

    public void Letter(char letter)
    {
        Services.Keys.Letters.Add(letter);
        Tick(Step);
        Services.Keys.Letters.Clear();
        Tick(Step);
    }

    public void Action(KeyAction action)
    {
        Services.Keys.Actions.Add(action);
        Tick(Step);
        Services.Keys.Actions.Clear();
        Tick(Step);
    }

    public void Hover(FakeUiLayer layer, FakeUiNode node)
    {
        layer.PointAt(node);
        Tick(Step);
        Backend.Pointer.Moved = false;
    }

    public void Click(FakeUiLayer layer, FakeUiNode node)
    {
        layer.PointAt(node);
        Backend.Pointer.Pressed = true;
        Tick(Step);
        Backend.Pointer.Pressed = false;
        Backend.Pointer.Moved = false;
        Tick(Step);
    }

    public void ClickHint(string layer, string label)
    {
        Shown(layer).KeyBarWith(label).Click(label);
        Tick(Step * 2f);
    }

    public void LeaveSettings()
    {
        Shown("SurvivorSettingsMenu").HubUi.Screens.Values.Last(screen => screen.IsVisible).Menu.Back();
        Tick(Step * 3f);
        Assert.False(IsOpen("SurvivorSettingsMenu"));
    }

    public void StartRun()
    {
        Shown("SurvivorMainMenu");
        Press(MenuKey.Confirm);
        Tick(0.2f);
        Assert.True(Game.IsPlaying);
    }

    public void Tick(float seconds)
    {
        for (float elapsed = 0f; elapsed < seconds - 0.0001f; elapsed += Step)
        {
            float scaled = Step * Services.Clock.TimeScale;
            Services.Clock.UnscaledTime += Step;
            Services.Clock.ScaledTime += scaled;
            Services.Clock.Frame++;
            World.Tick(scaled, Step);
        }
    }

    public int Draw()
    {
        Canvas.View = new UiRect(Game.Player.Position - new Vector2(960f, 540f), new Vector2(1920f, 1080f));
        Canvas.Begin();
        World.Draw(Canvas);
        Canvas.End();
        return Canvas.Triangles;
    }
}

public sealed class FakeSurvivorInput : ISurvivorInput
{
    public Vector2 MouseWorld { get; set; }

    public bool CursorShown { get; private set; }

    public Vector2 ScreenToWorld(float x, float y) => new((x - 0.5f) * 1920f, (y - 0.5f) * 1080f);

    public Vector2 WorldToScreen(Vector2 world) => world + new Vector2(960f, 540f);

    public void ShowCursor(bool visible) => CursorShown = visible;
}

public sealed class RecordingSurvivorAudio : ISurvivorAudio
{
    public List<(int Voice, string Clip, float Volume, float Pitch, Vector2? Position)> Played { get; } = new();

    public HashSet<int> Busy { get; } = new();

    public bool KeepsPlaying { get; set; }

    public string Song { get; private set; } = string.Empty;

    public float Cutoff { get; private set; }

    public Dictionary<int, float> Layers { get; } = new();

    public bool IsPlaying(int voice) => Busy.Contains(voice);

    public void Play(int voice, string clip, float volumeDb, float pitch, SurvivorCueBus bus, Vector2? position)
    {
        Played.Add((voice, clip, volumeDb, pitch, position));
        if (KeepsPlaying)
            Busy.Add(voice);
    }

    public void PlayMusic(string song) => Song = song;

    public void StopMusic() => Song = string.Empty;

    public void SetMusicLayer(int layer, float volumeDb) => Layers[layer] = volumeDb;

    public void SetMusicCutoff(float hertz) => Cutoff = hertz;
}
