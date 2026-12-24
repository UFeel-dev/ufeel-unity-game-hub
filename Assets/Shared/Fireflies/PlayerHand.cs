using System.Numerics;
using GameHub.Common;
using UFeel;

namespace GameHub.Fireflies
{
    public readonly struct PlayerHand
    {
        public const int MouseId = -1;

        public PlayerHand(int id, Vector2 position, float pinchStrength, bool isPinching, Hand? tracked = null, Vector2? rawPosition = null)
        {
            Id = id;
            Position = position;
            RawPosition = rawPosition ?? position;
            PinchStrength = pinchStrength;
            IsPinching = isPinching;
            Tracked = tracked;
        }

        public int Id { get; }

        public Vector2 Position { get; }

        public Vector2 RawPosition { get; }

        public float PinchStrength { get; }

        public bool IsPinching { get; }

        public Hand? Tracked { get; }

        public static PlayerHand From(int id, Hand hand, Vector2 position, Vector2 raw)
        {
            return new PlayerHand(id, position, hand.PinchStrength, hand.IsPinching, hand, raw);
        }
    }
}
