using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorScenes
    {
        private static readonly SurvivorEmitter BlackHoleSuction = new SurvivorEmitter
        {
            Amount = 70,
            Lifetime = 0.7f,
            Additive = true,
            EmissionShape = SurvivorEmissionShape.Ring,
            EmissionRadius = 170f,
            Gravity = new Vector2(0f, 0f),
            RadialAccelMin = -420f,
            RadialAccelMax = -300f,
            TangentialAccelMin = 80f,
            TangentialAccelMax = 140f,
            ScaleMin = 0.06f,
            ScaleMax = 0.12f,
            RampOffsets = new[] { 0f, 0.3f, 1f },
            RampColors = new[] { new Rgba(0.8f, 0.6f, 1f, 0f), new Rgba(0.8f, 0.6f, 1f, 0.9f), new Rgba(0.4f, 0.1f, 0.8f, 0f) },
        };

        private static readonly SurvivorEmitter BlizzardSnow = new SurvivorEmitter
        {
            Amount = 80,
            Lifetime = 1.4f,
            Additive = true,
            EmissionShape = SurvivorEmissionShape.Disk,
            EmissionRadius = 150f,
            Direction = new Vector2(0.35f, 1f),
            SpreadDegrees = 12f,
            Gravity = new Vector2(0f, 30f),
            VelocityMin = 40f,
            VelocityMax = 80f,
            ScaleMin = 0.05f,
            ScaleMax = 0.12f,
            RampOffsets = new[] { 0f, 0.2f, 1f },
            RampColors = new[] { new Rgba(1f, 1f, 1f, 0f), new Rgba(0.95f, 0.98f, 1f, 0.9f), new Rgba(0.8f, 0.9f, 1f, 0f) },
        };

        private static readonly SurvivorEmitter DecoyShimmer = new SurvivorEmitter
        {
            Amount = 14,
            Lifetime = 0.8f,
            Additive = true,
            EmissionShape = SurvivorEmissionShape.Disk,
            EmissionRadius = 14f,
            Direction = new Vector2(0f, -1f),
            SpreadDegrees = 20f,
            Gravity = new Vector2(0f, -30f),
            VelocityMin = 10f,
            VelocityMax = 30f,
            ScaleMin = 0.06f,
            ScaleMax = 0.12f,
            RampOffsets = new[] { 0f, 0.3f, 1f },
            RampColors = new[] { new Rgba(0.5f, 1f, 0.9f, 0f), new Rgba(0.5f, 1f, 0.9f, 0.8f), new Rgba(0.4f, 0.8f, 1f, 0f) },
        };

        private static readonly SurvivorEmitter FireballEmbers = new SurvivorEmitter
        {
            Amount = 32,
            Lifetime = 0.45f,
            Additive = true,
            EmissionShape = SurvivorEmissionShape.Disk,
            EmissionRadius = 6f,
            Direction = new Vector2(-1f, 0f),
            SpreadDegrees = 25f,
            Gravity = new Vector2(0f, 0f),
            VelocityMin = 20f,
            VelocityMax = 60f,
            ScaleMin = 0.12f,
            ScaleMax = 0.22f,
            RampOffsets = new[] { 0f, 0.4f, 1f },
            RampColors = new[] { new Rgba(1f, 0.95f, 0.6f), new Rgba(1f, 0.5f, 0.12f, 0.8f), new Rgba(0.6f, 0.1f, 0.05f, 0f) },
        };

        private static readonly SurvivorEmitter ShadowTrailWisps = new SurvivorEmitter
        {
            Amount = 10,
            Lifetime = 0.8f,
            Additive = false,
            EmissionShape = SurvivorEmissionShape.Disk,
            EmissionRadius = 22f,
            Direction = new Vector2(0f, -1f),
            SpreadDegrees = 25f,
            Gravity = new Vector2(0f, -30f),
            VelocityMin = 10f,
            VelocityMax = 25f,
            ScaleMin = 0.12f,
            ScaleMax = 0.24f,
            RampOffsets = new[] { 0f, 1f },
            RampColors = new[] { new Rgba(0.45f, 0.25f, 0.7f, 0.8f), new Rgba(0.1f, 0.02f, 0.2f, 0f) },
        };

        private static readonly SurvivorEmitter ShockwaveDebris = new SurvivorEmitter
        {
            Amount = 28,
            Lifetime = 0.5f,
            OneShot = true,
            Additive = false,
            EmissionShape = SurvivorEmissionShape.Disk,
            EmissionRadius = 20f,
            SpreadDegrees = 180f,
            Gravity = new Vector2(0f, 0f),
            VelocityMin = 160f,
            VelocityMax = 280f,
            DampingMin = 300f,
            DampingMax = 400f,
            ScaleMin = 0.1f,
            ScaleMax = 0.2f,
            RampOffsets = new[] { 0f, 1f },
            RampColors = new[] { new Rgba(0.85f, 0.75f, 0.5f), new Rgba(0.6f, 0.5f, 0.3f, 0f) },
        };

        private static readonly SurvivorEmitter ToxicCloudBubbles = new SurvivorEmitter
        {
            Amount = 40,
            Lifetime = 1.4f,
            Additive = false,
            EmissionShape = SurvivorEmissionShape.Disk,
            EmissionRadius = 100f,
            Direction = new Vector2(0f, -1f),
            SpreadDegrees = 30f,
            Gravity = new Vector2(0f, -20f),
            VelocityMin = 5f,
            VelocityMax = 20f,
            ScaleMin = 0.1f,
            ScaleMax = 0.28f,
            RampOffsets = new[] { 0f, 0.3f, 1f },
            RampColors = new[] { new Rgba(0.6f, 1f, 0.4f, 0f), new Rgba(0.6f, 1f, 0.4f, 0.7f), new Rgba(0.4f, 0.8f, 0.2f, 0f) },
        };

        private static readonly SurvivorEmitter WhirlwindGusts = new SurvivorEmitter
        {
            Amount = 36,
            Lifetime = 0.5f,
            Additive = true,
            EmissionShape = SurvivorEmissionShape.Ring,
            EmissionRadius = 95f,
            Gravity = new Vector2(0f, 0f),
            VelocityMin = 0f,
            VelocityMax = 10f,
            TangentialAccelMin = 260f,
            TangentialAccelMax = 320f,
            ScaleMin = 0.08f,
            ScaleMax = 0.16f,
            RampOffsets = new[] { 0f, 1f },
            RampColors = new[] { new Rgba(0.9f, 0.95f, 1f, 0.8f), new Rgba(0.7f, 0.85f, 1f, 0f) },
        };

        public static Bat Bat() => new Bat
        {
            ExperienceReward = 1,
            ContactDamageRadius = 22f,
            StatusRingRadius = 14f,
            BodyRadius = 9f,
            Health = new SurvivorHealth { StartingMaxHealth = 1 },
            Visual = new SurvivorPart("Bat")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -4f), new Vector2(12f, -10f), new Vector2(8f, 2f), new Vector2(0f, 6f), new Vector2(-8f, 2f), new Vector2(-12f, -10f) }, new Rgba(0.6f, 0.35f, 0.85f)),
                        Children =
                        {
                            new SurvivorPart("Eyes")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-3f, -2f), new Vector2(3f, -2f), new Vector2(0f, 1f) }, new Rgba(1f, 0.85f, 0.3f)),
                            },
                        },
                    },
                },
            },
        };

        public static BigChaser BigChaser() => new BigChaser
        {
            Scale = new Vector2(2f, 2f),
            Speed = 40f,
            Enemy = SurvivorEnemies.ExampleChaser,
            ExperienceReward = 5,
            ContactDamage = 2,
            ContactDamageRadius = 34f,
            BodyRadius = 15f,
            Health = new SurvivorHealth { StartingMaxHealth = 16, RegenerationInterval = 2f },
            Visual = new SurvivorPart("BigChaser")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -15f), new Vector2(13f, -7f), new Vector2(13f, 7f), new Vector2(0f, 15f), new Vector2(-13f, 7f), new Vector2(-13f, -7f) }, new Rgba(0.9414396f, 0.00022082389f, 0.81465334f)),
                        Children =
                        {
                            new SurvivorPart("Body2")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -3.75f), new Vector2(3.25f, -1.75f), new Vector2(3.25f, 1.75f), new Vector2(0f, 3.75f), new Vector2(-3.25f, 1.75f), new Vector2(-3.25f, -1.75f) }, Rgba.White),
                            },
                        },
                    },
                },
            },
        };

        public static Blinker Blinker() => new Blinker
        {
            ExperienceReward = 3,
            ContactDamageRadius = 28f,
            StatusRingRadius = 20f,
            BodyRadius = 13f,
            Health = new SurvivorHealth { StartingMaxHealth = 6 },
            Visual = new SurvivorPart("Blinker")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -16f), new Vector2(10f, 0f), new Vector2(0f, 16f), new Vector2(-10f, 0f) }, new Rgba(0.3f, 0.85f, 0.95f)),
                        Children =
                        {
                            new SurvivorPart("Core")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -6f), new Vector2(4f, 0f), new Vector2(0f, 6f), new Vector2(-4f, 0f) }, new Rgba(0.9f, 1f, 1f)),
                            },
                        },
                    },
                },
            },
        };

        public static Bomber Bomber() => new Bomber
        {
            ExperienceReward = 2,
            ContactDamageRadius = 26f,
            StatusRingRadius = 20f,
            BodyRadius = 13f,
            Health = new SurvivorHealth { StartingMaxHealth = 2 },
            Visual = new SurvivorPart("Bomber")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -14f), new Vector2(10f, -10f), new Vector2(14f, 0f), new Vector2(10f, 10f), new Vector2(0f, 14f), new Vector2(-10f, 10f), new Vector2(-14f, 0f), new Vector2(-10f, -10f) }, new Rgba(1f, 0.55f, 0.15f)),
                    },
                    new SurvivorPart("Fuse")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(-2f, -14f), new Vector2(2f, -14f), new Vector2(3f, -21f), new Vector2(-1f, -22f) }, new Rgba(0.15f, 0.1f, 0.08f)),
                    },
                    new SurvivorPart("Spark")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(1f, -25f), new Vector2(4f, -22f), new Vector2(1f, -19f), new Vector2(-2f, -22f) }, new Rgba(1f, 0.95f, 0.4f)),
                    },
                },
            },
        };

        public static EmberWyrm EmberWyrm() => new EmberWyrm
        {
            ExperienceReward = 50,
            ContactDamageRadius = 54f,
            StatusRingRadius = 44f,
            KnockbackResistance = 0.95f,
            ContactDamage = 2,
            BodyRadius = 36f,
            Look = new EmberWyrmLook(),
            Health = new SurvivorHealth { StartingMaxHealth = 600 },
        };

        public static GroveWarden GroveWarden() => new GroveWarden
        {
            ExperienceReward = 50,
            ContactDamageRadius = 56f,
            StatusRingRadius = 46f,
            KnockbackResistance = 0.95f,
            ContactDamage = 2,
            Minion = SurvivorEnemies.ExampleChaser,
            BodyRadius = 38f,
            Look = new GroveWardenLook(),
            Health = new SurvivorHealth { StartingMaxHealth = 600 },
        };

        public static Spitter LichClone() => new Spitter
        {
            ExperienceReward = 1,
            ContactDamageRadius = 28f,
            StatusRingRadius = 22f,
            AttackInterval = 3.2f,
            BodyRadius = 16f,
            Look = new VoidLichLook { Ghost = true },
            Health = new SurvivorHealth { StartingMaxHealth = 2 },
            Visual = new SurvivorPart("LichClone")
            {
                Children =
                {
                    new SurvivorPart("Body"),
                },
            },
        };

        public static VoidLich VoidLich() => new VoidLich
        {
            ExperienceReward = 50,
            ContactDamageRadius = 50f,
            StatusRingRadius = 40f,
            KnockbackResistance = 0.95f,
            ContactDamage = 2,
            Clone = SurvivorEnemies.LichClone,
            BodyRadius = 32f,
            Look = new VoidLichLook(),
            Health = new SurvivorHealth { StartingMaxHealth = 600 },
        };

        public static ChargingBruteEnemy ChargingBruteEnemy() => new ChargingBruteEnemy
        {
            ExperienceReward = 2,
            ContactDamageRadius = 42f,
            ContactDamageInterval = 0.8f,
            Armor = 1,
            StatusRingRadius = 28f,
            ApproachSpeed = 68f,
            ChargeTriggerDistance = 250f,
            TelegraphDuration = 0.8f,
            ChargeSpeed = 430f,
            ChargeDuration = 0.45f,
            RecoveryDuration = 1.15f,
            BodyRadius = 21f,
            Health = new SurvivorHealth { StartingMaxHealth = 6, RegenerationInterval = 4f },
            Visual = new SurvivorPart("ChargingBrute")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -22f), new Vector2(14f, -15f), new Vector2(21f, 0f), new Vector2(14f, 15f), new Vector2(0f, 22f), new Vector2(-14f, 15f), new Vector2(-21f, 0f), new Vector2(-14f, -15f) }, new Rgba(0.82f, 0.47f, 0.24f)),
                    },
                    new SurvivorPart("Core")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -9f), new Vector2(7f, 0f), new Vector2(0f, 9f), new Vector2(-7f, 0f) }, new Rgba(1f, 0.82f, 0.37f)),
                    },
                },
            },
        };

        public static ExampleChaserEnemy ExampleChaserEnemy() => new ExampleChaserEnemy
        {
            Speed = 100f,
            ContactDamageInterval = 1f,
            StatusRingRadius = 22f,
            ContactDamageRadius = 34f,
            BodyRadius = 15f,
            Health = new SurvivorHealth { StartingMaxHealth = 2 },
            Visual = new SurvivorPart("ExampleChaserEnemy")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -15f), new Vector2(13f, -7f), new Vector2(13f, 7f), new Vector2(0f, 15f), new Vector2(-13f, 7f), new Vector2(-13f, -7f) }, new Rgba(0.94f, 0.31f, 0.34f)),
                    },
                },
            },
        };

        public static Lobber Lobber() => new Lobber
        {
            ExperienceReward = 3,
            ContactDamageRadius = 30f,
            StatusRingRadius = 24f,
            BodyRadius = 16f,
            Health = new SurvivorHealth { StartingMaxHealth = 6 },
            Visual = new SurvivorPart("Lobber")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(-16f, -8f), new Vector2(-8f, -14f), new Vector2(8f, -14f), new Vector2(16f, -8f), new Vector2(16f, 8f), new Vector2(8f, 14f), new Vector2(-8f, 14f), new Vector2(-16f, 8f) }, new Rgba(0.55f, 0.38f, 0.22f)),
                    },
                    new SurvivorPart("Barrel")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -5f), new Vector2(22f, -4f), new Vector2(22f, 4f), new Vector2(0f, 5f) }, new Rgba(0.25f, 0.18f, 0.12f)),
                    },
                },
            },
        };

        public static Necromancer Necromancer() => new Necromancer
        {
            ExperienceReward = 5,
            ContactDamageRadius = 32f,
            StatusRingRadius = 26f,
            Skeleton = SurvivorEnemies.Skeleton,
            BodyRadius = 17f,
            Health = new SurvivorHealth { StartingMaxHealth = 16 },
            Visual = new SurvivorPart("Necromancer")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -17f), new Vector2(16.2f, -5.3f), new Vector2(10f, 13.8f), new Vector2(-10f, 13.8f), new Vector2(-16.2f, -5.3f) }, new Rgba(0.32f, 0.2f, 0.42f)),
                    },
                    new SurvivorPart("Eyes")
                    {
                        Children =
                        {
                            new SurvivorPart("LeftEye")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-6f, -4f), new Vector2(-2f, -4f), new Vector2(-4f, -1f) }, new Rgba(0.45f, 1f, 0.5f)),
                            },
                            new SurvivorPart("RightEye")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(2f, -4f), new Vector2(6f, -4f), new Vector2(4f, -1f) }, new Rgba(0.45f, 1f, 0.5f)),
                            },
                        },
                    },
                },
            },
        };

        public static ExampleChaserEnemy Skeleton() => new ExampleChaserEnemy
        {
            Speed = 90f,
            ContactDamageInterval = 1f,
            StatusRingRadius = 22f,
            ContactDamageRadius = 34f,
            BodyRadius = 15f,
            Health = new SurvivorHealth { StartingMaxHealth = 2 },
            Visual = new SurvivorPart("Skeleton")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -15f), new Vector2(13f, -7f), new Vector2(13f, 7f), new Vector2(0f, 15f), new Vector2(-13f, 7f), new Vector2(-13f, -7f) }, new Rgba(0.88f, 0.86f, 0.78f)),
                    },
                },
            },
        };

        public static OrbThief OrbThief() => new OrbThief
        {
            ExperienceReward = 2,
            ContactDamageRadius = 26f,
            StatusRingRadius = 20f,
            BodyRadius = 13f,
            Health = new SurvivorHealth { StartingMaxHealth = 6 },
            Visual = new SurvivorPart("OrbThief")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -14f), new Vector2(11f, 0f), new Vector2(0f, 14f), new Vector2(-11f, 0f) }, new Rgba(0.95f, 0.78f, 0.25f)),
                    },
                    new SurvivorPart("Sack")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(-6f, -6f), new Vector2(6f, -6f), new Vector2(8f, 4f), new Vector2(0f, 9f), new Vector2(-8f, 4f) }, new Rgba(0.45f, 1f, 0.55f)),
                    },
                },
            },
        };

        public static Shaman Shaman() => new Shaman
        {
            ExperienceReward = 3,
            ContactDamageRadius = 28f,
            StatusRingRadius = 20f,
            BodyRadius = 14f,
            Health = new SurvivorHealth { StartingMaxHealth = 6 },
            Visual = new SurvivorPart("Shaman")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(12.1f, 7f), new Vector2(0f, 14f), new Vector2(-12.1f, 7f), new Vector2(-12.1f, -7f), new Vector2(0f, -14f), new Vector2(12.1f, -7f) }, new Rgba(0.85f, 0.3f, 0.7f)),
                    },
                    new SurvivorPart("Gem")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -6f), new Vector2(5f, 0f), new Vector2(0f, 6f), new Vector2(-5f, 0f) }, new Rgba(1f, 0.85f, 0.95f)),
                    },
                },
            },
        };

        public static ShieldBearer ShieldBearer() => new ShieldBearer
        {
            ExperienceReward = 3,
            ContactDamageRadius = 32f,
            StatusRingRadius = 24f,
            KnockbackResistance = 0.5f,
            BodyRadius = 16f,
            Health = new SurvivorHealth { StartingMaxHealth = 6 },
            Visual = new SurvivorPart("ShieldBearer")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(-12f, -12f), new Vector2(10f, -12f), new Vector2(10f, 12f), new Vector2(-12f, 12f) }, new Rgba(0.45f, 0.55f, 0.7f)),
                        Children =
                        {
                            new SurvivorPart("Shield")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(14f, -18f), new Vector2(20f, -10f), new Vector2(22f, 0f), new Vector2(20f, 10f), new Vector2(14f, 18f), new Vector2(11f, 10f), new Vector2(13f, 0f), new Vector2(11f, -10f) }, new Rgba(0.85f, 0.92f, 1f)),
                            },
                        },
                    },
                },
            },
        };

        public static Slime Slime() => new Slime
        {
            ExperienceReward = 1,
            ContactDamageRadius = 34f,
            StatusRingRadius = 27f,
            SplitInto = SurvivorEnemies.SlimeMedium,
            BodyRadius = 20f,
            Health = new SurvivorHealth { StartingMaxHealth = 6 },
            Visual = new SurvivorPart("Slime")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(20f, 0f), new Vector2(17.8f, 10.6f), new Vector2(6.2f, 17.1f), new Vector2(-6.8f, 17.1f), new Vector2(-16.2f, 10.6f), new Vector2(-22f, 0f), new Vector2(-16.2f, -10.6f), new Vector2(-6.8f, -17.1f), new Vector2(6.2f, -17.1f), new Vector2(17.8f, -10.6f) }, new Rgba(0.25f, 0.85f, 0.75f)),
                        Children =
                        {
                            new SurvivorPart("Shine")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-9f, -10f), new Vector2(-3f, -12f), new Vector2(-5f, -6f) }, new Rgba(1f, 1f, 1f, 0.6f)),
                            },
                        },
                    },
                },
            },
        };

        public static Slime SlimeMedium() => new Slime
        {
            ExperienceReward = 1,
            ContactDamageRadius = 28f,
            StatusRingRadius = 21f,
            SplitInto = SurvivorEnemies.SlimeSmall,
            BodyRadius = 14f,
            Health = new SurvivorHealth { StartingMaxHealth = 3 },
            Visual = new SurvivorPart("SlimeMedium")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(14f, 0f), new Vector2(12.5f, 7.4f), new Vector2(4.3f, 12f), new Vector2(-4.8f, 12f), new Vector2(-11.3f, 7.4f), new Vector2(-15.4f, 0f), new Vector2(-11.3f, -7.4f), new Vector2(-4.8f, -12f), new Vector2(4.3f, -12f), new Vector2(12.5f, -7.4f) }, new Rgba(0.3f, 0.9f, 0.78f)),
                        Children =
                        {
                            new SurvivorPart("Shine")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-6.3f, -7f), new Vector2(-2.1f, -8.4f), new Vector2(-3.5f, -4.2f) }, new Rgba(1f, 1f, 1f, 0.6f)),
                            },
                        },
                    },
                },
            },
        };

        public static Slime SlimeSmall() => new Slime
        {
            ExperienceReward = 1,
            ContactDamageRadius = 23f,
            StatusRingRadius = 16f,
            SplitCount = 0,
            BodyRadius = 9f,
            Health = new SurvivorHealth { StartingMaxHealth = 1 },
            Visual = new SurvivorPart("SlimeSmall")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(9f, 0f), new Vector2(8f, 4.8f), new Vector2(2.8f, 7.7f), new Vector2(-3.1f, 7.7f), new Vector2(-7.3f, 4.8f), new Vector2(-9.9f, 0f), new Vector2(-7.3f, -4.8f), new Vector2(-3.1f, -7.7f), new Vector2(2.8f, -7.7f), new Vector2(8f, -4.8f) }, new Rgba(0.4f, 0.95f, 0.82f)),
                        Children =
                        {
                            new SurvivorPart("Shine")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-4.05f, -4.5f), new Vector2(-1.3499999999999999f, -5.3999999999999995f), new Vector2(-2.25f, -2.6999999999999997f) }, new Rgba(1f, 1f, 1f, 0.6f)),
                            },
                        },
                    },
                },
            },
        };

        public static Spitter Spitter() => new Spitter
        {
            ExperienceReward = 2,
            ContactDamageRadius = 30f,
            StatusRingRadius = 22f,
            BodyRadius = 15f,
            Health = new SurvivorHealth { StartingMaxHealth = 6 },
            Visual = new SurvivorPart("Spitter")
            {
                Children =
                {
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(18f, 0f), new Vector2(-12f, -13f), new Vector2(-6f, 0f), new Vector2(-12f, 13f) }, new Rgba(0.72f, 0.92f, 0.28f)),
                        Children =
                        {
                            new SurvivorPart("Mouth")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(18f, 0f), new Vector2(8f, -5f), new Vector2(8f, 5f) }, new Rgba(0.25f, 0.35f, 0.08f)),
                            },
                        },
                    },
                },
            },
        };

        public static SurvivorPlayerController Player() => new SurvivorPlayerController
        {
            MoveSpeed = 240f,
            Visual = new SurvivorPart("SurvivorPlayer")
            {
                Children =
                {
                    new SurvivorPart("ShieldRing")
                    {
                        Visible = false,
                        Shape = new SurvivorLineShape(new[] { new Vector2(26f, 0f), new Vector2(25.1f, 6.7f), new Vector2(22.5f, 13f), new Vector2(18.4f, 18.4f), new Vector2(13f, 22.5f), new Vector2(6.7f, 25.1f), new Vector2(0f, 26f), new Vector2(-6.7f, 25.1f), new Vector2(-13f, 22.5f), new Vector2(-18.4f, 18.4f), new Vector2(-22.5f, 13f), new Vector2(-25.1f, 6.7f), new Vector2(-26f, 0f), new Vector2(-25.1f, -6.7f), new Vector2(-22.5f, -13f), new Vector2(-18.4f, -18.4f), new Vector2(-13f, -22.5f), new Vector2(-6.7f, -25.1f), new Vector2(0f, -26f), new Vector2(6.7f, -25.1f), new Vector2(13f, -22.5f), new Vector2(18.4f, -18.4f), new Vector2(22.5f, -13f), new Vector2(25.1f, -6.7f) }, new Rgba(0.45f, 0.8f, 1f, 0.9f), 3f, true),
                    },
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -15f), new Vector2(13f, -7f), new Vector2(13f, 7f), new Vector2(0f, 15f), new Vector2(-13f, 7f), new Vector2(-13f, -7f) }, new Rgba(0.25f, 0.82f, 0.68f)),
                    },
                    new SurvivorPart("FacingMarker")
                    {
                        Children =
                        {
                            new SurvivorPart("Arrow")
                            {
                                Position = new Vector2(24f, 0f),
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(9f, 0f), new Vector2(-7f, -6f), new Vector2(-7f, 6f) }, new Rgba(1f, 0.88f, 0.42f)),
                            },
                        },
                    },
                },
            },
        };

        public static SurvivorStrike ArcaneNova() => new SurvivorStrike
        {
            HitShape = new SurvivorCircleHitShape(150f),
            Visual = new SurvivorPart("ArcaneNova")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(150f, 0f), new Vector2(148.2f, 23.5f), new Vector2(142.7f, 46.4f), new Vector2(133.7f, 68.1f), new Vector2(121.4f, 88.2f), new Vector2(106.1f, 106.1f), new Vector2(88.2f, 121.4f), new Vector2(68.1f, 133.7f), new Vector2(46.4f, 142.7f), new Vector2(23.5f, 148.2f), new Vector2(0f, 150f), new Vector2(-23.5f, 148.2f), new Vector2(-46.4f, 142.7f), new Vector2(-68.1f, 133.7f), new Vector2(-88.2f, 121.4f), new Vector2(-106.1f, 106.1f), new Vector2(-121.4f, 88.2f), new Vector2(-133.7f, 68.1f), new Vector2(-142.7f, 46.4f), new Vector2(-148.2f, 23.5f), new Vector2(-150f, 0f), new Vector2(-148.2f, -23.5f), new Vector2(-142.7f, -46.4f), new Vector2(-133.7f, -68.1f), new Vector2(-121.4f, -88.2f), new Vector2(-106.1f, -106.1f), new Vector2(-88.2f, -121.4f), new Vector2(-68.1f, -133.7f), new Vector2(-46.4f, -142.7f), new Vector2(-23.5f, -148.2f), new Vector2(0f, -150f), new Vector2(23.5f, -148.2f), new Vector2(46.4f, -142.7f), new Vector2(68.1f, -133.7f), new Vector2(88.2f, -121.4f), new Vector2(106.1f, -106.1f), new Vector2(121.4f, -88.2f), new Vector2(133.7f, -68.1f), new Vector2(142.7f, -46.4f), new Vector2(148.2f, -23.5f) }, new Rgba(0.35f, 0.72f, 1f, 0.12f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(150f, 0f), new Vector2(148.2f, 23.5f), new Vector2(142.7f, 46.4f), new Vector2(133.7f, 68.1f), new Vector2(121.4f, 88.2f), new Vector2(106.1f, 106.1f), new Vector2(88.2f, 121.4f), new Vector2(68.1f, 133.7f), new Vector2(46.4f, 142.7f), new Vector2(23.5f, 148.2f), new Vector2(0f, 150f), new Vector2(-23.5f, 148.2f), new Vector2(-46.4f, 142.7f), new Vector2(-68.1f, 133.7f), new Vector2(-88.2f, 121.4f), new Vector2(-106.1f, 106.1f), new Vector2(-121.4f, 88.2f), new Vector2(-133.7f, 68.1f), new Vector2(-142.7f, 46.4f), new Vector2(-148.2f, 23.5f), new Vector2(-150f, 0f), new Vector2(-148.2f, -23.5f), new Vector2(-142.7f, -46.4f), new Vector2(-133.7f, -68.1f), new Vector2(-121.4f, -88.2f), new Vector2(-106.1f, -106.1f), new Vector2(-88.2f, -121.4f), new Vector2(-68.1f, -133.7f), new Vector2(-46.4f, -142.7f), new Vector2(-23.5f, -148.2f), new Vector2(0f, -150f), new Vector2(23.5f, -148.2f), new Vector2(46.4f, -142.7f), new Vector2(68.1f, -133.7f), new Vector2(88.2f, -121.4f), new Vector2(106.1f, -106.1f), new Vector2(121.4f, -88.2f), new Vector2(133.7f, -68.1f), new Vector2(142.7f, -46.4f), new Vector2(148.2f, -23.5f) }, new Rgba(0.45f, 0.8f, 1f, 0.85f), 5f, true),
                    },
                    new SurvivorPart("Runes")
                    {
                        Spin = 3.141592653589793f,
                        Children =
                        {
                            new SurvivorPart("Rune0")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(137f, 0f), new Vector2(128f, 6f), new Vector2(119f, 0f), new Vector2(128f, -6f) }, new Rgba(0.7f, 0.9f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Rune1")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(96.9f, 96.9f), new Vector2(86.3f, 94.8f), new Vector2(84.1f, 84.1f), new Vector2(94.8f, 86.3f) }, new Rgba(0.7f, 0.9f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Rune2")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, 137f), new Vector2(-6f, 128f), new Vector2(0f, 119f), new Vector2(6f, 128f) }, new Rgba(0.7f, 0.9f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Rune3")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-96.9f, 96.9f), new Vector2(-94.8f, 86.3f), new Vector2(-84.1f, 84.1f), new Vector2(-86.3f, 94.8f) }, new Rgba(0.7f, 0.9f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Rune4")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-137f, 0f), new Vector2(-128f, -6f), new Vector2(-119f, 0f), new Vector2(-128f, 6f) }, new Rgba(0.7f, 0.9f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Rune5")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-96.9f, -96.9f), new Vector2(-86.3f, -94.8f), new Vector2(-84.1f, -84.1f), new Vector2(-94.8f, -86.3f) }, new Rgba(0.7f, 0.9f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Rune6")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -137f), new Vector2(6f, -128f), new Vector2(0f, -119f), new Vector2(-6f, -128f) }, new Rgba(0.7f, 0.9f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Rune7")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(96.9f, -96.9f), new Vector2(94.8f, -86.3f), new Vector2(84.1f, -84.1f), new Vector2(86.3f, -94.8f) }, new Rgba(0.7f, 0.9f, 1f, 0.9f)),
                            },
                        },
                    },
                    new SurvivorPart("Glow")
                    {
                        Scale = new Vector2(0.9375f, 0.9375f),
                        Modulate = new Rgba(0.35f, 0.72f, 1f, 0.5f),
                        Shape = new SurvivorGlowShape(true),
                    },
                },
            },
        };

        public static SurvivorZone BlackHole() => new SurvivorZone
        {
            ExpirationBurstRadius = 200f,
            BurstColor = new Rgba(0.7f, 0.45f, 1f),
            HitShape = new SurvivorCircleHitShape(170f),
            Visual = new SurvivorPart("BlackHole")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(170f, 0f), new Vector2(167.9f, 26.6f), new Vector2(161.7f, 52.5f), new Vector2(151.5f, 77.2f), new Vector2(137.5f, 99.9f), new Vector2(120.2f, 120.2f), new Vector2(99.9f, 137.5f), new Vector2(77.2f, 151.5f), new Vector2(52.5f, 161.7f), new Vector2(26.6f, 167.9f), new Vector2(0f, 170f), new Vector2(-26.6f, 167.9f), new Vector2(-52.5f, 161.7f), new Vector2(-77.2f, 151.5f), new Vector2(-99.9f, 137.5f), new Vector2(-120.2f, 120.2f), new Vector2(-137.5f, 99.9f), new Vector2(-151.5f, 77.2f), new Vector2(-161.7f, 52.5f), new Vector2(-167.9f, 26.6f), new Vector2(-170f, 0f), new Vector2(-167.9f, -26.6f), new Vector2(-161.7f, -52.5f), new Vector2(-151.5f, -77.2f), new Vector2(-137.5f, -99.9f), new Vector2(-120.2f, -120.2f), new Vector2(-99.9f, -137.5f), new Vector2(-77.2f, -151.5f), new Vector2(-52.5f, -161.7f), new Vector2(-26.6f, -167.9f), new Vector2(0f, -170f), new Vector2(26.6f, -167.9f), new Vector2(52.5f, -161.7f), new Vector2(77.2f, -151.5f), new Vector2(99.9f, -137.5f), new Vector2(120.2f, -120.2f), new Vector2(137.5f, -99.9f), new Vector2(151.5f, -77.2f), new Vector2(161.7f, -52.5f), new Vector2(167.9f, -26.6f) }, new Rgba(0.25f, 0.1f, 0.45f, 0.35f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(170f, 0f), new Vector2(167.9f, 26.6f), new Vector2(161.7f, 52.5f), new Vector2(151.5f, 77.2f), new Vector2(137.5f, 99.9f), new Vector2(120.2f, 120.2f), new Vector2(99.9f, 137.5f), new Vector2(77.2f, 151.5f), new Vector2(52.5f, 161.7f), new Vector2(26.6f, 167.9f), new Vector2(0f, 170f), new Vector2(-26.6f, 167.9f), new Vector2(-52.5f, 161.7f), new Vector2(-77.2f, 151.5f), new Vector2(-99.9f, 137.5f), new Vector2(-120.2f, 120.2f), new Vector2(-137.5f, 99.9f), new Vector2(-151.5f, 77.2f), new Vector2(-161.7f, 52.5f), new Vector2(-167.9f, 26.6f), new Vector2(-170f, 0f), new Vector2(-167.9f, -26.6f), new Vector2(-161.7f, -52.5f), new Vector2(-151.5f, -77.2f), new Vector2(-137.5f, -99.9f), new Vector2(-120.2f, -120.2f), new Vector2(-99.9f, -137.5f), new Vector2(-77.2f, -151.5f), new Vector2(-52.5f, -161.7f), new Vector2(-26.6f, -167.9f), new Vector2(0f, -170f), new Vector2(26.6f, -167.9f), new Vector2(52.5f, -161.7f), new Vector2(77.2f, -151.5f), new Vector2(99.9f, -137.5f), new Vector2(120.2f, -120.2f), new Vector2(137.5f, -99.9f), new Vector2(151.5f, -77.2f), new Vector2(161.7f, -52.5f), new Vector2(167.9f, -26.6f) }, new Rgba(0.7f, 0.45f, 1f, 0.8f), 3f, true),
                    },
                    new SurvivorPart("Swirl")
                    {
                        Spin = -4.1887902047863905f,
                        Children =
                        {
                            new SurvivorPart("Arm0")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(26f, 0f), new Vector2(32.8f, 4f), new Vector2(38.9f, 9.5f), new Vector2(44f, 16.6f), new Vector2(47.9f, 24.9f), new Vector2(50.3f, 34.4f), new Vector2(51.1f, 44.8f), new Vector2(50.1f, 55.8f), new Vector2(47f, 67.2f), new Vector2(41.9f, 78.5f), new Vector2(34.8f, 89.5f), new Vector2(25.6f, 99.8f), new Vector2(14.3f, 109.1f), new Vector2(1.3f, 117f), new Vector2(-13.5f, 123.3f), new Vector2(-29.8f, 127.6f), new Vector2(-47.2f, 129.7f), new Vector2(-65.6f, 129.3f), new Vector2(-84.5f, 126.4f), new Vector2(-103.5f, 120.7f), new Vector2(-122.4f, 112.1f) }, new Rgba(0.75f, 0.5f, 1f, 0.75f), 4f, false),
                            },
                            new SurvivorPart("Arm1")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(0f, 26f), new Vector2(-4f, 32.8f), new Vector2(-9.5f, 38.9f), new Vector2(-16.6f, 44f), new Vector2(-24.9f, 47.9f), new Vector2(-34.4f, 50.3f), new Vector2(-44.8f, 51.1f), new Vector2(-55.8f, 50.1f), new Vector2(-67.2f, 47f), new Vector2(-78.5f, 41.9f), new Vector2(-89.5f, 34.8f), new Vector2(-99.8f, 25.6f), new Vector2(-109.1f, 14.3f), new Vector2(-117f, 1.3f), new Vector2(-123.3f, -13.5f), new Vector2(-127.6f, -29.8f), new Vector2(-129.7f, -47.2f), new Vector2(-129.3f, -65.6f), new Vector2(-126.4f, -84.5f), new Vector2(-120.7f, -103.5f), new Vector2(-112.1f, -122.4f) }, new Rgba(0.75f, 0.5f, 1f, 0.75f), 4f, false),
                            },
                            new SurvivorPart("Arm2")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-26f, 0f), new Vector2(-32.8f, -4f), new Vector2(-38.9f, -9.5f), new Vector2(-44f, -16.6f), new Vector2(-47.9f, -24.9f), new Vector2(-50.3f, -34.4f), new Vector2(-51.1f, -44.8f), new Vector2(-50.1f, -55.8f), new Vector2(-47f, -67.2f), new Vector2(-41.9f, -78.5f), new Vector2(-34.8f, -89.5f), new Vector2(-25.6f, -99.8f), new Vector2(-14.3f, -109.1f), new Vector2(-1.3f, -117f), new Vector2(13.5f, -123.3f), new Vector2(29.8f, -127.6f), new Vector2(47.2f, -129.7f), new Vector2(65.6f, -129.3f), new Vector2(84.5f, -126.4f), new Vector2(103.5f, -120.7f), new Vector2(122.4f, -112.1f) }, new Rgba(0.75f, 0.5f, 1f, 0.75f), 4f, false),
                            },
                            new SurvivorPart("Arm3")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(0f, -26f), new Vector2(4f, -32.8f), new Vector2(9.5f, -38.9f), new Vector2(16.6f, -44f), new Vector2(24.9f, -47.9f), new Vector2(34.4f, -50.3f), new Vector2(44.8f, -51.1f), new Vector2(55.8f, -50.1f), new Vector2(67.2f, -47f), new Vector2(78.5f, -41.9f), new Vector2(89.5f, -34.8f), new Vector2(99.8f, -25.6f), new Vector2(109.1f, -14.3f), new Vector2(117f, -1.3f), new Vector2(123.3f, 13.5f), new Vector2(127.6f, 29.8f), new Vector2(129.7f, 47.2f), new Vector2(129.3f, 65.6f), new Vector2(126.4f, 84.5f), new Vector2(120.7f, 103.5f), new Vector2(112.1f, 122.4f) }, new Rgba(0.75f, 0.5f, 1f, 0.75f), 4f, false),
                            },
                        },
                    },
                    new SurvivorPart("Suction") { Shape = new SurvivorEmitterShape(BlackHoleSuction) },
                    new SurvivorPart("Glow")
                    {
                        Scale = new Vector2(1.09375f, 1.09375f),
                        Modulate = new Rgba(0.6f, 0.3f, 1f, 0.7f),
                        Shape = new SurvivorGlowShape(true),
                    },
                    new SurvivorPart("Core")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(28f, 0f), new Vector2(27f, 7.2f), new Vector2(24.2f, 14f), new Vector2(19.8f, 19.8f), new Vector2(14f, 24.2f), new Vector2(7.2f, 27f), new Vector2(0f, 28f), new Vector2(-7.2f, 27f), new Vector2(-14f, 24.2f), new Vector2(-19.8f, 19.8f), new Vector2(-24.2f, 14f), new Vector2(-27f, 7.2f), new Vector2(-28f, 0f), new Vector2(-27f, -7.2f), new Vector2(-24.2f, -14f), new Vector2(-19.8f, -19.8f), new Vector2(-14f, -24.2f), new Vector2(-7.2f, -27f), new Vector2(0f, -28f), new Vector2(7.2f, -27f), new Vector2(14f, -24.2f), new Vector2(19.8f, -19.8f), new Vector2(24.2f, -14f), new Vector2(27f, -7.2f) }, new Rgba(0.03f, 0.01f, 0.08f)),
                    },
                    new SurvivorPart("EventHorizon")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(30f, 0f), new Vector2(29f, 7.8f), new Vector2(26f, 15f), new Vector2(21.2f, 21.2f), new Vector2(15f, 26f), new Vector2(7.8f, 29f), new Vector2(0f, 30f), new Vector2(-7.8f, 29f), new Vector2(-15f, 26f), new Vector2(-21.2f, 21.2f), new Vector2(-26f, 15f), new Vector2(-29f, 7.8f), new Vector2(-30f, 0f), new Vector2(-29f, -7.8f), new Vector2(-26f, -15f), new Vector2(-21.2f, -21.2f), new Vector2(-15f, -26f), new Vector2(-7.8f, -29f), new Vector2(0f, -30f), new Vector2(7.8f, -29f), new Vector2(15f, -26f), new Vector2(21.2f, -21.2f), new Vector2(26f, -15f), new Vector2(29f, -7.8f) }, new Rgba(0.85f, 0.65f, 1f), 2f, true),
                    },
                },
            },
        };

        public static SurvivorZone Blizzard() => new SurvivorZone
        {
            HitShape = new SurvivorCircleHitShape(160f),
            Visual = new SurvivorPart("Blizzard")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(160f, 0f), new Vector2(158f, 25f), new Vector2(152.2f, 49.4f), new Vector2(142.6f, 72.6f), new Vector2(129.4f, 94f), new Vector2(113.1f, 113.1f), new Vector2(94f, 129.4f), new Vector2(72.6f, 142.6f), new Vector2(49.4f, 152.2f), new Vector2(25f, 158f), new Vector2(0f, 160f), new Vector2(-25f, 158f), new Vector2(-49.4f, 152.2f), new Vector2(-72.6f, 142.6f), new Vector2(-94f, 129.4f), new Vector2(-113.1f, 113.1f), new Vector2(-129.4f, 94f), new Vector2(-142.6f, 72.6f), new Vector2(-152.2f, 49.4f), new Vector2(-158f, 25f), new Vector2(-160f, 0f), new Vector2(-158f, -25f), new Vector2(-152.2f, -49.4f), new Vector2(-142.6f, -72.6f), new Vector2(-129.4f, -94f), new Vector2(-113.1f, -113.1f), new Vector2(-94f, -129.4f), new Vector2(-72.6f, -142.6f), new Vector2(-49.4f, -152.2f), new Vector2(-25f, -158f), new Vector2(0f, -160f), new Vector2(25f, -158f), new Vector2(49.4f, -152.2f), new Vector2(72.6f, -142.6f), new Vector2(94f, -129.4f), new Vector2(113.1f, -113.1f), new Vector2(129.4f, -94f), new Vector2(142.6f, -72.6f), new Vector2(152.2f, -49.4f), new Vector2(158f, -25f) }, new Rgba(0.6f, 0.85f, 1f, 0.16f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(160f, 0f), new Vector2(158f, 25f), new Vector2(152.2f, 49.4f), new Vector2(142.6f, 72.6f), new Vector2(129.4f, 94f), new Vector2(113.1f, 113.1f), new Vector2(94f, 129.4f), new Vector2(72.6f, 142.6f), new Vector2(49.4f, 152.2f), new Vector2(25f, 158f), new Vector2(0f, 160f), new Vector2(-25f, 158f), new Vector2(-49.4f, 152.2f), new Vector2(-72.6f, 142.6f), new Vector2(-94f, 129.4f), new Vector2(-113.1f, 113.1f), new Vector2(-129.4f, 94f), new Vector2(-142.6f, 72.6f), new Vector2(-152.2f, 49.4f), new Vector2(-158f, 25f), new Vector2(-160f, 0f), new Vector2(-158f, -25f), new Vector2(-152.2f, -49.4f), new Vector2(-142.6f, -72.6f), new Vector2(-129.4f, -94f), new Vector2(-113.1f, -113.1f), new Vector2(-94f, -129.4f), new Vector2(-72.6f, -142.6f), new Vector2(-49.4f, -152.2f), new Vector2(-25f, -158f), new Vector2(0f, -160f), new Vector2(25f, -158f), new Vector2(49.4f, -152.2f), new Vector2(72.6f, -142.6f), new Vector2(94f, -129.4f), new Vector2(113.1f, -113.1f), new Vector2(129.4f, -94f), new Vector2(142.6f, -72.6f), new Vector2(152.2f, -49.4f), new Vector2(158f, -25f) }, new Rgba(0.8f, 0.94f, 1f, 0.75f), 3f, true),
                    },
                    new SurvivorPart("Shards")
                    {
                        Spin = 0.4363323129985824f,
                        Children =
                        {
                            new SurvivorPart("Shard0")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(164f, 0f), new Vector2(150f, 4f), new Vector2(136f, 0f), new Vector2(150f, -4f) }, new Rgba(0.9f, 0.97f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Shard1")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(82f, 142f), new Vector2(71.5f, 131.9f), new Vector2(68f, 117.8f), new Vector2(78.5f, 127.9f) }, new Rgba(0.9f, 0.97f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Shard2")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-82f, 142f), new Vector2(-78.5f, 127.9f), new Vector2(-68f, 117.8f), new Vector2(-71.5f, 131.9f) }, new Rgba(0.9f, 0.97f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Shard3")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-164f, 0f), new Vector2(-150f, -4f), new Vector2(-136f, 0f), new Vector2(-150f, 4f) }, new Rgba(0.9f, 0.97f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Shard4")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-82f, -142f), new Vector2(-71.5f, -131.9f), new Vector2(-68f, -117.8f), new Vector2(-78.5f, -127.9f) }, new Rgba(0.9f, 0.97f, 1f, 0.9f)),
                            },
                            new SurvivorPart("Shard5")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(82f, -142f), new Vector2(78.5f, -127.9f), new Vector2(68f, -117.8f), new Vector2(71.5f, -131.9f) }, new Rgba(0.9f, 0.97f, 1f, 0.9f)),
                            },
                        },
                    },
                    new SurvivorPart("Snow") { Shape = new SurvivorEmitterShape(BlizzardSnow) },
                },
            },
        };

        public static SurvivorStrike Cleaver() => new SurvivorStrike
        {
            ActivationBurstRadius = 80f,
            BurstColor = new Rgba(1f, 0.55f, 0.2f),
            HitShape = new SurvivorPolygonHitShape(new[] { new Vector2(0f, 0f), new Vector2(109f, -155.6f), new Vector2(124.9f, -143.2f), new Vector2(139.5f, -129f), new Vector2(152.4f, -113.5f), new Vector2(163.6f, -96.6f), new Vector2(173f, -78.6f), new Vector2(180.4f, -59.8f), new Vector2(185.7f, -40.2f), new Vector2(188.9f, -20.2f), new Vector2(190f, 0f), new Vector2(188.9f, 20.2f), new Vector2(185.7f, 40.2f), new Vector2(180.4f, 59.8f), new Vector2(173f, 78.6f), new Vector2(163.6f, 96.6f), new Vector2(152.4f, 113.5f), new Vector2(139.5f, 129f), new Vector2(124.9f, 143.2f), new Vector2(109f, 155.6f) }),
            Visual = new SurvivorPart("Cleaver")
            {
                Children =
                {
                    new SurvivorPart("Telegraph")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, 0f), new Vector2(109f, -155.6f), new Vector2(124.9f, -143.2f), new Vector2(139.5f, -129f), new Vector2(152.4f, -113.5f), new Vector2(163.6f, -96.6f), new Vector2(173f, -78.6f), new Vector2(180.4f, -59.8f), new Vector2(185.7f, -40.2f), new Vector2(188.9f, -20.2f), new Vector2(190f, 0f), new Vector2(188.9f, 20.2f), new Vector2(185.7f, 40.2f), new Vector2(180.4f, 59.8f), new Vector2(173f, 78.6f), new Vector2(163.6f, 96.6f), new Vector2(152.4f, 113.5f), new Vector2(139.5f, 129f), new Vector2(124.9f, 143.2f), new Vector2(109f, 155.6f) }, new Rgba(0.7f, 0.25f, 0.15f, 0.25f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, 0f), new Vector2(109f, -155.6f), new Vector2(124.9f, -143.2f), new Vector2(139.5f, -129f), new Vector2(152.4f, -113.5f), new Vector2(163.6f, -96.6f), new Vector2(173f, -78.6f), new Vector2(180.4f, -59.8f), new Vector2(185.7f, -40.2f), new Vector2(188.9f, -20.2f), new Vector2(190f, 0f), new Vector2(188.9f, 20.2f), new Vector2(185.7f, 40.2f), new Vector2(180.4f, 59.8f), new Vector2(173f, 78.6f), new Vector2(163.6f, 96.6f), new Vector2(152.4f, 113.5f), new Vector2(139.5f, 129f), new Vector2(124.9f, 143.2f), new Vector2(109f, 155.6f) }, new Rgba(1f, 0.5f, 0.25f, 0.9f), 3f, true),
                    },
                    new SurvivorPart("Slash")
                    {
                        Shape = new SurvivorArcSlash
                        {
                            OuterRadius = 190f,
                            InnerRadius = 30f,
                            ArcDegrees = 110f,
                            Color = new Rgba(0.85f, 0.3f, 0.12f, 0.7f),
                            EdgeColor = new Rgba(1f, 0.85f, 0.55f),
                        },
                    },
                },
            },
        };

        public static SurvivorStrike Confusion() => new SurvivorStrike
        {
            HitShape = new SurvivorCircleHitShape(200f),
            Visual = new SurvivorPart("Confusion")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(200f, 0f), new Vector2(197.5f, 31.3f), new Vector2(190.2f, 61.8f), new Vector2(178.2f, 90.8f), new Vector2(161.8f, 117.6f), new Vector2(141.4f, 141.4f), new Vector2(117.6f, 161.8f), new Vector2(90.8f, 178.2f), new Vector2(61.8f, 190.2f), new Vector2(31.3f, 197.5f), new Vector2(0f, 200f), new Vector2(-31.3f, 197.5f), new Vector2(-61.8f, 190.2f), new Vector2(-90.8f, 178.2f), new Vector2(-117.6f, 161.8f), new Vector2(-141.4f, 141.4f), new Vector2(-161.8f, 117.6f), new Vector2(-178.2f, 90.8f), new Vector2(-190.2f, 61.8f), new Vector2(-197.5f, 31.3f), new Vector2(-200f, 0f), new Vector2(-197.5f, -31.3f), new Vector2(-190.2f, -61.8f), new Vector2(-178.2f, -90.8f), new Vector2(-161.8f, -117.6f), new Vector2(-141.4f, -141.4f), new Vector2(-117.6f, -161.8f), new Vector2(-90.8f, -178.2f), new Vector2(-61.8f, -190.2f), new Vector2(-31.3f, -197.5f), new Vector2(0f, -200f), new Vector2(31.3f, -197.5f), new Vector2(61.8f, -190.2f), new Vector2(90.8f, -178.2f), new Vector2(117.6f, -161.8f), new Vector2(141.4f, -141.4f), new Vector2(161.8f, -117.6f), new Vector2(178.2f, -90.8f), new Vector2(190.2f, -61.8f), new Vector2(197.5f, -31.3f) }, new Rgba(1f, 0.5f, 0.9f, 0.12f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(200f, 0f), new Vector2(197.5f, 31.3f), new Vector2(190.2f, 61.8f), new Vector2(178.2f, 90.8f), new Vector2(161.8f, 117.6f), new Vector2(141.4f, 141.4f), new Vector2(117.6f, 161.8f), new Vector2(90.8f, 178.2f), new Vector2(61.8f, 190.2f), new Vector2(31.3f, 197.5f), new Vector2(0f, 200f), new Vector2(-31.3f, 197.5f), new Vector2(-61.8f, 190.2f), new Vector2(-90.8f, 178.2f), new Vector2(-117.6f, 161.8f), new Vector2(-141.4f, 141.4f), new Vector2(-161.8f, 117.6f), new Vector2(-178.2f, 90.8f), new Vector2(-190.2f, 61.8f), new Vector2(-197.5f, 31.3f), new Vector2(-200f, 0f), new Vector2(-197.5f, -31.3f), new Vector2(-190.2f, -61.8f), new Vector2(-178.2f, -90.8f), new Vector2(-161.8f, -117.6f), new Vector2(-141.4f, -141.4f), new Vector2(-117.6f, -161.8f), new Vector2(-90.8f, -178.2f), new Vector2(-61.8f, -190.2f), new Vector2(-31.3f, -197.5f), new Vector2(0f, -200f), new Vector2(31.3f, -197.5f), new Vector2(61.8f, -190.2f), new Vector2(90.8f, -178.2f), new Vector2(117.6f, -161.8f), new Vector2(141.4f, -141.4f), new Vector2(161.8f, -117.6f), new Vector2(178.2f, -90.8f), new Vector2(190.2f, -61.8f), new Vector2(197.5f, -31.3f) }, new Rgba(1f, 0.6f, 0.92f, 0.8f), 3f, true),
                    },
                    new SurvivorPart("Swirl")
                    {
                        Spin = 5.235987755982989f,
                        Children =
                        {
                            new SurvivorPart("Arm0")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(20f, 0f), new Vector2(26.8f, 3.6f), new Vector2(33f, 9f), new Vector2(38f, 16.1f), new Vector2(41.6f, 24.6f), new Vector2(43.6f, 34.3f), new Vector2(43.5f, 44.8f), new Vector2(41.4f, 55.9f), new Vector2(37f, 67.1f), new Vector2(30.3f, 78.1f), new Vector2(21.4f, 88.3f), new Vector2(10.2f, 97.4f), new Vector2(-3.1f, 105f), new Vector2(-18.1f, 110.6f), new Vector2(-34.7f, 114f), new Vector2(-52.5f, 114.8f), new Vector2(-71.1f, 112.8f), new Vector2(-90f, 107.8f), new Vector2(-108.8f, 99.6f), new Vector2(-126.9f, 88.3f), new Vector2(-143.8f, 73.9f), new Vector2(-159f, 56.5f), new Vector2(-172f, 36.4f), new Vector2(-182.4f, 13.7f), new Vector2(-189.7f, -11.1f) }, new Rgba(1f, 0.65f, 0.95f, 0.7f), 3f, false),
                            },
                            new SurvivorPart("Arm1")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-10f, 17.3f), new Vector2(-16.5f, 21.4f), new Vector2(-24.3f, 24f), new Vector2(-32.9f, 24.9f), new Vector2(-42.1f, 23.8f), new Vector2(-51.5f, 20.6f), new Vector2(-60.6f, 15.3f), new Vector2(-69.1f, 7.9f), new Vector2(-76.7f, -1.5f), new Vector2(-82.8f, -12.7f), new Vector2(-87.1f, -25.6f), new Vector2(-89.4f, -39.9f), new Vector2(-89.4f, -55.1f), new Vector2(-86.7f, -71f), new Vector2(-81.3f, -87.1f), new Vector2(-73.1f, -102.9f), new Vector2(-62.1f, -118f), new Vector2(-48.3f, -131.8f), new Vector2(-31.9f, -144f), new Vector2(-13.1f, -154f), new Vector2(7.9f, -161.5f), new Vector2(30.5f, -166f), new Vector2(54.5f, -167.2f), new Vector2(79.3f, -164.8f), new Vector2(104.4f, -158.7f) }, new Rgba(1f, 0.65f, 0.95f, 0.7f), 3f, false),
                            },
                            new SurvivorPart("Arm2")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-10f, -17.3f), new Vector2(-10.3f, -25f), new Vector2(-8.7f, -33f), new Vector2(-5.1f, -40.9f), new Vector2(0.5f, -48.3f), new Vector2(7.9f, -54.9f), new Vector2(17.1f, -60.1f), new Vector2(27.7f, -63.8f), new Vector2(39.6f, -65.6f), new Vector2(52.4f, -65.3f), new Vector2(65.8f, -62.6f), new Vector2(79.3f, -57.5f), new Vector2(92.4f, -49.8f), new Vector2(104.9f, -39.6f), new Vector2(116.1f, -26.9f), new Vector2(125.7f, -11.9f), new Vector2(133.2f, 5.2f), new Vector2(138.3f, 24.1f), new Vector2(140.7f, 44.4f), new Vector2(139.9f, 65.7f), new Vector2(135.9f, 87.5f), new Vector2(128.5f, 109.4f), new Vector2(117.5f, 130.8f), new Vector2(103.1f, 151.1f), new Vector2(85.2f, 169.8f) }, new Rgba(1f, 0.65f, 0.95f, 0.7f), 3f, false),
                            },
                        },
                    },
                },
            },
        };

        public static SurvivorDecoy Decoy() => new SurvivorDecoy
        {
            Visual = new SurvivorPart("Decoy")
            {
                Children =
                {
                    new SurvivorPart("Shimmer") { Shape = new SurvivorEmitterShape(DecoyShimmer) },
                    new SurvivorPart("Glow")
                    {
                        Scale = new Vector2(0.53125f, 0.53125f),
                        Modulate = new Rgba(0.35f, 0.95f, 0.85f, 0.6f),
                        Shape = new SurvivorGlowShape(true),
                    },
                    new SurvivorPart("Body")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(0f, -15f), new Vector2(13f, -7f), new Vector2(13f, 7f), new Vector2(0f, 15f), new Vector2(-13f, 7f), new Vector2(-13f, -7f) }, new Rgba(0.35f, 0.9f, 0.8f, 0.55f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, -15f), new Vector2(13f, -7f), new Vector2(13f, 7f), new Vector2(0f, 15f), new Vector2(-13f, 7f), new Vector2(-13f, -7f) }, new Rgba(0.7f, 1f, 0.95f, 0.95f), 2f, true),
                    },
                    new SurvivorPart("Orbit")
                    {
                        Spin = 3.490658503988659f,
                        Children =
                        {
                            new SurvivorPart("Spark0")
                            {
                                Position = new Vector2(26f, 0f),
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(3.5f, 0f), new Vector2(2.8f, 2.1f), new Vector2(1.1f, 3.3f), new Vector2(-1.1f, 3.3f), new Vector2(-2.8f, 2.1f), new Vector2(-3.5f, 0f), new Vector2(-2.8f, -2.1f), new Vector2(-1.1f, -3.3f), new Vector2(1.1f, -3.3f), new Vector2(2.8f, -2.1f) }, new Rgba(0.75f, 1f, 0.95f, 0.9f)),
                            },
                            new SurvivorPart("Spark1")
                            {
                                Position = new Vector2(-13f, 22.5f),
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(3.5f, 0f), new Vector2(2.8f, 2.1f), new Vector2(1.1f, 3.3f), new Vector2(-1.1f, 3.3f), new Vector2(-2.8f, 2.1f), new Vector2(-3.5f, 0f), new Vector2(-2.8f, -2.1f), new Vector2(-1.1f, -3.3f), new Vector2(1.1f, -3.3f), new Vector2(2.8f, -2.1f) }, new Rgba(0.75f, 1f, 0.95f, 0.9f)),
                            },
                            new SurvivorPart("Spark2")
                            {
                                Position = new Vector2(-13f, -22.5f),
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(3.5f, 0f), new Vector2(2.8f, 2.1f), new Vector2(1.1f, 3.3f), new Vector2(-1.1f, 3.3f), new Vector2(-2.8f, 2.1f), new Vector2(-3.5f, 0f), new Vector2(-2.8f, -2.1f), new Vector2(-1.1f, -3.3f), new Vector2(1.1f, -3.3f), new Vector2(2.8f, -2.1f) }, new Rgba(0.75f, 1f, 0.95f, 0.9f)),
                            },
                        },
                    },
                },
            },
        };

        public static SurvivorStrike DecoyBlast() => new SurvivorStrike
        {
            ActivationBurstRadius = 130f,
            BurstColor = new Rgba(0.45f, 1f, 0.9f),
            HitShape = new SurvivorCircleHitShape(130f),
            Visual = new SurvivorPart("DecoyBlast")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(130f, 0f), new Vector2(128.4f, 20.3f), new Vector2(123.6f, 40.2f), new Vector2(115.8f, 59f), new Vector2(105.2f, 76.4f), new Vector2(91.9f, 91.9f), new Vector2(76.4f, 105.2f), new Vector2(59f, 115.8f), new Vector2(40.2f, 123.6f), new Vector2(20.3f, 128.4f), new Vector2(0f, 130f), new Vector2(-20.3f, 128.4f), new Vector2(-40.2f, 123.6f), new Vector2(-59f, 115.8f), new Vector2(-76.4f, 105.2f), new Vector2(-91.9f, 91.9f), new Vector2(-105.2f, 76.4f), new Vector2(-115.8f, 59f), new Vector2(-123.6f, 40.2f), new Vector2(-128.4f, 20.3f), new Vector2(-130f, 0f), new Vector2(-128.4f, -20.3f), new Vector2(-123.6f, -40.2f), new Vector2(-115.8f, -59f), new Vector2(-105.2f, -76.4f), new Vector2(-91.9f, -91.9f), new Vector2(-76.4f, -105.2f), new Vector2(-59f, -115.8f), new Vector2(-40.2f, -123.6f), new Vector2(-20.3f, -128.4f), new Vector2(0f, -130f), new Vector2(20.3f, -128.4f), new Vector2(40.2f, -123.6f), new Vector2(59f, -115.8f), new Vector2(76.4f, -105.2f), new Vector2(91.9f, -91.9f), new Vector2(105.2f, -76.4f), new Vector2(115.8f, -59f), new Vector2(123.6f, -40.2f), new Vector2(128.4f, -20.3f) }, new Rgba(0.35f, 0.9f, 0.8f, 0.22f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(130f, 0f), new Vector2(128.4f, 20.3f), new Vector2(123.6f, 40.2f), new Vector2(115.8f, 59f), new Vector2(105.2f, 76.4f), new Vector2(91.9f, 91.9f), new Vector2(76.4f, 105.2f), new Vector2(59f, 115.8f), new Vector2(40.2f, 123.6f), new Vector2(20.3f, 128.4f), new Vector2(0f, 130f), new Vector2(-20.3f, 128.4f), new Vector2(-40.2f, 123.6f), new Vector2(-59f, 115.8f), new Vector2(-76.4f, 105.2f), new Vector2(-91.9f, 91.9f), new Vector2(-105.2f, 76.4f), new Vector2(-115.8f, 59f), new Vector2(-123.6f, 40.2f), new Vector2(-128.4f, 20.3f), new Vector2(-130f, 0f), new Vector2(-128.4f, -20.3f), new Vector2(-123.6f, -40.2f), new Vector2(-115.8f, -59f), new Vector2(-105.2f, -76.4f), new Vector2(-91.9f, -91.9f), new Vector2(-76.4f, -105.2f), new Vector2(-59f, -115.8f), new Vector2(-40.2f, -123.6f), new Vector2(-20.3f, -128.4f), new Vector2(0f, -130f), new Vector2(20.3f, -128.4f), new Vector2(40.2f, -123.6f), new Vector2(59f, -115.8f), new Vector2(76.4f, -105.2f), new Vector2(91.9f, -91.9f), new Vector2(105.2f, -76.4f), new Vector2(115.8f, -59f), new Vector2(123.6f, -40.2f), new Vector2(128.4f, -20.3f) }, new Rgba(0.6f, 1f, 0.92f, 0.9f), 4f, true),
                    },
                },
            },
        };

        public static SurvivorProjectile Fireball() => new SurvivorProjectile
        {
            ImpactBurstRadius = 36f,
            BurstColor = new Rgba(1f, 0.55f, 0.15f),
            HitShape = new SurvivorCircleHitShape(10f),
            Visual = new SurvivorPart("Fireball")
            {
                Children =
                {
                    new SurvivorPart("Embers") { Shape = new SurvivorEmitterShape(FireballEmbers) },
                    new SurvivorPart("Glow")
                    {
                        Scale = new Vector2(0.40625f, 0.40625f),
                        Modulate = new Rgba(1f, 0.45f, 0.1f, 0.9f),
                        Shape = new SurvivorGlowShape(true),
                    },
                    new SurvivorPart("Flame")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(15f, 0f), new Vector2(4f, 8f), new Vector2(-11f, 5f), new Vector2(-16f, 0f), new Vector2(-11f, -5f), new Vector2(4f, -8f) }, new Rgba(1f, 0.32f, 0.08f)),
                    },
                    new SurvivorPart("Core")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(7f, 0f), new Vector2(1f, 4f), new Vector2(-6f, 0f), new Vector2(1f, -4f) }, new Rgba(1f, 0.9f, 0.5f)),
                    },
                },
            },
        };

        public static SurvivorStrike LeapImpact() => new SurvivorStrike
        {
            ActivationBurstRadius = 120f,
            BurstColor = new Rgba(0.95f, 0.8f, 0.5f),
            HitShape = new SurvivorCircleHitShape(110f),
            Visual = new SurvivorPart("LeapImpact")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(110f, 0f), new Vector2(108.6f, 17.2f), new Vector2(104.6f, 34f), new Vector2(98f, 49.9f), new Vector2(89f, 64.7f), new Vector2(77.8f, 77.8f), new Vector2(64.7f, 89f), new Vector2(49.9f, 98f), new Vector2(34f, 104.6f), new Vector2(17.2f, 108.6f), new Vector2(0f, 110f), new Vector2(-17.2f, 108.6f), new Vector2(-34f, 104.6f), new Vector2(-49.9f, 98f), new Vector2(-64.7f, 89f), new Vector2(-77.8f, 77.8f), new Vector2(-89f, 64.7f), new Vector2(-98f, 49.9f), new Vector2(-104.6f, 34f), new Vector2(-108.6f, 17.2f), new Vector2(-110f, 0f), new Vector2(-108.6f, -17.2f), new Vector2(-104.6f, -34f), new Vector2(-98f, -49.9f), new Vector2(-89f, -64.7f), new Vector2(-77.8f, -77.8f), new Vector2(-64.7f, -89f), new Vector2(-49.9f, -98f), new Vector2(-34f, -104.6f), new Vector2(-17.2f, -108.6f), new Vector2(0f, -110f), new Vector2(17.2f, -108.6f), new Vector2(34f, -104.6f), new Vector2(49.9f, -98f), new Vector2(64.7f, -89f), new Vector2(77.8f, -77.8f), new Vector2(89f, -64.7f), new Vector2(98f, -49.9f), new Vector2(104.6f, -34f), new Vector2(108.6f, -17.2f) }, new Rgba(0.85f, 0.65f, 0.35f, 0.35f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(110f, 0f), new Vector2(108.6f, 17.2f), new Vector2(104.6f, 34f), new Vector2(98f, 49.9f), new Vector2(89f, 64.7f), new Vector2(77.8f, 77.8f), new Vector2(64.7f, 89f), new Vector2(49.9f, 98f), new Vector2(34f, 104.6f), new Vector2(17.2f, 108.6f), new Vector2(0f, 110f), new Vector2(-17.2f, 108.6f), new Vector2(-34f, 104.6f), new Vector2(-49.9f, 98f), new Vector2(-64.7f, 89f), new Vector2(-77.8f, 77.8f), new Vector2(-89f, 64.7f), new Vector2(-98f, 49.9f), new Vector2(-104.6f, 34f), new Vector2(-108.6f, 17.2f), new Vector2(-110f, 0f), new Vector2(-108.6f, -17.2f), new Vector2(-104.6f, -34f), new Vector2(-98f, -49.9f), new Vector2(-89f, -64.7f), new Vector2(-77.8f, -77.8f), new Vector2(-64.7f, -89f), new Vector2(-49.9f, -98f), new Vector2(-34f, -104.6f), new Vector2(-17.2f, -108.6f), new Vector2(0f, -110f), new Vector2(17.2f, -108.6f), new Vector2(34f, -104.6f), new Vector2(49.9f, -98f), new Vector2(64.7f, -89f), new Vector2(77.8f, -77.8f), new Vector2(89f, -64.7f), new Vector2(98f, -49.9f), new Vector2(104.6f, -34f), new Vector2(108.6f, -17.2f) }, new Rgba(0.95f, 0.8f, 0.5f, 0.95f), 4f, true),
                    },
                    new SurvivorPart("CrossA")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(-16f, 0f), new Vector2(16f, 0f) }, new Rgba(0.95f, 0.8f, 0.5f, 0.95f), 3f, false),
                    },
                    new SurvivorPart("CrossB")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, -16f), new Vector2(0f, 16f) }, new Rgba(0.95f, 0.8f, 0.5f, 0.95f), 3f, false),
                    },
                },
            },
        };

        public static SurvivorStrike Meteor() => new SurvivorStrike
        {
            ActivationBurstRadius = 75f,
            BurstColor = new Rgba(1f, 0.55f, 0.15f),
            HitShape = new SurvivorCircleHitShape(55f),
            Visual = new SurvivorPart("Meteor")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(55f, 0f), new Vector2(54.3f, 8.6f), new Vector2(52.3f, 17f), new Vector2(49f, 25f), new Vector2(44.5f, 32.3f), new Vector2(38.9f, 38.9f), new Vector2(32.3f, 44.5f), new Vector2(25f, 49f), new Vector2(17f, 52.3f), new Vector2(8.6f, 54.3f), new Vector2(0f, 55f), new Vector2(-8.6f, 54.3f), new Vector2(-17f, 52.3f), new Vector2(-25f, 49f), new Vector2(-32.3f, 44.5f), new Vector2(-38.9f, 38.9f), new Vector2(-44.5f, 32.3f), new Vector2(-49f, 25f), new Vector2(-52.3f, 17f), new Vector2(-54.3f, 8.6f), new Vector2(-55f, 0f), new Vector2(-54.3f, -8.6f), new Vector2(-52.3f, -17f), new Vector2(-49f, -25f), new Vector2(-44.5f, -32.3f), new Vector2(-38.9f, -38.9f), new Vector2(-32.3f, -44.5f), new Vector2(-25f, -49f), new Vector2(-17f, -52.3f), new Vector2(-8.6f, -54.3f), new Vector2(0f, -55f), new Vector2(8.6f, -54.3f), new Vector2(17f, -52.3f), new Vector2(25f, -49f), new Vector2(32.3f, -44.5f), new Vector2(38.9f, -38.9f), new Vector2(44.5f, -32.3f), new Vector2(49f, -25f), new Vector2(52.3f, -17f), new Vector2(54.3f, -8.6f) }, new Rgba(1f, 0.4f, 0.1f, 0.4f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(55f, 0f), new Vector2(54.3f, 8.6f), new Vector2(52.3f, 17f), new Vector2(49f, 25f), new Vector2(44.5f, 32.3f), new Vector2(38.9f, 38.9f), new Vector2(32.3f, 44.5f), new Vector2(25f, 49f), new Vector2(17f, 52.3f), new Vector2(8.6f, 54.3f), new Vector2(0f, 55f), new Vector2(-8.6f, 54.3f), new Vector2(-17f, 52.3f), new Vector2(-25f, 49f), new Vector2(-32.3f, 44.5f), new Vector2(-38.9f, 38.9f), new Vector2(-44.5f, 32.3f), new Vector2(-49f, 25f), new Vector2(-52.3f, 17f), new Vector2(-54.3f, 8.6f), new Vector2(-55f, 0f), new Vector2(-54.3f, -8.6f), new Vector2(-52.3f, -17f), new Vector2(-49f, -25f), new Vector2(-44.5f, -32.3f), new Vector2(-38.9f, -38.9f), new Vector2(-32.3f, -44.5f), new Vector2(-25f, -49f), new Vector2(-17f, -52.3f), new Vector2(-8.6f, -54.3f), new Vector2(0f, -55f), new Vector2(8.6f, -54.3f), new Vector2(17f, -52.3f), new Vector2(25f, -49f), new Vector2(32.3f, -44.5f), new Vector2(38.9f, -38.9f), new Vector2(44.5f, -32.3f), new Vector2(49f, -25f), new Vector2(52.3f, -17f), new Vector2(54.3f, -8.6f) }, new Rgba(1f, 0.75f, 0.35f, 0.95f), 3f, true),
                    },
                    new SurvivorPart("Rock") { Shape = new SurvivorFallingMeteor { RockRadius = 18f } },
                },
            },
        };

        public static SurvivorStrike Scythe() => new SurvivorStrike
        {
            HitShape = new SurvivorPolygonHitShape(new[] { new Vector2(0f, 0f), new Vector2(26f, -147.7f), new Vector2(48.6f, -141.9f), new Vector2(69.9f, -132.7f), new Vector2(89.6f, -120.3f), new Vector2(107.1f, -105f), new Vector2(122f, -87.2f), new Vector2(134f, -67.3f), new Vector2(142.8f, -45.8f), new Vector2(148.2f, -23.2f), new Vector2(150f, 0f), new Vector2(148.2f, 23.2f), new Vector2(142.8f, 45.8f), new Vector2(134f, 67.3f), new Vector2(122f, 87.2f), new Vector2(107.1f, 105f), new Vector2(89.6f, 120.3f), new Vector2(69.9f, 132.7f), new Vector2(48.6f, 141.9f), new Vector2(26f, 147.7f) }),
            Visual = new SurvivorPart("Scythe")
            {
                Children =
                {
                    new SurvivorPart("Slash")
                    {
                        Shape = new SurvivorArcSlash
                        {
                            OuterRadius = 150f,
                            InnerRadius = 70f,
                            ArcDegrees = 160f,
                            Color = new Rgba(0.75f, 0.15f, 0.28f, 0.6f),
                            EdgeColor = new Rgba(1f, 0.75f, 0.8f),
                        },
                    },
                },
            },
        };

        public static SurvivorZone ShadowTrail() => new SurvivorZone
        {
            HitShape = new SurvivorCircleHitShape(30f),
            Visual = new SurvivorPart("ShadowTrail")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(30f, 0f), new Vector2(28.5f, 9.3f), new Vector2(24.3f, 17.6f), new Vector2(17.6f, 24.3f), new Vector2(9.3f, 28.5f), new Vector2(0f, 30f), new Vector2(-9.3f, 28.5f), new Vector2(-17.6f, 24.3f), new Vector2(-24.3f, 17.6f), new Vector2(-28.5f, 9.3f), new Vector2(-30f, 0f), new Vector2(-28.5f, -9.3f), new Vector2(-24.3f, -17.6f), new Vector2(-17.6f, -24.3f), new Vector2(-9.3f, -28.5f), new Vector2(0f, -30f), new Vector2(9.3f, -28.5f), new Vector2(17.6f, -24.3f), new Vector2(24.3f, -17.6f), new Vector2(28.5f, -9.3f) }, new Rgba(0.2f, 0.08f, 0.35f, 0.45f)),
                    },
                    new SurvivorPart("Wisps") { Shape = new SurvivorEmitterShape(ShadowTrailWisps) },
                },
            },
        };

        public static SurvivorStrike Shockwave() => new SurvivorStrike
        {
            ActivationBurstRadius = 140f,
            BurstColor = new Rgba(1f, 0.9f, 0.45f),
            HitShape = new SurvivorCircleHitShape(140f),
            Visual = new SurvivorPart("Shockwave")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(140f, 0f), new Vector2(138.3f, 21.9f), new Vector2(133.1f, 43.3f), new Vector2(124.7f, 63.6f), new Vector2(113.3f, 82.3f), new Vector2(99f, 99f), new Vector2(82.3f, 113.3f), new Vector2(63.6f, 124.7f), new Vector2(43.3f, 133.1f), new Vector2(21.9f, 138.3f), new Vector2(0f, 140f), new Vector2(-21.9f, 138.3f), new Vector2(-43.3f, 133.1f), new Vector2(-63.6f, 124.7f), new Vector2(-82.3f, 113.3f), new Vector2(-99f, 99f), new Vector2(-113.3f, 82.3f), new Vector2(-124.7f, 63.6f), new Vector2(-133.1f, 43.3f), new Vector2(-138.3f, 21.9f), new Vector2(-140f, 0f), new Vector2(-138.3f, -21.9f), new Vector2(-133.1f, -43.3f), new Vector2(-124.7f, -63.6f), new Vector2(-113.3f, -82.3f), new Vector2(-99f, -99f), new Vector2(-82.3f, -113.3f), new Vector2(-63.6f, -124.7f), new Vector2(-43.3f, -133.1f), new Vector2(-21.9f, -138.3f), new Vector2(0f, -140f), new Vector2(21.9f, -138.3f), new Vector2(43.3f, -133.1f), new Vector2(63.6f, -124.7f), new Vector2(82.3f, -113.3f), new Vector2(99f, -99f), new Vector2(113.3f, -82.3f), new Vector2(124.7f, -63.6f), new Vector2(133.1f, -43.3f), new Vector2(138.3f, -21.9f) }, new Rgba(0.95f, 0.85f, 0.5f, 0.18f)),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(140f, 0f), new Vector2(138.3f, 21.9f), new Vector2(133.1f, 43.3f), new Vector2(124.7f, 63.6f), new Vector2(113.3f, 82.3f), new Vector2(99f, 99f), new Vector2(82.3f, 113.3f), new Vector2(63.6f, 124.7f), new Vector2(43.3f, 133.1f), new Vector2(21.9f, 138.3f), new Vector2(0f, 140f), new Vector2(-21.9f, 138.3f), new Vector2(-43.3f, 133.1f), new Vector2(-63.6f, 124.7f), new Vector2(-82.3f, 113.3f), new Vector2(-99f, 99f), new Vector2(-113.3f, 82.3f), new Vector2(-124.7f, 63.6f), new Vector2(-133.1f, 43.3f), new Vector2(-138.3f, 21.9f), new Vector2(-140f, 0f), new Vector2(-138.3f, -21.9f), new Vector2(-133.1f, -43.3f), new Vector2(-124.7f, -63.6f), new Vector2(-113.3f, -82.3f), new Vector2(-99f, -99f), new Vector2(-82.3f, -113.3f), new Vector2(-63.6f, -124.7f), new Vector2(-43.3f, -133.1f), new Vector2(-21.9f, -138.3f), new Vector2(0f, -140f), new Vector2(21.9f, -138.3f), new Vector2(43.3f, -133.1f), new Vector2(63.6f, -124.7f), new Vector2(82.3f, -113.3f), new Vector2(99f, -99f), new Vector2(113.3f, -82.3f), new Vector2(124.7f, -63.6f), new Vector2(133.1f, -43.3f), new Vector2(138.3f, -21.9f) }, new Rgba(1f, 0.92f, 0.6f, 0.9f), 4f, true),
                    },
                    new SurvivorPart("Crack0")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, 0f), new Vector2(19.5f, -0.3f), new Vector2(38.2f, -2.2f), new Vector2(58.3f, -13.6f), new Vector2(80.6f, -19.5f), new Vector2(102.6f, -23.5f), new Vector2(123.6f, -12.1f), new Vector2(147.3f, -30.8f) }, new Rgba(0.4f, 0.3f, 0.15f, 0.85f), 3f, false),
                    },
                    new SurvivorPart("Crack1")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, 0f), new Vector2(14.2f, 19.7f), new Vector2(35.2f, 32.7f), new Vector2(61.5f, 44.3f), new Vector2(77.6f, 66.8f), new Vector2(97f, 73.7f), new Vector2(88.8f, 112f) }, new Rgba(0.4f, 0.3f, 0.15f, 0.85f), 3f, false),
                    },
                    new SurvivorPart("Crack2")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, 0f), new Vector2(-3.5f, 23.6f), new Vector2(-5.2f, 45.2f), new Vector2(4f, 64f), new Vector2(-13.6f, 83.1f), new Vector2(-3.2f, 106.5f), new Vector2(-10.4f, 129.9f) }, new Rgba(0.4f, 0.3f, 0.15f, 0.85f), 3f, false),
                    },
                    new SurvivorPart("Crack3")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, 0f), new Vector2(-23.3f, 11.5f), new Vector2(-40.7f, 22.3f), new Vector2(-64.3f, 26.7f), new Vector2(-78.1f, 54f), new Vector2(-96.5f, 75.9f), new Vector2(-131.3f, 61.2f) }, new Rgba(0.4f, 0.3f, 0.15f, 0.85f), 3f, false),
                    },
                    new SurvivorPart("Crack4")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, 0f), new Vector2(-22.7f, -3.3f), new Vector2(-43.7f, -18.7f), new Vector2(-64.4f, -30.7f), new Vector2(-85.8f, -34.3f), new Vector2(-109.8f, -38.6f), new Vector2(-126.2f, -58.2f) }, new Rgba(0.4f, 0.3f, 0.15f, 0.85f), 3f, false),
                    },
                    new SurvivorPart("Crack5")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, 0f), new Vector2(0.3f, -22.7f), new Vector2(1.1f, -41.3f), new Vector2(8.6f, -65.3f), new Vector2(-11.4f, -91.3f), new Vector2(1.6f, -113.9f), new Vector2(-8f, -131.9f) }, new Rgba(0.4f, 0.3f, 0.15f, 0.85f), 3f, false),
                    },
                    new SurvivorPart("Crack6")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(0f, 0f), new Vector2(7.1f, -17.8f), new Vector2(17.8f, -41.2f), new Vector2(31.4f, -57.3f), new Vector2(34.9f, -85.2f), new Vector2(60.7f, -97.1f), new Vector2(86.2f, -112.1f) }, new Rgba(0.4f, 0.3f, 0.15f, 0.85f), 3f, false),
                    },
                    new SurvivorPart("Debris") { Shape = new SurvivorEmitterShape(ShockwaveDebris) },
                },
            },
        };

        public static SurvivorStrike Mend() => new SurvivorStrike
        {
            HitShape = new SurvivorCircleHitShape(90f),
            Visual = new SurvivorPart("Mend")
            {
                Children =
                {
                    new SurvivorPart("Glow")
                    {
                        Scale = new Vector2(2.1f, 2.1f),
                        Modulate = new Rgba(1f, 0.52f, 0.6f, 0.45f),
                        Shape = new SurvivorGlowShape(true),
                    },
                    new SurvivorPart("Ring")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(90f, 0f), new Vector2(88.9f, 14.1f), new Vector2(85.6f, 27.8f), new Vector2(80.2f, 40.9f), new Vector2(72.8f, 52.9f), new Vector2(63.6f, 63.6f), new Vector2(52.9f, 72.8f), new Vector2(40.9f, 80.2f), new Vector2(27.8f, 85.6f), new Vector2(14.1f, 88.9f), new Vector2(0f, 90f), new Vector2(-14.1f, 88.9f), new Vector2(-27.8f, 85.6f), new Vector2(-40.9f, 80.2f), new Vector2(-52.9f, 72.8f), new Vector2(-63.6f, 63.6f), new Vector2(-72.8f, 52.9f), new Vector2(-80.2f, 40.9f), new Vector2(-85.6f, 27.8f), new Vector2(-88.9f, 14.1f), new Vector2(-90f, 0f), new Vector2(-88.9f, -14.1f), new Vector2(-85.6f, -27.8f), new Vector2(-80.2f, -40.9f), new Vector2(-72.8f, -52.9f), new Vector2(-63.6f, -63.6f), new Vector2(-52.9f, -72.8f), new Vector2(-40.9f, -80.2f), new Vector2(-27.8f, -85.6f), new Vector2(-14.1f, -88.9f), new Vector2(0f, -90f), new Vector2(14.1f, -88.9f), new Vector2(27.8f, -85.6f), new Vector2(40.9f, -80.2f), new Vector2(52.9f, -72.8f), new Vector2(63.6f, -63.6f), new Vector2(72.8f, -52.9f), new Vector2(80.2f, -40.9f), new Vector2(85.6f, -27.8f), new Vector2(88.9f, -14.1f) }, new Rgba(1f, 0.62f, 0.68f, 0.85f), 3f, true),
                    },
                    new SurvivorPart("Plus0")
                    {
                        Position = new Vector2(0.0f, -58.0f),
                        Children =
                        {
                            new SurvivorPart("Bar") { Shape = new SurvivorLineShape(new[] { new Vector2(-9f, 0f), new Vector2(9f, 0f) }, new Rgba(1f, 0.78f, 0.82f), 4f, false) },
                            new SurvivorPart("Post") { Shape = new SurvivorLineShape(new[] { new Vector2(0f, -9f), new Vector2(0f, 9f) }, new Rgba(1f, 0.78f, 0.82f), 4f, false) },
                        },
                    },
                    new SurvivorPart("Plus1")
                    {
                        Position = new Vector2(50.2f, 29.0f),
                        Children =
                        {
                            new SurvivorPart("Bar") { Shape = new SurvivorLineShape(new[] { new Vector2(-9f, 0f), new Vector2(9f, 0f) }, new Rgba(1f, 0.78f, 0.82f), 4f, false) },
                            new SurvivorPart("Post") { Shape = new SurvivorLineShape(new[] { new Vector2(0f, -9f), new Vector2(0f, 9f) }, new Rgba(1f, 0.78f, 0.82f), 4f, false) },
                        },
                    },
                    new SurvivorPart("Plus2")
                    {
                        Position = new Vector2(-50.2f, 29.0f),
                        Children =
                        {
                            new SurvivorPart("Bar") { Shape = new SurvivorLineShape(new[] { new Vector2(-9f, 0f), new Vector2(9f, 0f) }, new Rgba(1f, 0.78f, 0.82f), 4f, false) },
                            new SurvivorPart("Post") { Shape = new SurvivorLineShape(new[] { new Vector2(0f, -9f), new Vector2(0f, 9f) }, new Rgba(1f, 0.78f, 0.82f), 4f, false) },
                        },
                    },
                },
            },
        };

        public static SurvivorStrike Silence() => new SurvivorStrike
        {
            HitShape = new SurvivorCircleHitShape(220f),
            Visual = new SurvivorPart("Silence")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(220f, 0f), new Vector2(217.3f, 34.4f), new Vector2(209.2f, 68f), new Vector2(196f, 99.9f), new Vector2(178f, 129.3f), new Vector2(155.6f, 155.6f), new Vector2(129.3f, 178f), new Vector2(99.9f, 196f), new Vector2(68f, 209.2f), new Vector2(34.4f, 217.3f), new Vector2(0f, 220f), new Vector2(-34.4f, 217.3f), new Vector2(-68f, 209.2f), new Vector2(-99.9f, 196f), new Vector2(-129.3f, 178f), new Vector2(-155.6f, 155.6f), new Vector2(-178f, 129.3f), new Vector2(-196f, 99.9f), new Vector2(-209.2f, 68f), new Vector2(-217.3f, 34.4f), new Vector2(-220f, 0f), new Vector2(-217.3f, -34.4f), new Vector2(-209.2f, -68f), new Vector2(-196f, -99.9f), new Vector2(-178f, -129.3f), new Vector2(-155.6f, -155.6f), new Vector2(-129.3f, -178f), new Vector2(-99.9f, -196f), new Vector2(-68f, -209.2f), new Vector2(-34.4f, -217.3f), new Vector2(0f, -220f), new Vector2(34.4f, -217.3f), new Vector2(68f, -209.2f), new Vector2(99.9f, -196f), new Vector2(129.3f, -178f), new Vector2(155.6f, -155.6f), new Vector2(178f, -129.3f), new Vector2(196f, -99.9f), new Vector2(209.2f, -68f), new Vector2(217.3f, -34.4f) }, new Rgba(0.7f, 0.7f, 0.78f, 0.14f)),
                    },
                    new SurvivorPart("Dashes")
                    {
                        Spin = 0.6981317007977318f,
                        Children =
                        {
                            new SurvivorPart("Dash0")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(220f, 0f), new Vector2(218.7f, 24.2f), new Vector2(214.7f, 48f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash1")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(203.3f, 84.2f), new Vector2(192.8f, 106f), new Vector2(180f, 126.5f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash2")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(155.6f, 155.6f), new Vector2(137.5f, 171.7f), new Vector2(117.9f, 185.8f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash3")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(84.2f, 203.3f), new Vector2(61.4f, 211.3f), new Vector2(37.8f, 216.7f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash4")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(0f, 220f), new Vector2(-24.2f, 218.7f), new Vector2(-48f, 214.7f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash5")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-84.2f, 203.3f), new Vector2(-106f, 192.8f), new Vector2(-126.5f, 180f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash6")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-155.6f, 155.6f), new Vector2(-171.7f, 137.5f), new Vector2(-185.8f, 117.9f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash7")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-203.3f, 84.2f), new Vector2(-211.3f, 61.4f), new Vector2(-216.7f, 37.8f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash8")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-220f, 0f), new Vector2(-218.7f, -24.2f), new Vector2(-214.7f, -48f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash9")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-203.3f, -84.2f), new Vector2(-192.8f, -106f), new Vector2(-180f, -126.5f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash10")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-155.6f, -155.6f), new Vector2(-137.5f, -171.7f), new Vector2(-117.9f, -185.8f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash11")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(-84.2f, -203.3f), new Vector2(-61.4f, -211.3f), new Vector2(-37.8f, -216.7f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash12")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(0f, -220f), new Vector2(24.2f, -218.7f), new Vector2(48f, -214.7f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash13")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(84.2f, -203.3f), new Vector2(106f, -192.8f), new Vector2(126.5f, -180f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash14")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(155.6f, -155.6f), new Vector2(171.7f, -137.5f), new Vector2(185.8f, -117.9f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                            new SurvivorPart("Dash15")
                            {
                                Shape = new SurvivorLineShape(new[] { new Vector2(203.3f, -84.2f), new Vector2(211.3f, -61.4f), new Vector2(216.7f, -37.8f) }, new Rgba(0.85f, 0.85f, 0.92f, 0.9f), 4f, false),
                            },
                        },
                    },
                },
            },
        };

        public static SurvivorTimeWarp TimeWarp() => new SurvivorTimeWarp { Layer = 50 };

        public static SurvivorStrike TeleportFlash() => new SurvivorStrike
        {
            ActivationBurstRadius = 80f,
            BurstColor = new Rgba(0.55f, 0.75f, 1f),
            HitShape = new SurvivorCircleHitShape(80f),
            Visual = new SurvivorPart("TeleportFlash")
            {
                Children =
                {
                    new SurvivorPart("Glow")
                    {
                        Scale = new Vector2(0.9375f, 0.9375f),
                        Modulate = new Rgba(0.5f, 0.7f, 1f, 0.8f),
                        Shape = new SurvivorGlowShape(true),
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(40f, 0f), new Vector2(39.5f, 6.3f), new Vector2(38f, 12.4f), new Vector2(35.6f, 18.2f), new Vector2(32.4f, 23.5f), new Vector2(28.3f, 28.3f), new Vector2(23.5f, 32.4f), new Vector2(18.2f, 35.6f), new Vector2(12.4f, 38f), new Vector2(6.3f, 39.5f), new Vector2(0f, 40f), new Vector2(-6.3f, 39.5f), new Vector2(-12.4f, 38f), new Vector2(-18.2f, 35.6f), new Vector2(-23.5f, 32.4f), new Vector2(-28.3f, 28.3f), new Vector2(-32.4f, 23.5f), new Vector2(-35.6f, 18.2f), new Vector2(-38f, 12.4f), new Vector2(-39.5f, 6.3f), new Vector2(-40f, 0f), new Vector2(-39.5f, -6.3f), new Vector2(-38f, -12.4f), new Vector2(-35.6f, -18.2f), new Vector2(-32.4f, -23.5f), new Vector2(-28.3f, -28.3f), new Vector2(-23.5f, -32.4f), new Vector2(-18.2f, -35.6f), new Vector2(-12.4f, -38f), new Vector2(-6.3f, -39.5f), new Vector2(0f, -40f), new Vector2(6.3f, -39.5f), new Vector2(12.4f, -38f), new Vector2(18.2f, -35.6f), new Vector2(23.5f, -32.4f), new Vector2(28.3f, -28.3f), new Vector2(32.4f, -23.5f), new Vector2(35.6f, -18.2f), new Vector2(38f, -12.4f), new Vector2(39.5f, -6.3f) }, new Rgba(0.75f, 0.88f, 1f), 3f, true),
                    },
                },
            },
        };

        public static SurvivorStrike Thrust() => new SurvivorStrike
        {
            HitShape = new SurvivorRectHitShape(new Vector2(220f, 36f), new Vector2(126f, 0f)),
            Visual = new SurvivorPart("Thrust")
            {
                Children =
                {
                    new SurvivorPart("Glow")
                    {
                        Position = new Vector2(130f, 0f),
                        Scale = new Vector2(2.2f, 0.5f),
                        Modulate = new Rgba(0.55f, 0.82f, 1f, 0.5f),
                        Shape = new SurvivorGlowShape(true),
                    },
                    new SurvivorPart("Spear")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(16f, -16f), new Vector2(236f, 0f), new Vector2(16f, 16f) }, new Rgba(0.55f, 0.82f, 1f, 0.45f)),
                    },
                    new SurvivorPart("Core")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(16f, -5f), new Vector2(244f, 0f), new Vector2(16f, 5f) }, new Rgba(0.9f, 0.97f, 1f)),
                    },
                    new SurvivorPart("Streak0")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(30f, -11f), new Vector2(150f, -4.4f) }, new Rgba(0.8f, 0.92f, 1f, 0.7f), 2f, false),
                    },
                    new SurvivorPart("Streak1")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(30f, 11f), new Vector2(150f, 4.4f) }, new Rgba(0.8f, 0.92f, 1f, 0.7f), 2f, false),
                    },
                },
            },
        };

        public static SurvivorZone ToxicCloud() => new SurvivorZone
        {
            HitShape = new SurvivorCircleHitShape(120f),
            Visual = new SurvivorPart("ToxicCloud")
            {
                Children =
                {
                    new SurvivorPart("Wobble")
                    {
                        Spin = 0.5235987755982988f,
                        Children =
                        {
                            new SurvivorPart("Cloud")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(138f, 0f), new Vector2(114.2f, 30f), new Vector2(120.3f, 71.1f), new Vector2(75.4f, 76.2f), new Vector2(55.1f, 95.5f), new Vector2(31.4f, 121.6f), new Vector2(0f, 100.2f), new Vector2(-30.7f, 112.3f), new Vector2(-62.5f, 122.9f), new Vector2(-92.2f, 86.7f), new Vector2(-110.1f, 64.9f), new Vector2(-98.9f, 36.1f), new Vector2(-134.3f, 0f), new Vector2(-130.5f, -30.4f), new Vector2(-101.8f, -52.3f), new Vector2(-90.4f, -72.7f), new Vector2(-51.5f, -94.6f), new Vector2(-27.7f, -111.1f), new Vector2(0f, -100.1f), new Vector2(27.6f, -100.9f), new Vector2(58f, -87.6f), new Vector2(97.9f, -89.8f), new Vector2(92.3f, -55.6f), new Vector2(111.4f, -30f) }, new Rgba(0.4f, 0.85f, 0.25f, 0.28f)),
                            },
                            new SurvivorPart("Core")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(69.1f, 0f), new Vector2(91f, 20.5f), new Vector2(68.9f, 34f), new Vector2(48.5f, 53.4f), new Vector2(36.6f, 77.5f), new Vector2(18.2f, 64f), new Vector2(0f, 80.8f), new Vector2(-18.1f, 78.5f), new Vector2(-33.2f, 70f), new Vector2(-66.3f, 64f), new Vector2(-74.2f, 36.6f), new Vector2(-73.6f, 18.2f), new Vector2(-87.8f, 0f), new Vector2(-85f, -19.4f), new Vector2(-62.4f, -44.5f), new Vector2(-66.4f, -63.7f), new Vector2(-44.4f, -77.2f), new Vector2(-22.5f, -69.7f), new Vector2(0f, -75.8f), new Vector2(17.2f, -64.1f), new Vector2(36.8f, -63.3f), new Vector2(60.5f, -65.9f), new Vector2(68f, -46.3f), new Vector2(90.9f, -24.1f) }, new Rgba(0.55f, 1f, 0.35f, 0.22f)),
                            },
                        },
                    },
                    new SurvivorPart("Bubbles") { Shape = new SurvivorEmitterShape(ToxicCloudBubbles) },
                },
            },
        };

        public static SurvivorZone Whirlwind() => new SurvivorZone
        {
            HitShape = new SurvivorCircleHitShape(110f),
            Visual = new SurvivorPart("Whirlwind")
            {
                Children =
                {
                    new SurvivorPart("Fill")
                    {
                        Shape = new SurvivorPolygonShape(new[] { new Vector2(110f, 0f), new Vector2(108.6f, 17.2f), new Vector2(104.6f, 34f), new Vector2(98f, 49.9f), new Vector2(89f, 64.7f), new Vector2(77.8f, 77.8f), new Vector2(64.7f, 89f), new Vector2(49.9f, 98f), new Vector2(34f, 104.6f), new Vector2(17.2f, 108.6f), new Vector2(0f, 110f), new Vector2(-17.2f, 108.6f), new Vector2(-34f, 104.6f), new Vector2(-49.9f, 98f), new Vector2(-64.7f, 89f), new Vector2(-77.8f, 77.8f), new Vector2(-89f, 64.7f), new Vector2(-98f, 49.9f), new Vector2(-104.6f, 34f), new Vector2(-108.6f, 17.2f), new Vector2(-110f, 0f), new Vector2(-108.6f, -17.2f), new Vector2(-104.6f, -34f), new Vector2(-98f, -49.9f), new Vector2(-89f, -64.7f), new Vector2(-77.8f, -77.8f), new Vector2(-64.7f, -89f), new Vector2(-49.9f, -98f), new Vector2(-34f, -104.6f), new Vector2(-17.2f, -108.6f), new Vector2(0f, -110f), new Vector2(17.2f, -108.6f), new Vector2(34f, -104.6f), new Vector2(49.9f, -98f), new Vector2(64.7f, -89f), new Vector2(77.8f, -77.8f), new Vector2(89f, -64.7f), new Vector2(98f, -49.9f), new Vector2(104.6f, -34f), new Vector2(108.6f, -17.2f) }, new Rgba(0.75f, 0.85f, 1f, 0.1f)),
                    },
                    new SurvivorPart("Blades")
                    {
                        Spin = 12.566370614359172f,
                        Children =
                        {
                            new SurvivorPart("Blade0")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(60f, 0f), new Vector2(63.8f, 6.9f), new Vector2(66.7f, 14.7f), new Vector2(68.7f, 23.1f), new Vector2(69.6f, 32.2f), new Vector2(69.3f, 41.7f), new Vector2(67.7f, 51.4f), new Vector2(64.7f, 61.3f), new Vector2(60.4f, 71.1f), new Vector2(54.7f, 80.7f), new Vector2(47.6f, 89.8f), new Vector2(39.2f, 98.3f), new Vector2(29.4f, 106f), new Vector2(29.4f, 106f), new Vector2(37.8f, 95f), new Vector2(44.3f, 83.6f), new Vector2(49.2f, 72.5f), new Vector2(52.6f, 61.9f), new Vector2(54.9f, 52f), new Vector2(56.5f, 43f), new Vector2(57.7f, 34.7f), new Vector2(58.6f, 27.1f), new Vector2(59.3f, 20f), new Vector2(59.9f, 13.2f), new Vector2(60.2f, 6.5f), new Vector2(60f, 0f) }, new Rgba(0.85f, 0.93f, 1f, 0.75f)),
                            },
                            new SurvivorPart("Blade1")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-30f, 52f), new Vector2(-37.9f, 51.8f), new Vector2(-46.1f, 50.4f), new Vector2(-54.4f, 47.9f), new Vector2(-62.7f, 44.2f), new Vector2(-70.7f, 39.1f), new Vector2(-78.4f, 32.9f), new Vector2(-85.5f, 25.4f), new Vector2(-91.8f, 16.8f), new Vector2(-97.2f, 7f), new Vector2(-101.6f, -3.7f), new Vector2(-104.7f, -15.2f), new Vector2(-106.5f, -27.5f), new Vector2(-106.5f, -27.5f), new Vector2(-101.1f, -14.7f), new Vector2(-94.6f, -3.4f), new Vector2(-87.4f, 6.3f), new Vector2(-79.9f, 14.6f), new Vector2(-72.5f, 21.5f), new Vector2(-65.5f, 27.5f), new Vector2(-58.9f, 32.6f), new Vector2(-52.8f, 37.2f), new Vector2(-47f, 41.4f), new Vector2(-41.4f, 45.3f), new Vector2(-35.8f, 48.9f), new Vector2(-30f, 52f) }, new Rgba(0.85f, 0.93f, 1f, 0.75f)),
                            },
                            new SurvivorPart("Blade2")
                            {
                                Shape = new SurvivorPolygonShape(new[] { new Vector2(-30f, -52f), new Vector2(-25.9f, -58.7f), new Vector2(-20.6f, -65.1f), new Vector2(-14.3f, -71.1f), new Vector2(-6.9f, -76.4f), new Vector2(1.5f, -80.8f), new Vector2(10.7f, -84.3f), new Vector2(20.7f, -86.7f), new Vector2(31.4f, -87.9f), new Vector2(42.5f, -87.7f), new Vector2(54f, -86.2f), new Vector2(65.6f, -83.1f), new Vector2(77.1f, -78.5f), new Vector2(77.1f, -78.5f), new Vector2(63.3f, -80.2f), new Vector2(50.3f, -80.2f), new Vector2(38.2f, -78.8f), new Vector2(27.3f, -76.5f), new Vector2(17.6f, -73.6f), new Vector2(9f, -70.4f), new Vector2(1.2f, -67.3f), new Vector2(-5.8f, -64.3f), new Vector2(-12.4f, -61.4f), new Vector2(-18.5f, -58.5f), new Vector2(-24.4f, -55.4f), new Vector2(-30f, -52f) }, new Rgba(0.85f, 0.93f, 1f, 0.75f)),
                            },
                        },
                    },
                    new SurvivorPart("Outline")
                    {
                        Shape = new SurvivorLineShape(new[] { new Vector2(110f, 0f), new Vector2(108.6f, 17.2f), new Vector2(104.6f, 34f), new Vector2(98f, 49.9f), new Vector2(89f, 64.7f), new Vector2(77.8f, 77.8f), new Vector2(64.7f, 89f), new Vector2(49.9f, 98f), new Vector2(34f, 104.6f), new Vector2(17.2f, 108.6f), new Vector2(0f, 110f), new Vector2(-17.2f, 108.6f), new Vector2(-34f, 104.6f), new Vector2(-49.9f, 98f), new Vector2(-64.7f, 89f), new Vector2(-77.8f, 77.8f), new Vector2(-89f, 64.7f), new Vector2(-98f, 49.9f), new Vector2(-104.6f, 34f), new Vector2(-108.6f, 17.2f), new Vector2(-110f, 0f), new Vector2(-108.6f, -17.2f), new Vector2(-104.6f, -34f), new Vector2(-98f, -49.9f), new Vector2(-89f, -64.7f), new Vector2(-77.8f, -77.8f), new Vector2(-64.7f, -89f), new Vector2(-49.9f, -98f), new Vector2(-34f, -104.6f), new Vector2(-17.2f, -108.6f), new Vector2(0f, -110f), new Vector2(17.2f, -108.6f), new Vector2(34f, -104.6f), new Vector2(49.9f, -98f), new Vector2(64.7f, -89f), new Vector2(77.8f, -77.8f), new Vector2(89f, -64.7f), new Vector2(98f, -49.9f), new Vector2(104.6f, -34f), new Vector2(108.6f, -17.2f) }, new Rgba(0.85f, 0.92f, 1f, 0.6f), 2f, true),
                    },
                    new SurvivorPart("Gusts") { Shape = new SurvivorEmitterShape(WhirlwindGusts) },
                },
            },
        };
    }
}
