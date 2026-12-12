using GameHub.Common;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorArena : SurvivorEntity
    {
        public const float WorldExtent = 5000f;

        private const int ChunksPerSide = 10;
        private const int DecorationCount = 2200;
        private const int DecorationSeed = 20261204;

        private readonly List<SurvivorArenaChunk> chunks = new();

        public SurvivorArena()
        {
            Layer = -10;
            const float size = WorldExtent * 2f / ChunksPerSide;
            const int decorationsPerChunk = DecorationCount / (ChunksPerSide * ChunksPerSide);
            for (int y = 0; y < ChunksPerSide; y++)
            {
                for (int x = 0; x < ChunksPerSide; x++)
                {
                    SurvivorRect area = new(-WorldExtent + (x * size), -WorldExtent + (y * size), size, size);
                    chunks.Add(new SurvivorArenaChunk(area, DecorationSeed + (y * ChunksPerSide) + x, decorationsPerChunk, SurvivorArenaSanctuary.Radius));
                }
            }
        }

        public SurvivorArenaTheme Theme { get; set; } = new();

        public static Vector2 ClampInside(Vector2 point, float margin)
        {
            Vector2 bounds = Vector2.One * (WorldExtent - margin);
            return point.Clamp(-bounds, bounds);
        }

        public override void Draw(IUiCanvas canvas)
        {
            SurvivorRect bounds = new(-WorldExtent, -WorldExtent, WorldExtent * 2f, WorldExtent * 2f);
            canvas.Rect(bounds, Theme.Floor);
            canvas.Rect(bounds, Theme.Border, false, 4f);
            SurvivorRect view = canvas.View.Grow(32f);
            foreach (SurvivorArenaChunk chunk in chunks)
            {
                if (chunk.Bounds.Intersects(view))
                    chunk.Draw(canvas, Theme);
            }

            SurvivorArenaSanctuary.Draw(canvas, Theme);
        }
    }
}
