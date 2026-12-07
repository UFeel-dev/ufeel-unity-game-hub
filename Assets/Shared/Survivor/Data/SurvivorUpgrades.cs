using System.Collections.Generic;

namespace GameHub.Survivor
{
    public static class SurvivorUpgrades
    {
        public static readonly SurvivorUpgradeDefinition ArcaneForce = new SurvivorUpgradeDefinition
        {
            Id = "arcane_force",
            DisplayName = "Arcane force",
            FrenchDisplayName = "Puissance magique",
            Description = "+15% damage to every spell",
            FrenchDescription = "+15 % de dégâts pour chaque sort",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.Damage, Amount = 0.15f },
            MaximumStacks = 8,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Rare,
        };

        public static readonly SurvivorUpgradeDefinition Bounty = new SurvivorUpgradeDefinition
        {
            Id = "bounty",
            DisplayName = "Bounty",
            FrenchDisplayName = "Prime",
            Description = "+100 score",
            FrenchDescription = "+100 points de score",
            Effect = new SurvivorScoreUpgradeEffect { Points = 100 },
            MaximumStacks = 100,
            ChoiceWeight = 1f,
            IsFallback = true,
        };

        public static readonly SurvivorUpgradeDefinition FleetFoot = new SurvivorUpgradeDefinition
        {
            Id = "fleet_foot",
            DisplayName = "Fleet foot",
            FrenchDisplayName = "Pied léger",
            Description = "Move 10% faster",
            FrenchDescription = "Augmente la vitesse de déplacement de 10 %",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.MoveSpeed, Amount = 0.1f },
            MaximumStacks = 5,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Common,
        };

        public static readonly SurvivorUpgradeDefinition LuckyStrike = new SurvivorUpgradeDefinition
        {
            Id = "lucky_strike",
            DisplayName = "Lucky strike",
            FrenchDisplayName = "Coup de chance",
            Description = "+5% chance to deal double damage",
            FrenchDescription = "+5 % de chances d'infliger des dégâts doublés",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.CriticalChance, Amount = 0.05f },
            MaximumStacks = 6,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Rare,
        };

        public static readonly SurvivorUpgradeDefinition Magnetism = new SurvivorUpgradeDefinition
        {
            Id = "magnetism",
            DisplayName = "Magnetism",
            FrenchDisplayName = "Magnétisme",
            Description = "Increase experience pickup range by 25%",
            FrenchDescription = "Augmente la portée de collecte d'expérience de 25 %",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.PickupRange, Amount = 0.25f },
            MaximumStacks = 5,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Common,
        };

        public static readonly SurvivorUpgradeDefinition OrbPull = new SurvivorUpgradeDefinition
        {
            Id = "orb_pull",
            DisplayName = "Quick Collection",
            FrenchDisplayName = "Collecte rapide",
            Description = "Increase experience orb pull speed by 20%",
            FrenchDescription = "Augmente la vitesse d'attraction des orbes de 20 %",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.OrbPull, Amount = 0.2f },
            MaximumStacks = 5,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Uncommon,
        };

        public static readonly SurvivorUpgradeDefinition Piercing = new SurvivorUpgradeDefinition
        {
            Id = "piercing",
            DisplayName = "Piercing Shot",
            FrenchDisplayName = "Tir perforant",
            Description = "Projectiles pass through one additional enemy",
            FrenchDescription = "Les projectiles traversent un ennemi supplémentaire",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.Piercing, Amount = 1f },
            MaximumStacks = 5,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Rare,
        };

        public static readonly SurvivorUpgradeDefinition QuickThinking = new SurvivorUpgradeDefinition
        {
            Id = "quick_thinking",
            DisplayName = "Quick thinking",
            FrenchDisplayName = "Réflexes rapides",
            Description = "Spell cooldowns are 10% shorter",
            FrenchDescription = "Les temps de recharge des sorts sont 10 % plus courts",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.CooldownReduction, Amount = 0.1f },
            MaximumStacks = 5,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Rare,
        };

        public static readonly SurvivorUpgradeDefinition SecondWind = new SurvivorUpgradeDefinition
        {
            Id = "second_wind",
            DisplayName = "Second wind",
            FrenchDisplayName = "Second souffle",
            Description = "Heal two hearts",
            FrenchDescription = "Soigne deux cœurs",
            Effect = new SurvivorHealUpgradeEffect { Healing = 2 },
            MaximumStacks = 100,
            ChoiceWeight = 1f,
            IsFallback = true,
        };

        public static readonly SurvivorUpgradeDefinition SpellArea = new SurvivorUpgradeDefinition
        {
            Id = "spell_area",
            DisplayName = "Expanded Arcana",
            FrenchDisplayName = "Magie amplifiée",
            Description = "Increase area spell radius by 15%",
            FrenchDescription = "Augmente le rayon des sorts de zone de 15 %",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.Area, Amount = 0.15f },
            MaximumStacks = 6,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Rare,
        };

        public static readonly SurvivorUpgradeDefinition SwiftProjectiles = new SurvivorUpgradeDefinition
        {
            Id = "swift_projectiles",
            DisplayName = "Swift Projectiles",
            FrenchDisplayName = "Projectiles rapides",
            Description = "Increase projectile speed by 15%",
            FrenchDescription = "Augmente la vitesse des projectiles de 15 %",
            Effect = new SurvivorStatUpgradeEffect { Stat = SurvivorStat.ProjectileSpeed, Amount = 0.15f },
            MaximumStacks = 6,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Uncommon,
        };

        public static readonly SurvivorUpgradeDefinition UnlockBlackHole = new SurvivorUpgradeDefinition
        {
            Id = "unlock_black_hole",
            DisplayName = "Black Hole",
            FrenchDisplayName = "Trou noir",
            Description = "New spell. Say \"black hole\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « trou noir » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Epic,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "black_hole" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockBlizzard = new SurvivorUpgradeDefinition
        {
            Id = "unlock_blizzard",
            DisplayName = "Blizzard",
            FrenchDisplayName = "Blizzard",
            Description = "New spell. Say \"blizzard\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « blizzard » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "blizzard" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockCleaver = new SurvivorUpgradeDefinition
        {
            Id = "unlock_cleaver",
            DisplayName = "Cleaver",
            FrenchDisplayName = "Hachoir",
            Description = "New spell. Say \"cleaver\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « hachoir » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Epic,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "cleaver" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockConfusion = new SurvivorUpgradeDefinition
        {
            Id = "unlock_confusion",
            DisplayName = "Confusion",
            FrenchDisplayName = "Confusion",
            Description = "New spell. Say \"confusion\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « confusion » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Epic,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "confusion" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockDash = new SurvivorUpgradeDefinition
        {
            Id = "unlock_dash",
            DisplayName = "Dash",
            FrenchDisplayName = "Ruée",
            Description = "New spell. Say \"dash\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « ruée » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Uncommon,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "dash" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockDecoy = new SurvivorUpgradeDefinition
        {
            Id = "unlock_decoy",
            DisplayName = "Decoy",
            FrenchDisplayName = "Leurre",
            Description = "New spell. Say \"decoy\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « leurre » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "decoy" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockEcho = new SurvivorUpgradeDefinition
        {
            Id = "unlock_echo",
            DisplayName = "Echo",
            FrenchDisplayName = "Écho",
            Description = "New spell. Say \"echo\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « écho » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Legendary,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "echo" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockGrapple = new SurvivorUpgradeDefinition
        {
            Id = "unlock_grapple",
            DisplayName = "Grapple",
            FrenchDisplayName = "Grappin",
            Description = "New spell. Say \"grapple\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « grappin » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Uncommon,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "grapple" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockHaste = new SurvivorUpgradeDefinition
        {
            Id = "unlock_haste",
            DisplayName = "Haste",
            FrenchDisplayName = "Hâte",
            Description = "New spell. Say \"haste\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « hâte » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "haste" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockLeap = new SurvivorUpgradeDefinition
        {
            Id = "unlock_leap",
            DisplayName = "Leap",
            FrenchDisplayName = "Bondir",
            Description = "New spell. Say \"leap\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « bondir » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "leap" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockMeteorShower = new SurvivorUpgradeDefinition
        {
            Id = "unlock_meteor_shower",
            DisplayName = "Meteor Shower",
            FrenchDisplayName = "Pluie de météores",
            Description = "New spell. Say \"meteor shower\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « pluie de météores » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Legendary,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "meteor_shower" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockScythe = new SurvivorUpgradeDefinition
        {
            Id = "unlock_scythe",
            DisplayName = "Scythe",
            FrenchDisplayName = "Coup de faux",
            Description = "New spell. Say \"scythe\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « coup de faux » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "scythe" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockShadowStep = new SurvivorUpgradeDefinition
        {
            Id = "unlock_shadow_step",
            DisplayName = "Shadow Step",
            FrenchDisplayName = "Pas de l'ombre",
            Description = "New spell. Say \"shadow step\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « pas de l'ombre » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Epic,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "shadow_step" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockShield = new SurvivorUpgradeDefinition
        {
            Id = "unlock_shield",
            DisplayName = "Shield",
            FrenchDisplayName = "Bouclier",
            Description = "New spell. Say \"shield\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « bouclier » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "shield" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockShockwave = new SurvivorUpgradeDefinition
        {
            Id = "unlock_shockwave",
            DisplayName = "Shockwave",
            FrenchDisplayName = "Onde de choc",
            Description = "New spell. Say \"shockwave\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « onde de choc » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "shockwave" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockSilence = new SurvivorUpgradeDefinition
        {
            Id = "unlock_silence",
            DisplayName = "Silence",
            FrenchDisplayName = "Silence",
            Description = "New spell. Say \"silence\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « silence » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Uncommon,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "silence" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockSlowTime = new SurvivorUpgradeDefinition
        {
            Id = "unlock_slow_time",
            DisplayName = "Slow Time",
            FrenchDisplayName = "Ralenti",
            Description = "New spell. Say \"slow time\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « ralenti » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Epic,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "slow_time" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockTeleport = new SurvivorUpgradeDefinition
        {
            Id = "unlock_teleport",
            DisplayName = "Teleport",
            FrenchDisplayName = "Téléportation",
            Description = "New spell. Say \"teleport\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « téléportation » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "teleport" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockThrust = new SurvivorUpgradeDefinition
        {
            Id = "unlock_thrust",
            DisplayName = "Thrust",
            FrenchDisplayName = "Transpercer",
            Description = "New spell. Say \"thrust\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « transpercer » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Uncommon,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "thrust" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockToxicCloud = new SurvivorUpgradeDefinition
        {
            Id = "unlock_toxic_cloud",
            DisplayName = "Toxic Cloud",
            FrenchDisplayName = "Nuage toxique",
            Description = "New spell. Say \"toxic cloud\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « nuage toxique » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "toxic_cloud" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockWhirlwind = new SurvivorUpgradeDefinition
        {
            Id = "unlock_whirlwind",
            DisplayName = "Whirlwind",
            FrenchDisplayName = "Tourbillon",
            Description = "New spell. Say \"whirlwind\" to cast it.",
            FrenchDescription = "Nouveau sort. Dites « tourbillon » pour le lancer.",
            Rarity = SurvivorUpgradeRarity.Uncommon,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "whirlwind" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition Vitality = new SurvivorUpgradeDefinition
        {
            Id = "vitality",
            DisplayName = "Vitality",
            FrenchDisplayName = "Vitalité",
            Description = "Gain one maximum heart",
            FrenchDescription = "Ajoute un cœur à la santé maximale",
            Effect = new SurvivorVitalityUpgradeEffect { HealthIncrease = 1 },
            MaximumStacks = 5,
            ChoiceWeight = 1f,
            Rarity = SurvivorUpgradeRarity.Uncommon,
        };

        public static readonly IReadOnlyList<SurvivorUpgradeDefinition> All = new SurvivorUpgradeDefinition[]
        {
            SurvivorUpgrades.ArcaneForce,
            SurvivorUpgrades.QuickThinking,
            SurvivorUpgrades.FleetFoot,
            SurvivorUpgrades.Vitality,
            SurvivorUpgrades.Magnetism,
            SurvivorUpgrades.OrbPull,
            SurvivorUpgrades.SpellArea,
            SurvivorUpgrades.SwiftProjectiles,
            SurvivorUpgrades.Piercing,
            SurvivorUpgrades.UnlockWhirlwind,
            SurvivorUpgrades.UnlockThrust,
            SurvivorUpgrades.UnlockScythe,
            SurvivorUpgrades.UnlockShockwave,
            SurvivorUpgrades.UnlockCleaver,
            SurvivorUpgrades.UnlockBlizzard,
            SurvivorUpgrades.UnlockBlackHole,
            SurvivorUpgrades.UnlockToxicCloud,
            SurvivorUpgrades.UnlockMeteorShower,
            SurvivorUpgrades.UnlockDash,
            SurvivorUpgrades.UnlockTeleport,
            SurvivorUpgrades.UnlockLeap,
            SurvivorUpgrades.UnlockGrapple,
            SurvivorUpgrades.UnlockShadowStep,
            SurvivorUpgrades.UnlockSilence,
            SurvivorUpgrades.UnlockConfusion,
            SurvivorUpgrades.UnlockShield,
            SurvivorUpgrades.UnlockHaste,
            SurvivorUpgrades.UnlockDecoy,
            SurvivorUpgrades.UnlockSlowTime,
            SurvivorUpgrades.UnlockEcho,
            SurvivorUpgrades.SecondWind,
            SurvivorUpgrades.Bounty,
            SurvivorUpgrades.LuckyStrike,
        };
    }
}
