using GameHub.Common;

namespace GameHub.Platform
{
    public interface IHubKeys
    {
        /// <summary>Gets or sets whether the bound actions are ignored while the player picks a key.</summary>
        bool IsCapturing { get; set; }

        bool Down(KeyAction action);

        bool Held(KeyAction action);

        /// <summary>Gets whether the last input came from a gamepad rather than the keyboard or mouse.</summary>
        bool UsesGamepad { get; }

        /// <summary>Gets where the gamepad used last prints its A, B, X and Y labels.</summary>
        PadStyle PadStyle { get; }

        /// <summary>Gets the label for the device used last: the gamepad button when bound, otherwise the key.</summary>
        string Label(KeyAction action);

        string KeyLabel(KeyAction action);

        /// <summary>Gets the label of the gamepad button bound to the action.</summary>
        /// <returns>An empty string when no gamepad is connected or the action has no button.</returns>
        string PadLabel(KeyAction action);

        bool Down(MenuKey key);

        bool Held(MenuKey key);

        /// <summary>Gets whether the key printing this letter on the player's layout went down this frame.</summary>
        bool LetterDown(char letter);

        /// <summary>Gets the characters typed this frame on the player's layout, with '\b' for Backspace.</summary>
        string TypedText { get; }

        /// <summary>Binds the first key that went down this frame to the action, unless it is reserved.</summary>
        /// <returns>Null when no key went down.</returns>
        KeyBindResult? BindPressedKey(KeyAction action);

        void ResetBindings();
    }
}
