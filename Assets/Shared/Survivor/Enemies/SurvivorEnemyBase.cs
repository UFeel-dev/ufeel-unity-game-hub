using System;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public abstract class SurvivorEnemyBase : SurvivorEntity
    {
        private const float RepulsionDeceleration = 1800f;
        private const float MaximumRepulsionSpeed = 1000f;
        private const float MovingSpeedThreshold = 10f;
        private const float StatusRingWidth = 3f;
        private const float ConfusedRetargetInterval = 0.5f;
        private const float DefaultBodyRadius = 16f;
        private const int ArmoredBonus = 2;
        private const float ArmoredKnockbackResistance = 0.8f;
        private const float SwiftSpeed = 1.5f;
        private const float FrenzyThreshold = 0.5f;
        private const float FrenzySpeed = 1.6f;
        private const float VampiricRegeneration = 0.03f;
        private const float VolatileRadius = 100f;
        private const float VolatileWarning = 0.8f;
        private const int VolatileDamage = 2;
        private const int SplittingCopies = 2;
        private const float EliteRingGap = 6f;
        private const float EliteRingWidth = 3f;

        private Vector2 repulsionVelocity;
        private Vector2 pullVelocity;
        private Vector2 movedVelocity;
        private float contactDamageCooldown;
        private Rgba? statusRingColor;
        private SurvivorEnemyBase? confusedTarget;
        private float confusedRetargetTimer;
        private int scaledContactDamage = 1;
        private float speedScale = 1f;
        private float damageScale = 1f;
        private float vampiricHealing;

        public SurvivorHealth Health { get; set; } = new();

        public int ExperienceReward { get; set; } = 1;

        public int ContactDamage { get; set; } = 1;

        public float ContactDamageRadius { get; set; } = 36f;

        public float ContactDamageInterval { get; set; } = 1f;

        public int Armor { get; set; }

        public float StatusRingRadius { get; set; } = 22f;

        public float KnockbackResistance { get; set; }

        public SurvivorStatusEffects Statuses { get; } = new();

        public bool IsAlive => Health.CurrentHealth > 0;

        public SurvivorEnemyDefinition? Definition { get; private set; }

        public int MaxHealth => Health.MaxHealth;

        public int CurrentHealth => Health.CurrentHealth;

        public bool IsHurt => IsAlive && Health.CurrentHealth < Health.MaxHealth;

        public SurvivorEliteModifier? Elite { get; private set; }

        private bool IsFrenzied => Elite == SurvivorEliteModifier.Frenzied && Health.CurrentHealth < Health.MaxHealth * FrenzyThreshold;

        private SurvivorEnemyTier StatusTier => Elite != null ? SurvivorEnemyTier.Elite : Definition?.Tier ?? SurvivorEnemyTier.Fodder;

        protected int BonusExperience { get; set; }

        internal int RegistryIndex { get; set; } = -1;

        public bool IsMoving => movedVelocity.LengthSquared() > MovingSpeedThreshold * MovingSpeedThreshold;

        public float BodyRadius { get; set; } = DefaultBodyRadius;

        public SurvivorBossLook? Look { get; set; }

        internal Vector2 SeparationVelocity { get; set; }

        protected SurvivorGameManager? Manager { get; private set; }

        protected SurvivorPlayerController? Player { get; private set; }

        protected SurvivorEntity Target { get; private set; } = null!;

        public bool IsConfused => Statuses.TargetOverride == SurvivorEnemyTarget.NearestEnemy;

        protected override void OnAdded()
        {
            Look?.Attach(this);
            Manager = World.Game;
            Player = World.Player;
            World.Enemies.Register(this);
            Health.Reset();
            if (Manager == null || Player == null || ExperienceReward <= 0 || ContactDamage <= 0 ||
                !float.IsFinite(ContactDamageRadius) || ContactDamageRadius <= 0f ||
                !float.IsFinite(ContactDamageInterval) || ContactDamageInterval <= 0f || Armor < 0 ||
                !float.IsFinite(StatusRingRadius) || StatusRingRadius <= 0f ||
                !ValidateArchetypeConfiguration())
            {
                HubServices.Log.Failure($"{GetType().Name} needs valid health, player, manager, combat, and archetype settings.");
                Processing = false;
                return;
            }

            Target = Player;
            scaledContactDamage = ContactDamage;
            Health.Depleted += OnDepleted;
        }

        public void Configure(SurvivorEnemyDefinition definition, SurvivorEnemyScaling scaling, SurvivorEliteModifier? elite = null)
        {
            Definition = definition;
            Elite = elite;
            damageScale = scaling.Damage;
            scaledContactDamage = ScaledDamage(ContactDamage);
            speedScale = scaling.Speed;
            if (elite is SurvivorEliteModifier modifier)
            {
                Health.ScaleMaximum(scaling.Health * SurvivorElites.HealthMultiplier);
                scaledContactDamage += SurvivorElites.ExtraDamage;
                speedScale *= SurvivorElites.SpeedMultiplier * (modifier == SurvivorEliteModifier.Swift ? SwiftSpeed : 1f);
                if (modifier == SurvivorEliteModifier.Armored)
                {
                    Armor += ArmoredBonus;
                    KnockbackResistance = Math.Max(KnockbackResistance, ArmoredKnockbackResistance);
                }
            }
            else
            {
                Health.ScaleMaximum(scaling.Health);
            }

            OnSpawned();
        }

        protected override void OnRemoved()
        {
            World.Enemies.Unregister(this);
            Health.Depleted -= OnDepleted;
        }

        public override void Tick(float deltaTime)
        {
            Look?.Tick(deltaTime);
            if (Manager?.IsPlaying != true || Player?.IsActive != true)
                return;

            Statuses.Tick(this, deltaTime);
            if (!IsAlive)
                return;

            if (!Statuses.BlocksRegeneration)
            {
                Health.Regenerate(deltaTime);
                RegenerateVampiric(deltaTime);
            }

            Target = ResolveTarget(deltaTime);
            movedVelocity = (Steer(deltaTime) * Statuses.MoveSpeedMultiplier * speedScale * (IsFrenzied ? FrenzySpeed : 1f)) + repulsionVelocity + pullVelocity + (SeparationVelocity * (1f - KnockbackResistance));
            Position = SurvivorArena.ClampInside(Position + (movedVelocity * deltaTime), BodyRadius);
            repulsionVelocity = repulsionVelocity.MoveToward(Vector2.Zero, RepulsionDeceleration * deltaTime);
            pullVelocity = Vector2.Zero;
            ResolveContactDamage(deltaTime);
            UpdateStatusRing();
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            Look?.Draw(canvas);
            if (statusRingColor is Rgba color)
                canvas.Arc(Vector2.Zero, StatusRingRadius, 0f, SurvivorMath.Tau, 32, color, StatusRingWidth, true);

            if (Elite is SurvivorEliteModifier modifier)
                canvas.Arc(Vector2.Zero, StatusRingRadius + EliteRingGap, 0f, SurvivorMath.Tau, 40, SurvivorElites.Color(modifier), EliteRingWidth, true);
        }

        internal void DrawLookStill(ISurvivorCanvas canvas)
        {
            if (Look == null)
                return;

            Look.Pose(this);
            Look.Draw(canvas);
        }

        public void ApplyStatus(SurvivorStatus status, float durationScale = 1f, float damageMultiplier = 1f, string? source = null)
        {
            SurvivorEnemyTier tier = StatusTier;
            float resistance = SurvivorStatusResistance.For(tier, status.Kind);
            if (IsAlive && resistance > 0f)
                Statuses.Apply(status, durationScale * resistance, damageMultiplier, source, tier != SurvivorEnemyTier.Boss);
        }

        public int TakeDamage(int amount, bool critical = false, SurvivorSound? sound = SurvivorSound.EnemyHit, string? source = null, Vector2? origin = null)
        {
            SurvivorGuard.Positive(amount, nameof(amount));
            if (!IsAlive)
                return 0;

            int effectiveArmor = Math.Max(0, Armor - Statuses.ArmorReduction);
            int damage = ModifyIncomingDamage(Math.Max(1, SurvivorMath.CeilToInt(amount * Statuses.DamageTakenMultiplier) - effectiveArmor), origin);
            if (damage <= 0)
                return 0;

            SurvivorSound? played = critical ? SurvivorSound.EnemyCritical : sound;
            if (played.HasValue)
                World.Sounds.PlayAt(played.Value, Position);

            int dealt = Health.TakeDamage(damage);
            if (dealt > 0)
                World.Texts.Damage(this, Position, dealt, critical);

            if (source != null && dealt > 0)
                Manager?.SpellStats.RecordDamage(source, dealt, !IsAlive);

            return dealt;
        }

        public void RepulseFrom(Vector2 origin, float strength)
        {
            SurvivorGuard.Positive(strength, nameof(strength));

            Vector2 direction = Position - origin;
            if (direction.LengthSquared() <= 0f)
                direction = SurvivorMath.Up;

            repulsionVelocity = (repulsionVelocity + (direction.Normalized() * strength * (1f - KnockbackResistance)))
                .LimitLength(MaximumRepulsionSpeed);
        }

        public void LaunchToward(Vector2 destination)
        {
            Vector2 toDestination = destination - Position;
            float speed = MathF.Sqrt(2f * RepulsionDeceleration * toDestination.Length());
            repulsionVelocity = toDestination.Normalized() * Math.Min(speed, MaximumRepulsionSpeed) * (1f - KnockbackResistance);
        }

        public void Pull(Vector2 velocity)
        {
            pullVelocity += velocity * (1f - KnockbackResistance);
        }

        protected abstract Vector2 Steer(float deltaTime);

        protected virtual bool ValidateArchetypeConfiguration()
        {
            return true;
        }

        protected virtual void OnSpawned()
        {
        }

        protected virtual void OnDeath()
        {
        }

        protected virtual int ModifyIncomingDamage(int damage, Vector2? origin)
        {
            return damage;
        }

        public void Heal(int amount)
        {
            if (IsAlive && amount > 0)
                Health.Heal(amount);
        }

        protected Vector2 KeepRange(float minimum, float maximum, float speed)
        {
            Vector2 toTarget = Target.Position - Position;
            float distance = toTarget.Length();
            if (distance <= 0.01f)
                return Vector2.Zero;

            if (distance > maximum)
                return toTarget / distance * speed;

            return distance < minimum ? -toTarget / distance * speed : toTarget.Orthogonal() / distance * speed * 0.35f;
        }

        protected void Despawn()
        {
            World.Enemies.Unregister(this);
            Visible = false;
            Processing = false;
            Remove();
        }

        protected int ScaledDamage(int baseDamage)
        {
            return Math.Max(1, (int)MathF.Round(baseDamage * damageScale));
        }

        private SurvivorEntity ResolveTarget(float deltaTime)
        {
            SurvivorEnemyTarget? targetOverride = Statuses.TargetOverride;
            if (targetOverride == SurvivorEnemyTarget.NearestEnemy)
            {
                confusedRetargetTimer -= deltaTime;
                if (confusedRetargetTimer <= 0f || confusedTarget is not { IsAlive: true, RegistryIndex: >= 0, IsConfused: false })
                {
                    confusedRetargetTimer = ConfusedRetargetInterval;
                    confusedTarget = World.Enemies.FindNearestEnemy(Position, float.PositiveInfinity, SurvivorEnemyRegistry.IsClearHeaded);
                }

                return confusedTarget ?? (SurvivorEntity)Player!;
            }

            confusedTarget = null;
            return targetOverride == null
                ? World.Enemies.FindAttractingDecoy(Position) ?? (SurvivorEntity)Player!
                : Player!;
        }

        private void ResolveContactDamage(float deltaTime)
        {
            contactDamageCooldown = Math.Max(0f, contactDamageCooldown - deltaTime);
            if (contactDamageCooldown > 0f || Statuses.BlocksAttacks ||
                Position.DistanceSquaredTo(Target.Position) > ContactDamageRadius * ContactDamageRadius)
            {
                return;
            }

            contactDamageCooldown = ContactDamageInterval * (IsFrenzied ? 0.5f : 1f);
            if (Target is SurvivorEnemyBase enemy)
                enemy.TakeDamage(scaledContactDamage);
            else if (Target is SurvivorDecoy decoy)
                decoy.TakeHit(scaledContactDamage);
            else
                Manager!.DamagePlayer(scaledContactDamage, Position);
        }

        private void RegenerateVampiric(float deltaTime)
        {
            if (Elite != SurvivorEliteModifier.Vampiric || !IsHurt)
                return;

            vampiricHealing += Health.MaxHealth * VampiricRegeneration * deltaTime;
            int whole = SurvivorMath.FloorToInt(vampiricHealing);
            if (whole <= 0)
                return;

            vampiricHealing -= whole;
            Health.Heal(whole);
        }

        private void OnEliteDeath(SurvivorEliteModifier modifier)
        {
            if (Manager is not SurvivorGameManager manager || Definition == null)
                return;

            Vector2 position = Position;
            if (modifier == SurvivorEliteModifier.Volatile)
            {
                int damage = ScaledDamage(VolatileDamage);
                Rgba color = SurvivorElites.Color(modifier);
                World.Telegraphs.Circle(position, VolatileRadius, VolatileWarning, color, () =>
                {
                    World.Sounds.PlayAt(SurvivorSound.Explosion, position);
                    SurvivorAreaAttack.Strike(manager, position, VolatileRadius, damage, color, false);
                });
            }
            else if (modifier == SurvivorEliteModifier.Splitting)
            {
                for (int i = 0; i < SplittingCopies; i++)
                {
                    Vector2 direction = SurvivorMath.FromAngle(SurvivorMath.Tau * i / SplittingCopies);
                    manager.SpawnDirector.SpawnAtDeferred(Definition, position + (direction * 8f), position + (direction * 90f));
                }
            }
        }

        private void UpdateStatusRing()
        {
            statusRingColor = Statuses.Tint;
        }

        private void OnDepleted()
        {
            World.Enemies.Unregister(this);
            Visible = false;
            Processing = false;
            OnDeath();
            if (Elite is SurvivorEliteModifier modifier)
                OnEliteDeath(modifier);

            int experience = (ExperienceReward * (Elite != null ? SurvivorElites.ExperienceMultiplier : 1)) + BonusExperience;
            Manager?.EnqueueDeath(Definition, Elite, Position, experience, Definition?.DeathSound ?? SurvivorSound.EnemyDeath);
            Remove();
        }
    }
}
