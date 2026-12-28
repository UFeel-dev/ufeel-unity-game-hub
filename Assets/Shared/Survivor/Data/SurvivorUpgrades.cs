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
            Description = "+15% damage",
            FrenchDescription = "+15 % de dégâts",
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
            FrenchDescription = "+100 points",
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
            Description = "+10% move speed",
            FrenchDescription = "+10 % de vitesse",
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
            Description = "+5% chance of double damage",
            FrenchDescription = "+5 % de chances de dégâts doublés",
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
            Description = "+25% pickup range",
            FrenchDescription = "+25 % de ramassage",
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
            Description = "+20% orb pull",
            FrenchDescription = "+20 % d'attraction",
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
            Description = "+1 piercing",
            FrenchDescription = "+1 pénétration",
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
            Description = "-10% cooldown",
            FrenchDescription = "-10 % de recharge",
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
            Description = "Heal 2 hearts",
            FrenchDescription = "Soigne 2 cœurs",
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
            Description = "+15% area",
            FrenchDescription = "+15 % de zone",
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
            Description = "+15% projectile speed",
            FrenchDescription = "+15 % de vitesse des tirs",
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
            Description = SurvivorSpells.BlackHole.Description,
            FrenchDescription = SurvivorSpells.BlackHole.FrenchDescription,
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
            Description = SurvivorSpells.Blizzard.Description,
            FrenchDescription = SurvivorSpells.Blizzard.FrenchDescription,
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
            Description = SurvivorSpells.Cleaver.Description,
            FrenchDescription = SurvivorSpells.Cleaver.FrenchDescription,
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
            Description = SurvivorSpells.Confusion.Description,
            FrenchDescription = SurvivorSpells.Confusion.FrenchDescription,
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
            Description = SurvivorSpells.Dash.Description,
            FrenchDescription = SurvivorSpells.Dash.FrenchDescription,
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
            Description = SurvivorSpells.Decoy.Description,
            FrenchDescription = SurvivorSpells.Decoy.FrenchDescription,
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
            Description = SurvivorSpells.Echo.Description,
            FrenchDescription = SurvivorSpells.Echo.FrenchDescription,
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
            Description = SurvivorSpells.Grapple.Description,
            FrenchDescription = SurvivorSpells.Grapple.FrenchDescription,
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
            Description = SurvivorSpells.Haste.Description,
            FrenchDescription = SurvivorSpells.Haste.FrenchDescription,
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
            Description = SurvivorSpells.Leap.Description,
            FrenchDescription = SurvivorSpells.Leap.FrenchDescription,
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
            Description = SurvivorSpells.MeteorShower.Description,
            FrenchDescription = SurvivorSpells.MeteorShower.FrenchDescription,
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
            Description = SurvivorSpells.Scythe.Description,
            FrenchDescription = SurvivorSpells.Scythe.FrenchDescription,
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
            Description = SurvivorSpells.ShadowStep.Description,
            FrenchDescription = SurvivorSpells.ShadowStep.FrenchDescription,
            Rarity = SurvivorUpgradeRarity.Epic,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "shadow_step" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockMend = new SurvivorUpgradeDefinition
        {
            Id = "unlock_mend",
            DisplayName = "Mend",
            FrenchDisplayName = "Soin",
            Description = SurvivorSpells.Mend.Description,
            FrenchDescription = SurvivorSpells.Mend.FrenchDescription,
            Rarity = SurvivorUpgradeRarity.Rare,
            Effect = new SurvivorUnlockSpellUpgradeEffect { Spell = "mend" },
            MaximumStacks = 1,
            ChoiceWeight = 1f,
        };

        public static readonly SurvivorUpgradeDefinition UnlockShield = new SurvivorUpgradeDefinition
        {
            Id = "unlock_shield",
            DisplayName = "Shield",
            FrenchDisplayName = "Bouclier",
            Description = SurvivorSpells.Shield.Description,
            FrenchDescription = SurvivorSpells.Shield.FrenchDescription,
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
            Description = SurvivorSpells.Shockwave.Description,
            FrenchDescription = SurvivorSpells.Shockwave.FrenchDescription,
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
            Description = SurvivorSpells.Silence.Description,
            FrenchDescription = SurvivorSpells.Silence.FrenchDescription,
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
            Description = SurvivorSpells.SlowTime.Description,
            FrenchDescription = SurvivorSpells.SlowTime.FrenchDescription,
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
            Description = SurvivorSpells.Teleport.Description,
            FrenchDescription = SurvivorSpells.Teleport.FrenchDescription,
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
            Description = SurvivorSpells.Thrust.Description,
            FrenchDescription = SurvivorSpells.Thrust.FrenchDescription,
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
            Description = SurvivorSpells.ToxicCloud.Description,
            FrenchDescription = SurvivorSpells.ToxicCloud.FrenchDescription,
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
            Description = SurvivorSpells.Whirlwind.Description,
            FrenchDescription = SurvivorSpells.Whirlwind.FrenchDescription,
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
            Description = "+1 max heart",
            FrenchDescription = "+1 cœur max",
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
            SurvivorUpgrades.UnlockMend,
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
