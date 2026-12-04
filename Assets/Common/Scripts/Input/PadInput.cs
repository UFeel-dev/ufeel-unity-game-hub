using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

namespace GameHub.Common
{
    /// <summary>Gamepad state merged across connected pads, read from the Input System.</summary>
    public static class PadInput
    {
        private const float MouseSwitchDistance = 8f;

        private static readonly Dictionary<int, PadStyle> Styles = new();

        public static event Action? ActiveChanged;

        public static bool IsConnected => Gamepad.all.Count > 0;

        /// <summary>Gets whether the last input came from a gamepad rather than the keyboard or mouse.</summary>
        public static bool IsActive { get; private set; }

        /// <summary>Gets a number that changes each time <see cref="IsActive"/> does, so labels know to refresh.</summary>
        public static int ActiveVersion { get; private set; }

        /// <summary>Gets the label layout of the pad used last.</summary>
        public static PadStyle Style => Gamepad.current is Gamepad pad ? StyleOf(pad) : PadStyle.Xbox;

        /// <summary>Gets the movement, from the D-pad when pressed or else the left stick, with up as positive Y.</summary>
        public static Vector2 Move
        {
            get
            {
                Vector2 stick = Vector2.zero;
                foreach (Gamepad pad in Gamepad.all)
                {
                    Vector2 dpad = pad.dpad.ReadValue();
                    if (dpad != Vector2.zero)
                        return dpad.normalized;

                    stick = Strongest(stick, pad.leftStick.ReadValue());
                }

                return stick;
            }
        }

        /// <summary>Gets the right stick, with up as positive Y.</summary>
        public static Vector2 Look
        {
            get
            {
                Vector2 stick = Vector2.zero;
                foreach (Gamepad pad in Gamepad.all)
                    stick = Strongest(stick, pad.rightStick.ReadValue());
                return stick;
            }
        }

        public static float LeftTrigger => Max(pad => pad.leftTrigger.ReadValue());

        public static float RightTrigger => Max(pad => pad.rightTrigger.ReadValue());

        public static bool Down(PadButton button) => Any(button, control => control.wasPressedThisFrame);

        public static bool Held(PadButton button) => Any(button, control => control.isPressed);

        public static bool Up(PadButton button) => Any(button, control => control.wasReleasedThisFrame);

        public static string Label(PadButton button) => PadBindings.Label(button, Style);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            IsActive = false;
            InputSystem.onAnyButtonPress.Call(control => SetActive(control.device is Gamepad));
            InputSystem.onDeviceChange += OnDeviceChange;
            InputSystem.onAfterUpdate += OnAfterUpdate;
        }

        private static void OnDeviceChange(InputDevice device, InputDeviceChange change)
        {
            if (change == InputDeviceChange.Removed && Gamepad.all.Count == 0)
                SetActive(false);
        }

        /// <summary>Switches to the gamepad when a stick moves, and back to the keyboard when the mouse moves.</summary>
        private static void OnAfterUpdate()
        {
            if (Mouse.current is Mouse mouse && mouse.delta.ReadValue().sqrMagnitude > MouseSwitchDistance * MouseSwitchDistance)
                SetActive(false);
            else if (Move != Vector2.zero || Look != Vector2.zero)
                SetActive(true);
        }

        private static void SetActive(bool active)
        {
            if (IsActive == active)
                return;

            IsActive = active;
            ActiveVersion++;
            ActiveChanged?.Invoke();
        }

        private static bool Any(PadButton button, Func<ButtonControl, bool> test)
        {
            foreach (Gamepad pad in Gamepad.all)
            {
                if (test(Control(pad, button)) || (StickDirection(pad, button) is ButtonControl direction && test(direction)))
                    return true;
            }

            return false;
        }

        private static float Max(Func<Gamepad, float> read)
        {
            float value = 0f;
            foreach (Gamepad pad in Gamepad.all)
                value = Mathf.Max(value, read(pad));
            return value;
        }

        private static Vector2 Strongest(Vector2 current, Vector2 candidate)
        {
            return candidate.sqrMagnitude > current.sqrMagnitude ? candidate : current;
        }

        /// <summary>Gets the button at the label's place. The Input System names buttons by position, so A is the south one.</summary>
        private static ButtonControl Control(Gamepad pad, PadButton button)
        {
            bool nintendo = StyleOf(pad) == PadStyle.Nintendo;
            return button switch
            {
                PadButton.A => nintendo ? pad.buttonEast : pad.buttonSouth,
                PadButton.B => nintendo ? pad.buttonSouth : pad.buttonEast,
                PadButton.X => nintendo ? pad.buttonNorth : pad.buttonWest,
                PadButton.Y => nintendo ? pad.buttonWest : pad.buttonNorth,
                PadButton.LeftShoulder => pad.leftShoulder,
                PadButton.RightShoulder => pad.rightShoulder,
                PadButton.LeftTrigger => pad.leftTrigger,
                PadButton.RightTrigger => pad.rightTrigger,
                PadButton.Select => pad.selectButton,
                PadButton.Start => pad.startButton,
                PadButton.Up => pad.dpad.up,
                PadButton.Down => pad.dpad.down,
                PadButton.Left => pad.dpad.left,
                _ => pad.dpad.right,
            };
        }

        private static ButtonControl? StickDirection(Gamepad pad, PadButton button)
        {
            return button switch
            {
                PadButton.Up => pad.leftStick.up,
                PadButton.Down => pad.leftStick.down,
                PadButton.Left => pad.leftStick.left,
                PadButton.Right => pad.leftStick.right,
                _ => null,
            };
        }

        private static PadStyle StyleOf(Gamepad pad)
        {
            if (Styles.TryGetValue(pad.deviceId, out PadStyle style))
                return style;

            string product = pad.description.product ?? string.Empty;
            bool nintendo = InputSystem.IsFirstLayoutBasedOnSecond(pad.layout, SwitchPadLayouts.SwitchHidLayout)
                || InputSystem.IsFirstLayoutBasedOnSecond(pad.layout, SwitchPadLayouts.SwitchLinuxLayout)
                || product.Contains("Nintendo", StringComparison.OrdinalIgnoreCase)
                || product.Contains("Switch", StringComparison.OrdinalIgnoreCase);
            style = nintendo ? PadStyle.Nintendo : PadStyle.Xbox;
            Styles[pad.deviceId] = style;
            return style;
        }
    }
}
