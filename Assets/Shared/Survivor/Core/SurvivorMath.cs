using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public static class SurvivorMath
    {
        public const float Pi = MathF.PI;
        public const float Tau = MathF.PI * 2f;

        public static Vector2 Right => new(1f, 0f);

        public static Vector2 Left => new(-1f, 0f);

        public static Vector2 Up => new(0f, -1f);

        public static Vector2 Down => new(0f, 1f);

        public static Vector2 FromAngle(float angle) => new(MathF.Cos(angle), MathF.Sin(angle));

        public static float Lerp(float from, float to, float weight) => from + ((to - from) * weight);

        public static int RoundToInt(float value) => (int)MathF.Round(value);

        public static int FloorToInt(float value) => (int)MathF.Floor(value);

        public static int CeilToInt(float value) => (int)MathF.Ceiling(value);

        public static float DegToRad(float degrees) => degrees * (Pi / 180f);

        public static float PosMod(float value, float modulus)
        {
            float result = value % modulus;
            return (result < 0f && modulus > 0f) || (result > 0f && modulus < 0f) ? result + modulus : result;
        }

        public static float MoveToward(float from, float to, float delta)
        {
            return MathF.Abs(to - from) <= delta ? to : from + (MathF.Sign(to - from) * delta);
        }

        public static float AngleDifference(float from, float to)
        {
            float difference = (to - from) % Tau;
            return ((2f * difference) % Tau) - difference;
        }

        public static float RotateToward(float from, float to, float delta)
        {
            float difference = AngleDifference(from, to);
            float absolute = MathF.Abs(difference);
            return from + (Math.Clamp(delta, absolute - Pi, absolute) * (difference >= 0f ? 1f : -1f));
        }

        public static Vector2 ClosestPointOnSegment(Vector2 point, Vector2 from, Vector2 to)
        {
            Vector2 segment = to - from;
            float lengthSquared = segment.LengthSquared();
            if (lengthSquared <= 0f)
                return from;

            float weight = Math.Clamp(Vector2.Dot(point - from, segment) / lengthSquared, 0f, 1f);
            return from + (segment * weight);
        }

        public static Vector2 Normalized(this Vector2 vector)
        {
            float lengthSquared = vector.LengthSquared();
            return lengthSquared == 0f ? Vector2.Zero : vector / MathF.Sqrt(lengthSquared);
        }

        public static Vector2 LimitLength(this Vector2 vector, float length)
        {
            float current = vector.Length();
            return current > 0f && length < current ? vector / current * length : vector;
        }

        public static Vector2 MoveToward(this Vector2 from, Vector2 to, float delta)
        {
            Vector2 difference = to - from;
            float length = difference.Length();
            return length <= delta || length < 1e-6f ? to : from + (difference / length * delta);
        }

        public static Vector2 Orthogonal(this Vector2 vector) => new(vector.Y, -vector.X);

        public static Vector2 Rotated(this Vector2 vector, float angle)
        {
            float sin = MathF.Sin(angle);
            float cos = MathF.Cos(angle);
            return new Vector2((vector.X * cos) - (vector.Y * sin), (vector.X * sin) + (vector.Y * cos));
        }

        public static float Angle(this Vector2 vector) => MathF.Atan2(vector.Y, vector.X);

        public static float Cross(this Vector2 from, Vector2 to) => (from.X * to.Y) - (from.Y * to.X);

        public static float DistanceTo(this Vector2 from, Vector2 to) => Vector2.Distance(from, to);

        public static float DistanceSquaredTo(this Vector2 from, Vector2 to) => Vector2.DistanceSquared(from, to);

        public static Vector2 Lerp(this Vector2 from, Vector2 to, float weight) => from + ((to - from) * weight);
    }
}
