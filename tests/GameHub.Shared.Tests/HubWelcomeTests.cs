using System.Numerics;
using GameHub.Common;
using GameHub.Hub;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class HubWelcomeTests
{
    private const float Frame = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly FakeUiLayers layers = new();

    private FakeUiLayer Layer => layers.Layers[nameof(HubWelcome)];

    [Fact]
    public void ItShowsOnlyOnTheFirstVisit()
    {
        HubWelcome welcome = Show();
        Assert.False(Tick(welcome));

        services.Keys.Down.Add(MenuKey.Confirm);
        Assert.True(Tick(welcome));
        Assert.True(Layer.IsClosed);
        Assert.False(UiFocus.IsCaptured);
        Assert.Null(HubWelcome.ShowOnFirstVisit(layers));
    }

    [Fact]
    public void AnAutomatedRunSkipsIt()
    {
        AutomatedRun.IsOn = true;
        try
        {
            Assert.Null(HubWelcome.ShowOnFirstVisit(layers));
        }
        finally
        {
            AutomatedRun.IsOn = false;
        }
    }

    [Fact]
    public void ItHidesUnderAnotherPanel()
    {
        HubWelcome welcome = Show();
        Tick(welcome);
        Assert.Contains("Move", Layer.VisibleTexts);
        Assert.True(Layer.KeyBars[0].IsVisible);

        object panel = new();
        UiFocus.Capture(panel);
        services.Keys.Down.Add(MenuKey.Confirm);
        Assert.False(Tick(welcome));
        Assert.Empty(Layer.VisibleTexts);
        Assert.False(Layer.KeyBars[0].IsVisible);

        services.Keys.Down.Clear();
        UiFocus.Release(panel);
        Tick(welcome);
        Assert.Contains("Move", Layer.VisibleTexts);
    }

    [Fact]
    public void ItNamesTheKeysOfTheDeviceInUse()
    {
        HubWelcome welcome = Show();
        Tick(welcome);
        Assert.Contains("Esc", Layer.VisibleTexts);
        Assert.Contains("Mouse", Layer.VisibleTexts);

        services.Keys.UsesGamepad = true;
        Tick(welcome);
        Assert.Contains("Start", Layer.VisibleTexts);
        Assert.Contains("Left stick", Layer.VisibleTexts);
    }

    [Fact]
    public void ItStaysCenteredInAnotherWindowSize()
    {
        HubWelcome welcome = Show();
        Layer.Size = new Vector2(2560f, 1080f);
        Tick(welcome);
        Assert.Equal(1280f, Layer.Labelled("Welcome to the Game Hub").Global.Center.X);
    }

    private HubWelcome Show() => HubWelcome.ShowOnFirstVisit(layers)!;

    private bool Tick(HubWelcome welcome)
    {
        services.Clock.Frame++;
        return welcome.Tick(Frame);
    }
}
