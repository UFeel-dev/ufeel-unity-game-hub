using System;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorFloatingText : SurvivorEntity
    {
        private const int DamageCapacity = 128;
        private const int ShoutCapacity = 8;
        private const int CachedNumbers = 1000;
        private const int DamageFontSize = 18;
        private const int BigDamageFontSize = 26;
        private const int CriticalFontSize = 34;
        private const int ShoutFontSize = 30;
        private const int HealthFontSize = 30;
        private const int OutlineSize = 5;
        private const int BigHit = 5;
        private const float PopDuration = 0.12f;
        private const float MergeWindow = 0.25f;
        private const float MaxMergeAge = 0.8f;
        private const float DamageLifetime = 0.6f;
        private const float DamageRise = 70f;
        private const float ShoutLifetime = 0.9f;
        private const float HealthRise = 36f;
        private const float ShoutRise = 40f;
        private const float ShoutStackWindow = 0.4f;
        private const float ShoutStackSpacing = 34f;
        private const float ShoutStackRadius = 220f;

        private static readonly Rgba DamageColor = new(1f, 1f, 1f);
        private static readonly Rgba BigDamageColor = new(1f, 0.82f, 0.25f);
        private static readonly Rgba CriticalColor = new(1f, 0.45f, 0.15f);
        private static readonly Rgba OutlineColor = new(0f, 0f, 0f, 0.85f);
        private static readonly Rgba HealColor = new(0.5f, 1f, 0.6f);
        private static readonly Rgba LossColor = new(1f, 0.4f, 0.4f);
        private static readonly Vector2 HealthOffset = new(56f, -14f);
        private static readonly Vector2 DamageOffset = new(0f, -24f);
        private static readonly Vector2 ShoutOffset = new(0f, -56f);
        private static readonly string[] Numbers = CreateNumbers();

        private readonly Entry[] damage = new Entry[DamageCapacity];
        private readonly Entry[] shouts = new Entry[ShoutCapacity];
        private int activeCount;

        public SurvivorFloatingText()
        {
            Layer = 20;
        }

        public int Count => activeCount;

        public void Damage(object source, Vector2 position, int amount, bool critical)
        {
            AddDamage(source, position, amount, critical);
        }

        public void Shout(Vector2 position, string label, Rgba tint)
        {
            AddShout(position + ShoutOffset, label, tint);
        }

        public void Health(Vector2 position, int change)
        {
            ref Entry slot = ref damage[OldestSlot(damage, keepCritical: true)];
            slot = new Entry
            {
                Active = true,
                Critical = true,
                Position = position + HealthOffset,
                Lifetime = ShoutLifetime,
                Rise = HealthRise,
                FontSize = HealthFontSize,
                Color = change > 0 ? HealColor : LossColor,
                PopScale = 1.6f,
                Text = (change > 0 ? "+" : "-") + NumberText(Math.Abs(change), false),
            };
        }

        public void Clear()
        {
            for (int i = 0; i < DamageCapacity; i++)
                damage[i].Active = false;

            for (int i = 0; i < ShoutCapacity; i++)
                shouts[i].Active = false;

            activeCount = 0;
        }

        public override void Tick(float deltaTime)
        {
            activeCount = Advance(damage, deltaTime) + Advance(shouts, deltaTime);
            SurvivorPerfCounters.FloatingTexts = activeCount;
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            DrawEntries(canvas, damage);
            DrawEntries(canvas, shouts);
        }

        private static string[] CreateNumbers()
        {
            string[] numbers = new string[CachedNumbers * 2];
            for (int i = 0; i < CachedNumbers; i++)
            {
                numbers[i] = i.ToString(CultureInfo.InvariantCulture);
                numbers[CachedNumbers + i] = numbers[i] + "!";
            }

            return numbers;
        }

        private static string NumberText(int amount, bool critical)
        {
            if (amount >= 0 && amount < CachedNumbers)
                return Numbers[(critical ? CachedNumbers : 0) + amount];

            return amount.ToString(CultureInfo.InvariantCulture) + (critical ? "!" : string.Empty);
        }

        private static int Advance(Entry[] entries, float deltaTime)
        {
            int active = 0;
            for (int i = 0; i < entries.Length; i++)
            {
                ref Entry entry = ref entries[i];
                if (!entry.Active)
                    continue;

                entry.Elapsed += deltaTime;
                entry.Age += deltaTime;
                entry.Position += SurvivorMath.Up * entry.Rise * deltaTime;
                if (entry.Elapsed >= entry.Lifetime)
                {
                    entry.Active = false;
                    continue;
                }

                active++;
            }

            return active;
        }

        private static int OldestSlot(Entry[] entries, bool keepCritical)
        {
            int oldest = 0;
            float oldestElapsed = -1f;
            for (int i = 0; i < entries.Length; i++)
            {
                if (!entries[i].Active)
                    return i;

                if (keepCritical && entries[i].Critical)
                    continue;

                if (entries[i].Elapsed > oldestElapsed)
                {
                    oldest = i;
                    oldestElapsed = entries[i].Elapsed;
                }
            }

            return oldest;
        }

        private void AddDamage(object source, Vector2 globalPosition, int amount, bool critical)
        {
            if (!critical)
            {
                for (int i = 0; i < DamageCapacity; i++)
                {
                    ref Entry entry = ref damage[i];
                    if (!entry.Active || !ReferenceEquals(entry.Source, source) || entry.Critical ||
                        entry.Elapsed > MergeWindow || entry.Age > MaxMergeAge)
                    {
                        continue;
                    }

                    entry.Amount += amount;
                    entry.Elapsed = 0f;
                    entry.Position = new Vector2(entry.Position.X, globalPosition.Y + DamageOffset.Y);
                    StyleDamage(ref entry);
                    return;
                }
            }

            ref Entry slot = ref damage[OldestSlot(damage, keepCritical: true)];
            slot = new Entry
            {
                Active = true,
                Source = source,
                Amount = amount,
                Critical = critical,
                Position = globalPosition + DamageOffset + new Vector2(World.Random.Range(-10f, 10f), 0f),
                Lifetime = DamageLifetime,
                Rise = DamageRise,
            };
            StyleDamage(ref slot);
        }

        private static void StyleDamage(ref Entry entry)
        {
            entry.FontSize = DamageFontSize;
            entry.Color = DamageColor;
            entry.PopScale = 1f;
            if (entry.Critical)
            {
                entry.FontSize = CriticalFontSize;
                entry.Color = CriticalColor;
                entry.PopScale = 1.6f;
            }
            else if (entry.Amount >= BigHit)
            {
                entry.FontSize = BigDamageFontSize;
                entry.Color = BigDamageColor;
                entry.PopScale = 1.3f;
            }

            entry.Text = NumberText(entry.Amount, entry.Critical);
        }

        private void AddShout(Vector2 position, string label, Rgba tint)
        {
            int stacked = 0;
            for (int i = 0; i < ShoutCapacity; i++)
            {
                if (shouts[i].Active && shouts[i].Elapsed < ShoutStackWindow &&
                    shouts[i].Position.DistanceSquaredTo(position) < ShoutStackRadius * ShoutStackRadius)
                {
                    stacked++;
                }
            }

            ref Entry slot = ref shouts[OldestSlot(shouts, keepCritical: false)];
            slot = new Entry
            {
                Active = true,
                Position = position + new Vector2(0f, -ShoutStackSpacing * stacked),
                Lifetime = ShoutLifetime,
                Rise = ShoutRise,
                FontSize = ShoutFontSize,
                Color = tint,
                PopScale = 1.8f,
                Text = label,
            };
        }

        private static void DrawEntries(ISurvivorCanvas canvas, Entry[] entries)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                ref Entry entry = ref entries[i];
                if (!entry.Active)
                    continue;

                float pop = Math.Clamp(entry.Elapsed / PopDuration, 0f, 1f);
                float scale = SurvivorMath.Lerp(entry.PopScale, 1f, pop);
                float alpha = Math.Clamp((entry.Lifetime - entry.Elapsed) / (entry.Lifetime * 0.4f), 0f, 1f);
                canvas.PushTransform(entry.Position, 0f, new Vector2(scale, scale));
                Vector2 origin = new(-canvas.MeasureText(entry.Text, entry.FontSize).X / 2f, 0f);
                canvas.Text(origin, entry.Text, entry.FontSize, new Rgba(entry.Color, alpha), OutlineSize, new Rgba(OutlineColor, OutlineColor.A * alpha));
                canvas.PopTransform();
            }
        }

        private struct Entry
        {
            public bool Active;
            public bool Critical;
            public object? Source;
            public int Amount;
            public string Text;
            public int FontSize;
            public Rgba Color;
            public Vector2 Position;
            public float Elapsed;
            public float Age;
            public float Lifetime;
            public float Rise;
            public float PopScale;
        }
    }
}
