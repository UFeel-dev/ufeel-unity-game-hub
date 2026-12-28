using System.Collections.Generic;

namespace GameHub.Survivor
{
    public static class SurvivorEnemies
    {
        public static readonly SurvivorEnemyDefinition Bat = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Bat,
            DisplayName = "Bat",
            Id = "bat",
            Ability = "Fast and fragile, comes in flocks.",
            Counter = "Area and control spells.",
            Tier = SurvivorEnemyTier.Fodder,
            SpawnWeight = 0.6f,
            PackSize = 5,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition BigChaser = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.BigChaser,
            DisplayName = "Big chaser",
            Id = "big_chaser",
            Ability = "Calls a chaser every 10 s.",
            Counter = "Kill it early.",
            Tier = SurvivorEnemyTier.Heavy,
            DeathCue = "EnemyDeathBig",
            SpawnWeight = 0.25f,
        };

        public static readonly SurvivorEnemyDefinition Blinker = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Blinker,
            DisplayName = "Blinker",
            Id = "blinker",
            Ability = "Teleports next to you, then slashes.",
            Counter = "Dodge or shield.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.4f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition Bomber = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Bomber,
            DisplayName = "Bomber",
            Id = "bomber",
            Ability = "Runs in and explodes after a short fuse. The blast hurts enemies too.",
            Counter = "Kill it early or dodge.",
            Tier = SurvivorEnemyTier.Fodder,
            DeathCue = "EnemyDeath",
            SpawnWeight = 0.5f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition EmberWyrm = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.EmberWyrm,
            DisplayName = "Ember Wyrm",
            Id = "ember_wyrm",
            Ability = "Fire spirals, lava pools and a sweeping breath.",
            Tier = SurvivorEnemyTier.Boss,
            DeathCue = "BossDeath",
            SpawnWeight = 1f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition GroveWarden = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.GroveWarden,
            DisplayName = "Grove Warden",
            Id = "grove_warden",
            Ability = "Slams the ground, summons chasers and charges.",
            Tier = SurvivorEnemyTier.Boss,
            DeathCue = "BossDeath",
            SpawnWeight = 1f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition LichClone = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.LichClone,
            DisplayName = "Lich clone",
            Id = "lich_clone",
            Tier = SurvivorEnemyTier.Fodder,
            SpawnWeight = 1f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition VoidLich = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.VoidLich,
            DisplayName = "Void Lich",
            Id = "void_lich",
            Ability = "Teleports, fires homing orbs, summons clones and shrinks a safe ring.",
            Tier = SurvivorEnemyTier.Boss,
            DeathCue = "BossDeath",
            SpawnWeight = 1f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition ChargingBrute = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.ChargingBruteEnemy,
            DisplayName = "Brute",
            Id = "brute",
            Ability = "Stops, aims, then charges in a line.",
            Counter = "Step aside.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.6f,
            MinimumSpawnDistance = 720f,
            MaximumSpawnDistance = 940f,
        };

        public static readonly SurvivorEnemyDefinition ExampleChaser = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.ExampleChaserEnemy,
            DisplayName = "Chaser",
            Id = "chaser",
            Ability = "Runs straight at you.",
            Tier = SurvivorEnemyTier.Fodder,
            SpawnWeight = 1f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition Lobber = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Lobber,
            DisplayName = "Lobber",
            Id = "lobber",
            Ability = "Lobs shells on a marked spot.",
            Counter = "Keep moving.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.35f,
            MinimumSpawnDistance = 740f,
            MaximumSpawnDistance = 960f,
        };

        public static readonly SurvivorEnemyDefinition Necromancer = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Necromancer,
            DisplayName = "Necromancer",
            Id = "necromancer",
            Ability = "Raises 3 skeletons every 5 s.",
            Counter = "Kill it first.",
            Tier = SurvivorEnemyTier.Heavy,
            DeathCue = "EnemyDeathBig",
            SpawnWeight = 0.2f,
            MinimumSpawnDistance = 740f,
            MaximumSpawnDistance = 960f,
        };

        public static readonly SurvivorEnemyDefinition Skeleton = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Skeleton,
            DisplayName = "Skeleton",
            Id = "skeleton",
            Ability = "Raised by necromancers. Runs at you.",
            Tier = SurvivorEnemyTier.Fodder,
            SpawnWeight = 1f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition OrbThief = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.OrbThief,
            DisplayName = "Orb thief",
            Id = "orb_thief",
            Ability = "Steals XP orbs and flees. Drops them when killed.",
            Counter = "Chase it or hit it from afar.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.25f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition Shaman = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Shaman,
            DisplayName = "Shaman",
            Id = "shaman",
            Ability = "Heals nearby enemies every 3 s.",
            Counter = "Kill it first.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.3f,
            MinimumSpawnDistance = 720f,
            MaximumSpawnDistance = 940f,
        };

        public static readonly SurvivorEnemyDefinition ShieldBearer = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.ShieldBearer,
            DisplayName = "Shield-bearer",
            Id = "shield_bearer",
            Ability = "Its shield blocks 80% of the damage from the front.",
            Counter = "Hit it from behind or with areas.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.45f,
            MinimumSpawnDistance = 720f,
            MaximumSpawnDistance = 940f,
        };

        public static readonly SurvivorEnemyDefinition Slime = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Slime,
            DisplayName = "Slime",
            Id = "slime",
            Ability = "Splits in two when killed, twice.",
            Counter = "Area spells.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.5f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition SlimeMedium = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.SlimeMedium,
            DisplayName = "Slime",
            Id = "slime",
            Tier = SurvivorEnemyTier.Fodder,
            SpawnWeight = 0.5f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition SlimeSmall = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.SlimeSmall,
            DisplayName = "Slime",
            Id = "slime",
            Tier = SurvivorEnemyTier.Fodder,
            SpawnWeight = 0.5f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition Spitter = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Spitter,
            DisplayName = "Spitter",
            Id = "spitter",
            Ability = "Keeps its distance and spits slow shots.",
            Counter = "Close in.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.6f,
            MinimumSpawnDistance = 720f,
            MaximumSpawnDistance = 940f,
        };

        public static readonly IReadOnlyList<SurvivorEnemyDefinition> All = new SurvivorEnemyDefinition[]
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
        };

        public static readonly IReadOnlyList<SurvivorEnemyDefinition> Summoned = new SurvivorEnemyDefinition[] { SurvivorEnemies.Skeleton };
    }
}
