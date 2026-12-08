using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorContacts
    {
        private readonly List<SurvivorEnemyBase> query = new();
        private readonly List<SurvivorEnemyBase> entered = new();
        private readonly List<SurvivorEnemyBase> exited = new();
        private HashSet<SurvivorEnemyBase> inside = new();
        private HashSet<SurvivorEnemyBase> next = new();

        public IReadOnlyCollection<SurvivorEnemyBase> Inside => inside;

        public void Update(SurvivorEntity owner, SurvivorHitShape shape, Action<SurvivorEnemyBase>? onEntered, Action<SurvivorEnemyBase>? onExited = null)
        {
            SurvivorEnemyRegistry enemies = owner.World.Enemies;
            float scale = Math.Max(Math.Abs(owner.Scale.X), Math.Abs(owner.Scale.Y));
            enemies.QueryRadius(owner.Position, (shape.Reach * scale) + enemies.MaxBodyRadius, query);
            next.Clear();
            foreach (SurvivorEnemyBase enemy in query)
            {
                Vector2 local = (enemy.Position - owner.Position).Rotated(-owner.Rotation) / owner.Scale;
                if (shape.Overlaps(local, enemy.BodyRadius / scale))
                    next.Add(enemy);
            }

            entered.Clear();
            exited.Clear();
            foreach (SurvivorEnemyBase enemy in next)
            {
                if (!inside.Contains(enemy))
                    entered.Add(enemy);
            }

            foreach (SurvivorEnemyBase enemy in inside)
            {
                if (!next.Contains(enemy))
                    exited.Add(enemy);
            }

            (inside, next) = (next, inside);
            if (onExited != null)
            {
                foreach (SurvivorEnemyBase enemy in exited)
                    onExited(enemy);
            }

            if (onEntered != null)
            {
                foreach (SurvivorEnemyBase enemy in entered)
                    onEntered(enemy);
            }
        }

        public void Clear() => inside.Clear();
    }
}
