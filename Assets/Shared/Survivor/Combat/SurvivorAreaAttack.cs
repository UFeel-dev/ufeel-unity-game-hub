using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorAreaAttack
    {
        private static readonly List<SurvivorEnemyBase> Hits = new();

        public static void Strike(SurvivorGameManager manager, Vector2 center, float radius, int damage, Rgba color, bool hurtsEnemies)
        {
            SurvivorWorld world = manager.World;
            SurvivorBurst.Spawn(world, center, radius, color, 0.4f);
            if (world.Player.Position.DistanceSquaredTo(center) <= radius * radius)
                manager.DamagePlayer(damage, center);

            if (!hurtsEnemies)
                return;

            world.Enemies.EnemiesWithin(center, radius, Hits);
            foreach (SurvivorEnemyBase enemy in Hits)
            {
                if (enemy.IsAlive)
                    enemy.TakeDamage(damage * 2, sound: null, origin: center);
            }
        }

        public static void Line(SurvivorGameManager manager, Vector2 from, Vector2 to, float width, int damage, Rgba color)
        {
            SurvivorWorld world = manager.World;
            SurvivorBurst.Spawn(world, to, width * 2f, color, 0.3f);
            Vector2 closest = SurvivorMath.ClosestPointOnSegment(world.Player.Position, from, to);
            if (closest.DistanceSquaredTo(world.Player.Position) <= width * width / 4f)
                manager.DamagePlayer(damage, closest);
        }
    }
}
