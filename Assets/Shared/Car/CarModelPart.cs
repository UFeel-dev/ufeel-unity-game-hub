using GameHub.Common;

namespace GameHub.Car
{
    public readonly struct CarModelPart
    {
        public CarModelPart(SolidMesh mesh, CarMaterial material)
        {
            Mesh = mesh;
            Material = material;
        }

        public SolidMesh Mesh { get; }

        public CarMaterial Material { get; }
    }
}
