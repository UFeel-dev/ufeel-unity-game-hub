using GameHub.Common;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class CameraSourcePanelTests
{
    private readonly FakeServices services = new();
    private readonly FakeHubUi ui = new();

    [Fact]
    public void TheResolutionShowsTheSizeTheCameraDelivers()
    {
        UiFocus.Reset();
        CameraSourcePanel panel = new(ui);
        panel.Show();
        Tick(panel);
        FakeListScreen screen = ui.Screens["Camera"];
        Assert.Equal("Default", screen.Detail("Resolution"));

        services.UFeel.CameraFrameSize = (640, 480);
        Tick(panel);
        Assert.Equal("Default (640x480)", screen.Detail("Resolution"));
    }

    private void Tick(CameraSourcePanel panel)
    {
        services.Clock.Frame++;
        panel.Tick(0.1f, new FakePointer());
    }
}
