using System.Collections.Generic;

namespace GameHub.Survivor
{
    public static class SurvivorStages
    {
        public static readonly SurvivorStageDefinition EmberWastes = new SurvivorStageDefinition
        {
            Id = "ember_wastes",
            DisplayName = "Ember Wastes",
            FrenchDisplayName = "Terres de braise",
            RequiredStage = "verdant_grove",
            Theme = SurvivorThemes.Ember,
            Music = "Ember",
            DurationSeconds = 600f,
            FirstSpawnSeconds = 0.7f,
            HealthMultiplier = 1.7f,
            DamageMultiplier = 1.25f,
            HealthPerMinute = 0.15f,
            HealthPerMinuteSquared = 0.02f,
            DamagePerMinute = 0.1f,
            SpeedPerMinute = 0.015f,
            MaxSpeedBonus = 0.15f,
            Segments = new SurvivorWaveSegment[]
            {
                new SurvivorWaveSegment
                {
                    StartSeconds = 0f,
                    EndSeconds = 60f,
                    Enemies = new SurvivorEnemyDefinition[] { SurvivorEnemies.ExampleChaser, SurvivorEnemies.Bomber },
                    SpawnIntervalStart = 1.8f,
                    SpawnIntervalEnd = 1.2f,
                    GroupSizeStart = 1f,
                    GroupSizeEnd = 2f,
                    EnemyLimit = 12,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 60f,
                    EndSeconds = 180f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.Bomber,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.Bat,
                    },
                    SpawnIntervalStart = 1.2f,
                    SpawnIntervalEnd = 0.9f,
                    GroupSizeStart = 2f,
                    GroupSizeEnd = 3f,
                    EnemyLimit = 27,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 180f,
                    EndSeconds = 300f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.Bomber,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.Lobber,
                    },
                    SpawnIntervalStart = 0.9f,
                    SpawnIntervalEnd = 0.8f,
                    GroupSizeStart = 3f,
                    GroupSizeEnd = 4f,
                    EnemyLimit = 42,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 300f,
                    EndSeconds = 480f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.Bomber,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.Lobber,
                        SurvivorEnemies.Blinker,
                        SurvivorEnemies.ChargingBrute,
                    },
                    SpawnIntervalStart = 0.8f,
                    SpawnIntervalEnd = 0.7f,
                    GroupSizeStart = 4f,
                    GroupSizeEnd = 5f,
                    EnemyLimit = 58,
                    EliteChance = 0.01f,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 480f,
                    EndSeconds = 600f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.Bomber,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.Lobber,
                        SurvivorEnemies.Blinker,
                        SurvivorEnemies.ChargingBrute,
                    },
                    SpawnIntervalStart = 0.7f,
                    SpawnIntervalEnd = 0.6f,
                    GroupSizeStart = 5f,
                    GroupSizeEnd = 6f,
                    EnemyLimit = 70,
                    EliteChance = 0.015f,
                },
            },
            ScriptedSpawns = new SurvivorScriptedSpawn[]
            {
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 120f,
                    Enemy = SurvivorEnemies.Bomber,
                    Count = 8,
                    Pattern = SurvivorSpawnPattern.Line,
                    Distance = 600f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 240f,
                    Enemy = SurvivorEnemies.Bat,
                    Count = 20,
                    Pattern = SurvivorSpawnPattern.Surround,
                    Distance = 560f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 300f,
                    Enemy = SurvivorEnemies.ShieldBearer,
                    Count = 3,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 520f,
                    Elite = true,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 420f,
                    Enemy = SurvivorEnemies.Bomber,
                    Count = 14,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 560f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 540f,
                    Enemy = SurvivorEnemies.ExampleChaser,
                    Count = 24,
                    Pattern = SurvivorSpawnPattern.Surround,
                    Distance = 560f,
                },
            },
            Boss = SurvivorEnemies.EmberWyrm,
            BossSeconds = 570f,
        };

        public static readonly SurvivorStageDefinition HollowCrypt = new SurvivorStageDefinition
        {
            Id = "hollow_crypt",
            DisplayName = "Hollow Crypt",
            FrenchDisplayName = "Crypte creuse",
            RequiredStage = "ember_wastes",
            Theme = SurvivorThemes.Crypt,
            Music = "Crypt",
            DurationSeconds = 600f,
            FirstSpawnSeconds = 0.7f,
            HealthMultiplier = 2.6f,
            DamageMultiplier = 1.5f,
            HealthPerMinute = 0.15f,
            HealthPerMinuteSquared = 0.02f,
            DamagePerMinute = 0.1f,
            SpeedPerMinute = 0.015f,
            MaxSpeedBonus = 0.15f,
            Segments = new SurvivorWaveSegment[]
            {
                new SurvivorWaveSegment
                {
                    StartSeconds = 0f,
                    EndSeconds = 60f,
                    Enemies = new SurvivorEnemyDefinition[] { SurvivorEnemies.Skeleton, SurvivorEnemies.Bat },
                    SpawnIntervalStart = 1.8f,
                    SpawnIntervalEnd = 1.2f,
                    GroupSizeStart = 1f,
                    GroupSizeEnd = 2f,
                    EnemyLimit = 12,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 60f,
                    EndSeconds = 180f,
                    Enemies = new SurvivorEnemyDefinition[] { SurvivorEnemies.Skeleton, SurvivorEnemies.Bat, SurvivorEnemies.Slime, SurvivorEnemies.Shaman },
                    SpawnIntervalStart = 1.2f,
                    SpawnIntervalEnd = 0.9f,
                    GroupSizeStart = 2f,
                    GroupSizeEnd = 3f,
                    EnemyLimit = 27,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 180f,
                    EndSeconds = 300f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.Skeleton,
                        SurvivorEnemies.Slime,
                        SurvivorEnemies.Shaman,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.OrbThief,
                    },
                    SpawnIntervalStart = 0.9f,
                    SpawnIntervalEnd = 0.8f,
                    GroupSizeStart = 3f,
                    GroupSizeEnd = 4f,
                    EnemyLimit = 42,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 300f,
                    EndSeconds = 480f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.Skeleton,
                        SurvivorEnemies.Slime,
                        SurvivorEnemies.Shaman,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.OrbThief,
                        SurvivorEnemies.Necromancer,
                        SurvivorEnemies.Blinker,
                    },
                    SpawnIntervalStart = 0.8f,
                    SpawnIntervalEnd = 0.7f,
                    GroupSizeStart = 4f,
                    GroupSizeEnd = 5f,
                    EnemyLimit = 58,
                    EliteChance = 0.01f,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 480f,
                    EndSeconds = 600f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.Skeleton,
                        SurvivorEnemies.Slime,
                        SurvivorEnemies.Shaman,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.OrbThief,
                        SurvivorEnemies.Necromancer,
                        SurvivorEnemies.Blinker,
                    },
                    SpawnIntervalStart = 0.7f,
                    SpawnIntervalEnd = 0.6f,
                    GroupSizeStart = 5f,
                    GroupSizeEnd = 6f,
                    EnemyLimit = 70,
                    EliteChance = 0.015f,
                },
            },
            ScriptedSpawns = new SurvivorScriptedSpawn[]
            {
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 150f,
                    Enemy = SurvivorEnemies.Skeleton,
                    Count = 16,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 520f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 300f,
                    Enemy = SurvivorEnemies.Slime,
                    Count = 3,
                    Pattern = SurvivorSpawnPattern.Cluster,
                    Distance = 560f,
                    Elite = true,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 420f,
                    Enemy = SurvivorEnemies.Bat,
                    Count = 20,
                    Pattern = SurvivorSpawnPattern.Surround,
                    Distance = 560f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 540f,
                    Enemy = SurvivorEnemies.Skeleton,
                    Count = 24,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 560f,
                },
            },
            Boss = SurvivorEnemies.VoidLich,
            BossSeconds = 570f,
        };

        public static readonly SurvivorStageDefinition Rift = new SurvivorStageDefinition
        {
            Id = "rift",
            DisplayName = "Rift",
            FrenchDisplayName = "Faille",
            RequiredStage = "hollow_crypt",
            Theme = SurvivorThemes.Rift,
            Music = "Rift",
            DurationSeconds = 600f,
            FirstSpawnSeconds = 0.7f,
            HealthMultiplier = 2.6f,
            DamageMultiplier = 1.5f,
            HealthPerMinute = 0.15f,
            HealthPerMinuteSquared = 0.01f,
            DamagePerMinute = 0.1f,
            SpeedPerMinute = 0.015f,
            MaxSpeedBonus = 0.15f,
            Segments = new SurvivorWaveSegment[]
            {
                new SurvivorWaveSegment
                {
                    StartSeconds = 0f,
                    EndSeconds = 120f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.Bat,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.Bomber,
                    },
                    SpawnIntervalStart = 1.5f,
                    SpawnIntervalEnd = 1f,
                    GroupSizeStart = 1f,
                    GroupSizeEnd = 3f,
                    EnemyLimit = 25,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 120f,
                    EndSeconds = 300f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.Bat,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.Bomber,
                        SurvivorEnemies.Slime,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.Lobber,
                    },
                    SpawnIntervalStart = 1f,
                    SpawnIntervalEnd = 0.8f,
                    GroupSizeStart = 3f,
                    GroupSizeEnd = 4f,
                    EnemyLimit = 50,
                    EliteChance = 0.01f,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 300f,
                    EndSeconds = 600f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.ChargingBrute,
                        SurvivorEnemies.BigChaser,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.Bomber,
                        SurvivorEnemies.Slime,
                        SurvivorEnemies.Bat,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.Shaman,
                        SurvivorEnemies.Blinker,
                        SurvivorEnemies.Necromancer,
                        SurvivorEnemies.OrbThief,
                        SurvivorEnemies.Lobber,
                    },
                    SpawnIntervalStart = 0.8f,
                    SpawnIntervalEnd = 0.7f,
                    GroupSizeStart = 4f,
                    GroupSizeEnd = 6f,
                    EnemyLimit = 75,
                    EliteChance = 0.015f,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 600f,
                    EndSeconds = 1800f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.ChargingBrute,
                        SurvivorEnemies.BigChaser,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.Bomber,
                        SurvivorEnemies.Slime,
                        SurvivorEnemies.Bat,
                        SurvivorEnemies.ShieldBearer,
                        SurvivorEnemies.Shaman,
                        SurvivorEnemies.Blinker,
                        SurvivorEnemies.Necromancer,
                        SurvivorEnemies.OrbThief,
                        SurvivorEnemies.Lobber,
                    },
                    SpawnIntervalStart = 0.7f,
                    SpawnIntervalEnd = 0.5f,
                    GroupSizeStart = 6f,
                    GroupSizeEnd = 10f,
                    EnemyLimit = 110,
                    EliteChance = 0.02f,
                },
            },
            ScriptedSpawns = new SurvivorScriptedSpawn[]
            {
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 200f,
                    Enemy = SurvivorEnemies.Bat,
                    Count = 24,
                    Pattern = SurvivorSpawnPattern.Surround,
                    Distance = 560f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 450f,
                    Enemy = SurvivorEnemies.Bomber,
                    Count = 20,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 560f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 750f,
                    Enemy = SurvivorEnemies.Skeleton,
                    Count = 30,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 560f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 1050f,
                    Enemy = SurvivorEnemies.ExampleChaser,
                    Count = 30,
                    Pattern = SurvivorSpawnPattern.Surround,
                    Distance = 560f,
                },
            },
            BossSeconds = 300f,
            Endless = true,
            BossCycle = new SurvivorEnemyDefinition[] { SurvivorEnemies.GroveWarden, SurvivorEnemies.EmberWyrm, SurvivorEnemies.VoidLich },
            BossInterval = 300f,
            EndlessHealthPerMinute = 0.08f,
        };

        public static readonly SurvivorStageDefinition VerdantGrove = new SurvivorStageDefinition
        {
            Id = "verdant_grove",
            DisplayName = "Verdant Grove",
            FrenchDisplayName = "Bosquet verdoyant",
            Theme = SurvivorThemes.Grove,
            DurationSeconds = 600f,
            FirstSpawnSeconds = 0.7f,
            HealthMultiplier = 1f,
            DamageMultiplier = 1f,
            HealthPerMinute = 0.15f,
            HealthPerMinuteSquared = 0.02f,
            DamagePerMinute = 0.1f,
            SpeedPerMinute = 0.015f,
            MaxSpeedBonus = 0.15f,
            Segments = new SurvivorWaveSegment[]
            {
                new SurvivorWaveSegment
                {
                    StartSeconds = 0f,
                    EndSeconds = 60f,
                    Enemies = new SurvivorEnemyDefinition[] { SurvivorEnemies.ExampleChaser },
                    SpawnIntervalStart = 2f,
                    SpawnIntervalEnd = 1.2f,
                    GroupSizeStart = 1f,
                    GroupSizeEnd = 2f,
                    EnemyLimit = 10,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 60f,
                    EndSeconds = 180f,
                    Enemies = new SurvivorEnemyDefinition[] { SurvivorEnemies.ExampleChaser, SurvivorEnemies.ChargingBrute, SurvivorEnemies.Bat },
                    SpawnIntervalStart = 1.2f,
                    SpawnIntervalEnd = 0.9f,
                    GroupSizeStart = 2f,
                    GroupSizeEnd = 3f,
                    EnemyLimit = 25,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 180f,
                    EndSeconds = 300f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.ChargingBrute,
                        SurvivorEnemies.BigChaser,
                        SurvivorEnemies.Spitter,
                    },
                    SpawnIntervalStart = 0.9f,
                    SpawnIntervalEnd = 0.8f,
                    GroupSizeStart = 3f,
                    GroupSizeEnd = 4f,
                    EnemyLimit = 40,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 300f,
                    EndSeconds = 480f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.ChargingBrute,
                        SurvivorEnemies.BigChaser,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.Slime,
                        SurvivorEnemies.Bat,
                    },
                    SpawnIntervalStart = 0.8f,
                    SpawnIntervalEnd = 0.7f,
                    GroupSizeStart = 4f,
                    GroupSizeEnd = 5f,
                    EnemyLimit = 55,
                    EliteChance = 0.01f,
                },
                new SurvivorWaveSegment
                {
                    StartSeconds = 480f,
                    EndSeconds = 600f,
                    Enemies = new SurvivorEnemyDefinition[]
                    {
                        SurvivorEnemies.ExampleChaser,
                        SurvivorEnemies.ChargingBrute,
                        SurvivorEnemies.BigChaser,
                        SurvivorEnemies.Spitter,
                        SurvivorEnemies.Slime,
                        SurvivorEnemies.Bat,
                    },
                    SpawnIntervalStart = 0.7f,
                    SpawnIntervalEnd = 0.6f,
                    GroupSizeStart = 5f,
                    GroupSizeEnd = 6f,
                    EnemyLimit = 65,
                    EliteChance = 0.01f,
                },
            },
            ScriptedSpawns = new SurvivorScriptedSpawn[]
            {
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 150f,
                    Enemy = SurvivorEnemies.ExampleChaser,
                    Count = 12,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 520f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 285f,
                    Enemy = SurvivorEnemies.ExampleChaser,
                    Count = 18,
                    Pattern = SurvivorSpawnPattern.Surround,
                    Distance = 560f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 300f,
                    Enemy = SurvivorEnemies.ChargingBrute,
                    Count = 3,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 520f,
                    Elite = true,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 420f,
                    Enemy = SurvivorEnemies.ChargingBrute,
                    Count = 10,
                    Pattern = SurvivorSpawnPattern.Line,
                    Distance = 600f,
                },
                new SurvivorScriptedSpawn
                {
                    TimeSeconds = 555f,
                    Enemy = SurvivorEnemies.ExampleChaser,
                    Count = 24,
                    Pattern = SurvivorSpawnPattern.Ring,
                    Distance = 560f,
                },
            },
            Boss = SurvivorEnemies.GroveWarden,
            BossSeconds = 570f,
        };

        public static readonly IReadOnlyList<SurvivorStageDefinition> All = new SurvivorStageDefinition[] { SurvivorStages.VerdantGrove, SurvivorStages.EmberWastes, SurvivorStages.HollowCrypt, SurvivorStages.Rift };
    }
}
