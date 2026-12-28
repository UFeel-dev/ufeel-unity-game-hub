using GameHub.Car;
using GameHub.Common;

namespace GameHub.Shared.Tests;

public sealed class CarHudTests
{
    private const float Frame = 1f / 30f;

    private readonly FakeUiLayers layers = new();
    private readonly CarHud hud;

    public CarHudTests()
    {
        hud = new CarHud(layers);
    }

    private FakeUiLayer Layer => layers.Layers["CarHud"];

    [Fact]
    public void TheHudStartsHidden()
    {
        Tick(gaze: (0f, 0f));
        Assert.Empty(Layer.VisibleTexts);
        Assert.Null(Layer.Gaze.Point);
    }

    [Fact]
    public void TheInstructionsShortenAfterAWhile()
    {
        hud.SetMode(false);
        hud.SetVisible(true);
        Tick();
        Assert.Contains("Look far left or right to turn, blink twice to stop", Layer.VisibleTexts);
        Assert.Contains("Look here to brake, keep looking to reverse", Layer.VisibleTexts);

        Tick(seconds: 11f);
        Assert.Equal(new[] { "Brake" }, Layer.VisibleTexts);
    }

    [Fact]
    public void LookingAroundHasNoZones()
    {
        hud.SetVisible(true);
        hud.SetMode(true);
        Tick(gaze: (0.2f, 0.2f));

        Assert.Equal(new[] { "Look up to drive, down to stop and reverse, left or right to steer" }, Layer.VisibleTexts);
        Assert.Null(Layer.Gaze.Point);
    }

    [Fact]
    public void TheCaptionSaysHowToGetGoingAgain()
    {
        hud.SetVisible(true);
        Tick(stopped: true);
        Assert.Contains("Blink twice to drive", Layer.VisibleTexts);

        Tick(stopped: true, overturned: true);
        Assert.Contains("Press R to put the car back on its wheels", Layer.VisibleTexts);
    }

    [Fact]
    public void TheSideSteeredToLightsUp()
    {
        hud.SetVisible(true);
        FakeUiNode left = Layer.Nodes.First(node => node.Rect.X == 0f && node.Rect.Height == 1080f);
        FakeUiNode right = Layer.Nodes.First(node => node.Rect.End.X == 1920f && node.Rect.Height == 1080f);

        Tick(steering: -1f, gaze: (-1f, 0.5f));
        Assert.True(left.Color.A > 0f);
        Assert.Equal(0f, right.Color.A);
        Assert.Equal((0f, 0.75f), Layer.Gaze.Point);

        Tick(steering: 0.5f);
        Assert.Equal(0f, left.Color.A);
        Assert.True(right.Color.A > 0f);
        Assert.Null(Layer.Gaze.Point);
    }

    private void Tick(float steering = 0f, (float X, float Y)? gaze = null, bool stopped = false, bool overturned = false, float seconds = Frame) =>
        hud.Tick(steering, gaze, stopped, overturned, "R", seconds);
}
