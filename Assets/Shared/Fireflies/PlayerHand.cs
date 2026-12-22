using System.Numerics;
using UFeel;

namespace GameHub.Fireflies
{
    public readonly struct PlayerHand
    {
        public const int MouseId = -1;

        public PlayerHand(int id, Vector2 position, float pinchStrength, bool isPinching, Hand? tracked = null)
        {
            Id = id;
            Position = position;
            PinchStrength = pinchStrength;
            IsPinching = isPinching;
            Tracked = tracked;
        }

        public int Id { get; }

        public Vector2 Position { get; }

        public float PinchStrength { get; }

        public bool IsPinching { get; }

        public Hand? Tracked { get; }

        public static PlayerHand From(Hand hand, Vector2 size)
        {
            return new PlayerHand(hand.Id, new Vector2(hand.PointerX, hand.PointerY) * size, hand.PinchStrength, hand.IsPinching, hand);
        }
    }
}
