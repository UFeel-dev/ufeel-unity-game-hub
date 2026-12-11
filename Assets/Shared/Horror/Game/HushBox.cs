using System.Numerics;

namespace GameHub.Horror
{
    public readonly struct HushBox
    {
        public HushBox(string name, Vector3 center, Vector3 size, HushSurface surface)
        {
            Name = name;
            Center = center;
            Size = size;
            Surface = surface;
        }

        public string Name { get; }

        public Vector3 Center { get; }

        public Vector3 Size { get; }

        public HushSurface Surface { get; }
    }
}
