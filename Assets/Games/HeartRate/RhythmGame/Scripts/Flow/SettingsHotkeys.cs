using System;
using GameHub.Common;
using UnityEngine;

namespace GameHub.RhythmGame
{
    public static class SettingsHotkeys
    {
        public static bool Handle(RhythmOverlay overlay)
        {
            if (LayoutInput.GetKeyDown(KeyCode.PageDown))
                return Scroll(overlay, 1);
            if (LayoutInput.GetKeyDown(KeyCode.PageUp))
                return Scroll(overlay, -1);
            if (LayoutInput.GetKeyDown(KeyCode.Minus) || LayoutInput.GetKeyDown(KeyCode.KeypadMinus))
                return Offset(overlay, -1);
            return (LayoutInput.GetKeyDown(KeyCode.Equals) || LayoutInput.GetKeyDown(KeyCode.KeypadPlus)) && Offset(overlay, 1);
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
