using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Fireflies
{
    public sealed class Pond
    {
        public const float RoundSeconds = 90f;
        public const float CatchRadius = 160f;
        public const float LanternRadius = 190f;
        public const float WaveRadius = 200f;
        public const float TouchRadius = 100f;
        public const float TouchSeconds = 0.6f;
        public const float LostSeconds = 0.6f;
        public const float SlipSeconds = 0.25f;
        public const float DimSeconds = 5f;
        public const float AwaySeconds = 1f;

        private const int FirstFireflies = 6;
        private const int LastFireflies = 10;
        private const float FirstSpeed = 60f;
        private const float LastSpeed = 130f;
        private const float FirstMothSeconds = 12f;
        private const float LastMothSeconds = 6f;
        private const float MothSpeed = 130f;
        private const float ChaseSpeed = 1500f;
        private const float ChaseSeconds = 1.2f;
        private const float RelightSeconds = 1.5f;
        private const float CarrySpeed = 18f;
        private const float SteerSpeed = 2.5f;
        private const float FlySide = 90f;
        private const float FlyTop = 150f;
        private const float FlyBottom = 0.62f;
        private const float LanternHeight = 0.8f;
        private const float Tau = MathF.PI * 2f;

        private readonly Random random;
        private readonly Dictionary<int, HandTrail> trails = new();
        private readonly List<Firefly> fireflies = new();
        private readonly List<Moth> moths = new();
        private readonly List<PondEvent> events = new();
        private readonly List<int> gone = new();
        private float mothTimer = FirstMothSeconds;
        private float awayTime;

        public Pond(Vector2 size, int seed)
        {
            Size = size;
            random = new Random(seed);
            Lanterns = new[]
            {
                new Lantern(FireflyKind.Amber, new Vector2(size.X * 0.22f, size.Y * LanternHeight)),
                new Lantern(FireflyKind.Teal, new Vector2(size.X * 0.5f, size.Y * LanternHeight)),
                new Lantern(FireflyKind.Rose, new Vector2(size.X * 0.78f, size.Y * LanternHeight)),
            };
            for (int i = 0; i < FirstFireflies; i++)
                AddFirefly((FireflyKind)(i % Lanterns.Count));
        }

        public Vector2 Size { get; private set; }

        public IReadOnlyList<Lantern> Lanterns { get; }

        public IReadOnlyList<Firefly> Fireflies => fireflies;

        public IReadOnlyList<Moth> Moths => moths;

        public IReadOnlyList<PondEvent> Events => events;

        public int Score { get; private set; }

        public float TimeLeft { get; private set; } = RoundSeconds;

        public bool IsOver => TimeLeft <= 0f;

        public bool IsWaiting => awayTime >= AwaySeconds;

        private float Progress => 1f - (TimeLeft / RoundSeconds);

        public void Tick(float deltaTime, IReadOnlyList<PlayerHand> hands)
        {
            events.Clear();
            if (IsOver)
                return;

            awayTime = hands.Count == 0 ? awayTime + deltaTime : 0f;
            ReleaseMissingHands(deltaTime, hands);
            if (IsWaiting)
                return;

            TimeLeft = Math.Max(0f, TimeLeft - deltaTime);
            foreach (PlayerHand hand in hands)
                TickHand(deltaTime, hand);

            foreach (Firefly firefly in fireflies)
                Fly(deltaTime, firefly);

            TickMoths(deltaTime);
            TickLanterns(deltaTime);
            int wanted = FirstFireflies + (int)((LastFireflies - FirstFireflies) * Progress);
            while (fireflies.Count < wanted)
                AddFirefly((FireflyKind)random.Next(Lanterns.Count));
        }

        public void Resize(Vector2 size)
        {
            Vector2 scale = size / Size;
            Size = size;
            foreach (Lantern lantern in Lanterns)
                lantern.Position *= scale;
            foreach (Firefly firefly in fireflies)
                firefly.Position *= scale;
            foreach (Moth moth in moths)
                moth.Position *= scale;
        }

        public Firefly? Carried(int handId) => fireflies.Find(firefly => firefly.HandId == handId);

        public Firefly? Nearest(Vector2 position)
        {
            Firefly? nearest = null;
            float best = CatchRadius;
            foreach (Firefly firefly in fireflies)
            {
                float distance = Vector2.Distance(firefly.Position, position);
                if (firefly.HandId != null || distance > best)
                    continue;

                nearest = firefly;
                best = distance;
            }

            return nearest;
        }

        public Lantern? LanternAt(Vector2 position)
        {
            foreach (Lantern lantern in Lanterns)
            {
                if (Vector2.Distance(lantern.Position, position) <= LanternRadius)
                    return lantern;
            }

            return null;
        }

        private static float DistanceToPath(Vector2 point, Vector2 start, Vector2 end)
        {
            Vector2 path = end - start;
            float along = Math.Clamp(Vector2.Dot(point - start, path) / path.LengthSquared(), 0f, 1f);
            return Vector2.Distance(point, start + (path * along));
        }

        private void ReleaseMissingHands(float deltaTime, IReadOnlyList<PlayerHand> hands)
        {
            foreach (HandTrail trail in trails.Values)
            {
                trail.Age(deltaTime);
                trail.IsSeen = false;
            }

            foreach (PlayerHand hand in hands)
            {
                if (trails.TryGetValue(hand.Id, out HandTrail? trail))
                    trail.IsSeen = true;
            }

            gone.Clear();
            foreach ((int id, HandTrail trail) in trails)
            {
                trail.AwayTime = trail.IsSeen ? 0f : trail.AwayTime + deltaTime;
                if (trail.AwayTime > LostSeconds)
                    gone.Add(id);
            }

            foreach (int id in gone)
            {
                trails.Remove(id);
                if (Carried(id) is { } firefly)
                    Drop(firefly, firefly.Position);
            }
        }

        private void TickHand(float deltaTime, PlayerHand hand)
        {
            if (!trails.TryGetValue(hand.Id, out HandTrail? trail))
                trails[hand.Id] = trail = new HandTrail();
            trail.Follow(hand.RawPosition);

            Firefly? carried = Carried(hand.Id);
            if (carried != null)
            {
                Carry(deltaTime, hand, trail, carried);
                return;
            }

            if (hand.IsPinching && Nearest(hand.Position) is { } caught)
            {
                caught.HandId = hand.Id;
                trail.OpenTime = 0f;
                events.Add(new PondEvent(PondEventKind.Caught, caught.Position, caught.Kind));
                return;
            }

            ChaseMoths(deltaTime, hand, trail);
        }

        private void Carry(float deltaTime, PlayerHand hand, HandTrail trail, Firefly carried)
        {
            trail.OpenTime = hand.IsPinching ? 0f : trail.OpenTime + deltaTime;
            if (!hand.IsPinching && (trail.OpenTime >= SlipSeconds || LanternAt(hand.Position)?.Kind == carried.Kind))
            {
                Drop(carried, hand.Position);
                return;
            }

            carried.Position = Vector2.Lerp(carried.Position, hand.Position, 1f - MathF.Exp(-CarrySpeed * deltaTime));
        }

        private void Drop(Firefly firefly, Vector2 position)
        {
            Lantern? lantern = LanternAt(position);
            if (lantern == null)
            {
                LetGo(firefly);
                return;
            }

            if (lantern.Kind != firefly.Kind || lantern.IsDark)
            {
                firefly.HandId = null;
                firefly.Velocity = new Vector2(0f, -LastSpeed * 3f);
                events.Add(new PondEvent(PondEventKind.Refused, lantern.Position, firefly.Kind));
                return;
            }

            fireflies.Remove(firefly);
            lantern.Fireflies++;
            Score++;
            events.Add(new PondEvent(PondEventKind.Home, lantern.Position, firefly.Kind));
        }

        private void LetGo(Firefly firefly)
        {
            firefly.HandId = null;
            events.Add(new PondEvent(PondEventKind.Released, firefly.Position, firefly.Kind));
        }

        private void ChaseMoths(float deltaTime, PlayerHand hand, HandTrail trail)
        {
            Vector2? wave = trail.Wave();
            foreach (Moth moth in moths)
            {
                if (moth.IsChased)
                    continue;

                bool touched = Vector2.Distance(moth.Position, hand.Position) <= TouchRadius;
                moth.TouchTime = touched ? moth.TouchTime + deltaTime : 0f;
                if (wave is { } start && DistanceToPath(moth.Position, start, hand.RawPosition) <= WaveRadius)
                    Chase(moth, hand.RawPosition - start);
                else if (moth.TouchTime >= TouchSeconds)
                    Chase(moth, moth.Position - hand.Position);
            }
        }

        private void Chase(Moth moth, Vector2 away)
        {
            Vector2 direction = away.Length() > 1f ? Vector2.Normalize(away) : Vector2.Zero;
            moth.IsChased = true;
            moth.IsSettled = false;
            moth.Age = 0f;
            moth.Velocity = Vector2.Normalize(direction + new Vector2(0f, -0.35f)) * ChaseSpeed;
            events.Add(new PondEvent(PondEventKind.MothChased, moth.Position));
        }

        private void Fly(float deltaTime, Firefly firefly)
        {
            firefly.Age += deltaTime;
            if (firefly.HandId != null)
                return;

            float speed = FirstSpeed + ((LastSpeed - FirstSpeed) * Progress);
            float turn = firefly.Phase + (firefly.Age * 0.7f);
            Vector2 wish = new(MathF.Cos(turn) + (0.6f * MathF.Sin((turn * 1.7f) + firefly.Phase)), 0.7f * MathF.Sin(turn * 1.3f));
            Vector2 position = firefly.Position;
            float bottom = Size.Y * FlyBottom;
            wish.X += Outside(position.X, FlySide, Size.X - FlySide);
            wish.Y += Outside(position.Y, FlyTop, bottom);
            firefly.Velocity = Vector2.Lerp(firefly.Velocity, wish * speed, 1f - MathF.Exp(-SteerSpeed * deltaTime));
            firefly.Position = position + (firefly.Velocity * deltaTime);
        }

        private static float Outside(float value, float min, float max)
        {
            if (value < min)
                return MathF.Min((min - value) / 60f, 3f);
            return value > max ? -MathF.Min((value - max) / 60f, 3f) : 0f;
        }

        private void TickMoths(float deltaTime)
        {
            mothTimer -= deltaTime;
            if (mothTimer <= 0f)
            {
                mothTimer = FirstMothSeconds + ((LastMothSeconds - FirstMothSeconds) * Progress);
                AddMoth();
            }

            for (int i = moths.Count - 1; i >= 0; i--)
            {
                Moth moth = moths[i];
                moth.Age += deltaTime;
                if (moth.IsChased)
                {
                    moth.Position += moth.Velocity * deltaTime;
                    if (moth.Age > ChaseSeconds)
                        moths.RemoveAt(i);
                    continue;
                }

                if (moth.IsSettled)
                    continue;

                Vector2 offset = moth.Target.Position + new Vector2(0f, -70f) - moth.Position;
                float distance = offset.Length();
                float step = MothSpeed * deltaTime;
                if (distance <= step)
                {
                    moth.Position += offset;
                    moth.IsSettled = true;
                    events.Add(new PondEvent(PondEventKind.MothSettled, moth.Position));
                    continue;
                }

                moth.Position += offset / distance * step;
            }
        }

        private void TickLanterns(float deltaTime)
        {
            foreach (Lantern lantern in Lanterns)
            {
                int settled = moths.FindAll(moth => moth.IsSettled && moth.Target == lantern).Count;
                bool wasDark = lantern.IsDark;
                float change = settled > 0 ? -settled / DimSeconds : 1f / RelightSeconds;
                lantern.Light = Math.Clamp(lantern.Light + (change * deltaTime), 0f, 1f);
                if (lantern.IsDark && !wasDark)
                    events.Add(new PondEvent(PondEventKind.LanternDark, lantern.Position));
            }
        }

        private void AddFirefly(FireflyKind kind)
        {
            Vector2 position = new(Between(FlySide, Size.X - FlySide), Between(FlyTop, Size.Y * FlyBottom));
            fireflies.Add(new Firefly(kind, position, Between(0f, Tau)));
        }

        private void AddMoth()
        {
            Lantern target = Lanterns[random.Next(Lanterns.Count)];
            bool left = target.Position.X < Size.X / 2f || (target.Kind == FireflyKind.Teal && random.Next(2) == 0);
            moths.Add(new Moth(target, new Vector2(left ? -60f : Size.X + 60f, Between(FlyTop, Size.Y * 0.4f))));
        }

        private float Between(float min, float max) => min + ((max - min) * (float)random.NextDouble());
    }
}
