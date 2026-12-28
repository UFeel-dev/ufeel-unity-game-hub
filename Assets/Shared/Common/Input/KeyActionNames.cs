using System;
using System.Collections.Generic;

namespace GameHub.Common
{
    public static class KeyActionNames
    {
        public static readonly int Count = Enum.GetValues(typeof(KeyAction)).Length;

        public static IReadOnlyList<(string Name, KeyAction[] Actions)> Categories { get; } = new (string, KeyAction[])[]
        {
            ("General", new[] { KeyAction.MoveForward, KeyAction.MoveBack, KeyAction.MoveLeft, KeyAction.MoveRight, KeyAction.Interact, KeyAction.Flashlight, KeyAction.FreeMouse }),
            ("Hub", new[] { KeyAction.Jump, KeyAction.EyeControl, KeyAction.HandControl, KeyAction.FastCarousel, KeyAction.EnterRoom }),
            ("UFeel", new[] { KeyAction.CameraPanel, KeyAction.EmotionCalibration, KeyAction.EyeTrackingCalibration, KeyAction.Microphone, KeyAction.StartupCheck }),
            ("Maze", new[] { KeyAction.LevelSelect }),
            ("Escape Room", new[] { KeyAction.Hint, KeyAction.RestartListening }),
            ("Car", new[] { KeyAction.EyeDrivingMode, KeyAction.UprightCar }),
            ("Survivor", new[] { KeyAction.ToggleVoiceInput }),
            ("Hush", new[] { KeyAction.DebugOptions, KeyAction.HushPreset, KeyAction.HushStartle, KeyAction.HushSkip, KeyAction.HushFreeze, KeyAction.HushScareNoise, KeyAction.HushScareLights, KeyAction.HushScareApparition, KeyAction.HushScareChase }),
        };

        public static string Of(KeyAction action)
        {
            return action switch
            {
                KeyAction.MoveForward => "Move forward",
                KeyAction.MoveBack => "Move back",
                KeyAction.MoveLeft => "Move left",
                KeyAction.MoveRight => "Move right",
                KeyAction.Jump => "Jump",
                KeyAction.Interact => "Interact",
                KeyAction.Flashlight => "Flashlight",
                KeyAction.FreeMouse => "Free the mouse",
                KeyAction.EyeControl => "Eye control",
                KeyAction.HandControl => "Hand control",
                KeyAction.FastCarousel => "Fast carousel",
                KeyAction.EnterRoom => "Enter room now",
                KeyAction.LevelSelect => "Level select",
                KeyAction.Hint => "Hint",
                KeyAction.RestartListening => "Listen again",
                KeyAction.EyeDrivingMode => "Eye driving",
                KeyAction.UprightCar => "Back on the wheels",
                KeyAction.ToggleVoiceInput => "Voice input",
                KeyAction.CameraPanel => "Camera",
                KeyAction.EmotionCalibration => "Emotion calibration",
                KeyAction.EyeTrackingCalibration => "Eye-tracking calibration",
                KeyAction.Microphone => "Microphone",
                KeyAction.StartupCheck => "Startup check",
                KeyAction.DebugOptions => "Debug options",
                KeyAction.HushPreset => "Next mood",
                KeyAction.HushStartle => "Startle",
                KeyAction.HushSkip => "Next step",
                KeyAction.HushFreeze => "Freeze monster",
                KeyAction.HushScareNoise => "Noise scare",
                KeyAction.HushScareLights => "Lights out scare",
                KeyAction.HushScareApparition => "Apparition scare",
                _ => "Chase scare",
            };
        }
    }
}
