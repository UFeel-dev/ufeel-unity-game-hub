using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorSpells
    {
        public static readonly SurvivorSpellDefinition ArcaneNova = new SurvivorSpellDefinition
        {
            Id = "arcane_nova",
            DisplayName = "Arcane Nova",
            FrenchDisplayName = "Nova",
            StartsUnlocked = true,
            EnglishCommandPhrases = new string[] { "arcane nova", "nova" },
            FrenchCommandPhrases = new string[] { "nova" },
            GermanCommandPhrases = new string[] { "arkane nova", "nova" },
            Effect = new SurvivorStrikeSpellEffect
            {
                Strike = SurvivorScenes.ArcaneNova,
                ActiveDuration = 0.24f,
                StartScale = 0.05f,
                Hit = new SurvivorHit { Damage = 1, ShakeStrength = 0.2f, RepulseStrength = 700f },
            },
            CooldownSeconds = 2f,
            Role = SurvivorSpellRole.Control,
            IconColor = new Rgba(0.35f, 0.72f, 1f),
            CastCue = "CastArcane",
            ImpactCue = "ImpactArcane",
        };

        public static readonly SurvivorSpellDefinition BlackHole = new SurvivorSpellDefinition
        {
            Id = "black_hole",
            DisplayName = "Black Hole",
            FrenchDisplayName = "Trou noir",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "black hole" },
            FrenchCommandPhrases = new string[] { "trou noir" },
            GermanCommandPhrases = new string[] { "schwarzes loch" },
            Effect = new SurvivorZoneSpellEffect
            {
                Zone = SurvivorScenes.BlackHole,
                AutoAimRange = 450f,
                CastDistance = 200f,
                Duration = 2.5f,
                PullSpeed = 280f,
                ExpirationHit = new SurvivorHit { ShakeStrength = 0.6f, Damage = 2, Statuses = new SurvivorStatus[] { SurvivorStatuses.Mark } },
            },
            CooldownSeconds = 14f,
            Role = SurvivorSpellRole.Control,
            IconColor = new Rgba(0.5f, 0.25f, 0.85f),
            CastCue = "CastVoid",
        };

        public static readonly SurvivorSpellDefinition Blizzard = new SurvivorSpellDefinition
        {
            Id = "blizzard",
            DisplayName = "Blizzard",
            FrenchDisplayName = "Blizzard",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "blizzard" },
            FrenchCommandPhrases = new string[] { "blizzard" },
            GermanCommandPhrases = new string[] { "blizzard" },
            Effect = new SurvivorZoneSpellEffect
            {
                Zone = SurvivorScenes.Blizzard,
                AutoAimRange = 450f,
                CastDistance = 160f,
                Duration = 4f,
                TickInterval = 1.25f,
                TickHit = new SurvivorHit { Damage = 1, Statuses = new SurvivorStatus[] { SurvivorStatuses.Chill } },
            },
            CooldownSeconds = 12f,
            Role = SurvivorSpellRole.Area,
            IconColor = new Rgba(0.6f, 0.85f, 1f),
            CastCue = "CastIce",
        };

        public static readonly SurvivorSpellDefinition Cleaver = new SurvivorSpellDefinition
        {
            Id = "cleaver",
            DisplayName = "Cleaver",
            FrenchDisplayName = "Hachoir",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "cleaver" },
            FrenchCommandPhrases = new string[] { "hachoir" },
            GermanCommandPhrases = new string[] { "hackbeil" },
            Effect = new SurvivorStrikeSpellEffect
            {
                Strike = SurvivorScenes.Cleaver,
                FollowCaster = true,
                AutoAimRange = 260f,
                Windup = 0.5f,
                ActiveDuration = 0.15f,
                Hit = new SurvivorHit
                {
                    ShakeStrength = 0.45f,
                    Damage = 6,
                    Statuses = new SurvivorStatus[] { SurvivorStatuses.Corrosion },
                },
            },
            CooldownSeconds = 9f,
            Role = SurvivorSpellRole.Damage,
            IconColor = new Rgba(0.7f, 0.25f, 0.15f),
            CastCue = "CastSlashHeavy",
            ImpactCue = "ImpactBlade",
        };

        public static readonly SurvivorSpellDefinition Confusion = new SurvivorSpellDefinition
        {
            Id = "confusion",
            DisplayName = "Confusion",
            FrenchDisplayName = "Confusion",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "confusion" },
            FrenchCommandPhrases = new string[] { "confusion" },
            GermanCommandPhrases = new string[] { "verwirrung" },
            Effect = new SurvivorStrikeSpellEffect
            {
                Strike = SurvivorScenes.Confusion,
                ActiveDuration = 0.25f,
                StartScale = 0.3f,
                Hit = new SurvivorHit { Statuses = new SurvivorStatus[] { SurvivorStatuses.Confusion } },
            },
            CooldownSeconds = 12f,
            Role = SurvivorSpellRole.Control,
            IconColor = new Rgba(1f, 0.5f, 0.9f),
            CastCue = "CastHex",
        };

        public static readonly SurvivorSpellDefinition Dash = new SurvivorSpellDefinition
        {
            Id = "dash",
            DisplayName = "Dash",
            FrenchDisplayName = "Ruée",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "dash" },
            FrenchCommandPhrases = new string[] { "ruée" },
            GermanCommandPhrases = new string[] { "ansturm" },
            Effect = new SurvivorDashSpellEffect
            {
                Distance = 240f,
                Duration = 0.18f,
                Invulnerable = true,
                AfterimageColor = new Rgba(0.4f, 0.95f, 0.8f, 0.6f),
            },
            CooldownSeconds = 3.5f,
            Role = SurvivorSpellRole.Mobility,
            IconColor = new Rgba(0.4f, 0.95f, 0.8f),
            CastCue = "CastDash",
        };

        public static readonly SurvivorSpellDefinition Decoy = new SurvivorSpellDefinition
        {
            Id = "decoy",
            DisplayName = "Decoy",
            FrenchDisplayName = "Leurre",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "decoy" },
            FrenchCommandPhrases = new string[] { "leurre" },
            GermanCommandPhrases = new string[] { "köder" },
            Effect = new SurvivorDecoySpellEffect
            {
                Decoy = SurvivorScenes.Decoy,
                Duration = 5f,
                Health = 5,
                AttractRadius = 450f,
                Explosion = new SurvivorStrikeSpellEffect
                {
                    Strike = SurvivorScenes.DecoyBlast,
                    ActiveDuration = 0.15f,
                    StartScale = 0.4f,
                    Hit = new SurvivorHit { ShakeStrength = 0.35f, Damage = 2, RepulseStrength = 400f },
                },
            },
            CooldownSeconds = 12f,
            Role = SurvivorSpellRole.Control,
            IconColor = new Rgba(0.45f, 0.95f, 0.85f),
            CastCue = "CastDecoy",
        };

        public static readonly SurvivorSpellDefinition Echo = new SurvivorSpellDefinition
        {
            Id = "echo",
            DisplayName = "Echo",
            FrenchDisplayName = "Écho",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "echo" },
            FrenchCommandPhrases = new string[] { "écho" },
            GermanCommandPhrases = new string[] { "echo" },
            Effect = new SurvivorEchoSpellEffect { DamageMultiplier = 0.5f },
            CooldownSeconds = 10f,
            Role = SurvivorSpellRole.Defense,
            IconColor = new Rgba(0.8f, 0.7f, 1f),
            CastCue = "CastEcho",
        };

        public static readonly SurvivorSpellDefinition AbsoluteZero = new SurvivorSpellDefinition
        {
            Id = "absolute_zero",
            DisplayName = "Absolute Zero",
            FrenchDisplayName = "Zéro absolu",
            StartsUnlocked = false,
            Effect = new SurvivorCompositeSpellEffect
            {
                Effects = new SurvivorSpellEffect[]
                {
                    new SurvivorGlobalStatusSpellEffect
                    {
                        Status = SurvivorStatuses.Freeze,
                        Hit = new SurvivorHit { Damage = 3, Statuses = new SurvivorStatus[] { SurvivorStatuses.Chill } },
                        Radius = 900f,
                        Flash = new Rgba(0.6f, 0.9f, 1f),
                    },
                    new SurvivorCastSpellEffect
                    {
                        Spell = SurvivorSpells.Blizzard,
                        DamageMultiplier = 1.5f,
                        AreaMultiplier = 1.6f,
                    },
                },
            },
            CooldownSeconds = 24f,
            IconColor = new Rgba(0.6f, 0.9f, 1f),
            Role = SurvivorSpellRole.Control,
            CastCue = "CastIce",
            ImpactCue = "ImpactIce",
        };

        public static readonly SurvivorSpellDefinition Fireball = new SurvivorSpellDefinition
        {
            Id = "fireball",
            DisplayName = "Fireball",
            FrenchDisplayName = "Boule de feu",
            StartsUnlocked = true,
            EnglishCommandPhrases = new string[] { "fireball" },
            FrenchCommandPhrases = new string[] { "boule de feu" },
            GermanCommandPhrases = new string[] { "feuerball" },
            Effect = new SurvivorProjectileSpellEffect
            {
                Projectile = SurvivorScenes.Fireball,
                SpawnOffset = 26f,
                AutoAimRange = 700f,
                Speed = 620f,
                Lifetime = 1.8f,
                MaxHits = 1,
                Hit = new SurvivorHit { Damage = 3, Statuses = new SurvivorStatus[] { SurvivorStatuses.Burn } },
            },
            CooldownSeconds = 1.5f,
            Role = SurvivorSpellRole.Damage,
            IconColor = new Rgba(1f, 0.44f, 0.12f),
            CastCue = "CastFire",
            ImpactCue = "ImpactFire",
        };

        public static readonly SurvivorSpellDefinition MeteorShower = new SurvivorSpellDefinition
        {
            Id = "meteor_shower",
            DisplayName = "Meteor Shower",
            FrenchDisplayName = "Pluie de météores",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "meteor shower" },
            FrenchCommandPhrases = new string[] { "pluie de météores" },
            GermanCommandPhrases = new string[] { "meteorschauer" },
            Effect = new SurvivorScatterSpellEffect
            {
                Strike = new SurvivorStrikeSpellEffect
                {
                    Strike = SurvivorScenes.Meteor,
                    Windup = 0.7f,
                    ActiveDuration = 0.1f,
                    Hit = new SurvivorHit
                    {
                        ShakeStrength = 0.3f,
                        Damage = 3,
                        Statuses = new SurvivorStatus[] { SurvivorStatuses.Burn },
                    },
                },
                Count = 6,
                Radius = 280f,
                Interval = 0.16f,
            },
            CooldownSeconds = 15f,
            Role = SurvivorSpellRole.Area,
            IconColor = new Rgba(1f, 0.55f, 0.2f),
            CastCue = "MeteorFall",
            ImpactCue = "MeteorImpact",
        };

        public static readonly SurvivorSpellDefinition Armageddon = new SurvivorSpellDefinition
        {
            Id = "armageddon",
            DisplayName = "Armageddon",
            FrenchDisplayName = "Armageddon",
            StartsUnlocked = false,
            Effect = new SurvivorCompositeSpellEffect
            {
                Effects = new SurvivorSpellEffect[]
                {
                    new SurvivorRepeatSpellEffect
                    {
                        Effect = new SurvivorCastSpellEffect
                        {
                            Spell = SurvivorSpells.MeteorShower,
                            DamageMultiplier = 2f,
                            AreaMultiplier = 1.3f,
                        },
                        Count = 2,
                        Interval = 0.6f,
                    },
                    new SurvivorRepeatSpellEffect
                    {
                        Effect = new SurvivorCastSpellEffect
                        {
                            Spell = SurvivorSpells.Fireball,
                            DamageMultiplier = 1.5f,
                            AreaMultiplier = 1f,
                        },
                        Count = 10,
                        Interval = 0.06f,
                    },
                },
            },
            CooldownSeconds = 18f,
            IconColor = new Rgba(1f, 0.35f, 0.1f),
            Role = SurvivorSpellRole.Area,
            CastCue = "MeteorFall",
            ImpactCue = "MeteorImpact",
        };

        public static readonly SurvivorSpellDefinition Whirlwind = new SurvivorSpellDefinition
        {
            Id = "whirlwind",
            DisplayName = "Whirlwind",
            FrenchDisplayName = "Tourbillon",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "whirlwind" },
            FrenchCommandPhrases = new string[] { "tourbillon" },
            GermanCommandPhrases = new string[] { "wirbelwind" },
            Effect = new SurvivorZoneSpellEffect
            {
                Zone = SurvivorScenes.Whirlwind,
                Duration = 1.2f,
                TickInterval = 0.4f,
                FollowCaster = true,
                TickHit = new SurvivorHit { Damage = 1, RepulseStrength = 120f },
            },
            CooldownSeconds = 6f,
            Role = SurvivorSpellRole.Area,
            IconColor = new Rgba(0.75f, 0.85f, 1f),
            CastCue = "CastWhirl",
        };

        public static readonly SurvivorSpellDefinition BladeCyclone = new SurvivorSpellDefinition
        {
            Id = "blade_cyclone",
            DisplayName = "Blade Cyclone",
            FrenchDisplayName = "Cyclone de lames",
            StartsUnlocked = false,
            Effect = new SurvivorCompositeSpellEffect
            {
                Effects = new SurvivorSpellEffect[]
                {
                    new SurvivorOrbitSpellEffect
                    {
                        Hit = new SurvivorHit { Damage = 4, Statuses = new SurvivorStatus[] { SurvivorStatuses.Corrosion } },
                        Blades = 6,
                        Radius = 120f,
                        AngularSpeed = 6f,
                        Duration = 5f,
                        BladeRadius = 26f,
                        HitInterval = 0.35f,
                        Color = new Rgba(0.85f, 0.95f, 1f),
                    },
                    new SurvivorCastSpellEffect
                    {
                        Spell = SurvivorSpells.Whirlwind,
                        DamageMultiplier = 1.5f,
                        AreaMultiplier = 1.4f,
                    },
                },
            },
            CooldownSeconds = 11f,
            IconColor = new Rgba(0.85f, 0.95f, 1f),
            Role = SurvivorSpellRole.Area,
            CastCue = "CastWhirl",
            ImpactCue = "ImpactBlade",
        };

        public static readonly SurvivorSpellDefinition Thrust = new SurvivorSpellDefinition
        {
            Id = "thrust",
            DisplayName = "Thrust",
            FrenchDisplayName = "Transpercer",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "thrust" },
            FrenchCommandPhrases = new string[] { "transpercer" },
            GermanCommandPhrases = new string[] { "stoß" },
            Effect = new SurvivorStrikeSpellEffect
            {
                Strike = SurvivorScenes.Thrust,
                AutoAimRange = 300f,
                ActiveDuration = 0.12f,
                Hit = new SurvivorHit { Damage = 3, Effects = new SurvivorHitEffect[] { SurvivorStatuses.ChainLightning } },
            },
            CooldownSeconds = 2.5f,
            Role = SurvivorSpellRole.Damage,
            IconColor = new Rgba(0.55f, 0.82f, 1f),
            CastCue = "CastSlashLight",
            ImpactCue = "ImpactBlade",
        };

        public static readonly SurvivorSpellDefinition CometLance = new SurvivorSpellDefinition
        {
            Id = "comet_lance",
            DisplayName = "Comet Lance",
            FrenchDisplayName = "Lance comète",
            StartsUnlocked = false,
            Effect = new SurvivorCompositeSpellEffect
            {
                Effects = new SurvivorSpellEffect[]
                {
                    new SurvivorCastSpellEffect { Spell = SurvivorSpells.Dash, DamageMultiplier = 1.5f, AreaMultiplier = 1f },
                    new SurvivorRepeatSpellEffect
                    {
                        Effect = new SurvivorCastSpellEffect { Spell = SurvivorSpells.Thrust, DamageMultiplier = 2f, AreaMultiplier = 1f },
                        Count = 5,
                        Interval = 0.07f,
                    },
                },
            },
            CooldownSeconds = 4.2f,
            IconColor = new Rgba(0.5f, 0.85f, 1f),
            Role = SurvivorSpellRole.Damage,
            CastCue = "CastDash",
            ImpactCue = "ImpactBlade",
        };

        public static readonly SurvivorSpellDefinition Leap = new SurvivorSpellDefinition
        {
            Id = "leap",
            DisplayName = "Leap",
            FrenchDisplayName = "Bondir",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "leap" },
            FrenchCommandPhrases = new string[] { "bondir" },
            GermanCommandPhrases = new string[] { "sprung" },
            Effect = new SurvivorDashSpellEffect
            {
                Distance = 240f,
                Duration = 0.45f,
                Invulnerable = true,
                AfterimageColor = new Rgba(0.95f, 0.8f, 0.5f, 0.5f),
                LandingStrike = new SurvivorStrikeSpellEffect
                {
                    Strike = SurvivorScenes.LeapImpact,
                    ActiveDuration = 0.12f,
                    Hit = new SurvivorHit { ShakeStrength = 0.4f, Damage = 2, RepulseStrength = 500f },
                },
            },
            CooldownSeconds = 8f,
            Role = SurvivorSpellRole.Area,
            IconColor = new Rgba(0.85f, 0.65f, 0.35f),
            CastCue = "CastLeap",
            ImpactCue = "ImpactQuake",
        };

        public static readonly SurvivorSpellDefinition Shockwave = new SurvivorSpellDefinition
        {
            Id = "shockwave",
            DisplayName = "Shockwave",
            FrenchDisplayName = "Onde de choc",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "shockwave" },
            FrenchCommandPhrases = new string[] { "onde de choc" },
            GermanCommandPhrases = new string[] { "schockwelle" },
            Effect = new SurvivorStrikeSpellEffect
            {
                Strike = SurvivorScenes.Shockwave,
                ActiveDuration = 0.2f,
                StartScale = 0.3f,
                Hit = new SurvivorHit
                {
                    ShakeStrength = 0.4f,
                    Damage = 1,
                    RepulseStrength = 250f,
                    Statuses = new SurvivorStatus[] { SurvivorStatuses.Stun },
                },
            },
            CooldownSeconds = 7f,
            Role = SurvivorSpellRole.Control,
            IconColor = new Rgba(0.95f, 0.85f, 0.55f),
            CastCue = "CastQuake",
        };

        public static readonly SurvivorSpellDefinition Earthshatter = new SurvivorSpellDefinition
        {
            Id = "earthshatter",
            DisplayName = "Earthshatter",
            FrenchDisplayName = "Brise-terre",
            StartsUnlocked = false,
            Effect = new SurvivorCompositeSpellEffect
            {
                Effects = new SurvivorSpellEffect[]
                {
                    new SurvivorCastSpellEffect { Spell = SurvivorSpells.Leap, DamageMultiplier = 2f, AreaMultiplier = 1.3f },
                    new SurvivorRepeatSpellEffect
                    {
                        Effect = new SurvivorCastSpellEffect
                        {
                            Spell = SurvivorSpells.Shockwave,
                            DamageMultiplier = 2f,
                            AreaMultiplier = 1.5f,
                        },
                        Count = 3,
                        Interval = 0.35f,
                    },
                },
            },
            CooldownSeconds = 10f,
            IconColor = new Rgba(0.9f, 0.7f, 0.4f),
            Role = SurvivorSpellRole.Area,
            CastCue = "CastQuake",
            ImpactCue = "ImpactQuake",
        };

        public static readonly SurvivorSpellDefinition ShadowStep = new SurvivorSpellDefinition
        {
            Id = "shadow_step",
            DisplayName = "Shadow Step",
            FrenchDisplayName = "Pas de l'ombre",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "shadow step" },
            FrenchCommandPhrases = new string[] { "pas de l'ombre" },
            GermanCommandPhrases = new string[] { "schattenschritt" },
            Effect = new SurvivorDashSpellEffect
            {
                Distance = 240f,
                Duration = 0.22f,
                Invulnerable = true,
                AfterimageColor = new Rgba(0.35f, 0.15f, 0.6f, 0.7f),
                TrailSpacing = 36f,
                Trail = new SurvivorZoneSpellEffect
                {
                    Zone = SurvivorScenes.ShadowTrail,
                    Duration = 1.5f,
                    TickInterval = 0.4f,
                    TickHit = new SurvivorHit { Damage = 1, Statuses = new SurvivorStatus[] { SurvivorStatuses.Mark } },
                },
            },
            CooldownSeconds = 7f,
            Role = SurvivorSpellRole.Mobility,
            IconColor = new Rgba(0.55f, 0.35f, 0.85f),
            CastCue = "CastShadow",
        };

        public static readonly SurvivorSpellDefinition PhantomLegion = new SurvivorSpellDefinition
        {
            Id = "phantom_legion",
            DisplayName = "Phantom Legion",
            FrenchDisplayName = "Légion fantôme",
            StartsUnlocked = false,
            Effect = new SurvivorCompositeSpellEffect
            {
                Effects = new SurvivorSpellEffect[]
                {
                    new SurvivorCastSpellEffect
                    {
                        Spell = SurvivorSpells.ShadowStep,
                        DamageMultiplier = 1.5f,
                        AreaMultiplier = 1f,
                    },
                    new SurvivorRepeatSpellEffect
                    {
                        Effect = new SurvivorCastSpellEffect { Spell = SurvivorSpells.Decoy, DamageMultiplier = 2f, AreaMultiplier = 1f },
                        Count = 3,
                        Interval = 0.25f,
                    },
                },
            },
            CooldownSeconds = 14f,
            IconColor = new Rgba(0.55f, 0.35f, 0.85f),
            Role = SurvivorSpellRole.Control,
            CastCue = "CastShadow",
        };

        public static readonly SurvivorSpellDefinition ToxicCloud = new SurvivorSpellDefinition
        {
            Id = "toxic_cloud",
            DisplayName = "Toxic Cloud",
            FrenchDisplayName = "Nuage toxique",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "toxic cloud" },
            FrenchCommandPhrases = new string[] { "nuage toxique" },
            GermanCommandPhrases = new string[] { "giftwolke" },
            Effect = new SurvivorZoneSpellEffect
            {
                Zone = SurvivorScenes.ToxicCloud,
                AutoAimRange = 450f,
                CastDistance = 140f,
                Duration = 6f,
                TickInterval = 1.5f,
                DriftSpeed = 45f,
                TickHit = new SurvivorHit { Statuses = new SurvivorStatus[] { SurvivorStatuses.Poison } },
            },
            CooldownSeconds = 11f,
            Role = SurvivorSpellRole.Area,
            IconColor = new Rgba(0.5f, 1f, 0.35f),
            CastCue = "CastPoison",
        };

        public static readonly SurvivorSpellDefinition PlagueVortex = new SurvivorSpellDefinition
        {
            Id = "plague_vortex",
            DisplayName = "Plague Vortex",
            FrenchDisplayName = "Vortex de peste",
            StartsUnlocked = false,
            Effect = new SurvivorCompositeSpellEffect
            {
                Effects = new SurvivorSpellEffect[]
                {
                    new SurvivorCastSpellEffect
                    {
                        Spell = SurvivorSpells.BlackHole,
                        DamageMultiplier = 2f,
                        AreaMultiplier = 1.3f,
                    },
                    new SurvivorCastSpellEffect
                    {
                        Spell = SurvivorSpells.ToxicCloud,
                        DamageMultiplier = 2f,
                        AreaMultiplier = 1.6f,
                    },
                },
            },
            CooldownSeconds = 17f,
            IconColor = new Rgba(0.5f, 0.9f, 0.35f),
            Role = SurvivorSpellRole.Area,
            CastCue = "CastVoid",
        };

        public static readonly SurvivorSpellDefinition Grapple = new SurvivorSpellDefinition
        {
            Id = "grapple",
            DisplayName = "Grapple",
            FrenchDisplayName = "Grappin",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "grapple" },
            FrenchCommandPhrases = new string[] { "grappin" },
            GermanCommandPhrases = new string[] { "enterhaken" },
            Effect = new SurvivorGrappleSpellEffect
            {
                Mode = SurvivorGrappleMode.PullCaster,
                Range = 420f,
                StopDistance = 40f,
                PullDuration = 0.25f,
                Hit = new SurvivorHit { Damage = 2 },
            },
            CooldownSeconds = 5f,
            Role = SurvivorSpellRole.Mobility,
            IconColor = new Rgba(0.85f, 0.75f, 0.55f),
            CastCue = "CastGrapple",
            ImpactCue = "ImpactBlade",
        };

        public static readonly SurvivorSpellDefinition Scythe = new SurvivorSpellDefinition
        {
            Id = "scythe",
            DisplayName = "Scythe",
            FrenchDisplayName = "Coup de faux",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "scythe" },
            FrenchCommandPhrases = new string[] { "coup de faux" },
            GermanCommandPhrases = new string[] { "sense" },
            Effect = new SurvivorStrikeSpellEffect
            {
                Strike = SurvivorScenes.Scythe,
                FollowCaster = true,
                AutoAimRange = 220f,
                ActiveDuration = 0.2f,
                StartScale = 0.8f,
                Hit = new SurvivorHit
                {
                    Damage = 2,
                    Statuses = new SurvivorStatus[] { SurvivorStatuses.Bleed },
                    Effects = new SurvivorHitEffect[] { new SurvivorLifeStealHitEffect { HealingPerDamage = 0.15f } },
                },
            },
            CooldownSeconds = 6f,
            Role = SurvivorSpellRole.Damage,
            IconColor = new Rgba(0.75f, 0.2f, 0.3f),
            CastCue = "CastSlashHeavy",
            ImpactCue = "ImpactBlade",
        };

        public static readonly SurvivorSpellDefinition ReapersHarvest = new SurvivorSpellDefinition
        {
            Id = "reapers_harvest",
            DisplayName = "Reaper's Harvest",
            FrenchDisplayName = "Moisson de la faucheuse",
            StartsUnlocked = false,
            Effect = new SurvivorCompositeSpellEffect
            {
                Effects = new SurvivorSpellEffect[]
                {
                    new SurvivorCastSpellEffect { Spell = SurvivorSpells.Grapple, DamageMultiplier = 1.5f, AreaMultiplier = 1f },
                    new SurvivorRepeatSpellEffect
                    {
                        Effect = new SurvivorCastSpellEffect
                        {
                            Spell = SurvivorSpells.Scythe,
                            DamageMultiplier = 1.8f,
                            AreaMultiplier = 1.4f,
                        },
                        Count = 4,
                        Interval = 0.15f,
                    },
                },
            },
            CooldownSeconds = 7.2f,
            IconColor = new Rgba(0.8f, 0.2f, 0.35f),
            Role = SurvivorSpellRole.Damage,
            CastCue = "CastSlashHeavy",
            ImpactCue = "ImpactBlade",
        };

        public static readonly SurvivorSpellDefinition Haste = new SurvivorSpellDefinition
        {
            Id = "haste",
            DisplayName = "Haste",
            FrenchDisplayName = "Hâte",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "haste" },
            FrenchCommandPhrases = new string[] { "hâte" },
            GermanCommandPhrases = new string[] { "eile" },
            Effect = new SurvivorHasteSpellEffect { Duration = 5f, MoveSpeedMultiplier = 1.4f, CooldownRateMultiplier = 1.5f },
            CooldownSeconds = 15f,
            Role = SurvivorSpellRole.Defense,
            IconColor = new Rgba(1f, 0.9f, 0.35f),
            CastCue = "CastHaste",
        };

        public static readonly SurvivorSpellDefinition Shield = new SurvivorSpellDefinition
        {
            Id = "shield",
            DisplayName = "Shield",
            FrenchDisplayName = "Bouclier",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "shield" },
            FrenchCommandPhrases = new string[] { "bouclier" },
            GermanCommandPhrases = new string[] { "schild" },
            Effect = new SurvivorShieldSpellEffect { AbsorbedDamage = 3, Duration = 8f },
            CooldownSeconds = 16f,
            Role = SurvivorSpellRole.Defense,
            IconColor = new Rgba(0.45f, 0.8f, 1f),
            CastCue = "CastShield",
        };

        public static readonly SurvivorSpellDefinition Silence = new SurvivorSpellDefinition
        {
            Id = "silence",
            DisplayName = "Silence",
            FrenchDisplayName = "Silence",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "silence" },
            FrenchCommandPhrases = new string[] { "silence" },
            GermanCommandPhrases = new string[] { "stille" },
            Effect = new SurvivorStrikeSpellEffect
            {
                Strike = SurvivorScenes.Silence,
                ActiveDuration = 0.25f,
                StartScale = 0.3f,
                Hit = new SurvivorHit { Statuses = new SurvivorStatus[] { SurvivorStatuses.Silence } },
            },
            CooldownSeconds = 12f,
            Role = SurvivorSpellRole.Control,
            IconColor = new Rgba(0.7f, 0.7f, 0.78f),
            CastCue = "CastHex",
        };

        public static readonly SurvivorSpellDefinition SlowTime = new SurvivorSpellDefinition
        {
            Id = "slow_time",
            DisplayName = "Slow Time",
            FrenchDisplayName = "Ralenti",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "slow time" },
            FrenchCommandPhrases = new string[] { "ralenti" },
            GermanCommandPhrases = new string[] { "zeitlupe" },
            Effect = new SurvivorSlowTimeSpellEffect { Status = SurvivorStatuses.TimeSlow, Warp = SurvivorScenes.TimeWarp },
            CooldownSeconds = 20f,
            Role = SurvivorSpellRole.Control,
            IconColor = new Rgba(0.55f, 0.6f, 1f),
            CastCue = "CastSlowTime",
        };

        public static readonly SurvivorSpellDefinition Teleport = new SurvivorSpellDefinition
        {
            Id = "teleport",
            DisplayName = "Teleport",
            FrenchDisplayName = "Téléportation",
            StartsUnlocked = false,
            EnglishCommandPhrases = new string[] { "teleport" },
            FrenchCommandPhrases = new string[] { "téléportation" },
            GermanCommandPhrases = new string[] { "teleport" },
            Effect = new SurvivorTeleportSpellEffect
            {
                MaxDistance = 360f,
                EnemyStopDistance = 48f,
                Flash = new SurvivorStrikeSpellEffect
                {
                    Strike = SurvivorScenes.TeleportFlash,
                    ActiveDuration = 0.1f,
                    Hit = new SurvivorHit { RepulseStrength = 650f },
                },
            },
            CooldownSeconds = 6f,
            Role = SurvivorSpellRole.Mobility,
            IconColor = new Rgba(0.45f, 0.6f, 1f),
            CastCue = "CastTeleport",
            ImpactCue = "ImpactArcane",
        };

        public static readonly IReadOnlyList<SurvivorSpellDefinition> All = new SurvivorSpellDefinition[]
        {
            SurvivorSpells.Fireball,
            SurvivorSpells.Whirlwind,
            SurvivorSpells.Thrust,
            SurvivorSpells.Scythe,
            SurvivorSpells.Shockwave,
            SurvivorSpells.Cleaver,
            SurvivorSpells.ArcaneNova,
            SurvivorSpells.Blizzard,
            SurvivorSpells.BlackHole,
            SurvivorSpells.ToxicCloud,
            SurvivorSpells.MeteorShower,
            SurvivorSpells.Dash,
            SurvivorSpells.Teleport,
            SurvivorSpells.Leap,
            SurvivorSpells.Grapple,
            SurvivorSpells.ShadowStep,
            SurvivorSpells.Silence,
            SurvivorSpells.Confusion,
            SurvivorSpells.Shield,
            SurvivorSpells.Haste,
            SurvivorSpells.Decoy,
            SurvivorSpells.SlowTime,
            SurvivorSpells.Echo,
        };
    }
}
