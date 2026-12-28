using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public struct SurvivorFloorRandom
    {
        private uint state;

        public SurvivorFloorRandom(int a, int b = 0, int c = 0)
        {
            state = Hash(a, b, c) | 1u;
        }

        public static uint Hash(int a, int b, int c)
        {
            unchecked
            {
                uint hash = ((uint)a * 374761393u) + ((uint)b * 668265263u) + ((uint)c * 2246822519u);
                hash = (hash ^ (hash >> 13)) * 1274126177u;
                hash = (hash ^ (hash >> 16)) * 2654435761u;
                return hash ^ (hash >> 15);
            }
        }

        public static float Unit(int a, int b, int c) => (Hash(a, b, c) >> 8) * (1f / 16777216f);

        public uint Next()
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return state;
        }

        public float Value() => (Next() >> 8) * (1f / 16777216f);

        public float Range(float from, float to) => from + ((to - from) * Value());

        public int Range(int from, int toExclusive) => Math.Min(toExclusive - 1, from + (int)(Value() * (toExclusive - from)));

        public bool Chance(float probability) => Value() < probability;

        public float Angle() => Value() * SurvivorMath.Tau;

        public float Gauss(float deviation) => (Value() + Value() + Value() - 1.5f) * 2f * deviation;

        public Vector2 Spread(float deviation) => new(Gauss(deviation), Gauss(deviation));

        public int Seed() => (int)(Next() >> 1);
    }
}
