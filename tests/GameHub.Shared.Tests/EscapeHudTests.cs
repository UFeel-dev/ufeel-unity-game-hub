using System.Numerics;
using GameHub.Common;
using GameHub.EscapeRoom;
using UFeel;

namespace GameHub.Shared.Tests;

public sealed class EscapeHudTests
{
    private const float Frame = 1f / 30f;

    private readonly FakeUiLayers layers = new();
    private readonly EscapeHud hud;

    public EscapeHudTests()
    {
        hud = new EscapeHud(layers);
    }

    private FakeUiLayer Layer => layers.Layers["EscapeRoomHud"];

    [Fact]
    public void ThePromptFollowsTheObject()
    {
        Show(EscapeStep.Light, new Vector2(0.5f, 0.4f), true, false);

        FakeUiNode turnOn = Layer.Labelled("turn on");
        FakeUiNode light = Layer.Labelled("the light");
        Assert.Equal(UiPalette.Accent, turnOn.Color);
        Assert.Equal(UiPalette.Text, light.Color);
        Assert.True(turnOn.Rect.End.X < light.Rect.X + 12f);
        Assert.True(turnOn.Rect.Y > 0.4f * 1080f);
        Assert.StartsWith("or ", Layer.Labelled("or switch on the light").Text);

        Show(EscapeStep.Light, new Vector2(0.5f, 0.9f));
        Assert.True(turnOn.Rect.End.Y < 0.9f * 1080f);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(1f)]
    public void ThePromptStaysOnScreen(float x)
    {
        Show(EscapeStep.Tv, new Vector2(x, 0.3f));

        Assert.All(new[] { "turn on", "the screen" }, word =>
        {
            Assert.True(Layer.Labelled(word).Rect.X >= 60f);
            Assert.True(Layer.Labelled(word).Rect.End.X <= 1920f);
        });
    }

    [Fact]
    public void WithoutAnObjectInViewThePromptIsAtTheBottom()
    {
        Show(EscapeStep.Radio, new Vector2(0.5f, 0.3f));
        int withMarker = Icons;
        Show(EscapeStep.Radio, null);

        Assert.True(Layer.Labelled("turn off").Rect.Y > 900f);
        Assert.True(Icons < withMarker);
    }

    [Fact]
    public void TheTrailShowsTheStepsDone()
    {
        Show(EscapeStep.Window, null);
        FakeUiNode radio = Layer.Nodes.First(node => node.IsShown && node.Icon == UiIcon.Radio);
        FakeUiNode window = Layer.Nodes.First(node => node.IsShown && node.Icon == UiIcon.Window);
        FakeUiNode door = Layer.Nodes.First(node => node.IsShown && node.Icon == UiIcon.Door);

        Assert.Equal(UiPalette.Accent.WithAlpha(0.9f), radio.Color);
        Assert.Equal(1f, window.Color.A);
        Assert.Equal(0.3f, door.Color.A);
    }

    [Fact]
    public void ThePromptHidesBetweenSteps()
    {
        hud.Update(EscapeRoomTexts.English, EscapeStep.Door, false, null, new bool[2], Frame);
        Assert.Empty(Layer.VisibleTexts);
        Assert.True(Icons > 0);

        hud.Update(EscapeRoomTexts.English, EscapeStep.Finished, true, null, Array.Empty<bool>(), Frame);
        Assert.Empty(Layer.VisibleTexts);
        Assert.Equal(0, Icons);
    }

    [Fact]
    public void ThePromptChangesLanguage()
    {
        Show(EscapeStep.Door, null);
        hud.Update(EscapeRoomTexts.French, EscapeStep.Door, true, null, Array.Empty<bool>(), Frame);

        Assert.Contains("ouvre", Layer.VisibleTexts);
        Assert.DoesNotContain("open", Layer.VisibleTexts);
    }

    [Fact]
    public void TheEndShowsTheTimeOfEachStep()
    {
        EscapeRun run = Run(12f, 40f, 9f);
        hud.ShowEnd("You escaped", run, 1f);
        FakeUiNode total = Layer.Labelled("1:01");
        Assert.Equal(0f, total.Parent!.Alpha);
        Assert.True(Layer.Labelled("0:40").Bold);
        Assert.False(Layer.Labelled("0:12").Bold);

        Finish(0.5f);
        Assert.Equal(0.5f, total.Parent.Alpha, 3);
        Finish(2f);
        Assert.Equal(1f, total.Parent.Alpha);

        hud.HideEnd(1f);
        Finish(0.4f);
        Assert.True(total.IsShown);
        Finish(2f);
        Assert.False(total.IsShown);
    }

    [Fact]
    public void TheEndCanShowAndHideAtOnce()
    {
        hud.ShowEnd("You escaped", Run(), 0f);
        Assert.Contains("0:00", Layer.VisibleTexts);
        Assert.Equal(1f, Layer.Labelled("You escaped").Parent!.Alpha);

        hud.HideEnd(0f);
        Finish(Frame);
        Assert.DoesNotContain("You escaped", Layer.VisibleTexts);

        hud.Close();
        Assert.True(Layer.IsClosed);
    }

    [Fact]
    public void ARunTimesEachStep()
    {
        EscapeRun run = Run(5f, 65f);
        Assert.Equal(new[] { 5f, 65f }, run.Splits);
        Assert.Equal(1, run.Slowest());
        Assert.Equal("1:10", EscapeRun.Clock(run.Total));
        Assert.Equal("0:00", EscapeRun.Clock(-3f));

        run.Start(200f);
        Assert.Empty(run.Splits);
        Assert.Equal(-1, run.Slowest());
    }

    public static TheoryData<SpeechLanguage, EscapeStep> Prompts
    {
        get
        {
            TheoryData<SpeechLanguage, EscapeStep> prompts = new();
            foreach (EscapeStep step in Enum.GetValues<EscapeStep>().Where(step => step != EscapeStep.Finished))
            {
                prompts.Add(SpeechLanguage.French, step);
                prompts.Add(SpeechLanguage.English, step);
            }

            return prompts;
        }
    }

    [Theory]
    [MemberData(nameof(Prompts))]
    public void EveryPromptIsShownWhole(SpeechLanguage language, EscapeStep step)
    {
        EscapeRoomTexts texts = EscapeRoomTexts.For(language);
        hud.Update(texts, step, true, null, texts.Heard(step, string.Empty), Frame);

        Assert.All(texts.PromptParts(step), part => Assert.Contains(part, Layer.VisibleTexts));
        Assert.All(texts.PromptParts(step), part => Assert.Equal(UiPalette.Text, Layer.Labelled(part).Color));
    }

    private static EscapeRun Run(params float[] seconds)
    {
        EscapeRun run = new();
        float now = 10f;
        run.Start(now);
        foreach (float split in seconds)
            run.Complete(now += split);
        return run;
    }

    private int Icons => Layer.Nodes.Count(node => node.IsShown && node.Icon != default);

    private void Show(EscapeStep step, Vector2? anchor, params bool[] heard) => hud.Update(EscapeRoomTexts.English, step, true, anchor, heard, Frame);

    private void Finish(float deltaTime) => hud.Update(EscapeRoomTexts.English, EscapeStep.Finished, false, null, Array.Empty<bool>(), deltaTime);
}
