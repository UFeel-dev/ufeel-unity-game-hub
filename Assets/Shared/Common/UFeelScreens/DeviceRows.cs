using System.Collections.Generic;
using System.Linq;
using UFeel;

namespace GameHub.Common
{
    public sealed class DeviceRows
    {
        public const string InUse = "In use";
        public const string DefaultCaption = "Default";

        public static readonly DeviceRows Empty = new(new List<MenuEntry>(), new List<string?>(), -1, null);

        private DeviceRows(List<MenuEntry> entries, List<string?> ids, int inUse, string? footer)
        {
            Entries = entries;
            Ids = ids;
            InUseRow = inUse;
            Footer = footer;
        }

        public IReadOnlyList<MenuEntry> Entries { get; }

        /// <summary>Gets the id each row selects, null for the default device.</summary>
        public IReadOnlyList<string?> Ids { get; }

        public int InUseRow { get; }

        public string? Footer { get; }

        public static DeviceRows Microphones(IReadOnlyList<MicrophoneDevice> microphones, string? selectedId)
        {
            bool selectedListed = microphones.Any(microphone => microphone.Id == selectedId);
            List<MenuEntry> entries = new();
            List<string?> ids = new();
            int inUse = -1;
            foreach (MicrophoneDevice microphone in microphones)
            {
                bool used = selectedListed ? microphone.Id == selectedId : microphone.IsDefault;
                inUse = used ? entries.Count : inUse;
                entries.Add(new MenuEntry(microphone.Name, used ? InUse : string.Empty, microphone.IsDefault ? DefaultCaption : string.Empty));
                ids.Add(microphone.IsDefault ? null : microphone.Id);
            }

            string? footer = selectedId != null && !selectedListed && microphones.Count > 0
                ? "The chosen microphone is unplugged, the default one is used"
                : null;
            return new DeviceRows(entries, ids, inUse, footer);
        }

        public static DeviceRows Cameras(IReadOnlyList<CameraDevice> cameras, string? selectedId)
        {
            bool selectedListed = cameras.Any(camera => camera.Id == selectedId);
            List<MenuEntry> entries = new();
            List<string?> ids = new();
            int inUse = -1;
            foreach (CameraDevice camera in cameras)
            {
                bool used = selectedId is null ? camera.IsDefault : camera.Id == selectedId;
                inUse = used ? entries.Count : inUse;
                entries.Add(new MenuEntry(camera.Name, used ? InUse : string.Empty, CameraCaption(camera)));
                ids.Add(camera.IsDefault ? null : camera.Id);
            }

            string? footer = selectedId != null && !selectedListed && cameras.Count > 0 ? "The chosen camera is unplugged" : null;
            return new DeviceRows(entries, ids, inUse, footer);
        }

        private static string CameraCaption(CameraDevice camera)
        {
            if (camera.IsDefault && camera.IsInfrared)
                return "Default, infrared";
            if (camera.IsDefault)
                return DefaultCaption;
            return camera.IsInfrared ? "Infrared" : string.Empty;
        }
    }
}
