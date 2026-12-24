using GameHub.Common;

namespace GameHub.Horror
{
    public static class HushPalette
    {
        public static readonly Rgba Eyes = new(1f, 0.08f, 0.04f);
        public static readonly Rgba Fuse = new(1f, 0.55f, 0.12f);
        public static readonly Rgba Candle = new(1f, 0.75f, 0.45f);
        public static readonly Rgba PowerOff = new(1f, 0.15f, 0.1f);
        public static readonly Rgba PowerOn = new(0.3f, 1f, 0.45f);

        public static Rgba Figure(HushFigureMaterial material)
        {
            return material switch
            {
                HushFigureMaterial.Cloak => new Rgba(0.008f, 0.007f, 0.009f),
                HushFigureMaterial.Lining => new Rgba(0.004f, 0.0035f, 0.0045f),
                HushFigureMaterial.Void => new Rgba(0f, 0f, 0f),
                HushFigureMaterial.Skin => new Rgba(0.5f, 0.49f, 0.46f),
                HushFigureMaterial.Claw => new Rgba(0.08f, 0.07f, 0.06f),
                _ => Eyes,
            };
        }

        public static Rgba Surface(HushSurface surface)
        {
            return surface switch
            {
                HushSurface.Floor => new Rgba(0.22f, 0.15f, 0.1f),
                HushSurface.Wall => new Rgba(0.36f, 0.31f, 0.28f),
                HushSurface.Wood => new Rgba(0.3f, 0.2f, 0.13f),
                HushSurface.Door => new Rgba(0.16f, 0.1f, 0.07f),
                HushSurface.Metal => new Rgba(0.25f, 0.26f, 0.27f),
                _ => new Rgba(0.2f, 0.13f, 0.08f),
            };
        }
    }
}
