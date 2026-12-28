using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorOrbField : SurvivorEntity
    {
        private const int Capacity = 300;
        private const float MergeDistance = 48f;
        private const float StrayDistance = 1200f;
        private const float PickupRadius = 96f;
        private const float AttractionSpeed = 520f;
        private const float CollectionDistance = 20f;
        private const float SpinSpeed = 1.8f;

        private static readonly Vector2[] OuterGem = { new(0f, -9f), new(7f, 0f), new(0f, 9f), new(-7f, 0f) };
        private static readonly Vector2[] InnerGem = { new(0f, -5f), new(3f, 0f), new(0f, 5f), new(-3f, 0f) };
        private static readonly (int Minimum, Rgba Color)[] Tiers =
        {
            (100, new Rgba(1f, 0.45f, 0.9f)),
            (20, new Rgba(1f, 0.82f, 0.3f)),
            (5, new Rgba(0.45f, 1f, 0.55f)),
            (1, new Rgba(0.43f, 0.96f, 1f)),
        };

        private readonly List<Orb> orbs = new(Capacity);

        public int Count => orbs.Count;

        public SurvivorOrbField()
        {
            Layer = 4;
        }

        public bool TryFindNearest(Vector2 from, float radius, out Vector2 position)
        {
            position = Vector2.Zero;
            float best = radius * radius;
            bool found = false;
            foreach (Orb orb in orbs)
            {
                float distance = orb.Position.DistanceSquaredTo(from);
                if (orb.Attracted || distance > best)
                    continue;

                best = distance;
                position = orb.Position;
                found = true;
            }

            return found;
        }

        public int TakeNear(Vector2 center, float radius)
        {
            int taken = 0;
            for (int i = orbs.Count - 1; i >= 0; i--)
            {
                if (orbs[i].Attracted || orbs[i].Position.DistanceSquaredTo(center) > radius * radius)
                    continue;

                taken += orbs[i].Amount;
                orbs[i] = orbs[^1];
                orbs.RemoveAt(orbs.Count - 1);
            }

            return taken;
        }

        public void Spawn(Vector2 position, int amount)
        {
            if (amount <= 0)
                return;

            int nearest = -1;
            float nearestDistance = float.PositiveInfinity;
            for (int i = 0; i < orbs.Count; i++)
            {
                float distance = orbs[i].Position.DistanceSquaredTo(position);
                if (distance < nearestDistance)
                {
                    nearest = i;
                    nearestDistance = distance;
                }
            }

            if (orbs.Count >= Capacity && nearestDistance > MergeDistance * MergeDistance && FarthestStray() is int stray)
            {
                Orb moved = orbs[stray];
                moved.Position = position;
                moved.Amount += amount;
                orbs[stray] = moved;
            }
            else if (nearest >= 0 && (nearestDistance <= MergeDistance * MergeDistance || orbs.Count >= Capacity))
            {
                Orb merged = orbs[nearest];
                merged.Amount += amount;
                orbs[nearest] = merged;
            }
            else
            {
                orbs.Add(new Orb { Position = position, Amount = amount, Rotation = World.Random.Angle() });
            }
        }

        private int? FarthestStray()
        {
            int? farthest = null;
            float best = StrayDistance * StrayDistance;
            for (int i = 0; i < orbs.Count; i++)
            {
                float distance = orbs[i].Position.DistanceSquaredTo(World.Player.Position);
                if (orbs[i].Attracted || distance <= best)
                    continue;

                best = distance;
                farthest = i;
            }

            return farthest;
        }

        public void AttractAll()
        {
            for (int i = 0; i < orbs.Count; i++)
            {
                Orb orb = orbs[i];
                orb.Attracted = true;
                orbs[i] = orb;
            }
        }

        public void Clear()
        {
            orbs.Clear();
        }

        public override void Tick(float deltaTime)
        {
            SurvivorPerfCounters.Orbs = orbs.Count;
            if (orbs.Count > 0 && World.Game != null)
                MoveOrbs(deltaTime);
        }

        public override void Draw(IUiCanvas canvas)
        {
            foreach (Orb orb in orbs)
            {
                float scale = Math.Min(2.5f, 1f + (MathF.Log(orb.Amount) * 0.35f));
                Rgba color = TierColor(orb.Amount);
                canvas.PushTransform(orb.Position, orb.Rotation, new Vector2(scale, scale));
                canvas.Circle(Vector2.Zero, 12f, new Rgba(color, 0.2f));
                canvas.Polygon(OuterGem, color);
                canvas.Polygon(InnerGem, Rgba.White);
                canvas.PopTransform();
            }
        }

        private static Rgba TierColor(int amount)
        {
            foreach ((int minimum, Rgba color) in Tiers)
            {
                if (amount >= minimum)
                    return color;
            }

            return Tiers[^1].Color;
        }

        private void MoveOrbs(float deltaTime)
        {
            SurvivorGameManager manager = World.Game;
            Vector2 target = World.Player.Position;
            float pickupRadius = PickupRadius * manager.Stats.PickupRangeMultiplier;
            float pickupSquared = pickupRadius * pickupRadius;
            float pullSpeed = AttractionSpeed * manager.Stats.OrbPullMultiplier;
            int collected = 0;
            for (int i = orbs.Count - 1; i >= 0; i--)
            {
                Orb orb = orbs[i];
                Vector2 toPlayer = target - orb.Position;
                float distanceSquared = toPlayer.LengthSquared();
                if (!orb.Attracted && distanceSquared > pickupSquared)
                    continue;

                float distance = MathF.Sqrt(distanceSquared);
                if (distance <= CollectionDistance)
                {
                    collected += orb.Amount;
                    orbs[i] = orbs[^1];
                    orbs.RemoveAt(orbs.Count - 1);
                    World.Sounds.Pickup();
                    continue;
                }

                float speed = pullSpeed * (orb.Attracted ? 2f : 1f);
                orb.Position += toPlayer * (Math.Min(speed * deltaTime, distance) / distance);
                orb.Rotation += deltaTime * SpinSpeed;
                orbs[i] = orb;
            }

            if (collected > 0)
                manager.CollectExperience(collected);
        }

        private struct Orb
        {
            public Vector2 Position;
            public int Amount;
            public float Rotation;
            public bool Attracted;
        }
    }
}
