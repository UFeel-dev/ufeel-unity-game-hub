using GameHub.Common;

namespace GameHub.RhythmGame
{
    /// <summary>The keyboard and gamepad as the lanes read them. A key is the number the engine gives it, 0 for none.</summary>
    public interface ILaneKeys
    {
        int PressedKey { get; }

        int DefaultKey(int lane, int slot);

        string Label(int key);

        bool Down(int key);

        bool Held(int key);

        bool Down(PadButton button);

        bool Held(PadButton button);
    }
}
