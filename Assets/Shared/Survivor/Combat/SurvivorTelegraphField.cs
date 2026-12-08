using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorTelegraphField : SurvivorEntity
    {
        public const float MinimumWarning = 0.5f;

        private const int Capacity = 96;
        private const int ArcSegments = 40;

        private readonly Entry[] entries = new Entry[Capacity];
        private int activeCount;

        public void Circle(Vector2 center, float radius, float warning, Rgba color, Action onComplete)
        {
            Add(center, center, radius, warning, color, onComplete, false);
        }

        public void Line(Vector2 from, Vector2 to, float width, float warning, Rgba color, Action onComplete)
        {
            Add(from, to, width, warning, color, onComplete, true);
        }

        public SurvivorTelegraphField()
        {
            Layer = 3;
        }

        public void Clear()
        {
            for (int i = 0; i < Capacity; i++)
                entries[i] = default;

            activeCount = 0;
        }

        public override void Tick(float deltaTime)
        {
            if (World.Game?.IsPlaying != true)
                return;

            activeCount = 0;
            for (int i = 0; i < Capacity; i++)
            {
                ref Entry entry = ref entries[i];
                if (!entry.Active)
                    continue;

                entry.Elapsed += deltaTime;
                if (entry.Elapsed < entry.Warning)
                {
                    activeCount++;
                    continue;
                }

                Action? complete = entry.OnComplete;
                entry = default;
                complete?.Invoke();
            }
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            for (int i = 0; i < Capacity; i++)
            {
                ref Entry entry = ref entries[i];
                if (!entry.Active)
                    continue;

                float progress = Math.Clamp(entry.Elapsed / entry.Warning, 0f, 1f);
                float pulse = 0.55f + (0.45f * MathF.Sin(entry.Elapsed * 18f));
                Rgba edge = new(entry.Color, 0.5f + (0.5f * pulse));
                Rgba fill = new(entry.Color, 0.12f + (0.25f * progress));
                if (entry.IsLine)
                {
                    canvas.Line(entry.From, entry.To, new Rgba(entry.Color, 0.15f), entry.Size);
                    canvas.Line(entry.From, entry.From.Lerp(entry.To, progress), fill, entry.Size);
                    canvas.Line(entry.From, entry.To, edge, 2f);
                    continue;
                }

                canvas.Circle(entry.From, entry.Size, new Rgba(entry.Color, 0.1f));
                canvas.Circle(entry.From, entry.Size * progress, fill);
                canvas.Arc(entry.From, entry.Size, 0f, SurvivorMath.Tau, ArcSegments, edge, 3f, true);
            }
        }

        private void Add(Vector2 from, Vector2 to, float size, float warning, Rgba color, Action onComplete, bool isLine)
        {
            int slot = -1;
            for (int i = 0; i < Capacity; i++)
            {
                if (!entries[i].Active)
                {
                    slot = i;
                    break;
                }
            }

            if (slot < 0)
            {
                onComplete();
                return;
            }

            entries[slot] = new Entry
            {
                Active = true,
                From = from,
                To = to,
                Size = size,
                Warning = Math.Max(MinimumWarning, warning),
                Color = color,
                OnComplete = onComplete,
                IsLine = isLine,
            };
            activeCount++;
            World.Sounds.PlayAt(SurvivorSound.Telegraph, from);
        }

        private struct Entry
        {
            public bool Active;
            public bool IsLine;
            public Vector2 From;
            public Vector2 To;
            public float Size;
            public float Warning;
            public float Elapsed;
            public Rgba Color;
            public Action? OnComplete;
        }
    }
}
