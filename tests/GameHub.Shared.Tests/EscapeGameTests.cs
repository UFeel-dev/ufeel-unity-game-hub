using System.Numerics;
using GameHub.Common;
using GameHub.EscapeRoom;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class EscapeGameTests
{
    private const float Frame = 0.1f;

    private static readonly string[] Commands = { "turn on the light", "turn off the radio", "close the window", "turn on the purple light", "turn on the screen", "open the door" };

    private readonly FakeServices services = new();
    private readonly FakeUiLayers layers = new();
    private readonly Stage stage = new();
    private readonly EscapeGame game;
    private bool left;

    public EscapeGameTests()
    {
        GameFlow.WayBack = null;
        services.Flow.HubLoading = () => left = true;
        PlayerScene.Reset();
        PlayerScene.Active = "EscapeRoom";
        services.UFeel.SpeechLanguage = SpeechLanguage.English;
        game = new EscapeGame(stage, layers);
    }

    private FakeUiLayer Hud => layers.Layers["EscapeRoomHud"];

    [Fact]
    public void TheRoomWaitsForThePlayer()
    {
        PlayerScene.Pinned = SceneNames.Hub;
        game.Tick(Frame);
        Assert.False(services.UFeel.IsSpeechRunning);
        Assert.Equal(0, stage.RadioPlays);

        services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French);
        Assert.Same(EscapeRoomTexts.French, stage.Clues);
        Assert.Empty(services.UFeel.Vocabulary);

        PlayerScene.Pinned = null;
        game.Tick(Frame);
        Assert.True(services.UFeel.IsSpeechRunning);
        Assert.Equal(EscapeRoomTexts.French.Vocabulary, services.UFeel.Vocabulary);
        Assert.NotNull(services.UFeel.Endpointer);
        PlayerScene.Reset();
    }

    [Fact]
    public void EveryCommandInOrderOpensTheDoor()
    {
        foreach (string command in Commands)
        {
            Say(command);
            Run(1.1f);
        }

        Assert.Equal(new[] { EscapeStep.Light, EscapeStep.Radio, EscapeStep.Window, EscapeStep.BlueLight, EscapeStep.Tv, EscapeStep.Door }, stage.Played);
        Run(1.5f);
        Assert.Contains("You escaped", Hud.VisibleTexts);
        Assert.Contains("0:05", Hud.VisibleTexts);
        Assert.Equal(SoundCue.Win, services.Sounds.Played[^1]);
        Assert.False(left);

        Run(7f);
        Assert.True(left);
        left = false;
        Run(5f);
        Assert.False(left);
    }

    [Fact]
    public void AnOpenWayBackKeepsThePlayerInTheRoom()
    {
        GameFlow.WayBack = new OpenDoor();
        foreach (string command in Commands)
            Say(command);

        Run(10.5f);
        GameFlow.WayBack = null;
        Assert.False(left);
        Assert.DoesNotContain("You escaped", Hud.VisibleTexts);
    }

    [Fact]
    public void OnlyTheCommandOfTheStepCounts()
    {
        Say("open the door");
        Say("turn on the");
        Assert.Empty(stage.Played);
        services.Keys.Actions.Add(KeyAction.Hint);
        game.Tick(Frame);
        Assert.Equal(UiPalette.Accent, Hud.Labelled("turn on").Color);

        Run(3.2f);
        Assert.Equal(UiPalette.Text, Hud.Labelled("turn on").Color);
    }

    [Fact]
    public void TheHintComesAfterAMinute()
    {
        Run(59f);
        Assert.DoesNotContain("turn on", Hud.VisibleTexts);
        Run(1.5f);
        Assert.Contains("turn on", Hud.VisibleTexts);

        Say(Commands[0]);
        game.Tick(Frame);
        Assert.DoesNotContain("turn off", Hud.VisibleTexts);
        Run(60f);
        Assert.Contains("turn off", Hud.VisibleTexts);
    }

    [Fact]
    public void ThePromptIsPlacedOnItsObjectOnlyWhenVisible()
    {
        stage.Point = new Vector2(0.5f, 0.4f);
        services.Keys.Actions.Add(KeyAction.Hint);
        game.Tick(Frame);
        float onObject = Hud.Labelled("turn on").Rect.Y;

        stage.Point = new Vector2(0.99f, 0.4f);
        game.Tick(Frame);
        Assert.True(Hud.Labelled("turn on").Rect.Y > onObject + 200f);
    }

    [Fact]
    public void TheRadioPlaysUntilItIsTurnedOff()
    {
        game.Tick(Frame);
        Assert.Equal(1, stage.RadioPlays);
        Run(14.5f);
        Assert.Equal(1, stage.RadioPlays);
        Run(1f);
        Assert.Equal(2, stage.RadioPlays);

        Say(Commands[0]);
        Say(Commands[1]);
        Run(40f);
        Assert.Equal(2, stage.RadioPlays);
    }

    [Fact]
    public void TheDoorShutsOnceThePlayerIsInside()
    {
        game.Tick(Frame);
        stage.DistanceInside = 1f;
        game.Tick(Frame);
        Assert.Equal(0, stage.DoorsShut);
        stage.DistanceInside = 1.3f;
        Run(1f);
        Assert.Equal(1, stage.DoorsShut);
    }

    [Fact]
    public void ANewLanguageKeepsTheStep()
    {
        Say(Commands[0]);
        services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French);
        Assert.Same(EscapeRoomTexts.French, stage.Clues);
        Assert.Equal(EscapeRoomTexts.French.Vocabulary, services.UFeel.Vocabulary);
        Say("éteins la radio");
        Assert.Equal(new[] { EscapeStep.Light, EscapeStep.Radio }, stage.Played);
    }

    [Fact]
    public void ANewLanguageAfterTheEndChangesNothing()
    {
        foreach (string command in Commands)
            Say(command);
        services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French);
        Run(9.5f);
        Assert.True(left);
    }

    [Fact]
    public void ClosingStopsListening()
    {
        game.Tick(Frame);
        game.Close();
        Assert.Empty(services.UFeel.Vocabulary);
        Assert.True(Hud.IsClosed);
        services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French);
        Assert.Same(EscapeRoomTexts.English, stage.Clues);
    }

    private void Say(string text)
    {
        game.Tick(0f);
        SpeechWord[] words = text.Split(' ').Select((word, i) => new SpeechWord(word, 0.95f, i * 0.3f, (i * 0.3f) + 0.25f)).ToArray();
        services.UFeel.Utterances.Enqueue(new SpeechUtterance(1, true, text, words, 0.2f, 0.1f, 0));
        game.Tick(0f);
    }

    private void Run(float seconds)
    {
        for (int i = 0; i < (int)MathF.Round(seconds / Frame); i++)
        {
            services.Clock.Frame++;
            game.Tick(Frame);
        }
    }

    private sealed class OpenDoor : IWayBack
    {
        public bool Open() => true;
    }

    private sealed class Stage : IEscapeStage
    {
        public float? DistanceInside { get; set; }

        public Vector2? Point { get; set; }

        public EscapeRoomTexts? Clues { get; private set; }

        public List<EscapeStep> Played { get; } = new();

        public int RadioPlays { get; private set; }

        public int DoorsShut { get; private set; }

        public Vector2? Project(EscapeStep step) => Point;

        public void SetClues(EscapeRoomTexts texts) => Clues = texts;

        public void Play(EscapeStep step) => Played.Add(step);

        public void ShutDoor() => DoorsShut++;

        public float PlayRadio()
        {
            RadioPlays++;
            return 10f;
        }
    }

    [Fact]
    public void NothingIsHeardWhileAPanelIsOpen()
    {
        Run(0.2f);
        object panel = new();
        UiFocus.Capture(panel);
        Say(Commands[0]);
        Run(0.5f);
        UiFocus.Release(panel);
        Run(0.5f);
        Assert.Empty(stage.Played);

        Say(Commands[0]);
        Run(0.2f);
        Assert.Equal(new[] { EscapeStep.Light }, stage.Played);
    }
}
