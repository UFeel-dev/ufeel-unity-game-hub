using System.Numerics;

namespace GameHub.Fireflies
{
    public enum PondEventKind
    {
        Caught,
        Released,
        Home,
        Refused,
        MothSettled,
        MothChased,
        LanternDark,
    }

    public readonly struct PondEvent
    {
        public PondEvent(PondEventKind kind, Vector2 position, FireflyKind? firefly = null)
        {
            Kind = kind;
            Position = position;
            Firefly = firefly;
        }

        public PondEventKind Kind { get; }

        public Vector2 Position { get; }

        public FireflyKind? Firefly { get; }
    }
}
