using GameHub.Common;

namespace GameHub.Platform
{
    public interface IHubKeys
    {
        bool IsCapturing { get; set; }

        bool Down(KeyAction action);

        bool Held(KeyAction action);

        bool UsesGamepad { get; }

        PadStyle PadStyle { get; }

        string Label(KeyAction action);

        string KeyLabel(KeyAction action);

        string PadLabel(KeyAction action);

        bool Down(MenuKey key);

        bool Held(MenuKey key);

        bool LetterDown(char letter);

        string TypedText { get; }

        KeyBindResult? BindPressedKey(KeyAction action);

        void ResetBindings();
    }
}
