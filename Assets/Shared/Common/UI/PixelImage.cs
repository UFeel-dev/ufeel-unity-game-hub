using System;
using System.Collections.Generic;

namespace GameHub.Common
{
    /// <summary>Pixels painted by code, row by row from the bottom left.</summary>
    public sealed class PixelImage
    {
        public PixelImage(int width, int height, Func<int, int, Rgba> shade)
        {
            Width = width;
            Height = height;
            Rgba[] pixels = new Rgba[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                    pixels[(y * width) + x] = shade(x, y);
            }

            Pixels = pixels;
        }

        public int Width { get; }

        public int Height { get; }

        public IReadOnlyList<Rgba> Pixels { get; }

        public Rgba this[int x, int y] => Pixels[(y * Width) + x];
    }
}
