using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GameHub.Common
{
    public static class KeyBinds
    {
        private static readonly KeyBindings Bindings = new(action => (int)Default(action), key => !IsReserved((Key)key) && Enum.IsDefined(typeof(Key), key));

        /// <summary>Gets a number that changes with the bindings, the keyboard layout and the device used last.</summary>
        public static int Version => Bindings.Version + KeyLayout.Version + PadInput.ActiveVersion;

        public static bool IsCapturing { get; set; }

        public static Key Get(KeyAction action) => (Key)Bindings.Get(action);

        public static KeyAction? Set(KeyAction action, Key key) => Bindings.Set(action, (int)key);

        public static void Reset() => Bindings.Reset();

        public static bool IsReserved(Key key)
        {
            return key is Key.None or Key.Escape or Key.Enter or Key.NumpadEnter or Key.Backspace
                or Key.UpArrow or Key.DownArrow or Key.LeftArrow or Key.RightArrow
                or (>= Key.Digit1 and <= Key.Digit0) or (>= Key.Numpad0 and <= Key.Numpad9);
        }

        public static bool Down(KeyAction action)
        {
            return Control(action)?.wasPressedThisFrame == true || (BoundButton(action) is PadButton button && PadInput.Down(button));
        }

        public static bool Held(KeyAction action)
        {
            return KeyboardHeld(action) || (BoundButton(action) is PadButton button && PadInput.Held(button));
        }

        public static bool Up(KeyAction action)
        {
            return Control(action)?.wasReleasedThisFrame == true || (BoundButton(action) is PadButton button && PadInput.Up(button));
        }

        public static bool KeyboardHeld(KeyAction action)
        {
            return Control(action)?.isPressed == true;
        }

        /// <summary>Gets the label for the device used last: the gamepad button when bound, otherwise the key.</summary>
        public static string Label(KeyAction action)
        {
            return PadInput.IsActive && PadBindings.Of(action) is PadButton button ? PadInput.Label(button) : KeyLabel(action);
        }

        public static string KeyLabel(KeyAction action)
        {
            return KeyLabel(Get(action));
        }

        public static string PadLabel(KeyAction action)
        {
            return PadInput.IsConnected && PadBindings.Of(action) is PadButton button ? PadInput.Label(button) : string.Empty;
        }

        public static string KeyLabel(Key key)
        {
            switch (key)
            {
                case Key.None:
                    return string.Empty;
                case Key.LeftArrow:
                    return KeyHint.Left;
                case Key.RightArrow:
                    return KeyHint.Right;
                case Key.UpArrow:
                    return KeyHint.Up;
                case Key.DownArrow:
                    return KeyHint.Down;
            }

            string? name = KeyLayout.Character(key);
            if (string.IsNullOrWhiteSpace(name) || HasControlCharacter(name))
                return key.ToString();
            return name.Length == 1 ? name.ToUpperInvariant() : name;
        }

        private static bool HasControlCharacter(string text)
        {
            foreach (char character in text)
            {
                if (char.IsControl(character))
                    return true;
            }

            return false;
        }

        private static PadButton? BoundButton(KeyAction action)
        {
            return IsCapturing ? null : PadBindings.Of(action);
        }

        private static KeyControl? Control(KeyAction action)
        {
            Keyboard? keyboard = Keyboard.current;
            Key key = Get(action);
            return keyboard == null || key == Key.None || IsCapturing ? null : keyboard[key];
        }

        private static Key Default(KeyAction action)
        {
            return action switch
            {
                KeyAction.MoveForward => Key.W,
                KeyAction.MoveBack => Key.S,
                KeyAction.MoveLeft => Key.A,
                KeyAction.MoveRight => Key.D,
                KeyAction.Jump => Key.Space,
                KeyAction.Interact => Key.E,
                KeyAction.Flashlight => Key.T,
                KeyAction.FreeMouse => Key.Tab,
                KeyAction.EyeControl => Key.N,
                KeyAction.HandControl => Key.X,
                KeyAction.FastCarousel => Key.F,
                KeyAction.EnterRoom => Key.Q,
                KeyAction.LevelSelect => Key.L,
                KeyAction.Hint => Key.H,
                KeyAction.RestartListening => Key.V,
                KeyAction.EyeDrivingMode => Key.G,
                KeyAction.UprightCar => Key.R,
                KeyAction.CameraPanel => Key.F1,
                KeyAction.EmotionCalibration => Key.F2,
                KeyAction.EyeTrackingCalibration => Key.F3,
                KeyAction.Microphone => Key.F4,
                KeyAction.ToggleVoiceInput => Key.C,
                KeyAction.StartupCheck => Key.F5,
                KeyAction.DebugOptions => Key.F8,
                KeyAction.HushPreset => Key.M,
                KeyAction.HushStartle => Key.B,
                KeyAction.HushSkip => Key.J,
                KeyAction.HushFreeze => Key.K,
                KeyAction.HushScareNoise => Key.U,
                KeyAction.HushScareLights => Key.I,
                KeyAction.HushScareApparition => Key.O,
                _ => Key.P,
            };
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache()
        {
            Bindings.Reload();
            IsCapturing = false;
        }
    }
}
