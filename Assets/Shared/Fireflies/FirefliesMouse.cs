using GameHub.Common;

namespace GameHub.Fireflies
{
    public sealed class FirefliesMouse
    {
        public bool IsUsed { get; private set; }

        public PlayerHand Hand { get; private set; }

        public void Rest() => IsUsed = false;

        public void Tick(IUiPointer mouse)
        {
            IsUsed |= mouse.Moved || mouse.Pressed;
            Hand = new PlayerHand(PlayerHand.MouseId, mouse.Screen, mouse.Held ? 1f : 0f, mouse.Held);
        }
    }
}
