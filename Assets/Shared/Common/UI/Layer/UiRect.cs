using System;
using System.Numerics;

namespace GameHub.Common
{
    public readonly struct UiRect : IEquatable<UiRect>
    {
        public UiRect(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public UiRect(Vector2 position, Vector2 size)
            : this(position.X, position.Y, size.X, size.Y)
        {
        }

        public float X { get; }

        public float Y { get; }

        public float Width { get; }

        public float Height { get; }

        public Vector2 Position => new(X, Y);

        public Vector2 Size => new(Width, Height);

        public Vector2 End => new(X + Width, Y + Height);

        public Vector2 Center => new(X + (Width / 2f), Y + (Height / 2f));

        public static bool operator ==(UiRect left, UiRect right) => left.Equals(right);

        public static bool operator !=(UiRect left, UiRect right) => !left.Equals(right);

        public static UiRect Centered(Vector2 container, Vector2 size) => new((container - size) / 2f, size);

        public UiRect Grow(float amount) => new(X - amount, Y - amount, Width + (2f * amount), Height + (2f * amount));

        public UiRect Offset(Vector2 offset) => new(Position + offset, Size);

        public bool Contains(Vector2 point) => point.X >= X && point.Y >= Y && point.X < X + Width && point.Y < Y + Height;

        public bool Equals(UiRect other) => X == other.X && Y == other.Y && Width == other.Width && Height == other.Height;

        public override bool Equals(object? obj) => obj is UiRect other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);
    }
}
