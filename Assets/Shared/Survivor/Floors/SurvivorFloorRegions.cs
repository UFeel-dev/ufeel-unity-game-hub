using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorFloorRegions<T>
    {
        private const int Capacity = 160;
        private const int KeptDistance = 5;

        private readonly Vector2 size;
        private readonly float reach;
        private readonly Func<int, int, T> create;
        private readonly Dictionary<(int X, int Y), T> regions = new();
        private readonly List<(int X, int Y)> stale = new();
        private (int Left, int Top, int Right, int Bottom)? focused;

        public SurvivorFloorRegions(Vector2 size, float reach, Func<int, int, T> create)
        {
            this.size = size;
            this.reach = reach;
            this.create = create;
        }

        public List<T> Near { get; } = new();

        public int Count => regions.Count;

        public T Get(int x, int y)
        {
            if (!regions.TryGetValue((x, y), out T? region))
            {
                region = create(x, y);
                regions[(x, y)] = region;
            }

            return region;
        }

        public SurvivorRect Area(int x, int y) => new(x * size.X, y * size.Y, size.X, size.Y);

        public void Focus(SurvivorRect area)
        {
            int left = SurvivorMath.FloorToInt((area.Position.X - reach) / size.X);
            int right = SurvivorMath.FloorToInt((area.End.X + reach) / size.X);
            int top = SurvivorMath.FloorToInt((area.Position.Y - reach) / size.Y);
            int bottom = SurvivorMath.FloorToInt((area.End.Y + reach) / size.Y);
            if (focused == (left, top, right, bottom))
                return;

            focused = (left, top, right, bottom);
            Near.Clear();
            for (int y = top; y <= bottom; y++)
            {
                for (int x = left; x <= right; x++)
                    Near.Add(Get(x, y));
            }

            if (regions.Count > Capacity)
                Forget(left - KeptDistance, top - KeptDistance, right + KeptDistance, bottom + KeptDistance);
        }

        private void Forget(int left, int top, int right, int bottom)
        {
            stale.Clear();
            foreach ((int x, int y) in regions.Keys)
            {
                if (x < left || x > right || y < top || y > bottom)
                    stale.Add((x, y));
            }

            foreach ((int, int) key in stale)
                regions.Remove(key);
        }
    }
}
