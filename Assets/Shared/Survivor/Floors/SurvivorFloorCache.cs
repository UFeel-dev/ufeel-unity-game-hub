using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorFloorCache
    {
        public const float ChunkSize = 512f;

        private const int Capacity = 96;
        private static readonly int ChunksPerSide = (int)MathF.Ceiling(SurvivorArena.WorldExtent * 2f / ChunkSize);

        private readonly SurvivorFloor floor;
        private readonly SurvivorFloorPainter painter = new();
        private readonly Dictionary<int, UiMeshBatch?[]> chunks = new();
        private readonly Dictionary<int, int> used = new();
        private readonly List<int> visible = new();
        private UiMeshBatch? sanctuary;
        private bool sanctuaryBaked;
        private int frame;

        public SurvivorFloorCache(SurvivorFloor floor)
        {
            this.floor = floor;
        }

        public SurvivorFloor Floor => floor;

        public int Baked => chunks.Count;

        public static SurvivorRect ChunkRect(int x, int y)
        {
            float left = -SurvivorArena.WorldExtent + (x * ChunkSize);
            float top = -SurvivorArena.WorldExtent + (y * ChunkSize);
            return new SurvivorRect(left, top, MathF.Min(ChunkSize, SurvivorArena.WorldExtent - left), MathF.Min(ChunkSize, SurvivorArena.WorldExtent - top));
        }

        public UiMeshBatch?[] Bake(int x, int y)
        {
            SurvivorRect rect = ChunkRect(x, y);
            UiMeshBatch?[] layers = new UiMeshBatch?[SurvivorFloor.LayerCount];
            for (int layer = 0; layer < layers.Length; layer++)
            {
                SurvivorFloorLayer current = (SurvivorFloorLayer)layer;
                layers[layer] = UiMeshBatch.Record(rect, canvas =>
                {
                    painter.Canvas = canvas;
                    floor.Paint(painter, rect, current);
                });
            }

            return layers;
        }

        public void Draw(IUiCanvas canvas, SurvivorRect view)
        {
            frame++;
            visible.Clear();
            Visit(view.Grow(floor.Reach), key =>
            {
                Get(key);
                visible.Add(key);
            });

            UiRect area = view;
            for (int layer = 0; layer < SurvivorFloor.LayerCount; layer++)
            {
                foreach (int key in visible)
                {
                    UiMeshBatch? batch = chunks[key][layer];
                    if (batch != null && batch.Intersects(area))
                        canvas.Mesh(batch);
                }
            }

            if (!sanctuaryBaked)
            {
                sanctuaryBaked = true;
                float size = SurvivorArenaSanctuary.Radius + floor.Reach;
                sanctuary = UiMeshBatch.Record(new UiRect(-size, -size, size * 2f, size * 2f), recorder =>
                {
                    painter.Canvas = recorder;
                    floor.PaintSanctuary(painter);
                });
            }

            if (sanctuary != null && sanctuary.Intersects(area))
                canvas.Mesh(sanctuary);

            bool prefetched = false;
            Visit(view.Grow(floor.Reach + ChunkSize), key =>
            {
                if (prefetched || chunks.ContainsKey(key))
                    return;

                Get(key);
                prefetched = true;
            });
            Evict();
        }

        private static void Visit(SurvivorRect area, Action<int> action)
        {
            int left = Math.Max(0, (int)MathF.Floor((area.Position.X + SurvivorArena.WorldExtent) / ChunkSize));
            int right = Math.Min(ChunksPerSide - 1, (int)MathF.Floor((area.End.X + SurvivorArena.WorldExtent) / ChunkSize));
            int top = Math.Max(0, (int)MathF.Floor((area.Position.Y + SurvivorArena.WorldExtent) / ChunkSize));
            int bottom = Math.Min(ChunksPerSide - 1, (int)MathF.Floor((area.End.Y + SurvivorArena.WorldExtent) / ChunkSize));
            for (int y = top; y <= bottom; y++)
            {
                for (int x = left; x <= right; x++)
                    action((y * ChunksPerSide) + x);
            }
        }

        private void Get(int key)
        {
            if (!chunks.ContainsKey(key))
                chunks[key] = Bake(key % ChunksPerSide, key / ChunksPerSide);

            used[key] = frame;
        }

        private void Evict()
        {
            while (chunks.Count > Capacity)
            {
                int oldest = -1;
                int oldestFrame = int.MaxValue;
                foreach (KeyValuePair<int, int> entry in used)
                {
                    if (entry.Value < oldestFrame)
                    {
                        oldest = entry.Key;
                        oldestFrame = entry.Value;
                    }
                }

                if (oldestFrame >= frame)
                    return;

                chunks.Remove(oldest);
                used.Remove(oldest);
            }
        }
    }
}
