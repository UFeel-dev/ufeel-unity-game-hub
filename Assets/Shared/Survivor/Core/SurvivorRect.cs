using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public readonly struct SurvivorRect
    {
        public SurvivorRect(Vector2 position, Vector2 size)
        {
            Position = position;
            Size = size;
        }

        public SurvivorRect(float x, float y, float width, float height)
            : this(new Vector2(x, y), new Vector2(width, height))
        {
        }

        public Vector2 Position { get; }

        public Vector2 Size { get; }

        public Vector2 End => Position + Size;

        public static implicit operator UiRect(SurvivorRect rect) => rect.ToUiRect();

        public static implicit operator SurvivorRect(UiRect rect) => FromUiRect(rect);

        public static SurvivorRect FromUiRect(UiRect rect) => new(rect.Position, rect.Size);

        public UiRect ToUiRect() => new(Position, Size);

        public bool HasPoint(Vector2 point) => point.X >= Position.X && point.Y >= Position.Y && point.X < End.X && point.Y < End.Y;

        public SurvivorRect Grow(float amount) => new(Position - new Vector2(amount, amount), Size + new Vector2(amount * 2f, amount * 2f));
    }
}
