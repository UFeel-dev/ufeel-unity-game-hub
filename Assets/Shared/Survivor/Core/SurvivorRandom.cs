using System;
using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed class SurvivorRandom
    {
        private Random random;

        public SurvivorRandom(int? seed = null)
        {
            random = seed is int value ? new Random(value) : new Random();
        }

        public void Reseed(int seed) => random = new Random(seed);

        public float Value() => (float)random.NextDouble();

        public float Range(float from, float to) => from + ((to - from) * Value());

        public int Range(int from, int to) => random.Next(Math.Min(from, to), Math.Max(from, to) + 1);

        public bool Chance(float probability) => Value() < probability;

        public float Angle() => Value() * SurvivorMath.Tau;

        public T Pick<T>(IReadOnlyList<T> items) => items[random.Next(items.Count)];
    }
}
