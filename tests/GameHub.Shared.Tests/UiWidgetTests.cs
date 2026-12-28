using System.Numerics;
using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class UiWidgetTests
{
    private readonly FakeServices services = new();
    private readonly FakeUiLayer layer = new();

    public UiWidgetTests() => UiFocus.Reset();

    [Fact]
    public void AButtonLightsUpUnderThePointerAndClicksWhenEnabled()
    {
        IUiButton button = layer.Button("Start");
        button.Rect = new UiRect(10f, 10f, 100f, 40f);
        FakeUiNode background = layer.Nodes[0];
        layer.PointAt(background);
        layer.Pointer.Pressed = true;
        Rgba idle = background.Color;
        Assert.True(button.Clicked(layer.Pointer));
        button.Tick(1f, layer.Pointer);
        Assert.NotEqual(idle, background.Color);

        button.Enabled = false;
        button.Tick(1f, layer.Pointer);
        Assert.False(button.Clicked(layer.Pointer));
        Assert.Equal(UiPalette.TextFaint, layer.Labelled("Start").Color);
        button.Tick(1f, null);
        Assert.Equal(74f, button.PreferredWidth());
    }

    [Fact]
    public void ATabUnderlinesTheActiveOne()
    {
        IUiButton button = layer.Button("Stats");
        FakeUiNode underline = layer.Nodes[^1];
        button.Tab = true;
        button.Accent = new Rgba(1f, 0f, 0f);
        button.Active = true;
        button.Tick(0.1f, null);
        Assert.Equal(button.Accent, underline.Color);
        button.Active = false;
        button.Tick(0.1f, null);
        Assert.Equal(UiPalette.Line, underline.Color);
        button.Enabled = false;
        button.Tick(0.1f, null);
        Assert.Equal(0f, layer.Nodes[0].Color.A);
    }

    [Fact]
    public void AButtonActsAsOneNode()
    {
        IUiButton button = layer.Button("Start");
        button.Alpha = 0.5f;
        button.Scale = 2f;
        button.Visible = false;
        button.Text = "Stop";
        Assert.Equal((0.5f, 2f, false, "Stop"), (button.Alpha, button.Scale, button.Visible, button.Text));
        Assert.Equal(default, button.Rect);
        button.Remove();
        Assert.True(layer.Nodes[0].Removed);
    }

    [Fact]
    public void APanelIsFramedInsideItsBounds()
    {
        IUiBox panel = layer.Panel(new UiRect(50f, 60f, 200f, 100f));
        FakeUiNode[] parts = layer.Nodes.Where(node => node.Parent == panel).ToArray();
        Assert.Equal(12, parts.Length);
        Assert.All(parts, part =>
        {
            Assert.InRange(part.Rect.X, -1f, 201f);
            Assert.InRange(part.Rect.End.Y, 0f, 101f);
        });

        int nodes = layer.Nodes.Count;
        layer.Frame(new UiRect(0f, 0f, 10f, 10f), Rgba.White, Rgba.Transparent);
        Assert.Equal(nodes + 4, layer.Nodes.Count);
        layer.Frame(new UiRect(0f, 0f, 10f, 10f));
        Assert.Equal(nodes + 16, layer.Nodes.Count);
    }

    [Fact]
    public void RectanglesGrowMoveAndCompare()
    {
        UiRect rect = new(10f, 20f, 30f, 40f);
        Assert.Equal(new UiRect(8f, 18f, 34f, 44f), rect.Grow(2f));
        Assert.True(rect.Offset(new Vector2(1f, 1f)) != rect);
        Assert.True(rect == new UiRect(new Vector2(10f, 20f), new Vector2(30f, 40f)));
        Assert.True(rect.Equals((object)rect));
        Assert.False(rect.Equals("rect"));
        Assert.Equal(rect.GetHashCode(), new UiRect(10f, 20f, 30f, 40f).GetHashCode());
        Assert.Equal(new UiRect(35f, 40f, 30f, 20f), UiRect.Centered(new Vector2(100f, 100f), new Vector2(30f, 20f)));
        Assert.True(rect.Contains(new Vector2(10f, 20f)));
        Assert.False(rect.Contains(new Vector2(40f, 20f)));
        Assert.False(rect.Contains(new Vector2(10f, 60f)));
        Assert.False(rect.Contains(new Vector2(9f, 30f)));
        Assert.False(rect.Contains(new Vector2(12f, 19f)));
        Assert.Equal(100f, UiType.TableHeight(2, 50f, false));
    }

    [Fact]
    public void ColorsMixAndCompare()
    {
        Rgba red = new(1f, 0f, 0f);
        Assert.Equal(new Rgba(0.5f, 0.5f, 0.5f), Rgba.Black.Lightened(0.5f));
        Assert.Equal(new Rgba(0.5f, 0f, 0f), red.Darkened(0.5f));
        Assert.Equal(new Rgba(0.5f, 0f, 0f, 0.5f), Rgba.Black.WithAlpha(0f).Lerp(red, 0.5f));
        Assert.Equal(red, red * Rgba.White);
        Assert.True(red != Rgba.White);
        Assert.True(red.Equals((object)new Rgba(1f, 0f, 0f)));
        Assert.False(red.Equals(null));
        Assert.Equal(red.GetHashCode(), new Rgba(1f, 0f, 0f).GetHashCode());
        Assert.Equal("(1, 0, 0, 1)", red.ToString());
    }

    [Fact]
    public void EverySkinHasItsOwnMarker()
    {
        UiSkin[] skins = { UiSkin.Default, UiSkin.Survivor, UiSkin.Hub, UiSkin.Hush, UiSkin.Fireflies, UiSkin.Semaphore };
        Assert.Equal(skins.Length, skins.Select(skin => skin.Marker).Distinct().Count());
        Assert.Equal(new[] { UiIcon.Play, UiIcon.Hexagon, UiIcon.Door, UiIcon.Play, UiIcon.Circle, UiIcon.Triangle }, skins.Select(skin => skin.MarkerIcon));
        UiSkin tinted = UiSkin.Hub.WithAccent(Rgba.Black);
        Assert.Equal((Rgba.Black, UiMarker.Door, UiSkin.Hub.Fill), (tinted.Accent, tinted.Marker, tinted.Fill));
    }

    [Fact]
    public void AFadeReachesItsTargetInTheGivenTime()
    {
        Fader fader = new();
        fader.To(true, 1f);
        fader.Tick(0.4f);
        Assert.Equal(0.4f, fader.Value, 3);
        fader.Tick(2f);
        Assert.Equal(1f, fader.Value);
        fader.To(false, 1f);
        fader.Tick(0.5f);
        Assert.Equal(0.5f, fader.Value, 3);
        fader.To(true, 0f);
        Assert.Equal(1f, fader.Value);
        fader.Tick(0.1f);
        Assert.Equal(1f, fader.Value);
    }

    [Fact]
    public void AHeldDirectionRepeats()
    {
        MenuRepeat repeat = new();
        Assert.Equal(1, repeat.Step(1, 0.1f));
        Assert.Equal(0, repeat.Step(1, 0.3f));
        Assert.Equal(1, repeat.Step(1, 0.11f));
        Assert.Equal(-1, repeat.Step(-1, 0f));
        Assert.Equal(0, repeat.Step(0, 1f));
        Assert.Equal(-1, repeat.Step(-1, 0f));
    }

    [Fact]
    public void TheLastCustomPauseHandlesALostFocus()
    {
        List<string> paused = new();
        Action first = () => paused.Add("first");
        Action second = () => paused.Add("second");
        Assert.False(GamePause.HandleFocusLost());
        GamePause.UseCustomPause(first);
        GamePause.UseCustomPause(second);
        Assert.True(GamePause.HandleFocusLost());
        GamePause.ReleaseCustomPause(second);
        Assert.True(GamePause.HandleFocusLost());
        GamePause.ReleaseCustomPause(first);
        Assert.False(GamePause.HandleFocusLost());
        Assert.Equal(new[] { "second", "first" }, paused);
    }

    [Fact]
    public void AnAutomatedRunGoesOnWithoutFocus()
    {
        List<string> paused = new();
        Action pause = () => paused.Add("pause");
        GamePause.UseCustomPause(pause);
        AutomatedRun.IsOn = true;
        try
        {
            Assert.True(GamePause.HandleFocusLost());
            Assert.Empty(paused);
        }
        finally
        {
            AutomatedRun.IsOn = false;
            GamePause.ReleaseCustomPause(pause);
        }
    }

    [Fact]
    public void OnlyTheTopOwnerHasTheFocusFromTheNextFrame()
    {
        object below = new();
        object above = new();
        UiFocus.Capture(below);
        UiFocus.Capture(below);
        Assert.True(UiFocus.IsCaptured);
        Assert.False(UiFocus.Has(below));
        services.Clock.Frame++;
        Assert.True(UiFocus.Has(below));

        UiFocus.Capture(above);
        UiFocus.KeepOnTop(below);
        Assert.True(UiFocus.IsTop(below));
        UiFocus.KeepOnTop(below);
        UiFocus.Release(below);
        Assert.True(UiFocus.IsTop(above));
        UiFocus.Release(above);
        UiFocus.Release(above);
        Assert.False(UiFocus.IsTop(above));
        Assert.False(UiFocus.IsFree);
        services.Clock.Frame++;
        Assert.True(UiFocus.IsFree);
    }

    [Fact]
    public void TheStepsMenuDrawsItsStepsAndReturnsTheChoice()
    {
        FakeUiLayers layers = new();
        List<float> phases = new();
        StepsMenu menu = new(layers, "Title", "Detail", "Play", ("Aim", (canvas, center, phase) => phases.Add(phase)), ("Pinch", (canvas, center, phase) => canvas.Circle(center, 10f, Rgba.White)));
        FakeUiLayer shown = layers.Layers[nameof(StepsMenu)];
        services.Clock.Frame++;

        Assert.Equal(StepsMenuChoice.None, menu.Tick(1.2f));
        Assert.Equal(0.5f, Assert.Single(phases), 3);
        Assert.Contains("Pinch", shown.VisibleTexts);
        Assert.True(shown.Triangles > 0);
        shown.Menu.Confirm("Play");
        Assert.Equal(StepsMenuChoice.Play, menu.Tick(0.1f));
        shown.Menu.Confirm("Lobby");
        Assert.Equal(StepsMenuChoice.Lobby, menu.Tick(0.1f));

        UiFocus.Capture(this);
        shown.Menu.Confirm("Play");
        Assert.Equal(StepsMenuChoice.None, menu.Tick(0.1f));
        UiFocus.Reset();
        menu.Close();
        Assert.True(shown.IsClosed);
    }

    [Fact]
    public void AStepsMenuWorksWithoutSteps()
    {
        FakeUiLayers layers = new();
        StepsMenu menu = new(layers, "Title", "Detail", "Play");
        services.Clock.Frame++;
        Assert.Equal(StepsMenuChoice.None, menu.Tick(0.1f));
        Assert.Empty(layers.Layers[nameof(StepsMenu)].Nodes.OfType<FakeUiDrawing>());
    }

    [Fact]
    public void HandsAndTheirHintsAreDrawnOverTheCamera()
    {
        FakeUiDrawing drawing = new();
        HandDrawing.OverCamera(drawing, TestHands.None, TestBodies.None, new Vector2(640f, 480f));
        Assert.Equal(0, drawing.Recorder.Triangles);
        HandDrawing.OverCamera(drawing, TestHands.None, TestBodies.Of(0f, 0f), new Vector2(640f, 480f));
        int body = drawing.Recorder.Triangles;
        HandDrawing.OverCamera(drawing, TestHands.Of(TestHands.Hand()), TestBodies.Of(0f, 0f), new Vector2(640f, 480f));
        Assert.True(body > 0 && drawing.Recorder.Triangles > body);

        UiRect view = new(0f, 0f, 200f, 100f);
        TextCanvas canvas = new();
        foreach ((HandFeedback edge, Vector2 near) in new[]
        {
            (HandFeedback.LeftEdge, new Vector2(20f, 50f)), (HandFeedback.RightEdge, new Vector2(180f, 50f)),
            (HandFeedback.TopEdge, new Vector2(100f, 20f)), (HandFeedback.BottomEdge, new Vector2(100f, 80f)),
        })
        {
            canvas.Begin();
            HandDrawing.EdgeArrows(canvas, edge, view, 20f, Rgba.White);
            canvas.End();
            Assert.NotEmpty(canvas.Points);
            Assert.All(canvas.Points, point => Assert.True(Vector2.Distance(point, near) < 25f));
        }
    }

    [Fact]
    public void ThePointerRingClosesWithThePinch()
    {
        float Radius(float pinch, bool pinching, float progress = 0f)
        {
            TextCanvas canvas = new();
            canvas.Begin();
            HandDrawing.Ring(canvas, Vector2.Zero, pinch, pinching, Rgba.White);
            HandDrawing.Progress(canvas, Vector2.Zero, progress, Rgba.White);
            canvas.End();
            return canvas.Points.Max(point => point.Length());
        }

        Assert.True(Radius(0f, false) > Radius(0.8f, false));
        Assert.True(Radius(0.8f, false) > Radius(1f, true));
        Assert.True(Radius(0f, false, 0.5f) > Radius(0f, false));
    }

    [Theory]
    [InlineData("bulb", 0.5f, 0.33f, 0.5f, 0.6f)]
    [InlineData("lit", 0.5f, 0.6f, 0.05f, 0.05f)]
    [InlineData("radio", 0.14f, 0.4f, 0.5f, 0.95f)]
    [InlineData("window", 0.5f, 0.5f, 0.3f, 0.3f)]
    [InlineData("screen", 0.5f, 0.2f, 0.5f, 0.6f)]
    [InlineData("microphone", 0.5f, 0.7f, 0.1f, 0.9f)]
    public void EveryIconShapeHasAnInsideAndAnOutside(string shape, float insideX, float insideY, float outsideX, float outsideY)
    {
        Func<float, float, bool> contains = shape switch
        {
            "bulb" => UiShapes.InBulb,
            "lit" => UiShapes.InBulbLit,
            "radio" => UiShapes.InRadio,
            "window" => UiShapes.InWindow,
            "screen" => UiShapes.InScreen,
            _ => UiShapes.InMicrophone,
        };
        Assert.True(contains(insideX, insideY));
        Assert.False(contains(outsideX, outsideY));

        int filled = 0;
        for (int x = 0; x < 64; x++)
        {
            for (int y = 0; y < 64; y++)
                filled += contains(x / 63f, y / 63f) ? 1 : 0;
            Assert.False(contains(x / 63f, 0f));
            Assert.False(contains(x / 63f, 1f));
        }

        Assert.InRange(filled, 200, 2500);
    }
}
