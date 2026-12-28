using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpawnDirector : SurvivorEntity
    {
        private const float BreakDelay = 0.2f;
        private const float StrayDistance = 1900f;
        private const float StrayInterval = 0.5f;
        private const float ReturnDistance = 1150f;
        private const float ReturnArc = 1.2f;
        private const float LineSpacing = 48f;
        private const float ClusterRadius = 90f;
        private const float SurroundArc = 1.75f;
        private const float PackSpread = 40f;
        private const float MixedEliteChance = 0.03f;
        private const float BossDistance = 520f;
        private const float BossSpawnSlowdown = 2.5f;
        private const float BossEnemyShare = 0.5f;

        private readonly List<SurvivorScriptedSpawn> scripted = new();
        private int nextScripted;
        private float enemyTimer;
        private float strayTimer;
        private bool wasPlaying;

        public SurvivorSpawnDirector(SurvivorGameManager manager, SurvivorPlayerController player, IReadOnlyList<SurvivorEnemyDefinition> enemyTypes, IReadOnlyList<SurvivorEnemyDefinition> summonedTypes)
        {
            Manager = manager;
            Player = player;
            EnemyTypes = enemyTypes;
            SummonedTypes = summonedTypes;
        }

        public SurvivorGameManager Manager { get; }

        public SurvivorPlayerController Player { get; }

        public IReadOnlyList<SurvivorEnemyDefinition> EnemyTypes { get; }

        public IReadOnlyList<SurvivorEnemyDefinition> SummonedTypes { get; }

        public bool SpawningEnabled { get; set; } = true;

        public int? EnemyLimitOverride { get; set; }

        public int EnemyLimit => EnemyLimitOverride ??
            SurvivorMath.RoundToInt((Manager.Stage.SegmentAt(Manager.SurvivalTime)?.EnemyLimit ?? 0) * (Manager.IsBossFight ? BossEnemyShare : 1f));

        private SurvivorRandom Random => World.Random;

        private int LivingEnemies => World.Enemies.Count;

        protected override void OnAdded()
        {
            if (EnemyTypes.Count == 0)
            {
                HubServices.Log.Failure($"{nameof(SurvivorSpawnDirector)} needs a non-empty enemy list.");
                Processing = false;
                return;
            }

            foreach (SurvivorEnemyDefinition enemy in EnemyTypes)
            {
                string? error = enemy.ValidationError();
                if (error != null)
                {
                    HubServices.Log.Failure($"The Survivor enemy list has {error}.");
                    Processing = false;
                    return;
                }
            }
        }

        public override void Tick(float deltaTime)
        {
            if (!Manager.IsRunInProgress)
            {
                wasPlaying = false;
                return;
            }

            if (!wasPlaying)
                BeginRun();

            if (!Manager.IsPlaying)
                return;

            ReturnStrays(deltaTime);
            float time = Manager.SurvivalTime;
            SpawnScripted(time);
            if (!SpawningEnabled || SurvivorWaves.IsBreak(time))
            {
                enemyTimer = Math.Max(enemyTimer, BreakDelay);
                return;
            }

            enemyTimer -= deltaTime;
            if (enemyTimer > 0f)
                return;

            SurvivorWaveSegment? segment = Manager.Stage.SegmentAt(time);
            if (segment == null)
                return;

            int room = EnemyLimit - LivingEnemies;
            int groups = Math.Min(room, segment.GroupSize(time));
            for (int i = 0; i < groups && room > 0; i++)
            {
                SurvivorEnemyDefinition? enemy = Choose(segment.Enemies);
                if (enemy == null)
                    continue;

                if (Random.Value() < segment.EliteChance)
                {
                    SpawnElite(enemy, null);
                    room--;
                }
                else
                {
                    room -= SpawnPack(enemy, room);
                }
            }

            enemyTimer = segment.SpawnInterval(time) * (Manager.IsBossFight ? BossSpawnSlowdown : 1f);
        }

        public void SpawnNow(SurvivorEnemyDefinition enemy, int count)
        {
            for (int i = 0; i < count; i++)
                SpawnPack(enemy, int.MaxValue);
        }

        public void SpawnMixed(int count)
        {
            for (int i = 0; i < count; i++)
            {
                SurvivorEnemyDefinition? enemy = Choose(EnemyTypes);
                if (enemy != null)
                    Spawn(enemy, null, Random.Value() < MixedEliteChance ? SurvivorElites.Random(Random) : null);
            }
        }

        public SurvivorEnemyBase SpawnBoss(SurvivorEnemyDefinition boss)
        {
            return Spawn(boss, Player.Position + (SurvivorMath.FromAngle(Random.Angle()) * BossDistance), scaling: Manager.Stage.BossScalingAt(Manager.SurvivalTime));
        }

        public void SpawnElite(SurvivorEnemyDefinition enemy, SurvivorEliteModifier? modifier)
        {
            SurvivorEliteModifier elite = modifier ?? SurvivorElites.Random(Random);
            Spawn(enemy, null, elite);
            Manager.AnnounceElite(enemy, elite);
        }

        public void SpawnPattern(SurvivorEnemyDefinition enemy, int count, SurvivorSpawnPattern pattern, float distance, bool elite = false)
        {
            Vector2 center = Player.Position;
            float axis = Random.Angle();
            Vector2 direction = SurvivorMath.FromAngle(axis);
            for (int i = 0; i < count; i++)
            {
                float share = count == 1 ? 0.5f : (float)i / (count - 1);
                Vector2 position = pattern switch
                {
                    SurvivorSpawnPattern.Ring => center + (SurvivorMath.FromAngle(axis + (SurvivorMath.Tau * i / count)) * distance),
                    SurvivorSpawnPattern.Line => center + (direction * distance) + (direction.Orthogonal() * (i - ((count - 1) / 2f)) * LineSpacing),
                    SurvivorSpawnPattern.Cluster => center + (direction * distance) + (SurvivorMath.FromAngle(Random.Angle()) * Random.Range(0f, ClusterRadius)),
                    _ => center + (SurvivorMath.FromAngle(axis + (i % 2 == 0 ? 0f : SurvivorMath.Pi) + ((share - 0.5f) * SurroundArc)) * distance),
                };
                SurvivorEliteModifier? modifier = elite ? SurvivorElites.Random(Random) : null;
                Spawn(enemy, position, modifier);
                if (modifier is SurvivorEliteModifier announced && i == 0)
                    Manager.AnnounceElite(enemy, announced);
            }
        }

        public void SpawnAtDeferred(SurvivorEnemyDefinition enemy, Vector2 position, Vector2 launchTo)
        {
            World.Defer(() =>
            {
                if (Manager.IsRunInProgress)
                    Spawn(enemy, position).LaunchToward(launchTo);
            });
        }

        public SurvivorEnemyBase SpawnDummy(SurvivorEnemyDefinition enemy, Vector2 position, float speed, float health, SurvivorEliteModifier? elite)
        {
            return Spawn(enemy, position, elite, new SurvivorEnemyScaling(health, 1f, speed));
        }

        public bool TrySpawnMinion(SurvivorEnemyDefinition enemy, Vector2 position)
        {
            if (LivingEnemies >= EnemyLimit)
                return false;

            Spawn(enemy, position);
            return true;
        }

        private void BeginRun()
        {
            enemyTimer = Manager.Stage.FirstSpawnSeconds;
            wasPlaying = true;
            SpawningEnabled = true;
            scripted.Clear();
            scripted.AddRange(Manager.Stage.ScriptedSpawns.OrderBy(spawn => spawn.TimeSeconds));
            nextScripted = 0;
        }

        private void ReturnStrays(float delta)
        {
            strayTimer -= delta;
            if (strayTimer > 0f)
                return;

            strayTimer = StrayInterval;
            bool moving = Player.Velocity.LengthSquared() > 1f;
            foreach (SurvivorEnemyBase enemy in World.Enemies.Enemies)
            {
                if (enemy.Position.DistanceSquaredTo(Player.Position) < StrayDistance * StrayDistance)
                    continue;

                float angle = moving ? Player.Velocity.Angle() + Random.Range(-ReturnArc, ReturnArc) : Random.Angle();
                enemy.Position = Player.Position + (SurvivorMath.FromAngle(angle) * ReturnDistance);
            }
        }

        private void SpawnScripted(float time)
        {
            while (nextScripted < scripted.Count && scripted[nextScripted].TimeSeconds <= time)
            {
                SurvivorScriptedSpawn spawn = scripted[nextScripted++];
                if (SpawningEnabled)
                    SpawnPattern(spawn.Enemy!, spawn.Count, spawn.Pattern, spawn.Distance, spawn.Elite);
            }
        }

        private int SpawnPack(SurvivorEnemyDefinition enemy, int room)
        {
            int count = Math.Min(room, enemy.PackSize);
            Vector2 center = Player.Position +
                (SurvivorMath.FromAngle(Random.Angle()) * Random.Range(enemy.MinimumSpawnDistance, enemy.MaximumSpawnDistance));
            for (int i = 0; i < count; i++)
            {
                Vector2 offset = count == 1 ? Vector2.Zero : SurvivorMath.FromAngle(Random.Angle()) * Random.Range(0f, PackSpread);
                Spawn(enemy, center + offset);
            }

            return count;
        }

        private SurvivorEnemyDefinition? Choose(IReadOnlyList<SurvivorEnemyDefinition> enemies)
        {
            float totalWeight = 0f;
            foreach (SurvivorEnemyDefinition enemy in enemies)
                totalWeight += enemy.SpawnWeight;

            float choice = Random.Range(0f, totalWeight);
            foreach (SurvivorEnemyDefinition enemy in enemies)
            {
                choice -= enemy.SpawnWeight;
                if (choice <= 0f)
                    return enemy;
            }

            return enemies.Count > 0 ? enemies[^1] : null;
        }

        private SurvivorEnemyBase Spawn(SurvivorEnemyDefinition enemy, Vector2? position, SurvivorEliteModifier? elite = null, SurvivorEnemyScaling? scaling = null)
        {
            SurvivorEnemyBase instance = enemy.Create!();
            Vector2 target = position ??
                Player.Position + (SurvivorMath.FromAngle(Random.Angle()) * Random.Range(enemy.MinimumSpawnDistance, enemy.MaximumSpawnDistance));
            instance.IsRunEntity = true;
            instance.Position = target;
            World.Add(instance);
            instance.Configure(enemy, scaling ?? Manager.Stage.ScalingAt(Manager.SurvivalTime), elite);
            Manager.AnnounceEnemy(enemy);
            return instance;
        }
    }
}
