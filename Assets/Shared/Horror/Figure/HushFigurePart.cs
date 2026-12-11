using System.Numerics;

namespace GameHub.Horror
{
    public readonly struct HushFigurePart
    {
        public HushFigurePart(int joint, HushShape shape, Vector3 center, Vector3 size, HushFigureMaterial material, Vector3 rotation = default)
        {
            Rotation = rotation;
            Joint = joint;
            Shape = shape;
            Center = center;
            Size = size;
            Material = material;
        }

        public int Joint { get; }

        public HushShape Shape { get; }

        public Vector3 Center { get; }

        public Vector3 Size { get; }

        public HushFigureMaterial Material { get; }

        public Vector3 Rotation { get; }
    }
}
