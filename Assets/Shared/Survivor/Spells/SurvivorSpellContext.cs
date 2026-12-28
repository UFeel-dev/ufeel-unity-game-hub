using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellContext
    {
        private const int CriticalMultiplier = 2;

        private readonly SurvivorSpellController controller;
        private readonly SurvivorRunStats stats;

        internal SurvivorSpellContext(
            SurvivorSpellController controller,
            SurvivorPlayerController caster,
            SurvivorRunStats stats,
            string spellId,
            float spellDamageMultiplier,
            float spellAreaMultiplier,
            float effectMultiplier,
            SurvivorSound? impactSound)
        {
            SpellId = spellId;
            EffectMultiplier = effectMultiplier;
            this.controller = controller;
            this.stats = stats;
            Caster = caster;
            DamageMultiplier = stats.DamageMultiplier * spellDamageMultiplier;
            AreaMultiplier = stats.AreaMultiplier * spellAreaMultiplier;
            ImpactSound = impactSound;
        }

        public SurvivorSound? ImpactSound { get; }

        public bool CanCast => controller.CanCastNow;

        public string SpellId { get; }

        public float EffectMultiplier { get; }

        public SurvivorPlayerController Caster { get; }

        public SurvivorHealth PlayerHealth => controller.PlayerHealth;

        public float DamageMultiplier { get; }

        public float AreaMultiplier { get; }

        public int ProjectilePiercingBonus => stats.ProjectilePiercing;

        public float ProjectileSpeedMultiplier => stats.ProjectileSpeedMultiplier;

        public SurvivorWorld World => Caster.World;

        public SurvivorEnemyBase? FindNearestEnemy(float range)
        {
            return range > 0f ? World.Enemies.FindNearestThreat(Caster.Position, range) : null;
        }

        public Vector2 AimDirection(float autoAimRange)
        {
            if (Caster.ScriptedAim is Vector2 aim && aim != Caster.Position)
                return (aim - Caster.Position).Normalized();

            SurvivorEnemyBase? target = FindNearestEnemy(autoAimRange);
            Vector2 toTarget = target == null ? Vector2.Zero : target.Position - Caster.Position;
            return toTarget.LengthSquared() > 0f ? toTarget.Normalized() : Caster.LookDirection;
        }

        public (int Damage, bool Critical) RollDamage(int baseDamage)
        {
            bool critical = World.Random.Value() < stats.CriticalChance;
            int damage = ScaleDamage(baseDamage);
            return critical ? (damage * CriticalMultiplier, true) : (damage, false);
        }

        public SurvivorSpellContext Scaled(float damage, float area, SurvivorSound? impactSound)
        {
            return new SurvivorSpellContext(
                controller,
                Caster,
                stats,
                SpellId,
                DamageMultiplier / stats.DamageMultiplier * damage,
                AreaMultiplier / stats.AreaMultiplier * area,
                EffectMultiplier,
                impactSound ?? ImpactSound);
        }

        public int ScaleDamage(int baseDamage)
        {
            float scaled = baseDamage * DamageMultiplier;
            int whole = SurvivorMath.FloorToInt(scaled);
            return World.Random.Value() < scaled - whole ? whole + 1 : whole;
        }

        public T Spawn<T>(T entity, Vector2 position)
            where T : SurvivorEntity
        {
            entity.IsRunEntity = true;
            entity.Position = position;
            return World.Add(entity);
        }

        public bool EchoLastSpell(float damageMultiplier)
        {
            return controller.EchoLastSpell(damageMultiplier);
        }

        public void HealCaster(float amount)
        {
            controller.HealPlayer(amount);
        }
    }
}
