using System.Linq;
using UnityEngine;

namespace GameHub.Common
{
    public static class PixelTextures
    {
        public static Texture2D Create(string name, PixelImage image, TextureWrapMode wrap, int anisotropy = 1)
        {
            Texture2D texture = new(image.Width, image.Height, TextureFormat.RGBA32, true)
            {
                name = name,
                wrapMode = wrap,
                filterMode = FilterMode.Trilinear,
                anisoLevel = anisotropy,
            };
            texture.SetPixels32(image.Pixels.Select(pixel => (Color32)pixel.ToColor()).ToArray());
            texture.Apply(true, true);
            return texture;
        }
    }
}
