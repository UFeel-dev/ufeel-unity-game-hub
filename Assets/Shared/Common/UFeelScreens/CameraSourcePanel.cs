using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class CameraSourcePanel : DevicePanel
    {
        private IReadOnlyList<CameraDevice> cameras = Array.Empty<CameraDevice>();
        private (int Width, int Height)? shownSize;

        public CameraSourcePanel(IHubUi ui)
            : base(ui, "Camera")
        {
        }

        protected override string NoDevice => "No camera found";

        protected override string? Notice => HubServices.UFeel.DemoVideo is null ? null : "Demo video instead of the camera";

        protected override async Task<int> LoadAsync()
        {
            cameras = await HubServices.UFeel.GetCamerasAsync();
            return cameras.Count;
        }

        protected override DeviceRows Describe() => DeviceRows.Cameras(cameras, HubServices.UFeel.SelectedCameraId);

        protected override Task<bool> UseDeviceAsync(string? id) => HubServices.UFeel.SelectCameraAsync(id, HubServices.UFeel.IsHighResolution);

        protected override IEnumerable<MenuEntry> ExtraRows()
        {
            shownSize = HubServices.UFeel.CameraFrameSize;
            string mode = HubServices.UFeel.IsHighResolution ? "High" : "Default";
            yield return new MenuEntry("Resolution", shownSize is (int width, int height) ? $"{mode} ({width}x{height})" : mode);
        }

        protected override bool ExtraRowsChanged() => HubServices.UFeel.CameraFrameSize != shownSize;

        protected override Task<bool> UseExtraRowAsync(int row) =>
            HubServices.UFeel.SelectCameraAsync(HubServices.UFeel.SelectedCameraId, !HubServices.UFeel.IsHighResolution);
    }
}
