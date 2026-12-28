using System.Numerics;

namespace GameHub.Hub
{
    public readonly struct StairsBox
    {
        public StairsBox(Vector3 center, Vector3 size)
        {
            Min = center - (size / 2f);
            Max = center + (size / 2f);
        }

        public Vector3 Min { get; }

        public Vector3 Max { get; }

        public bool IsUnder(in StairsBox other) => other.Max.X > Min.X && other.Min.X < Max.X && other.Max.Z > Min.Z && other.Min.Z < Max.Z;
    }
}
