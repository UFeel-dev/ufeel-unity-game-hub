using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorBurst : SurvivorEntity
    {
        private const int Capacity = 64;
        private const int ShardCount = 8;
        private const int ArcSegments = 32;

        private readonly Entry[] entries = new Entry[Capacity];
        private int activeCount;

        public SurvivorBurst()
        {
            Layer = 10;
        }

        public static void Spawn(SurvivorWorld world, Vector2 position, float radius, Rgba color, float lifetime = 0.35f)
        {
            world.Bursts.Add(position, radius, color, lifetime);
        }

        public void Clear()
        {
            for (int i = 0; i < Capacity; i++)
                entries[i].Active = false;

            activeCount = 0;
        }

        public override void Tick(float deltaTime)
        {
            activeCount = 0;
            for (int i = 0; i < Capacity; i++)
            {
                ref Entry entry = ref entries[i];
                if (!entry.Active)
                    continue;

                entry.Elapsed += deltaTime;
                if (entry.Elapsed >= entry.Lifetime)
                    entry.Active = false;
                else
                    activeCount++;
            }

            SurvivorPerfCounters.Effects = activeCount;
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            for (int i = 0; i < Capacity; i++)
            {
                ref Entry entry = ref entries[i];
                if (entry.Active)
                    DrawBurst(canvas, ref entry);
            }
        }

        public void Add(Vector2 position, float radius, Rgba color, float lifetime)
        {
            int slot = 0;
            float oldest = -1f;
            for (int i = 0; i < Capacity; i++)
            {
                if (!entries[i].Active)
                {
                    slot = i;
                    break;
                }

                float progress = entries[i].Elapsed / entries[i].Lifetime;
                if (progress > oldest)
                {
                    slot = i;
                    oldest = progress;
                }
            }

            entries[slot] = new Entry
            {
                Active = true,
                Position = position,
                Radius = radius,
                Color = color,
                Lifetime = lifetime,
                ShardOffset = World.Random.Angle(),
            };
        }

        private static void DrawBurst(ISurvivorCanvas canvas, ref Entry entry)
        {
            float progress = entry.Elapsed / entry.Lifetime;
            float easeOut = 1f - ((1f - progress) * (1f - progress));
            Rgba faded = new(entry.Color, 1f - progress);
            float radius = entry.Radius;
            float width = Math.Max(2f, radius * 0.07f);
            Vector2 center = entry.Position;
            canvas.Circle(center, radius * 0.4f * (1f - progress), faded);
            canvas.Arc(center, radius * easeOut, 0f, SurvivorMath.Tau, ArcSegments, faded, width);
            for (int i = 0; i < ShardCount; i++)
            {
                float angle = entry.ShardOffset + (i * SurvivorMath.Tau / ShardCount) + (MathF.Sin(entry.ShardOffset * (i + 1)) * 0.3f);
                Vector2 direction = SurvivorMath.FromAngle(angle);
                canvas.Line(center + (direction * radius * 0.65f * easeOut), center + (direction * radius * 1.3f * easeOut), faded, width);
            }
        }

        private struct Entry
        {
            public bool Active;
            public Vector2 Position;
            public float Radius;
            public Rgba Color;
            public float Lifetime;
            public float Elapsed;
            public float ShardOffset;
        }
    }
}
