using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;

namespace GameHub.Common
{
    /// <summary>
    /// Makes wired Nintendo Switch pads full gamepads. The Input System knows the PowerA NSW Wired controller only
    /// as a generic joystick on Linux, where B, the D-pad, - and + do not work, and as an unknown HID elsewhere.
    /// </summary>
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoad]
#endif
    public static class SwitchPadLayouts
    {
        public const string SwitchHidLayout = "SwitchProControllerHID";
        public const string SwitchLinuxLayout = "SwitchWiredGamepadLinux";

        private const string PowerAProduct = "PowerA NSW Wired controller";
        private const int PowerAVendorId = 0x20d6;
        private const int PowerAProductId = 0xa713;

        // The SDL joystick state of the pad: buttons in SDL order in bytes 0 and 1, then 32-bit sticks and D-pad.
        // The D-pad holds -1, 0 or 1, which the 32-bit normalization rounds to 0, so it is read from its low signed byte.
        private const string LinuxLayoutJson = @"{
  ""name"": ""SwitchWiredGamepadLinux"",
  ""extend"": ""Gamepad"",
  ""format"": ""LJOY"",
  ""controls"": [
    { ""name"": ""buttonWest"", ""offset"": 0, ""bit"": 0, ""format"": ""BIT"" },
    { ""name"": ""buttonSouth"", ""offset"": 0, ""bit"": 1, ""format"": ""BIT"" },
    { ""name"": ""buttonEast"", ""offset"": 0, ""bit"": 2, ""format"": ""BIT"" },
    { ""name"": ""buttonNorth"", ""offset"": 0, ""bit"": 3, ""format"": ""BIT"" },
    { ""name"": ""leftShoulder"", ""offset"": 0, ""bit"": 4, ""format"": ""BIT"" },
    { ""name"": ""rightShoulder"", ""offset"": 0, ""bit"": 5, ""format"": ""BIT"" },
    { ""name"": ""leftTrigger"", ""offset"": 0, ""bit"": 6, ""format"": ""BIT"" },
    { ""name"": ""rightTrigger"", ""offset"": 0, ""bit"": 7, ""format"": ""BIT"" },
    { ""name"": ""select"", ""offset"": 1, ""bit"": 0, ""format"": ""BIT"" },
    { ""name"": ""start"", ""offset"": 1, ""bit"": 1, ""format"": ""BIT"" },
    { ""name"": ""leftStickPress"", ""offset"": 1, ""bit"": 2, ""format"": ""BIT"" },
    { ""name"": ""rightStickPress"", ""offset"": 1, ""bit"": 3, ""format"": ""BIT"" },
    { ""name"": ""leftStick"", ""offset"": 4, ""sizeInBits"": 64 },
    { ""name"": ""leftStick/x"", ""offset"": 0, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=-1,clampMax=1,scale,scaleFactor=65538"" },
    { ""name"": ""leftStick/y"", ""offset"": 4, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=-1,clampMax=1,scale,scaleFactor=65538,invert"" },
    { ""name"": ""leftStick/up"", ""offset"": 4, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=-1,clampMax=0,scale,scaleFactor=65538,invert"" },
    { ""name"": ""leftStick/down"", ""offset"": 4, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=0,clampMax=1,scale,scaleFactor=65538,invert=false"" },
    { ""name"": ""leftStick/left"", ""offset"": 0, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=-1,clampMax=0,scale,scaleFactor=65538,invert"" },
    { ""name"": ""leftStick/right"", ""offset"": 0, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=0,clampMax=1,scale,scaleFactor=65538"" },
    { ""name"": ""rightStick"", ""offset"": 12, ""sizeInBits"": 64 },
    { ""name"": ""rightStick/x"", ""offset"": 0, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=-1,clampMax=1,scale,scaleFactor=65538"" },
    { ""name"": ""rightStick/y"", ""offset"": 4, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=-1,clampMax=1,scale,scaleFactor=65538,invert"" },
    { ""name"": ""rightStick/up"", ""offset"": 4, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=-1,clampMax=0,scale,scaleFactor=65538,invert"" },
    { ""name"": ""rightStick/down"", ""offset"": 4, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=0,clampMax=1,scale,scaleFactor=65538,invert=false"" },
    { ""name"": ""rightStick/left"", ""offset"": 0, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=-1,clampMax=0,scale,scaleFactor=65538,invert"" },
    { ""name"": ""rightStick/right"", ""offset"": 0, ""format"": ""INT"", ""parameters"": ""clamp=1,clampMin=0,clampMax=1,scale,scaleFactor=65538"" },
    { ""name"": ""dpad"", ""offset"": 20, ""sizeInBits"": 64 },
    { ""name"": ""dpad/up"", ""offset"": 4, ""bit"": 0, ""sizeInBits"": 8, ""format"": ""SBYT"", ""parameters"": ""normalize,normalizeMin=0.0039216,normalizeMax=-0.0039216,clamp=2,clampMin=0,clampMax=1"" },
    { ""name"": ""dpad/down"", ""offset"": 4, ""bit"": 0, ""sizeInBits"": 8, ""format"": ""SBYT"", ""parameters"": ""normalize,normalizeMin=0.0039216,normalizeMax=0.0117648,clamp=2,clampMin=0,clampMax=1"" },
    { ""name"": ""dpad/left"", ""offset"": 0, ""bit"": 0, ""sizeInBits"": 8, ""format"": ""SBYT"", ""parameters"": ""normalize,normalizeMin=0.0039216,normalizeMax=-0.0039216,clamp=2,clampMin=0,clampMax=1"" },
    { ""name"": ""dpad/right"", ""offset"": 0, ""bit"": 0, ""sizeInBits"": 8, ""format"": ""SBYT"", ""parameters"": ""normalize,normalizeMin=0.0039216,normalizeMax=0.0117648,clamp=2,clampMin=0,clampMax=1"" }
  ]
}";

        // Unity builds the final layout from the SDL descriptor on top of ours, and its Select and Start buttons, ZL and ZR,
        // replace select and start because control names ignore case. This override puts them back.
        private const string LinuxButtonsOverrideJson = @"{
  ""name"": ""SwitchWiredGamepadLinuxButtons"",
  ""extend"": ""Linux::PowerANSWWiredcontroller"",
  ""controls"": [
    { ""name"": ""select"", ""layout"": ""Button"", ""offset"": 1, ""bit"": 0, ""format"": ""BIT"" },
    { ""name"": ""start"", ""layout"": ""Button"", ""offset"": 1, ""bit"": 1, ""format"": ""BIT"" }
  ]
}";

        static SwitchPadLayouts()
        {
            InputSystem.RegisterLayoutOverride(LinuxButtonsOverrideJson);
            InputSystem.RegisterLayout(
                LinuxLayoutJson,
                SwitchLinuxLayout,
                new InputDeviceMatcher().WithInterface("Linux").WithProduct(PowerAProduct));
#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX
            InputSystem.RegisterLayoutMatcher(
                SwitchHidLayout,
                new InputDeviceMatcher().WithInterface("HID").WithCapability("vendorId", PowerAVendorId).WithCapability("productId", PowerAProductId));
#endif
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
        }
    }
}
