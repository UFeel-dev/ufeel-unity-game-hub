using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class PanelStackTests : IDisposable
{
    private readonly FakeServices services = new();
    private readonly FakeHubUi ui = new();
    private readonly UFeelOverlay overlay;
    private readonly PauseScreen pause;
    private readonly FakePointer mouse = new();

    public PanelStackTests()
    {
        UiFocus.Reset();
        PlayerScene.Reset();
        PlayerScene.Active = "Maze";
        EyeControl.Reset();
        UFeelOverlay.ResetSession();
        GameSettings.SetHideStartupCheck(true);
        overlay = new UFeelOverlay(ui, new FakeUFeelViews());
        overlay.Start();
        pause = new PauseScreen(ui);
        Tick();
    }

    public void Dispose()
    {
        pause.Close();
        overlay.Stop();
        PlayerScene.Reset();
        UiFocus.Reset();
        EyeControl.Reset();
    }

    [Fact]
    public void TheMicrophonesHideTheKeyBindings()
    {
        Key(MenuKey.Pause);
        Confirm("Pause", "Settings");
        ui.Tabs.Press(2);
        Tick();
        Confirm("Settings", "Key bindings");
        Tick();
        OneVisible();
        Action(KeyAction.Microphone);
        Tick();
        OneVisible();
    }

    [Fact]
    public void TheStartupCheckHidesTheMicrophones()
    {
        Action(KeyAction.Microphone);
        Tick();
        OneVisible();
        Action(KeyAction.StartupCheck);
        Tick();
        OneVisible();
    }

    [Fact]
    public void TheMicrophonesHideThePlayer()
    {
        services.UFeel.IsPlayerRecognitionEnabled = true;
        services.UFeel.Players = new uint[] { 1 };
        UFeelOverlay.ShowPlayers();
        Tick();
        Confirm("Players", "Player 1");
        Tick();
        OneVisible();
        Action(KeyAction.Microphone);
        Tick();
        OneVisible();
    }

    private void OneVisible()
    {
        string[] shown = ui.Screens.Where(s => s.Value.IsVisible).Select(s => s.Key).ToArray();
        Assert.True(shown.Length == 1 && ui.KeyBars.Count(b => b.IsVisible) == 1, $"screens: {string.Join(", ", shown)}; key bars: {ui.KeyBars.Count(b => b.IsVisible)}");
    }

    private void Confirm(string screen, string row)
    {
        Tick();
        ui.Screens[screen].Menu.Confirm(ui.Screens[screen].Row(row));
        Tick();
    }

    private void Key(MenuKey key)
    {
        services.Keys.Down.Add(key);
        Tick();
        services.Keys.Down.Remove(key);
    }

    private void Action(KeyAction key)
    {
        services.Keys.Actions.Add(key);
        Tick();
        services.Keys.Actions.Remove(key);
    }

    private void Tick()
    {
        services.Clock.Frame++;
        services.Clock.UnscaledTime += 0.033f;
        overlay.Tick(0.033f, mouse);
        pause.Tick(0.033f, mouse);
    }
}
