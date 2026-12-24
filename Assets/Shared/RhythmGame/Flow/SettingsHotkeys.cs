using System;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public static class SettingsHotkeys
    {
        public static bool Handle(RhythmOverlay overlay)
        {
            IHubKeys keys = HubServices.Keys;
            if (keys.Down(MenuKey.PageDown))
                return Scroll(overlay, 1);
            if (keys.Down(MenuKey.PageUp))
                return Scroll(overlay, -1);
            if (keys.Down(MenuKey.Minus))
                return Offset(overlay, -1);
            return keys.Down(MenuKey.Plus) && Offset(overlay, 1);
        }

        private static bool Scroll(RhythmOverlay overlay, int steps)
        {
            int value = RhythmSettings.AdjustScroll(steps, MenuKeys.Fine());
            overlay.Toast(FormattableString.Invariant($"Scroll speed   {value} ms on screen"));
            return true;
        }

        private static bool Offset(RhythmOverlay overlay, int steps)
        {
            int value = RhythmSettings.AdjustOffset(steps, MenuKeys.Fine());
            overlay.Toast(FormattableString.Invariant($"Audio offset   {value:+0;-0;0} ms"));
            return true;
        }
    }
}
