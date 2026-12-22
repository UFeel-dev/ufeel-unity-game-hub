using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class PlayersPanelTests : IDisposable
{
    private const string Recognize = "Recognize players";
    private const string Remember = "Remember me";

    private readonly FakeServices services = new();
    private readonly FakeHubUi ui = new();
    private readonly FakeUFeelViews views = new();
    private readonly UFeelOverlay overlay;

    public PlayersPanelTests()
    {
        UiFocus.Reset();
        PlayerScene.Reset();
        GameSettings.SetHideStartupCheck(true);
        UFeelOverlay.ResetSession();
        overlay = new UFeelOverlay(ui, views);
        overlay.Start();
        Tick();
        Confirm("Startup check", "Continue");
        Tick();
        UFeelOverlay.ShowPlayers();
        Tick();
    }

    private FakeListScreen Screen => ui.Screens["Players"];

    public void Dispose()
    {
        overlay.Stop();
        PlayerScene.Reset();
    }

    [Fact]
    public void RecognitionIsOffUntilThePlayerTurnsItOn()
    {
        Assert.Equal("Off", Screen.Entry(Recognize).Detail);
        Assert.False(Screen.Entry(Remember).IsEnabled);

        Confirm(Remember);
        Assert.False(services.UFeel.IsRememberingPlayer);

        Confirm(Recognize);
        Assert.True(services.UFeel.IsPlayerRecognitionEnabled);
        Assert.Equal("On", Screen.Entry(Recognize).Detail);
        Assert.True(Screen.Entry(Remember).IsEnabled);
    }

    [Fact]
    public void RememberingShowsTheProgressThenThePlayer()
    {
        Confirm(Recognize);
        Confirm(Remember);
        services.UFeel.PlayerRecognition = Result(FaceRecognitionStatus.Remembering, 0, 0.4f);
        Tick();
        Assert.Equal("40%", Screen.Entry(Remember).Detail);

        services.UFeel.FinishRemembering(1);
        services.UFeel.PlayerRecognition = Result(FaceRecognitionStatus.Valid, 1, 1f);
        Tick();
        Assert.Equal("Playing", Screen.Entry("Player 1").Detail);
        Assert.Empty(Screen.Entry(Remember).Detail);
        Assert.Equal("Player 1 recognized", views.Message.Text);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RememberingStopsWhenPressedAgainOrClosed(bool close)
    {
        Confirm(Recognize);
        Confirm(Remember);
        Assert.True(services.UFeel.IsRememberingPlayer);

        if (close)
        {
            Screen.Menu.Back();
            Tick();
        }
        else
        {
            Confirm(Remember);
        }

        Assert.False(services.UFeel.IsRememberingPlayer);
        Assert.Equal(!close, Screen.IsVisible);
        Assert.Empty(services.UFeel.Players);
    }

    [Fact]
    public void ForgettingAPlayerAsksTwiceAndWorksWhileOff()
    {
        services.UFeel.Players = new uint[] { 1, 3 };
        Tick();

        Confirm("Player 3");
        Assert.Equal(2, services.UFeel.Players.Count);
        Assert.Equal("Press again to confirm", Screen.Entry("Player 3").Caption);

        Confirm("Player 1");
        Confirm("Player 3");
        Assert.Equal(2, services.UFeel.Players.Count);

        Confirm("Player 3");
        Assert.Equal(new uint[] { 1 }, services.UFeel.Players);
        Assert.Equal(-1, Screen.Row("Player 3"));
        Assert.Equal(-1, Screen.Row("Forget everyone"));
    }

    [Fact]
    public void ForgettingEveryoneReportsAFileThatStays()
    {
        services.UFeel.Players = new uint[] { 1, 2 };
        services.UFeel.CanWriteFiles = false;
        Tick();

        Confirm("Forget everyone");
        Confirm("Forget everyone");
        Assert.Empty(services.UFeel.Players);
        Assert.NotEmpty(Screen.Footer);
    }

    [Fact]
    public void NothingCanBeChangedWithoutTheFeature()
    {
        services.UFeel.IsPlayerRecognitionSupported = false;
        Tick();

        Confirm(Recognize);
        Assert.False(services.UFeel.IsPlayerRecognitionEnabled);
        Assert.Equal("Unavailable", Screen.Entry(Recognize).Caption);
    }

    [Fact]
    public void CalibrationsChangeInTheHubAndThePlayersScreenOnly()
    {
        PlayerScene.Active = SceneNames.Hub;
        Close();
        Assert.True(services.UFeel.CanChangePlayer);

        PlayerScene.Active = "Other";
        Tick();
        Assert.False(services.UFeel.CanChangePlayer);

        UFeelOverlay.ShowPlayers();
        Tick();
        Assert.True(services.UFeel.CanChangePlayer);
    }

    [Fact]
    public void SomebodyUnknownShowsNoMessage()
    {
        services.UFeel.ChangePlayer(0);

        Assert.Null(views.Message.Text);
    }

    [Fact]
    public void TheReadoutShowsThePlayerWhileRecognitionIsOn()
    {
        List<(string Label, string Value)> rows = new();
        CameraReadout.Rows(services.UFeel, rows);
        Assert.DoesNotContain(rows, row => row.Label == "Player");

        services.UFeel.IsPlayerRecognitionEnabled = true;
        services.UFeel.PlayerRecognition = Result(FaceRecognitionStatus.Unknown, 0, 0f);
        CameraReadout.Rows(services.UFeel, rows);
        Assert.Contains(("Player", "Not remembered"), rows);
    }

    private static FaceRecognitionResult Result(FaceRecognitionStatus status, uint player, float progress) =>
        new(status, player, 0f, progress, default);

    private void Close()
    {
        Screen.Menu.Back();
        Tick();
    }

    private void Confirm(string label) => Confirm("Players", label);

    private void Confirm(string screen, string label)
    {
        FakeListScreen list = ui.Screens[screen];
        list.Menu.Confirm(list.Row(label));
        Tick();
    }

    private void Tick()
    {
        services.Clock.Frame++;
        overlay.Tick(0.1f, new FakePointer());
    }
}
