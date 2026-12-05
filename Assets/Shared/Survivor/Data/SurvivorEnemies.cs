using System.Collections.Generic;

namespace GameHub.Survivor
{
    public static class SurvivorEnemies
    {
        public static readonly SurvivorEnemyDefinition Bat = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Bat,
            DisplayName = "Bat",
            FrenchDisplayName = "Chauve-souris",
            Id = "bat",
            Ability = "Fast and fragile, comes in flocks.",
            FrenchAbility = "Rapide et fragile, arrive en nuée.",
            Counter = "Area and control spells.",
            FrenchCounter = "Sorts de zone et de contrôle.",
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
            FrenchDisplayName = "Gros poursuivant",
            Id = "big_chaser",
            Ability = "Calls a chaser every 10 s.",
            FrenchAbility = "Appelle un chasseur toutes les 10 s.",
            Counter = "Kill it early.",
            FrenchCounter = "Tuez-le vite.",
            Tier = SurvivorEnemyTier.Heavy,
            DeathCue = "EnemyDeathBig",
            SpawnWeight = 0.25f,
        };

        public static readonly SurvivorEnemyDefinition Blinker = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Blinker,
            DisplayName = "Blinker",
            FrenchDisplayName = "Clignoteur",
            Id = "blinker",
            Ability = "Teleports next to you, then slashes.",
            FrenchAbility = "Se téléporte près de vous, puis frappe.",
            Counter = "Dodge or shield.",
            FrenchCounter = "Esquive ou bouclier.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.4f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition Bomber = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Bomber,
            DisplayName = "Bomber",
            FrenchDisplayName = "Kamikaze",
            Id = "bomber",
            Ability = "Runs in and explodes after a short fuse. The blast hurts enemies too.",
            FrenchAbility = "Fonce et explose après une courte mèche. L'explosion blesse aussi les ennemis.",
            Counter = "Kill it early or dodge.",
            FrenchCounter = "Tuez-le tôt ou esquivez.",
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
            FrenchDisplayName = "Wyrm de braise",
            Id = "ember_wyrm",
            Ability = "Fire spirals, lava pools and a sweeping breath.",
            FrenchAbility = "Spirales de feu, mares de lave et souffle balayant.",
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
            FrenchDisplayName = "Gardien du bosquet",
            Id = "grove_warden",
            Ability = "Slams the ground, summons chasers and charges.",
            FrenchAbility = "Frappe le sol, invoque des chasseurs et charge.",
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
            FrenchDisplayName = "Clone de liche",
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
            FrenchDisplayName = "Liche du néant",
            Id = "void_lich",
            Ability = "Teleports, fires homing orbs, summons clones and shrinks a safe ring.",
            FrenchAbility = "Se téléporte, lance des orbes chercheurs, invoque des clones et resserre un cercle.",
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
            FrenchDisplayName = "Brute",
            Id = "brute",
            Ability = "Stops, aims, then charges in a line.",
            FrenchAbility = "S'arrête, vise, puis charge en ligne droite.",
            Counter = "Step aside.",
            FrenchCounter = "Écartez-vous.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.6f,
            MinimumSpawnDistance = 720f,
            MaximumSpawnDistance = 940f,
        };

        public static readonly SurvivorEnemyDefinition ExampleChaser = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.ExampleChaserEnemy,
            DisplayName = "Chaser",
            FrenchDisplayName = "Poursuivant",
            Id = "chaser",
            Ability = "Runs straight at you.",
            FrenchAbility = "Fonce droit sur vous.",
            Tier = SurvivorEnemyTier.Fodder,
            SpawnWeight = 1f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition Lobber = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Lobber,
            DisplayName = "Lobber",
            FrenchDisplayName = "Mortier",
            Id = "lobber",
            Ability = "Lobs shells on a marked spot.",
            FrenchAbility = "Lance des obus sur une zone marquée.",
            Counter = "Keep moving.",
            FrenchCounter = "Restez en mouvement.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.35f,
            MinimumSpawnDistance = 740f,
            MaximumSpawnDistance = 960f,
        };

        public static readonly SurvivorEnemyDefinition Necromancer = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Necromancer,
            DisplayName = "Necromancer",
            FrenchDisplayName = "Nécromancien",
            Id = "necromancer",
            Ability = "Raises 3 skeletons every 5 s.",
            FrenchAbility = "Relève 3 squelettes toutes les 5 s.",
            Counter = "Kill it first.",
            FrenchCounter = "Tuez-le en premier.",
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
            FrenchDisplayName = "Squelette",
            Id = "skeleton",
            Ability = "Raised by necromancers. Runs at you.",
            FrenchAbility = "Relevé par les nécromanciens. Fonce sur vous.",
            Tier = SurvivorEnemyTier.Fodder,
            SpawnWeight = 1f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition OrbThief = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.OrbThief,
            DisplayName = "Orb thief",
            FrenchDisplayName = "Voleur d'orbes",
            Id = "orb_thief",
            Ability = "Steals XP orbs and flees. Drops them when killed.",
            FrenchAbility = "Vole les orbes d'XP et fuit. Les rend à sa mort.",
            Counter = "Chase it or hit it from afar.",
            FrenchCounter = "Poursuivez-le ou frappez de loin.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.25f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition Shaman = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Shaman,
            DisplayName = "Shaman",
            FrenchDisplayName = "Chaman",
            Id = "shaman",
            Ability = "Heals nearby enemies every 3 s.",
            FrenchAbility = "Soigne les ennemis proches toutes les 3 s.",
            Counter = "Kill it first.",
            FrenchCounter = "Tuez-le en premier.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.3f,
            MinimumSpawnDistance = 720f,
            MaximumSpawnDistance = 940f,
        };

        public static readonly SurvivorEnemyDefinition ShieldBearer = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.ShieldBearer,
            DisplayName = "Shield-bearer",
            FrenchDisplayName = "Porte-bouclier",
            Id = "shield_bearer",
            Ability = "Its shield blocks 80% of the damage from the front.",
            FrenchAbility = "Son bouclier bloque 80 % des dégâts de face.",
            Counter = "Hit it from behind or with areas.",
            FrenchCounter = "Frappez-le de dos ou en zone.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.45f,
            MinimumSpawnDistance = 720f,
            MaximumSpawnDistance = 940f,
        };

        public static readonly SurvivorEnemyDefinition Slime = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.Slime,
            DisplayName = "Slime",
            FrenchDisplayName = "Slime",
            Id = "slime",
            Ability = "Splits in two when killed, twice.",
            FrenchAbility = "Se divise en deux à sa mort, deux fois.",
            Counter = "Area spells.",
            FrenchCounter = "Sorts de zone.",
            Tier = SurvivorEnemyTier.Regular,
            SpawnWeight = 0.5f,
            MinimumSpawnDistance = 680f,
            MaximumSpawnDistance = 900f,
        };

        public static readonly SurvivorEnemyDefinition SlimeMedium = new SurvivorEnemyDefinition
        {
            Create = SurvivorScenes.SlimeMedium,
            DisplayName = "Slime",
            FrenchDisplayName = "Slime",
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
            FrenchDisplayName = "Slime",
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
            FrenchDisplayName = "Cracheur",
            Id = "spitter",
            Ability = "Keeps its distance and spits slow shots.",
            FrenchAbility = "Garde ses distances et crache des tirs lents.",
            Counter = "Close in.",
            FrenchCounter = "Rapprochez-vous.",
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
