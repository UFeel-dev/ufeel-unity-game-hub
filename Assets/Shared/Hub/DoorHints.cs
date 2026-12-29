using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Hub
{
    public static class DoorHints
    {
        public static List<KeyHint> Build(bool usingMenu, bool inCategory, bool eyeControl, bool handControl, string? enterLabel, string? skipLabel, string on)
        {
            List<KeyHint> hints = new();
            if (enterLabel != null)
                hints.Add(new KeyHint(enterLabel, 0, HintKey.Of(KeyAction.Interact)));

            if (skipLabel != null)
                hints.Add(new KeyHint(skipLabel, 0, HintKey.Of(KeyAction.EnterRoom)));

            if (usingMenu)
            {
                hints.Add(new KeyHint("Select", 0, KeyHint.Up, KeyHint.Down));
                hints.Add(new KeyHint(inCategory ? "Go" : "Open", 0, HintKey.Confirm));
                if (inCategory)
                    hints.Add(new KeyHint("Back", 0, HintKey.Back));
            }

            hints.Add(new KeyHint(usingMenu ? "Look around" : "Use the menu", 0, HintKey.Of(KeyAction.FreeMouse)));
            hints.Add(new KeyHint("Door number", 0, "0-9"));
            hints.Add(new KeyHint($"Eye control {(eyeControl ? on : "off")}", 0, HintKey.Of(KeyAction.EyeControl)));
            hints.Add(new KeyHint($"Hand control {(handControl ? on : "off")}", 0, HintKey.Of(KeyAction.HandControl)));
            hints.Add(new KeyHint("Pause", 0, HintKey.Pause));
            return hints;
        }
    }
}
