using GameHub.Common;

namespace GameHub.Platform
{
    public sealed class NoKeys : IHubKeys
    {
        public bool IsCapturing { get; set; }

        public bool Down(KeyAction action) => false;

        public bool Held(KeyAction action) => false;

        public bool UsesGamepad => false;

        public PadStyle PadStyle => PadStyle.Xbox;

        public string Label(KeyAction action) => string.Empty;

        public string KeyLabel(KeyAction action) => string.Empty;

        public string PadLabel(KeyAction action) => string.Empty;

        public bool Down(MenuKey key) => false;

        public bool Held(MenuKey key) => false;

        public bool LetterDown(char letter) => false;

        public string TypedText => string.Empty;

        public KeyBindResult? BindPressedKey(KeyAction action) => null;

        public void ResetBindings()
        {
        }
    }
}
