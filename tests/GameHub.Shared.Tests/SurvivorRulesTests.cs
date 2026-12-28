using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SurvivorRulesTests
{
    private static readonly SurvivorHit GoodHit = new() { Damage = 1 };
    private static readonly SurvivorHit BadHit = new() { Damage = -1 };
    private static readonly SurvivorStrikeSpellEffect GoodStrike = new() { Strike = () => new SurvivorStrike(), Hit = GoodHit };
    private static readonly SurvivorStrikeSpellEffect BadStrike = new();
    private static readonly SurvivorStatus GoodStatus = new SurvivorModifierStatus { SpeedMultiplier = 0.5f };
    private static readonly SurvivorStatus BadStatus = new SurvivorModifierStatus { Duration = 0f };
    private static readonly SurvivorSpellDefinition Spell = new() { Effect = GoodStrike };

    public static TheoryData<string, SurvivorSpellEffect> InvalidEffects => new()
    {
        { "cast without a spell", new SurvivorCastSpellEffect() },
        { "cast of an empty spell", new SurvivorCastSpellEffect { Spell = new SurvivorSpellDefinition() } },
        { "cast without damage", new SurvivorCastSpellEffect { Spell = Spell, DamageMultiplier = 0f } },
        { "cast without area", new SurvivorCastSpellEffect { Spell = Spell, AreaMultiplier = float.NaN } },
        { "empty composite", new SurvivorCompositeSpellEffect() },
        { "composite with a hole", new SurvivorCompositeSpellEffect { Effects = new SurvivorSpellEffect[] { null! } } },
        { "composite with a bad effect", new SurvivorCompositeSpellEffect { Effects = new SurvivorSpellEffect[] { GoodStrike, BadStrike } } },
        { "dash without distance", new SurvivorDashSpellEffect { Distance = 0f } },
        { "dash without duration", new SurvivorDashSpellEffect { Duration = 0f } },
        { "dash without trail spacing", new SurvivorDashSpellEffect { TrailSpacing = 0f } },
        { "dash with a bad trail", new SurvivorDashSpellEffect { Trail = new SurvivorZoneSpellEffect() } },
        { "dash with a bad landing", new SurvivorDashSpellEffect { LandingStrike = BadStrike } },
        { "decoy without a scene", new SurvivorDecoySpellEffect() },
        { "decoy without duration", new SurvivorDecoySpellEffect { Decoy = () => new SurvivorDecoy(), Duration = 0f } },
        { "decoy without health", new SurvivorDecoySpellEffect { Decoy = () => new SurvivorDecoy(), Health = 0 } },
        { "decoy without attraction", new SurvivorDecoySpellEffect { Decoy = () => new SurvivorDecoy(), AttractRadius = 0f } },
        { "decoy with a bad explosion", new SurvivorDecoySpellEffect { Decoy = () => new SurvivorDecoy(), Explosion = BadStrike } },
        { "echo without damage", new SurvivorEchoSpellEffect { DamageMultiplier = 0f } },
        { "global status with nothing", new SurvivorGlobalStatusSpellEffect() },
        { "global status without radius", new SurvivorGlobalStatusSpellEffect { Status = GoodStatus, Radius = 0f } },
        { "global status with a bad status", new SurvivorGlobalStatusSpellEffect { Status = BadStatus } },
        { "global status with a bad hit", new SurvivorGlobalStatusSpellEffect { Hit = BadHit } },
        { "grapple without range", new SurvivorGrappleSpellEffect { Range = 0f } },
        { "grapple with a negative stop", new SurvivorGrappleSpellEffect { StopDistance = -1f } },
        { "grapple without duration", new SurvivorGrappleSpellEffect { PullDuration = 0f } },
        { "grapple with a bad hit", new SurvivorGrappleSpellEffect { Hit = BadHit } },
        { "haste without duration", new SurvivorHasteSpellEffect { Duration = 0f } },
        { "haste that slows", new SurvivorHasteSpellEffect { MoveSpeedMultiplier = 0f } },
        { "haste that freezes cooldowns", new SurvivorHasteSpellEffect { CooldownRateMultiplier = 0f } },
        { "mend without health", new SurvivorMendSpellEffect { Health = 0 } },
        { "mend with a bad pulse", new SurvivorMendSpellEffect { Pulse = BadStrike } },
        { "orbit without a hit", new SurvivorOrbitSpellEffect() },
        { "orbit without blades", new SurvivorOrbitSpellEffect { Hit = GoodHit, Blades = 0 } },
        { "orbit without radius", new SurvivorOrbitSpellEffect { Hit = GoodHit, Radius = 0f } },
        { "orbit without speed", new SurvivorOrbitSpellEffect { Hit = GoodHit, AngularSpeed = 0f } },
        { "orbit without duration", new SurvivorOrbitSpellEffect { Hit = GoodHit, Duration = 0f } },
        { "orbit without blade radius", new SurvivorOrbitSpellEffect { Hit = GoodHit, BladeRadius = 0f } },
        { "orbit without interval", new SurvivorOrbitSpellEffect { Hit = GoodHit, HitInterval = 0f } },
        { "orbit with a bad hit", new SurvivorOrbitSpellEffect { Hit = BadHit } },
        { "projectile without a scene", new SurvivorProjectileSpellEffect { Hit = GoodHit } },
        { "projectile without a hit", new SurvivorProjectileSpellEffect { Projectile = () => new SurvivorProjectile() } },
        { "projectile behind the caster", Projectile(effect => effect.SpawnOffset = -1f) },
        { "projectile with a negative aim", Projectile(effect => effect.AutoAimRange = -1f) },
        { "projectile without speed", Projectile(effect => effect.Speed = 0f) },
        { "projectile without lifetime", Projectile(effect => effect.Lifetime = 0f) },
        { "projectile without hits", Projectile(effect => effect.MaxHits = 0) },
        { "projectile with a bad hit", Projectile(effect => effect.Hit = BadHit) },
        { "repeat of nothing", new SurvivorRepeatSpellEffect() },
        { "repeat without a count", new SurvivorRepeatSpellEffect { Effect = GoodStrike, Count = 0 } },
        { "repeat without an interval", new SurvivorRepeatSpellEffect { Effect = GoodStrike, Interval = 0f } },
        { "repeat of a bad effect", new SurvivorRepeatSpellEffect { Effect = BadStrike } },
        { "scatter without a strike", new SurvivorScatterSpellEffect() },
        { "scatter without a count", new SurvivorScatterSpellEffect { Strike = GoodStrike, Count = 0 } },
        { "scatter without radius", new SurvivorScatterSpellEffect { Strike = GoodStrike, Radius = 0f } },
        { "scatter with a negative interval", new SurvivorScatterSpellEffect { Strike = GoodStrike, Interval = -1f } },
        { "scatter of a bad strike", new SurvivorScatterSpellEffect { Strike = BadStrike } },
        { "shield without absorption", new SurvivorShieldSpellEffect { AbsorbedDamage = 0 } },
        { "shield without duration", new SurvivorShieldSpellEffect { Duration = 0f } },
        { "slow time without a status", new SurvivorSlowTimeSpellEffect { Warp = () => new SurvivorTimeWarp() } },
        { "slow time without a warp", new SurvivorSlowTimeSpellEffect { Status = GoodStatus } },
        { "slow time with a bad status", new SurvivorSlowTimeSpellEffect { Status = BadStatus, Warp = () => new SurvivorTimeWarp() } },
        { "strike without a scene", BadStrike },
        { "strike with a negative aim", Strike(effect => effect.AutoAimRange = -1f) },
        { "strike with a negative windup", Strike(effect => effect.Windup = -1f) },
        { "strike that ends at once", Strike(effect => effect.ActiveDuration = 0f) },
        { "strike without scale", Strike(effect => effect.StartScale = 0f) },
        { "strike with a bad hit", Strike(effect => effect.Hit = BadHit) },
        { "teleport without distance", new SurvivorTeleportSpellEffect { MaxDistance = 0f } },
        { "teleport with a negative stop", new SurvivorTeleportSpellEffect { EnemyStopDistance = -1f } },
        { "teleport with a bad flash", new SurvivorTeleportSpellEffect { Flash = BadStrike } },
        { "zone without a scene", new SurvivorZoneSpellEffect() },
        { "zone with a negative aim", Zone(effect => effect.AutoAimRange = -1f) },
        { "zone behind the caster", Zone(effect => effect.CastDistance = -1f) },
        { "zone without duration", Zone(effect => effect.Duration = 0f) },
        { "zone without ticks", Zone(effect => effect.TickInterval = 0f) },
        { "zone that pushes", Zone(effect => effect.PullSpeed = -1f) },
        { "zone with a negative drift", Zone(effect => effect.DriftSpeed = -1f) },
        { "zone with a bad tick", Zone(effect => effect.TickHit = BadHit) },
        { "zone with a bad end", Zone(effect => effect.ExpirationHit = BadHit) },
    };

    [Theory]
    [MemberData(nameof(InvalidEffects))]
    public void AnInvalidSpellEffectSaysWhatItNeeds(string name, SurvivorSpellEffect effect)
    {
        Assert.False(string.IsNullOrWhiteSpace(effect.ValidationError()), name);
    }

    [Fact]
    public void ASpellDealsDamageWhenAnyPartOfItDoes()
    {
        SurvivorHit harmless = new() { Statuses = new[] { GoodStatus } };
        SurvivorHit poison = new() { Statuses = new SurvivorStatus[] { new SurvivorDamageOverTimeStatus() } };
        SurvivorHit lightning = new() { Effects = new SurvivorHitEffect[] { new SurvivorChainLightningHitEffect() } };
        SurvivorStrikeSpellEffect push = new() { Strike = () => new SurvivorStrike(), Hit = harmless };
        SurvivorSpellEffect[] harmful =
        {
            GoodStrike,
            new SurvivorStrikeSpellEffect { Hit = poison },
            new SurvivorOrbitSpellEffect { Hit = lightning },
            new SurvivorCastSpellEffect { Spell = Spell },
            new SurvivorCompositeSpellEffect { Effects = new SurvivorSpellEffect[] { push, GoodStrike } },
            new SurvivorDashSpellEffect { LandingStrike = GoodStrike },
            new SurvivorDashSpellEffect { Trail = new SurvivorZoneSpellEffect { TickHit = GoodHit } },
            new SurvivorDecoySpellEffect { Explosion = GoodStrike },
            new SurvivorGlobalStatusSpellEffect { Hit = GoodHit },
            new SurvivorGlobalStatusSpellEffect { Status = new SurvivorDamageOverTimeStatus() },
            new SurvivorGrappleSpellEffect { Hit = GoodHit },
            new SurvivorProjectileSpellEffect { Hit = GoodHit },
            new SurvivorRepeatSpellEffect { Effect = GoodStrike },
            new SurvivorScatterSpellEffect { Strike = GoodStrike },
            new SurvivorTeleportSpellEffect { Flash = GoodStrike },
            new SurvivorZoneSpellEffect { ExpirationHit = GoodHit },
        };
        SurvivorSpellEffect[] safe =
        {
            push,
            BadStrike,
            new SurvivorOrbitSpellEffect(),
            new SurvivorCastSpellEffect(),
            new SurvivorCastSpellEffect { Spell = new SurvivorSpellDefinition() },
            new SurvivorCompositeSpellEffect { Effects = new SurvivorSpellEffect[] { push } },
            new SurvivorDashSpellEffect(),
            new SurvivorDecoySpellEffect(),
            new SurvivorGlobalStatusSpellEffect { Status = GoodStatus },
            new SurvivorGrappleSpellEffect(),
            new SurvivorProjectileSpellEffect(),
            new SurvivorRepeatSpellEffect(),
            new SurvivorScatterSpellEffect(),
            new SurvivorTeleportSpellEffect(),
            new SurvivorZoneSpellEffect(),
            new SurvivorHasteSpellEffect(),
            new SurvivorMendSpellEffect(),
            new SurvivorShieldSpellEffect(),
            new SurvivorSlowTimeSpellEffect(),
        };
        Assert.All(harmful, effect => Assert.True(effect.DealsDamage, effect.GetType().Name));
        Assert.All(safe, effect => Assert.False(effect.DealsDamage, effect.GetType().Name));
    }

    [Fact]
    public void HitsAndStatusesNameTheirMistakes()
    {
        SurvivorHit[] hits =
        {
            new() { Damage = -1 },
            new() { RepulseStrength = -1f },
            new() { ShakeStrength = float.PositiveInfinity },
            new() { Statuses = new SurvivorStatus[] { null! } },
            new() { Statuses = new[] { BadStatus } },
            new() { Effects = new SurvivorHitEffect[] { null! } },
            new() { Effects = new SurvivorHitEffect[] { new SurvivorChainLightningHitEffect { Jumps = 0 } } },
            new() { Effects = new SurvivorHitEffect[] { new SurvivorChainLightningHitEffect { JumpRange = 0f } } },
            new() { Effects = new SurvivorHitEffect[] { new SurvivorChainLightningHitEffect { Damage = 0 } } },
            new() { Effects = new SurvivorHitEffect[] { new SurvivorLifeStealHitEffect { HealingPerDamage = 0f } } },
        };
        SurvivorStatus[] statuses =
        {
            new SurvivorDamageOverTimeStatus { Duration = 0f },
            new SurvivorDamageOverTimeStatus { Interval = 0f },
            new SurvivorDamageOverTimeStatus { Damage = 0 },
            new SurvivorDamageOverTimeStatus { Damage = 3, DamageWhileMoving = 2 },
            new SurvivorModifierStatus { MaxStacks = 0 },
            new SurvivorModifierStatus { FreezeAtStacks = -1 },
            new SurvivorModifierStatus { MaxStacks = 2, FreezeAtStacks = 2 },
            new SurvivorModifierStatus { MaxStacks = 2, FreezeAtStacks = 3, FreezeStatus = GoodStatus },
            new SurvivorModifierStatus { SpeedMultiplier = -1f },
            new SurvivorModifierStatus { DamageMultiplier = 0f },
            new SurvivorModifierStatus { ArmorLoss = -1 },
        };
        Assert.All(hits, hit => Assert.False(string.IsNullOrWhiteSpace(hit.ValidationError())));
        Assert.All(statuses, status => Assert.False(string.IsNullOrWhiteSpace(status.ValidationError())));
        Assert.Null(new SurvivorHit { Statuses = new[] { GoodStatus }, Effects = new SurvivorHitEffect[] { new SurvivorLifeStealHitEffect() } }.ValidationError());
    }

    [Fact]
    public void BiggerEnemiesResistStatuses()
    {
        foreach (SurvivorStatusKind kind in Enum.GetValues<SurvivorStatusKind>())
        {
            float fodder = SurvivorStatusResistance.For(SurvivorEnemyTier.Fodder, kind);
            float elite = SurvivorStatusResistance.For(SurvivorEnemyTier.Elite, kind);
            float boss = SurvivorStatusResistance.For(SurvivorEnemyTier.Boss, kind);
            Assert.Equal(1f, fodder);
            Assert.InRange(elite, boss, fodder);
        }

        Assert.Equal(0f, SurvivorStatusResistance.For(SurvivorEnemyTier.Boss, SurvivorStatusKind.Control));
        Assert.Equal(0.25f, SurvivorStatusResistance.For(SurvivorEnemyTier.Boss, SurvivorStatusKind.Stun));
        Assert.Equal(0.5f, SurvivorStatusResistance.For(SurvivorEnemyTier.Boss, SurvivorStatusKind.Slow));
    }

    [Fact]
    public void AnEnemyNeedsASceneNamesAndASpawnRange()
    {
        SurvivorEnemyDefinition[] wrong =
        {
            Enemy(enemy => enemy.Create = null),
            Enemy(enemy => enemy.DisplayName = " "),
            Enemy(enemy => enemy.Id = string.Empty),
            Enemy(enemy => enemy.SpawnWeight = 0f),
            Enemy(enemy => enemy.PackSize = 0),
            Enemy(enemy => enemy.MinimumSpawnDistance = -1f),
            Enemy(enemy => enemy.MaximumSpawnDistance = float.NaN),
            Enemy(enemy => enemy.MaximumSpawnDistance = 1f),
            Enemy(enemy => enemy.DeathCue = "Silence"),
        };
        Assert.All(wrong, enemy => Assert.False(string.IsNullOrWhiteSpace(enemy.ValidationError())));
        Assert.Null(Enemy(_ => { }).ValidationError());
        Assert.Equal(SurvivorSound.EnemyDeath, wrong[^1].DeathSound);
    }

    [Fact]
    public void AStageNamesItsMistakes()
    {
        SurvivorStageDefinition[] wrong =
        {
            Stage(stage => stage.Id = "bad id"),
            Stage(stage => stage.DisplayName = string.Empty),
            Stage(stage => stage.DurationSeconds = 0f),
            Stage(stage => stage.FirstSpawnSeconds = -1f),
            Stage(stage => stage.HealthMultiplier = 0f),
            Stage(stage => stage.DamageMultiplier = 0f),
            Stage(stage => stage.HealthPerMinute = -1f),
            Stage(stage => stage.HealthPerMinuteSquared = -1f),
            Stage(stage => stage.DamagePerMinute = -1f),
            Stage(stage => stage.SpeedPerMinute = -1f),
            Stage(stage => stage.MaxSpeedBonus = -1f),
            Stage(stage => stage.Segments = Array.Empty<SurvivorWaveSegment>()),
            Stage(stage => stage.Segments = new SurvivorWaveSegment[] { null! }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.EndSeconds = 0f) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.StartSeconds = -1f) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.SpawnIntervalStart = 0f) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.SpawnIntervalEnd = 0f) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.GroupSizeStart = 0f) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.GroupSizeEnd = 0f) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.EnemyLimit = 0) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.EliteChance = -1f) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.EliteChance = 2f) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.Enemies = Array.Empty<SurvivorEnemyDefinition>()) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.Enemies = new SurvivorEnemyDefinition[] { null! }) }),
            Stage(stage => stage.Segments = new[] { Segment(segment => segment.Enemies = new[] { new SurvivorEnemyDefinition() }) }),
            Stage(stage => stage.ScriptedSpawns = new SurvivorScriptedSpawn[] { null! }),
            Stage(stage => stage.ScriptedSpawns = new[] { new SurvivorScriptedSpawn() }),
            Stage(stage => stage.ScriptedSpawns = new[] { new SurvivorScriptedSpawn { Enemy = new SurvivorEnemyDefinition() } }),
            Stage(stage => stage.ScriptedSpawns = new[] { new SurvivorScriptedSpawn { TimeSeconds = -1f } }),
            Stage(stage => stage.ScriptedSpawns = new[] { new SurvivorScriptedSpawn { Count = 0 } }),
            Stage(stage => stage.ScriptedSpawns = new[] { new SurvivorScriptedSpawn { Distance = 0f } }),
            Stage(stage => stage.Endless = true),
            Stage(stage =>
            {
                stage.Endless = true;
                stage.BossCycle = new[] { SurvivorEnemies.GroveWarden };
                stage.BossInterval = 0f;
            }),
            Stage(stage => stage.Boss = new SurvivorEnemyDefinition()),
            Stage(stage => stage.BossCycle = new SurvivorEnemyDefinition[] { null! }),
        };
        Assert.All(wrong, stage => Assert.False(string.IsNullOrWhiteSpace(stage.ValidationError())));
        Assert.Null(Stage(_ => { }).ValidationError());
    }

    [Fact]
    public void AnEndlessStageKeepsGrowingAndCyclesItsBosses()
    {
        SurvivorStageDefinition stage = Stage(stage =>
        {
            stage.Endless = true;
            stage.DurationSeconds = 60f;
            stage.EndlessHealthPerMinute = 0.5f;
            stage.BossSeconds = 30f;
            stage.BossInterval = 100f;
            stage.BossCycle = new[] { SurvivorEnemies.GroveWarden, SurvivorEnemies.All[0] };
        });
        Assert.Null(stage.ValidationError());
        Assert.Equal(1f, stage.ScalingAt(30f).Health, 3);
        Assert.Equal(1.5f, stage.ScalingAt(120f).Health, 3);
        Assert.Equal(2f, stage.BossScalingAt(180f).Health / stage.BossScalingAt(60f).Health, 3);
        Assert.Same(stage.BossCycle[0], stage.BossAt(2));
        Assert.Same(stage.BossCycle[1], stage.BossAt(3));
        Assert.Equal(230f, stage.BossTime(2));
        Assert.Same(stage.Segments[0], stage.SegmentAt(500f));

        stage.BossCycle = Array.Empty<SurvivorEnemyDefinition>();
        Assert.Null(stage.BossAt(0));
        stage.Endless = false;
        Assert.Null(stage.BossAt(1));
        Assert.Equal(30f, stage.BossTime(4));
    }

    [Fact]
    public void TheUpgradeCatalogRefusesMistakes()
    {
        SurvivorUpgradeDefinition fallback = Upgrade("heal", new SurvivorHealUpgradeEffect(), upgrade => upgrade.IsFallback = true);
        SurvivorUpgradeDefinition?[] wrong =
        {
            null,
            Upgrade("a", new SurvivorHealUpgradeEffect(), upgrade => upgrade.DisplayName = string.Empty),
            Upgrade("a", new SurvivorHealUpgradeEffect(), upgrade => upgrade.Description = string.Empty),
            Upgrade("a", new SurvivorHealUpgradeEffect(), upgrade => upgrade.Effect = null),
            Upgrade("a", new SurvivorHealUpgradeEffect(), upgrade => upgrade.MaximumStacks = 0),
            Upgrade("a", new SurvivorHealUpgradeEffect(), upgrade => upgrade.Rarity = (SurvivorUpgradeRarity)99),
            Upgrade("a", new SurvivorHealUpgradeEffect(), upgrade => upgrade.ChoiceWeight = 0f),
            Upgrade("a b", new SurvivorHealUpgradeEffect()),
            Upgrade("heal", new SurvivorHealUpgradeEffect()),
            Upgrade("a", new SurvivorHealUpgradeEffect { Healing = 0 }),
            Upgrade("a", new SurvivorScoreUpgradeEffect { Points = 0 }),
            Upgrade("a", new SurvivorVitalityUpgradeEffect { HealthIncrease = 0 }),
            Upgrade("a", new SurvivorEvolutionUpgradeEffect()),
            Upgrade("a", new SurvivorSpellLevelUpgradeEffect()),
            Upgrade("a", new SurvivorUnlockSpellUpgradeEffect()),
            Upgrade("a", new SurvivorStatUpgradeEffect { Amount = 0f }),
            Upgrade("a", new SurvivorStatUpgradeEffect { Stat = SurvivorStat.Piercing, Amount = 0.5f }),
        };
        Assert.All(wrong, upgrade => Assert.Throws<ArgumentException>(() => Catalog(fallback, upgrade!)));
        Assert.Throws<ArgumentException>(() => Catalog(Upgrade("a", new SurvivorHealUpgradeEffect())));
        Assert.Throws<ArgumentNullException>(() => new SurvivorUpgradeController(null!, Array.Empty<SurvivorUpgradeDefinition>(), new SurvivorRandom(1)));
        Assert.Equal(0, Catalog(fallback).GetStackCount("heal"));
    }

    [Fact]
    public void AnUpgradeStopsAtItsMaximumThenTheFallbacksCome()
    {
        SurvivorPlay play = new(new[] { "--survivor-preview=hud" });
        SurvivorScoreManager score = new();
        SurvivorHealth health = new();
        health.Reset();
        health.TakeDamage(2);
        SurvivorUpgradeContext context = new(new SurvivorRunStats(), health, play.Game.Spells, score);
        SurvivorUpgradeDefinition fallback = Upgrade("heal", new SurvivorHealUpgradeEffect(), upgrade =>
        {
            upgrade.IsFallback = true;
            upgrade.MaximumStacks = 5;
        });
        SurvivorUpgradeDefinition bonus = Upgrade("bonus", new SurvivorScoreUpgradeEffect { Points = 40 });
        SurvivorUpgradeController catalog = Catalog(fallback, bonus);

        Assert.Equal(new[] { bonus }, catalog.CreateChoices(context, 3));
        catalog.Apply(bonus, context);
        Assert.Equal(40, score.Score);
        Assert.Equal(1, catalog.GetStackCount("bonus"));
        Assert.Throws<InvalidOperationException>(() => catalog.Apply(bonus, context));
        Assert.Throws<ArgumentException>(() => catalog.Apply(Upgrade("bonus", new SurvivorScoreUpgradeEffect()), context));
        Assert.Throws<ArgumentException>(() => catalog.Apply(Upgrade("other", new SurvivorScoreUpgradeEffect()), context));
        Assert.Equal(new[] { fallback }, catalog.CreateChoices(context, 3));
        Assert.Empty(catalog.CreateChoices(context, 3, _ => false));
        Assert.Throws<ArgumentOutOfRangeException>(() => catalog.CreateChoices(context, 0));

        int before = health.CurrentHealth;
        catalog.Apply(fallback, context);
        Assert.Equal(before + 2, health.CurrentHealth);
        catalog.Reset();
        Assert.Equal(0, catalog.GetStackCount("bonus"));
    }

    [Fact]
    public void AnEvolutionUpgradeUnlocksItsSpell()
    {
        SurvivorPlay play = new(new[] { "--survivor-preview=hud" });
        SurvivorEvolutionDefinition evolution = SurvivorEvolutions.All[0];
        SurvivorUpgradeDefinition upgrade = SurvivorEvolutionUpgradeEffect.CreateDefinition(evolution);
        SurvivorUpgradeContext context = new(new SurvivorRunStats(), play.Game.PlayerHealth, play.Game.Spells, new SurvivorScoreManager());
        SurvivorUpgradeController catalog = Catalog(Upgrade("heal", new SurvivorHealUpgradeEffect(), entry => entry.IsFallback = true), upgrade);
        play.Game.Spells.SetSpellLevel(evolution.FirstSpell!.Id, SurvivorSpellController.MaximumSpellLevel);
        play.Game.Spells.SetSpellLevel(evolution.SecondSpell!.Id, SurvivorSpellController.MaximumSpellLevel);
        play.Game.Spells.SetSpellLevel(evolution.Evolved!.Id, 0);

        Assert.Equal(evolution.Evolved.Id, upgrade.Effect!.SpellId);
        catalog.Apply(upgrade, context);
        Assert.Equal(1, play.Game.Spells.SpellLevel(evolution.Evolved.Id));
        Assert.Throws<InvalidOperationException>(() => play.Game.Spells.UnlockSpell(evolution.Evolved.Id));
        Assert.Throws<InvalidOperationException>(() => play.Game.Spells.LevelUpSpell(evolution.Evolved.Id));
        Assert.Throws<KeyNotFoundException>(() => play.Game.Spells.SpellLevel("nothing"));
        Assert.False(play.Game.Spells.CanUnlockSpell("nothing"));
    }

    [Fact]
    public void NumbersOutOfRangeAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SurvivorGuard.Positive(0f, "value"));
        Assert.Throws<ArgumentOutOfRangeException>(() => SurvivorGuard.NonNegative(-1f, "value"));
        Assert.Throws<ArgumentOutOfRangeException>(() => SurvivorGuard.AtLeast(1f, 2f, "value"));
        Assert.Throws<ArgumentNullException>(() => SurvivorGuard.NotNull(null, "value"));
        Assert.False(SurvivorValidation.IsPositive(float.NaN));
        Assert.False(SurvivorValidation.IsNonNegative(float.PositiveInfinity));
        Assert.False(SurvivorValidation.IsValidId(" "));
        Assert.False(SurvivorValidation.IsValidId("a.b"));
        Assert.True(SurvivorValidation.IsValidId("a_b-1"));
        Assert.Throws<ArgumentOutOfRangeException>(() => SurvivorSpells.All[0].PhrasesFor((SpeechLanguage)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => SurvivorLocalization.StatName((SurvivorStat)99));
    }

    [Fact]
    public void HealthNeedsAValidSetup()
    {
        Assert.Throws<InvalidOperationException>(() => new SurvivorHealth { StartingMaxHealth = 0 }.Reset());
        Assert.Throws<InvalidOperationException>(() => new SurvivorHealth { RegenerationInterval = -1f }.Reset());
        SurvivorHealth health = new() { StartingMaxHealth = 3 };
        health.Reset();
        Assert.Equal(3, health.TakeDamage(10));
        Assert.Equal(0, health.TakeDamage(1));
        health.Heal(1);
        Assert.Equal(0, health.CurrentHealth);
    }

    [Fact]
    public void AStatStopsAtItsRunLimit()
    {
        foreach (SurvivorStat stat in Enum.GetValues<SurvivorStat>())
        {
            SurvivorRunStats stats = new();
            Assert.False(stats.CanIncrease(stat, 0f));
            float step = SurvivorRunStats.IsWhole(stat) ? 1f : 0.05f;
            Assert.True(stats.CanIncrease(stat, step));
            stats.Increase(stat, step);
            if (stat == SurvivorStat.Damage)
                continue;

            stats.Maximize();
            Assert.False(stats.CanIncrease(stat, step));
            Assert.Throws<ArgumentOutOfRangeException>(() => stats.Increase(stat, step));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => SurvivorRunStats.Cap((SurvivorStat)99));
    }

    [Fact]
    public void MathHandlesDegenerateInput()
    {
        Assert.Equal(2f, SurvivorMath.PosMod(-1f, 3f));
        Assert.Equal(-2f, SurvivorMath.PosMod(1f, -3f));
        Assert.Equal(1f, SurvivorMath.PosMod(1f, 3f));
        Assert.Equal(-1f, SurvivorMath.PosMod(-1f, -3f));
        Assert.Equal(Vector2.One, SurvivorMath.ClosestPointOnSegment(Vector2.Zero, Vector2.One, Vector2.One));
        Assert.Equal(new Vector2(1f, 0f), SurvivorMath.ClosestPointOnSegment(new Vector2(1f, 5f), Vector2.Zero, new Vector2(4f, 0f)));
    }

    [Fact]
    public void WordsAdaptToTheirValue()
    {
        Assert.Equal("1 revive", SurvivorLocalization.MetaEffect(SurvivorMetaUpgrade.SecondChance, 1));
        Assert.Equal("Legendary", SurvivorLocalization.RarityName(SurvivorUpgradeRarity.Legendary));
        Assert.Equal(Enum.GetValues<SurvivorUpgradeRarity>().Length, Enum.GetValues<SurvivorUpgradeRarity>().Select(SurvivorLocalization.RarityColor).Distinct().Count());
        Assert.Equal(Rgba.White, SurvivorLocalization.RarityColor((SurvivorUpgradeRarity)99));
        Assert.Equal("Wave 3 - break - treasure", SurvivorLocalization.WaveLabel(3, true, SurvivorWaveEvent.Treasure));
        Assert.Equal("Wave 3", SurvivorLocalization.WaveLabel(3, false, SurvivorWaveEvent.Treasure));
        Assert.Equal("Wave 4 - double XP", SurvivorLocalization.WaveLabel(4, false, SurvivorWaveEvent.DoubleExperience));
        Assert.Equal("Wave 1 - break", SurvivorLocalization.WaveLabel(1, true, SurvivorWaveEvent.None));
        Assert.Equal(string.Empty, SurvivorLocalization.WaveEventName(SurvivorWaveEvent.None));
        Assert.Equal(SurvivorWaveEvent.None, SurvivorWaves.EventFor(1));
    }

    [Fact]
    public void AnEmitterFadesThroughItsRamp()
    {
        SurvivorEmitter emitter = new() { Color = Rgba.White };
        Assert.Equal(Rgba.White, emitter.ColorAt(0.5f));
        Rgba red = new(1f, 0f, 0f);
        Rgba blue = new(0f, 0f, 1f);
        emitter.RampOffsets = new[] { 0.2f, 0.8f };
        emitter.RampColors = new[] { red, blue };
        Assert.Equal(red, emitter.ColorAt(0f));
        Assert.Equal(0.5f, emitter.ColorAt(0.5f).R, 3);
        Assert.Equal(blue, emitter.ColorAt(1f));
    }

    [Fact]
    public void ParticlesGrowUpToTheirBudget()
    {
        SurvivorParticles particles = new() { Budget = 1500 };
        SurvivorRandom random = new(1);
        SurvivorEmitter emitter = new() { Lifetime = 1f };
        for (int i = 0; i < 1600; i++)
            particles.Emit(emitter, Matrix3x2.Identity, random);

        Assert.Equal(1500, particles.Count);
        particles.Tick(2f);
        Assert.Equal(0, particles.Count);
    }

    [Fact]
    public void AWorldWithoutInputAimsAtNothing()
    {
        SurvivorWorld world = new();
        Assert.Equal(Vector2.Zero, world.Input.MouseWorld);
        Assert.Equal(Vector2.Zero, world.Input.ScreenToWorld(0.5f, 0.5f));
        Assert.Equal(Vector2.One, world.Input.WorldToScreen(Vector2.One));
        world.Input.ShowCursor(true);
        world.Tick(0.1f, 0.1f);
        TextCanvas canvas = new();
        canvas.Begin();
        world.Draw(canvas);
        canvas.End();
        Assert.Throws<InvalidOperationException>(() => new SurvivorOrbField().World);
    }

    private static SurvivorProjectileSpellEffect Projectile(Action<SurvivorProjectileSpellEffect> change)
    {
        SurvivorProjectileSpellEffect effect = new() { Projectile = () => new SurvivorProjectile(), Hit = GoodHit };
        Assert.Null(effect.ValidationError());
        change(effect);
        return effect;
    }

    private static SurvivorStrikeSpellEffect Strike(Action<SurvivorStrikeSpellEffect> change)
    {
        SurvivorStrikeSpellEffect effect = new() { Strike = () => new SurvivorStrike(), Hit = GoodHit };
        Assert.Null(effect.ValidationError());
        change(effect);
        return effect;
    }

    private static SurvivorZoneSpellEffect Zone(Action<SurvivorZoneSpellEffect> change)
    {
        SurvivorZoneSpellEffect effect = new() { Zone = () => new SurvivorZone(), TickHit = GoodHit };
        Assert.Null(effect.ValidationError());
        change(effect);
        return effect;
    }

    private static SurvivorEnemyDefinition Enemy(Action<SurvivorEnemyDefinition> change)
    {
        SurvivorEnemyDefinition enemy = new() { Create = SurvivorEnemies.All[0].Create, DisplayName = "Test", Id = "test" };
        change(enemy);
        return enemy;
    }

    private static SurvivorWaveSegment Segment(Action<SurvivorWaveSegment> change)
    {
        SurvivorWaveSegment segment = new() { Enemies = new[] { SurvivorEnemies.All[0] } };
        change(segment);
        return segment;
    }

    private static SurvivorStageDefinition Stage(Action<SurvivorStageDefinition> change)
    {
        SurvivorStageDefinition stage = new() { Id = "test", DisplayName = "Test", Segments = new[] { Segment(_ => { }) } };
        change(stage);
        return stage;
    }

    private static SurvivorUpgradeDefinition Upgrade(string id, SurvivorUpgradeEffect effect, Action<SurvivorUpgradeDefinition>? change = null)
    {
        SurvivorUpgradeDefinition upgrade = new() { Id = id, DisplayName = id, Description = "Test", Effect = effect };
        change?.Invoke(upgrade);
        return upgrade;
    }

    private static SurvivorUpgradeController Catalog(params SurvivorUpgradeDefinition[] upgrades)
    {
        return new SurvivorUpgradeController(upgrades, Array.Empty<SurvivorUpgradeDefinition>(), new SurvivorRandom(1));
    }
}
