using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorChainLightningHitEffect : SurvivorHitEffect
    {
        public int Jumps { get; set; } = 3;
        public float JumpRange { get; set; } = 180f;
        public int Damage { get; set; } = 1;
        public Rgba ArcColor { get; set; } = new(0.55f, 0.82f, 1f, 1f);

        public override string? ValidationError()
        {
            return Jumps > 0 && SurvivorValidation.IsPositive(JumpRange) && Damage > 0
                ? null
                : "chain lightning needs positive jumps, jump range, and damage";
        }

        public override void Apply(SurvivorHitInfo hit)
        {
            HashSet<SurvivorEnemyBase> struck = new() { hit.Target };
            List<Vector2> arcPoints = new() { hit.Target.Position };
            SurvivorEnemyBase current = hit.Target;
            for (int i = 0; i < Jumps; i++)
            {
                SurvivorEnemyBase? next = hit.Target.World.Enemies.FindNearestEnemy(
                    current.Position,
                    JumpRange,
                    enemy => !struck.Contains(enemy));
                if (next == null)
                    break;

                struck.Add(next);
                arcPoints.Add(next.Position);
                next.TakeDamage(hit.Context.ScaleDamage(Damage), sound: SurvivorSound.Zap, source: hit.Context.SpellId);
                current = next;
            }

            if (arcPoints.Count > 1)
                SurvivorBeam.Spawn(hit.Context, arcPoints, ArcColor, jagged: true);
        }
    }
}
