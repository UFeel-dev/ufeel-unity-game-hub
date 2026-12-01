using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class MicrophonePanel : DevicePanel
    {
        private IReadOnlyList<MicrophoneDevice> microphones = Array.Empty<MicrophoneDevice>();

        public MicrophonePanel(IHubUi ui)
            : base(ui, "Microphone")
        {
        }

        protected override string NoDevice => "No microphone found";

        protected override async Task<int> LoadAsync()
        {
            microphones = await HubServices.UFeel.GetMicrophonesAsync();
            return microphones.Count;
        }

        protected override DeviceRows Describe() => DeviceRows.Microphones(microphones, HubServices.UFeel.SelectedMicrophoneId);

        protected override Task<bool> UseDeviceAsync(string? id) => HubServices.UFeel.SelectMicrophoneAsync(id);
    }
}
