using System;

namespace GameHub.Common
{
    public readonly struct Rgba : IEquatable<Rgba>
    {
        public Rgba(float r, float g, float b, float a = 1f)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public Rgba(Rgba color, float alpha)
            : this(color.R, color.G, color.B, alpha)
        {
        }

        public static Rgba White => new(1f, 1f, 1f);

        public static Rgba Black => new(0f, 0f, 0f);

        public static Rgba Transparent => new(1f, 1f, 1f, 0f);

        public float R { get; }

        public float G { get; }

        public float B { get; }

        public float A { get; }

        public static bool operator ==(Rgba left, Rgba right) => left.Equals(right);

        public static bool operator !=(Rgba left, Rgba right) => !left.Equals(right);

        public static Rgba operator *(Rgba left, Rgba right) => Multiply(left, right);

        public static Rgba Multiply(Rgba left, Rgba right) => new(left.R * right.R, left.G * right.G, left.B * right.B, left.A * right.A);

        public Rgba WithAlpha(float alpha) => new(R, G, B, alpha);

        public Rgba Lerp(Rgba to, float weight)
        {
            return new Rgba(
                R + ((to.R - R) * weight),
                G + ((to.G - G) * weight),
                B + ((to.B - B) * weight),
                A + ((to.A - A) * weight));
        }

        public Rgba Lightened(float amount) => new(R + ((1f - R) * amount), G + ((1f - G) * amount), B + ((1f - B) * amount), A);

        public Rgba Darkened(float amount) => new(R * (1f - amount), G * (1f - amount), B * (1f - amount), A);

        public bool Equals(Rgba other) => R.Equals(other.R) && G.Equals(other.G) && B.Equals(other.B) && A.Equals(other.A);

        public override bool Equals(object? obj) => obj is Rgba other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(R, G, B, A);

        public override string ToString() => FormattableString.Invariant($"({R}, {G}, {B}, {A})");
    }
}
