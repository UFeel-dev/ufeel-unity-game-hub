using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class LaneBindings
    {
        public const int SlotCount = RhythmKeys.SlotCount;

        private const string Prefix = "GameHub.RhythmGame.Key.";

        private readonly ILaneKeys keys;

        public LaneBindings(ILaneKeys keys)
        {
            this.keys = keys;
        }

        public int Get(int lane, int slot) => HubServices.Preferences.GetInt(Name(lane, slot), keys.DefaultKey(lane, slot));

        public void Set(int lane, int slot, int key)
        {
            for (int other = 0; key != 0 && other < SlotCount * LaneMask.LaneCount; other++)
            {
                (int otherLane, int otherSlot) = (other % LaneMask.LaneCount, other / LaneMask.LaneCount);
                if (Get(otherLane, otherSlot) == key)
                    HubServices.Preferences.SetInt(Name(otherLane, otherSlot), 0);
            }

            HubServices.Preferences.SetInt(Name(lane, slot), key);
            HubServices.Preferences.Save();
        }

        public static void Reset()
        {
            for (int i = 0; i < SlotCount * LaneMask.LaneCount; i++)
                HubServices.Preferences.Delete(Name(i % LaneMask.LaneCount, i / LaneMask.LaneCount));
            HubServices.Preferences.Save();
        }

        public string Label(int lane, int slot)
        {
            int key = Get(lane, slot);
            return key == 0 ? string.Empty : keys.Label(key);
        }

        public IReadOnlyList<string> PrimaryLabels() => Labels(lane => Label(lane, 0));

        public IReadOnlyList<string> ActiveLabels()
        {
            if (!HubServices.Keys.UsesGamepad)
                return PrimaryLabels();

            PadStyle style = HubServices.Keys.PadStyle;
            return Labels(lane => PadBindings.Lane(lane, style) switch
            {
                PadButton.Left => "Left",
                PadButton.Right => "Right",
                PadButton button => PadBindings.Label(button, style),
            });
        }

        private static string[] Labels(Func<int, string> label) => Enumerable.Range(0, LaneMask.LaneCount).Select(label).ToArray();

        private static string Name(int lane, int slot) => FormattableString.Invariant($"{Prefix}{slot}.{lane}");
    }
}
