using GameHub.Common;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GameHub.RhythmGame
{
    public sealed class LaneKeys : ILaneKeys
    {
        private static readonly Key[] Defaults =
        {
            Key.D, Key.F, Key.J, Key.K,
            Key.LeftArrow, Key.DownArrow, Key.UpArrow, Key.RightArrow,
        };

        public int PressedKey
        {
            get
            {
                Keyboard? keyboard = Keyboard.current;
                if (keyboard == null)
                    return 0;

                foreach (KeyControl control in keyboard.allKeys)
                {
                    if (control != null && control.wasPressedThisFrame)
                        return (int)control.keyCode;
                }

                return 0;
            }
        }

        public int DefaultKey(int lane, int slot) => (int)Defaults[(slot * LaneMask.LaneCount) + lane];

        public string Label(int key)
        {
            switch ((Key)key)
            {
                case Key.LeftArrow:
                    return "Left";
                case Key.RightArrow:
                    return "Right";
                case Key.UpArrow:
                    return "Up";
                case Key.DownArrow:
                    return "Down";
            }

            string? name = KeyLayout.Character((Key)key);
            return string.IsNullOrEmpty(name) ? ((Key)key).ToString() : name.ToUpperInvariant();
        }

        public bool Down(int key) => Control(key)?.wasPressedThisFrame == true;

        public bool Held(int key) => Control(key)?.isPressed == true;

        public bool Down(PadButton button) => PadInput.Down(button);

        public bool Held(PadButton button) => PadInput.Held(button);

        private static KeyControl? Control(int key)
        {
            return Keyboard.current != null && key > 0 && key <= Keyboard.KeyCount ? Keyboard.current[(Key)key] : null;
        }
    }
}
