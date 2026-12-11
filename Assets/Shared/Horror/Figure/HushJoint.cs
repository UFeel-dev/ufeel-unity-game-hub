using System.Numerics;

namespace GameHub.Horror
{
    public sealed class HushJoint
    {
        public HushJoint(string name, int parent, Vector3 pivot)
        {
            Name = name;
            Parent = parent;
            Pivot = pivot;
        }

        public string Name { get; }

        public int Parent { get; }

        public Vector3 Pivot { get; }
    }
}
