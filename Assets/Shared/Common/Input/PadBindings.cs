namespace GameHub.Common
{
    /// <summary>The fixed gamepad layout: menu buttons, the button of each action, rhythm lanes and button labels.</summary>
    public static class PadBindings
    {
        public const PadButton Confirm = PadButton.A;

        /// <summary>Gets the back button. Pause goes back too, like Esc. B alone does not pause, since it jumps in the hub.</summary>
        public const PadButton Back = PadButton.B;
        public const PadButton Pause = PadButton.Start;
        public const PadButton Fine = PadButton.LeftTrigger;
        public const PadButton PreviousTab = PadButton.LeftShoulder;
        public const PadButton NextTab = PadButton.RightShoulder;
        public const PadButton Reset = PadButton.X;
        public const PadButton Options = PadButton.Y;
        public const PadButton Clear = PadButton.Y;

        /// <summary>Gets the button bound to the action, or null when the action has no gamepad button.</summary>
        public static PadButton? Of(KeyAction action)
        {
            return action switch
            {
                KeyAction.MoveForward => PadButton.Up,
                KeyAction.MoveBack => PadButton.Down,
                KeyAction.MoveLeft => PadButton.Left,
                KeyAction.MoveRight => PadButton.Right,
                KeyAction.Jump => PadButton.B,
                KeyAction.Interact => PadButton.A,
                KeyAction.Flashlight => PadButton.Y,
                KeyAction.FreeMouse => PadButton.Select,
                KeyAction.FastCarousel or KeyAction.LevelSelect or KeyAction.Hint or KeyAction.UprightCar => PadButton.X,
                KeyAction.EyeControl or KeyAction.EyeDrivingMode or KeyAction.RestartListening or KeyAction.ToggleVoiceInput
                    => PadButton.RightShoulder,
                KeyAction.HandControl => PadButton.LeftShoulder,
                KeyAction.EnterRoom => PadButton.RightTrigger,
                _ => null,
            };
        }

        /// <summary>Gets the button of a rhythm lane: the D-pad sides for the left hand, the side face buttons for the right.</summary>
        public static PadButton Lane(int lane, PadStyle style)
        {
            return lane switch
            {
                0 => PadButton.Left,
                1 => PadButton.Right,
                2 => style == PadStyle.Nintendo ? PadButton.Y : PadButton.X,
                _ => style == PadStyle.Nintendo ? PadButton.A : PadButton.B,
            };
        }

        public static string Label(PadButton button, PadStyle style)
        {
            bool nintendo = style == PadStyle.Nintendo;
            return button switch
            {
                PadButton.LeftShoulder => nintendo ? "L" : "LB",
                PadButton.RightShoulder => nintendo ? "R" : "RB",
                PadButton.LeftTrigger => nintendo ? "ZL" : "LT",
                PadButton.RightTrigger => nintendo ? "ZR" : "RT",
                PadButton.Select => nintendo ? "-" : "Select",
                PadButton.Start => nintendo ? "+" : "Start",
                PadButton.Up => KeyHint.Up,
                PadButton.Down => KeyHint.Down,
                PadButton.Left => KeyHint.Left,
                PadButton.Right => KeyHint.Right,
                _ => button.ToString(),
            };
        }
    }
}
