using System;
using GameHub.Common;

namespace GameHub.Maze
{
    public static class MazeSurfaces
    {
        private const int FloorSize = 512;
        private const int FloorTile = FloorSize / 4;
        private const int Grout = 4;
        private const int Bevel = 3;
        private const int WallWidth = 256;
        private const int WallHeight = 512;
        private const int CeilingSize = 256;
        private const int CeilingPanel = CeilingSize / 2;
        private const int CeilingLine = 3;
        private const int Seed = 1337;
        private const int NoiseCell = 8;

        private static readonly Rgba Slate = new(0.36f, 0.38f, 0.4f);
        private static readonly Rgba GroutColor = new(0.14f, 0.15f, 0.16f);
        private static readonly Rgba Plaster = new(0.74f, 0.72f, 0.68f);
        private static readonly Rgba Skirting = new(0.2f, 0.22f, 0.24f);
        private static readonly Rgba Rail = new(0.5f, 0.5f, 0.5f);
        private static readonly Rgba Panel = new(0.58f, 0.6f, 0.62f);
        private static readonly Rgba PanelLine = new(0.32f, 0.34f, 0.36f);

        public static PixelImage Floor() => new(FloorSize, FloorSize, (x, y) =>
        {
            int tileX = x % FloorTile;
            int tileY = y % FloorTile;
            if (tileX < Grout || tileY < Grout)
                return GroutColor;

            float shade = 1f + ((Hash(x / FloorTile, y / FloorTile) - 0.5f) * 0.14f);
            shade *= Grain(x, y, FloorSize, FloorSize, 0.12f, 0.05f);
            if (tileX < Grout + Bevel || tileY >= FloorTile - Bevel)
                shade *= 1.12f;
            else if (tileX >= FloorTile - Bevel || tileY < Grout + Bevel)
                shade *= 0.85f;
            return Shade(Slate, shade);
        });

        public static PixelImage Wall() => new(WallWidth, WallHeight, (x, y) =>
        {
            float height = (float)y / WallHeight;
            float grain = Grain(x, y, WallWidth, WallHeight, 0.08f, 0.03f);
            if (height < 0.07f)
                return Shade(Skirting, height > 0.062f ? 1.6f : grain);
            if (height is > 0.34f and < 0.36f)
                return Shade(Rail, height > 0.352f ? 1.25f : 0.9f);
            if (height > 0.94f)
                return Shade(Plaster, 0.82f * grain);
            return Shade(Plaster, x < 2 ? 0.9f * grain : grain);
        });

        public static PixelImage Ceiling() => new(CeilingSize, CeilingSize, (x, y) =>
        {
            bool line = x % CeilingPanel < CeilingLine || y % CeilingPanel < CeilingLine;
            return line ? PanelLine : Shade(Panel, 1f + ((Hash(x, y) - 0.5f) * 0.04f));
        });

        private static Rgba Shade(Rgba color, float shade) => new(MathF.Min(1f, color.R * shade), MathF.Min(1f, color.G * shade), MathF.Min(1f, color.B * shade));

        private static float Grain(int x, int y, int width, int height, float soft, float fine)
        {
            return 1f + ((Noise(x, y, width, height) - 0.5f) * soft) + ((Hash(x, y) - 0.5f) * fine);
        }

        private static float Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)((x * 374761393) + (y * 668265263) + Seed);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / (float)0x1000000;
            }
        }

        private static float Noise(int x, int y, int width, int height)
        {
            int columns = width / NoiseCell;
            int rows = height / NoiseCell;
            int column = x / NoiseCell;
            int row = y / NoiseCell;
            float u = Smooth((x % NoiseCell) / (float)NoiseCell);
            float v = Smooth((y % NoiseCell) / (float)NoiseCell);
            float bottom = Lerp(Hash(column, row), Hash((column + 1) % columns, row), u);
            float top = Lerp(Hash(column, (row + 1) % rows), Hash((column + 1) % columns, (row + 1) % rows), u);
            return Lerp(bottom, top, v);
        }

        private static float Smooth(float t) => t * t * (3f - (2f * t));

        private static float Lerp(float from, float to, float weight) => from + ((to - from) * weight);
    }
}
