using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorAfterimage : SurvivorEntity
    {
        private const float Lifetime = 0.3f;

        private static readonly Vector2[] Silhouette =
        {
            new(0f, -15f), new(13f, -7f), new(13f, 7f), new(0f, 15f), new(-13f, 7f), new(-13f, -7f),
        };

        private Rgba color;
        private float timeLeft = Lifetime;

        public static void Spawn(SurvivorWorld world, Vector2 position, Rgba color)
        {
            world.Add(new SurvivorAfterimage { color = color, Layer = -1, IsRunEntity = true, Position = position });
        }

        public override void Tick(float deltaTime)
        {
            timeLeft -= deltaTime;
            if (timeLeft <= 0f)
            {
                Remove();
            }
        }

        public override void Draw(IUiCanvas canvas)
        {
            canvas.Polygon(Silhouette, new Rgba(color, color.A * (timeLeft / Lifetime)));
        }
    }
}
