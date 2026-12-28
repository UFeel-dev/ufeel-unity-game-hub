using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public readonly struct HushLight
    {
        public HushLight(string name, Vector3 position, Rgba color, float energy, float range)
        {
            Name = name;
            Position = position;
            Color = color;
            Energy = energy;
            Range = range;
        }

        public string Name { get; }

        public Vector3 Position { get; }

        public Rgba Color { get; }

        public float Energy { get; }

        public float Range { get; }
    }
}
