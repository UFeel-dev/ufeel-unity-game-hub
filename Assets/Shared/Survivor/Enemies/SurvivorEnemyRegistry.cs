using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorEnemyRegistry : SurvivorEntity
    {
        public const float CellSize = 128f;

        private const int MaxSeparationNeighbors = 6;
        private const float SeparationSpeed = 140f;

        private const int Columns = 79;
        private const int CellCount = Columns * Columns;

        private readonly List<SurvivorEnemyBase> enemies = new();
        private readonly List<SurvivorDecoy> decoys = new();
        private readonly int[] cellHeads = new int[CellCount];
        private SurvivorEnemyBase[] gridEnemies = new SurvivorEnemyBase[256];
        private Vector2[] gridPositions = new Vector2[256];
        private float[] gridRadii = new float[256];
        private int[] gridNext = new int[256];
        private int gridCount;
        private Vector2 gridOrigin;

        public SurvivorEnemyRegistry()
        {
            Array.Fill(cellHeads, -1);
        }

        public static Predicate<SurvivorEnemyBase> IsClearHeaded { get; } = enemy => !enemy.IsConfused;

        public IReadOnlyList<SurvivorEnemyBase> Enemies => enemies;

        public int Count => enemies.Count;

        public int GridCount => gridCount;

        public float MaxBodyRadius { get; private set; }

        public override void Tick(float deltaTime)
        {
            Rebuild();
        }

        public SurvivorEnemyBase? FindNearestEnemy(Vector2 from, float maxDistance, Predicate<SurvivorEnemyBase>? accept = null)
        {
            return FindNearest(from, maxDistance, accept);
        }

        public SurvivorEnemyBase? FindNearestThreat(Vector2 from, float maxDistance)
        {
            return FindNearest(from, maxDistance, IsClearHeaded) ?? FindNearest(from, maxDistance);
        }

        public void EnemiesWithin(Vector2 center, float radius, List<SurvivorEnemyBase> results)
        {
            QueryRadius(center, radius, results);
        }

        public void Register(SurvivorEnemyBase enemy)
        {
            if (enemy.RegistryIndex >= 0)
                return;

            enemy.RegistryIndex = enemies.Count;
            enemies.Add(enemy);
        }

        public void Unregister(SurvivorEnemyBase enemy)
        {
            int index = enemy.RegistryIndex;
            if (index < 0)
                return;

            int last = enemies.Count - 1;
            SurvivorEnemyBase moved = enemies[last];
            enemies[index] = moved;
            moved.RegistryIndex = index;
            enemies.RemoveAt(last);
            enemy.RegistryIndex = -1;
        }

        public void RegisterDecoy(SurvivorDecoy decoy)
        {
            if (!decoys.Contains(decoy))
                decoys.Add(decoy);
        }

        public void UnregisterDecoy(SurvivorDecoy decoy)
        {
            decoys.Remove(decoy);
        }

        public SurvivorDecoy? FindAttractingDecoy(Vector2 position)
        {
            SurvivorDecoy? nearest = null;
            float nearestDistance = float.PositiveInfinity;
            foreach (SurvivorDecoy decoy in decoys)
            {
                if (!decoy.IsAttracting)
                    continue;

                float distance = decoy.Position.DistanceSquaredTo(position);
                if (distance <= decoy.AttractRadius * decoy.AttractRadius && distance < nearestDistance)
                {
                    nearest = decoy;
                    nearestDistance = distance;
                }
            }

            return nearest;
        }

        public SurvivorEnemyBase? FindNearest(Vector2 from, float maxDistance, Predicate<SurvivorEnemyBase>? accept = null)
        {
            if (gridCount == 0 || maxDistance <= 0f)
                return null;

            float limitSquared = float.IsFinite(maxDistance) ? maxDistance * maxDistance : float.PositiveInfinity;
            int maxRing = float.IsFinite(maxDistance) ? SurvivorMath.CeilToInt(maxDistance / CellSize) + 1 : Columns;
            (int centerX, int centerY) = CellOf(from);
            SurvivorEnemyBase? nearest = null;
            float nearestDistance = limitSquared;
            for (int ring = 0; ring <= maxRing; ring++)
            {
                VisitRing(centerX, centerY, ring, from, accept, ref nearest, ref nearestDistance);
                float reach = ring * CellSize;
                if (nearest != null && nearestDistance <= reach * reach)
                    break;
            }

            return nearest;
        }

        public void QueryRadius(Vector2 center, float radius, List<SurvivorEnemyBase> results)
        {
            results.Clear();
            if (gridCount == 0 || radius <= 0f)
                return;

            float radiusSquared = radius * radius;
            (int minX, int minY) = CellOf(center - (Vector2.One * radius));
            (int maxX, int maxY) = CellOf(center + (Vector2.One * radius));
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    for (int i = cellHeads[(y * Columns) + x]; i >= 0; i = gridNext[i])
                    {
                        SurvivorEnemyBase enemy = gridEnemies[i];
                        if (IsTargetable(enemy) && gridPositions[i].DistanceSquaredTo(center) <= radiusSquared)
                            results.Add(enemy);
                    }
                }
            }
        }

        private static bool IsTargetable(SurvivorEnemyBase enemy)
        {
            return enemy.RegistryIndex >= 0 && enemy.IsAlive;
        }

        private int CellIndex(Vector2 position)
        {
            (int x, int y) = CellOf(position);
            return (y * Columns) + x;
        }

        private (int X, int Y) CellOf(Vector2 position)
        {
            int x = (int)((position.X - gridOrigin.X) / CellSize);
            int y = (int)((position.Y - gridOrigin.Y) / CellSize);
            return (Math.Clamp(x, 0, Columns - 1), Math.Clamp(y, 0, Columns - 1));
        }

        private void Rebuild()
        {
            long start = Stopwatch.GetTimestamp();
            Array.Fill(cellHeads, -1);
            gridOrigin = (World.Player?.Position ?? Vector2.Zero) - new Vector2(Columns * CellSize / 2f);
            gridCount = enemies.Count;
            if (gridEnemies.Length < gridCount)
            {
                int capacity = Math.Max(gridCount, gridEnemies.Length * 2);
                gridEnemies = new SurvivorEnemyBase[capacity];
                gridPositions = new Vector2[capacity];
                gridRadii = new float[capacity];
                gridNext = new int[capacity];
            }

            MaxBodyRadius = 0f;
            for (int i = 0; i < gridCount; i++)
            {
                SurvivorEnemyBase enemy = enemies[i];
                MaxBodyRadius = Math.Max(MaxBodyRadius, enemy.BodyRadius);
                Vector2 position = enemy.Position;
                int cell = CellIndex(position);
                gridEnemies[i] = enemy;
                gridPositions[i] = position;
                gridRadii[i] = enemy.BodyRadius;
                gridNext[i] = cellHeads[cell];
                cellHeads[cell] = i;
            }

            for (int i = 0; i < gridCount; i++)
                gridEnemies[i].SeparationVelocity = Separation(i);

            SurvivorPerfCounters.Enemies = gridCount;
            SurvivorPerfCounters.GridRebuildMilliseconds = (Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
        }

        private Vector2 Separation(int index)
        {
            Vector2 position = gridPositions[index];
            float radius = gridRadii[index];
            (int centerX, int centerY) = CellOf(position);
            Vector2 push = Vector2.Zero;
            int neighbors = 0;
            for (int y = Math.Max(0, centerY - 1); y <= Math.Min(Columns - 1, centerY + 1); y++)
            {
                for (int x = Math.Max(0, centerX - 1); x <= Math.Min(Columns - 1, centerX + 1); x++)
                {
                    for (int i = cellHeads[(y * Columns) + x]; i >= 0; i = gridNext[i])
                    {
                        if (i == index)
                            continue;

                        Vector2 away = position - gridPositions[i];
                        float minimum = radius + gridRadii[i];
                        float distanceSquared = away.LengthSquared();
                        if (distanceSquared >= minimum * minimum)
                            continue;

                        float distance = MathF.Sqrt(distanceSquared);
                        Vector2 direction = distance > 0.01f ? away / distance : SurvivorMath.FromAngle(index * 2.399963f);
                        push += direction * (1f - (distance / minimum));
                        if (++neighbors >= MaxSeparationNeighbors)
                            return push.LimitLength(1f) * SeparationSpeed;
                    }
                }
            }

            return push.LimitLength(1f) * SeparationSpeed;
        }

        private void VisitRing(
            int centerX,
            int centerY,
            int ring,
            Vector2 from,
            Predicate<SurvivorEnemyBase>? accept,
            ref SurvivorEnemyBase? nearest,
            ref float nearestDistance)
        {
            int minX = centerX - ring;
            int maxX = centerX + ring;
            int minY = centerY - ring;
            int maxY = centerY + ring;
            for (int y = Math.Max(0, minY); y <= Math.Min(Columns - 1, maxY); y++)
            {
                bool edgeRow = y == minY || y == maxY;
                int step = edgeRow || ring == 0 ? 1 : maxX - minX;
                for (int x = minX; x <= maxX; x += step)
                {
                    if (x < 0 || x >= Columns)
                        continue;

                    for (int i = cellHeads[(y * Columns) + x]; i >= 0; i = gridNext[i])
                    {
                        SurvivorEnemyBase enemy = gridEnemies[i];
                        if (!IsTargetable(enemy))
                            continue;

                        float distance = gridPositions[i].DistanceSquaredTo(from);
                        if (distance > nearestDistance || (accept != null && !accept(enemy)))
                            continue;

                        nearest = enemy;
                        nearestDistance = distance;
                    }
                }
            }
        }
    }
}
