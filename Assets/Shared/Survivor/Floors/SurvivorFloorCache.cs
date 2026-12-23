using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorFloorCache
    {
        public const float ChunkSize = 512f;

        private const int Capacity = 96;

        private readonly SurvivorFloorPainter painter = new();
        private readonly Dictionary<(int X, int Y), UiMeshBatch?[]> chunks = new();
        private readonly Dictionary<(int X, int Y), int> used = new();
        private readonly List<(int X, int Y)> visible = new();
        private UiMeshBatch? sanctuary;
        private bool sanctuaryBaked;
        private int frame;

        public SurvivorFloorCache(SurvivorFloor floor)
        {
            Floor = floor;
        }

        public SurvivorFloor Floor { get; }

        public int Baked => chunks.Count;

        public static SurvivorRect ChunkRect(int x, int y) => new(x * ChunkSize, y * ChunkSize, ChunkSize, ChunkSize);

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
                    Floor.Paint(painter, rect, current);
                });
            }

            return layers;
        }

        public void Draw(IUiCanvas canvas, SurvivorRect view)
        {
            frame++;
            visible.Clear();
            Visit(view.Grow(Floor.Reach), key =>
            {
                Get(key);
                visible.Add(key);
            });

            UiRect area = view;
            for (int layer = 0; layer < SurvivorFloor.LayerCount; layer++)
            {
                foreach ((int X, int Y) key in visible)
                {
                    UiMeshBatch? batch = chunks[key][layer];
                    if (batch != null && batch.Intersects(area))
                        canvas.Mesh(batch);
                }
            }

            if (!sanctuaryBaked)
            {
                sanctuaryBaked = true;
                float size = SurvivorArenaSanctuary.Radius + Floor.Reach;
                sanctuary = UiMeshBatch.Record(new UiRect(-size, -size, size * 2f, size * 2f), recorder =>
                {
                    painter.Canvas = recorder;
                    Floor.PaintSanctuary(painter);
                });
            }

            if (sanctuary != null && sanctuary.Intersects(area))
                canvas.Mesh(sanctuary);

            bool prefetched = false;
            Visit(view.Grow(Floor.Reach + ChunkSize), key =>
            {
                if (prefetched || chunks.ContainsKey(key))
                    return;

                Get(key);
                prefetched = true;
            });
            Evict();
        }

        private static void Visit(SurvivorRect area, Action<(int X, int Y)> action)
        {
            int left = SurvivorMath.FloorToInt(area.Position.X / ChunkSize);
            int right = SurvivorMath.FloorToInt(area.End.X / ChunkSize);
            int top = SurvivorMath.FloorToInt(area.Position.Y / ChunkSize);
            int bottom = SurvivorMath.FloorToInt(area.End.Y / ChunkSize);
            for (int y = top; y <= bottom; y++)
            {
                for (int x = left; x <= right; x++)
                    action((x, y));
            }
        }

        private void Get((int X, int Y) key)
        {
            if (!chunks.ContainsKey(key))
                chunks[key] = Bake(key.X, key.Y);

            used[key] = frame;
        }

        private void Evict()
        {
            while (chunks.Count > Capacity)
            {
                (int X, int Y) oldest = default;
                int oldestFrame = int.MaxValue;
                foreach (KeyValuePair<(int X, int Y), int> entry in used)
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
