using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorHazardField : SurvivorEntity
    {
        private const int Capacity = 32;
        private const float FadeSeconds = 0.3f;
        private const int Segments = 48;
        private const float RingWidth = 6f;

        private readonly Entry[] entries = new Entry[Capacity];
        private int activeCount;

        public void Pool(Vector2 center, float radius, float duration, float tickInterval, int damage, Rgba color)
        {
            Add(new Entry
            {
                Active = true,
                Center = center,
                StartRadius = radius,
                EndRadius = radius,
                Duration = duration,
                TickInterval = tickInterval,
                Damage = damage,
                Color = color,
            });
        }

        public void Ring(Vector2 center, float startRadius, float endRadius, float duration, float tickInterval, int damage, Rgba color)
        {
            Add(new Entry
            {
                Active = true,
                IsRing = true,
                Center = center,
                StartRadius = startRadius,
                EndRadius = endRadius,
                Duration = duration,
                TickInterval = tickInterval,
                Damage = damage,
                Color = color,
            });
        }

        public SurvivorHazardField()
        {
            Layer = 2;
        }

        public void Clear()
        {
            for (int i = 0; i < Capacity; i++)
                entries[i] = default;

            activeCount = 0;
        }

        public override void Tick(float deltaTime)
        {
            SurvivorGameManager manager = World.Game;
            if (manager?.IsPlaying != true)
                return;

            Vector2 target = World.Player.Position;
            activeCount = 0;
            for (int i = 0; i < Capacity; i++)
            {
                ref Entry entry = ref entries[i];
                if (!entry.Active)
                    continue;

                entry.Elapsed += deltaTime;
                if (entry.Elapsed >= entry.Duration)
                {
                    entry.Active = false;
                    continue;
                }

                activeCount++;
                entry.TickTimer -= deltaTime;
                if (entry.TickTimer > 0f)
                    continue;

                float radius = Radius(entry);
                bool inside = target.DistanceSquaredTo(entry.Center) <= radius * radius;
                if (inside != entry.IsRing)
                {
                    entry.TickTimer = entry.TickInterval;
                    manager.DamagePlayer(entry.Damage, entry.IsRing ? entry.Center : target);
                }
            }
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            for (int i = 0; i < Capacity; i++)
            {
                ref Entry entry = ref entries[i];
                if (!entry.Active)
                    continue;

                float fade = Math.Clamp(Math.Min(entry.Elapsed, entry.Duration - entry.Elapsed) / FadeSeconds, 0f, 1f);
                float radius = Radius(entry);
                float pulse = 0.8f + (0.2f * MathF.Sin(entry.Elapsed * 6f));
                if (entry.IsRing)
                {
                    canvas.Arc(entry.Center, radius, 0f, SurvivorMath.Tau, Segments * 2, new Rgba(entry.Color, 0.9f * fade), RingWidth, true);
                    canvas.Arc(entry.Center, radius + (RingWidth * 3f), 0f, SurvivorMath.Tau, Segments * 2, new Rgba(entry.Color, 0.25f * fade), RingWidth * 4f, true);
                    continue;
                }

                canvas.Circle(entry.Center, radius, new Rgba(entry.Color, 0.35f * fade * pulse));
                canvas.Arc(entry.Center, radius, 0f, SurvivorMath.Tau, Segments, new Rgba(entry.Color, 0.8f * fade), 3f, true);
            }
        }

        private static float Radius(Entry entry)
        {
            return SurvivorMath.Lerp(entry.StartRadius, entry.EndRadius, Math.Clamp(entry.Elapsed / entry.Duration, 0f, 1f));
        }

        private void Add(Entry entry)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (entries[i].Active)
                    continue;

                entries[i] = entry;
                activeCount++;
                return;
            }
        }

        private struct Entry
        {
            public bool Active;
            public bool IsRing;
            public Vector2 Center;
            public float StartRadius;
            public float EndRadius;
            public float Duration;
            public float Elapsed;
            public float TickInterval;
            public float TickTimer;
            public int Damage;
            public Rgba Color;
        }
    }
}
