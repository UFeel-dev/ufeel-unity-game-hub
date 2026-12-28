using GameHub.Common;

namespace GameHub.RhythmGame
{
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
