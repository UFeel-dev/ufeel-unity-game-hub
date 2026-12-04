using System;

namespace GameHub.Common
{
    public static class KeyActionNames
    {
        public static readonly int Count = Enum.GetValues(typeof(KeyAction)).Length;

        public static string Of(KeyAction action)
        {
            return action switch
            {
                KeyAction.MoveForward => "Move forward",
                KeyAction.MoveBack => "Move back",
                KeyAction.MoveLeft => "Move left",
                KeyAction.MoveRight => "Move right",
                KeyAction.Jump => "Jump (hub)",
                KeyAction.Interact => "Interact",
                KeyAction.Flashlight => "Flashlight",
                KeyAction.FreeMouse => "Free the mouse",
                KeyAction.EyeControl => "Eye control (hub)",
                KeyAction.FastCarousel => "Fast carousel (hub)",
                KeyAction.LevelSelect => "Level select (Maze)",
                KeyAction.Hint => "Hint (Escape Room)",
                KeyAction.RestartListening => "Listen again (Escape Room)",
                KeyAction.EyeDrivingMode => "Eye driving mode (Car)",
                KeyAction.UprightCar => "Back on the wheels (Car)",
                KeyAction.CameraPanel => "Camera panel",
                KeyAction.EmotionCalibration => "Emotion calibration",
                KeyAction.EyeTrackingCalibration => "Eye-tracking calibration",
                KeyAction.Microphone => "Microphone",
                KeyAction.ToggleVoiceInput => "Toggle voice input (Survivor)",
                _ => "Startup check",
            };
        }
    }
}
