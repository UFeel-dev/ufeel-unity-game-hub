using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorStill
    {
        public static void Draw(SurvivorEntity entity, IUiCanvas canvas, float scale = 1f)
        {
            canvas.PushTransform(Vector2.Zero, 0f, Vector2.One * scale);
            if (entity is SurvivorEnemyBase enemy)
                enemy.DrawLookStill(canvas);

            entity.Visual?.Draw(canvas, entity);
            canvas.PopTransform();
        }
    }
}
