using GameHub.Common;

namespace GameHub.Horror
{
    public readonly struct HushFigurePart
    {
        public HushFigurePart(int joint, SolidMesh mesh, HushFigureMaterial material)
        {
            Joint = joint;
            Mesh = mesh;
            Material = material;
        }

        public int Joint { get; }

        public SolidMesh Mesh { get; }

        public HushFigureMaterial Material { get; }
    }
}
