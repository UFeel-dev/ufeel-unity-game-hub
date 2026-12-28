using System.Numerics;

namespace GameHub.Horror
{
    public sealed class HushProp
    {
        public HushProp(string name, HushInteraction kind, Vector3 position, float yaw = 0f)
        {
            Name = name;
            Kind = kind;
            Position = position;
            Yaw = yaw;
        }

        public string Name { get; }

        public HushInteraction Kind { get; }

        public Vector3 Position { get; }

        public float Yaw { get; }

        public Vector3 Local(Vector3 offset) => Position + HushLevel.Rotate(offset, Yaw);
    }
}
