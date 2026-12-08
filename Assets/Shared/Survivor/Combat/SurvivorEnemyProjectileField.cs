using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorEnemyProjectileField : SurvivorEntity
    {
        private const int Capacity = 256;
        private const float PlayerRadius = 14f;
        private const float TrailLength = 0.05f;

        private readonly Projectile[] projectiles = new Projectile[Capacity];
        private int activeCount;

        public SurvivorEnemyProjectileField()
        {
            Layer = 8;
        }

        public int Count => activeCount;

        public void Clear()
        {
            for (int i = 0; i < Capacity; i++)
                projectiles[i].Active = false;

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
                ref Projectile projectile = ref projectiles[i];
                if (!projectile.Active)
                    continue;

                if (projectile.TurnRate > 0f)
                {
                    float angle = projectile.Velocity.Angle();
                    float wanted = (target - projectile.Position).Angle();
                    projectile.Velocity = SurvivorMath.FromAngle(SurvivorMath.RotateToward(angle, wanted, projectile.TurnRate * deltaTime)) * projectile.Velocity.Length();
                }

                projectile.Position += projectile.Velocity * deltaTime;
                projectile.Remaining -= deltaTime;
                float reach = projectile.Radius + PlayerRadius;
                if (projectile.Position.DistanceSquaredTo(target) <= reach * reach)
                {
                    projectile.Active = false;
                    manager.DamagePlayer(projectile.Damage, projectile.Position);
                    continue;
                }

                if (projectile.Remaining <= 0f || SurvivorArena.ClampInside(projectile.Position, 0f) != projectile.Position)
                {
                    projectile.Active = false;
                    continue;
                }

                activeCount++;
            }
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            for (int i = 0; i < Capacity; i++)
            {
                ref Projectile projectile = ref projectiles[i];
                if (!projectile.Active)
                    continue;

                canvas.Line(projectile.Position - (projectile.Velocity * TrailLength), projectile.Position, new Rgba(projectile.Color, 0.45f), projectile.Radius);
                canvas.Circle(projectile.Position, projectile.Radius, projectile.Color);
                canvas.Circle(projectile.Position, projectile.Radius * 0.45f, Rgba.White);
            }
        }

        public void Spawn(Vector2 position, Vector2 velocity, int damage, float radius, Rgba color, float lifetime, float turnRate = 0f)
        {
            int slot = 0;
            float shortest = float.PositiveInfinity;
            for (int i = 0; i < Capacity; i++)
            {
                if (!projectiles[i].Active)
                {
                    slot = i;
                    break;
                }

                if (projectiles[i].Remaining < shortest)
                {
                    slot = i;
                    shortest = projectiles[i].Remaining;
                }
            }

            projectiles[slot] = new Projectile
            {
                Active = true,
                Position = position,
                Velocity = velocity,
                Damage = damage,
                Radius = radius,
                Color = color,
                Remaining = lifetime,
                TurnRate = turnRate,
            };
            activeCount++;
        }

        private struct Projectile
        {
            public bool Active;
            public Vector2 Position;
            public Vector2 Velocity;
            public int Damage;
            public float Radius;
            public Rgba Color;
            public float Remaining;
            public float TurnRate;
        }
    }
}
