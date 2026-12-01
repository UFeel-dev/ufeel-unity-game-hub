using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

public class DeviceRowsTests
{
    private static readonly MicrophoneDevice[] Microphones =
    {
        new("usb-headset", "Headset", false),
        new("pci-builtin", "Built-in", true),
    };

    private static readonly CameraDevice[] Cameras =
    {
        new("usb-webcam", "Webcam", false, true),
        new("usb-ir", "IR camera", true),
    };

    [Fact]
    public void WithoutAChoiceTheDefaultMicrophoneIsInUseAndFollowsTheSystem()
    {
        DeviceRows rows = DeviceRows.Microphones(Microphones, null);

        Assert.Equal(1, rows.InUseRow);
        Assert.Equal(new[] { "usb-headset", null }, rows.Ids);
        Assert.Equal(DeviceRows.InUse, rows.Entries[1].Detail);
        Assert.Equal(DeviceRows.DefaultCaption, rows.Entries[1].Caption);
        Assert.Null(rows.Footer);
    }

    [Fact]
    public void AnUnpluggedMicrophoneFallsBackToTheDefaultOne()
    {
        DeviceRows rows = DeviceRows.Microphones(Microphones, "usb-gone");

        Assert.Equal(1, rows.InUseRow);
        Assert.NotNull(rows.Footer);
    }

    [Fact]
    public void TheChosenMicrophoneIsInUse()
    {
        DeviceRows rows = DeviceRows.Microphones(Microphones, "usb-headset");

        Assert.Equal(0, rows.InUseRow);
        Assert.Equal(string.Empty, rows.Entries[1].Detail);
    }

    [Fact]
    public void CamerasShowWhichOneIsTheDefaultAndWhichOnesAreInfrared()
    {
        DeviceRows rows = DeviceRows.Cameras(Cameras, null);

        Assert.Equal(0, rows.InUseRow);
        Assert.Equal(new[] { null, "usb-ir" }, rows.Ids);
        Assert.Equal(DeviceRows.DefaultCaption, rows.Entries[0].Caption);
        Assert.Equal("Infrared", rows.Entries[1].Caption);
    }

    [Fact]
    public void AnUnpluggedCameraIsReportedWithoutAnotherOneInUse()
    {
        DeviceRows rows = DeviceRows.Cameras(Cameras, "usb-gone");

        Assert.Equal(-1, rows.InUseRow);
        Assert.NotNull(rows.Footer);
    }
}
