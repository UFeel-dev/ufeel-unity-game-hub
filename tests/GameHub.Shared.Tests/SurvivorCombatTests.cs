using System.Numerics;
using System.Reflection;
using GameHub.Common;
using GameHub.Platform;
using GameHub.Survivor;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SurvivorCombatTests
{
    private const float Step = SurvivorPlay.Step;

    [Fact]
    public void ThePlayerFollowsTheMouseOnceItIsFree()
    {
        SurvivorPlay play = Quiet();
        play.Action(KeyAction.FreeMouse);
        Assert.True(play.Game.Player.IsMouseControl);
        Assert.True(play.Input.CursorShown);
        Assert.Contains("Move: mouse", play.Hud.VisibleTexts);
        play.Input.MouseWorld = new Vector2(300f, 0f);
        Assert.Equal(play.Input.MouseWorld, play.Game.Player.AimPoint);
        play.Tick(3f);
        Assert.InRange(Vector2.Distance(play.Game.Player.Position, play.Input.MouseWorld), 0f, 40f);
        Vector2 rest = play.Game.Player.Position;
        play.Tick(0.5f);
        Assert.Equal(rest, play.Game.Player.Position);

        play.Services.Keys.UsesGamepad = true;
        play.Hold(0.3f, MenuKey.Left);
        Assert.True(play.Game.Player.Position.X < rest.X);
        play.Action(KeyAction.FreeMouse);
        Assert.False(play.Input.CursorShown);
    }

    [Fact]
    public void ThePlayerFollowsTheEyesUntilTheyAreLost()
    {
        SurvivorPlay play = Quiet();
        Look(play, 0.9f, 0f);
        play.Tick(1f);
        Assert.Equal((1, 0), play.Game.Player.GazeCell);
        Assert.True(play.Game.Player.Position.X > 50f);
        Assert.Equal(play.Input.ScreenToWorld(0.95f, 0.5f), play.Game.Player.AimPoint);
        Look(play, 0.9f, -0.9f);
        play.Tick(1f);
        Assert.Equal((1, -1), play.Game.Player.GazeCell);

        play.Services.UFeel.EyeTracking = UFeelSnapshot.Initial.EyeTracking;
        play.Tick(0.2f);
        Assert.NotNull(play.Game.Player.AimPoint);
        play.Tick(0.5f);
        Assert.Null(play.Game.Player.AimPoint);
        Vector2 stopped = play.Game.Player.Position;
        play.Tick(0.5f);
        Assert.Equal(stopped, play.Game.Player.Position);
    }

    [Fact]
    public void TheGazeGridFollowsTheEyesWhenShown()
    {
        SurvivorPlay play = Quiet();
        play.Press(MenuKey.Debug);
        FakeUiLayer debug = play.Shown("SurvivorDebugMenu");
        for (int category = 0; category < 12 && !debug.VisibleTexts.Contains("Gaze grid"); category++)
            play.Press(MenuKey.Tab);

        play.Hover(debug, debug.Labelled("Gaze grid"));
        play.Press(MenuKey.Confirm);
        play.Press(MenuKey.Debug);
        List<int> drawn = new();
        foreach ((float x, float y) in new[] { (0f, 0f), (0.9f, 0f), (0.9f, 0.9f), (0f, -0.9f) })
        {
            Look(play, x, y);
            play.Tick(0.6f);
            drawn.Add(play.Shown("SurvivorGaze").Triangles);
        }

        Assert.True(drawn.Distinct().Count() > 1);

        Assert.Equal((0, -1), play.Game.Player.GazeCell);
    }

    [Fact]
    public void TheLastHeartWarns()
    {
        SurvivorPlay play = Quiet();
        play.Game.PlayerHealth.TakeDamage(play.Game.PlayerHealth.CurrentHealth - 1);
        play.Audio.Played.Clear();
        play.Tick(3f);
        Assert.True(play.Audio.Played.Count >= 2);
        play.Game.PlayerHealth.Heal(1);
        play.Tick(0.2f);
        play.Audio.Played.Clear();
        play.Tick(2f);
        Assert.Empty(play.Audio.Played);
    }

    [Fact]
    public void HasteTeleportAndDashMoveThePlayer()
    {
        SurvivorPlay play = Quiet();
        SurvivorPlayerController player = play.Game.Player;
        play.Game.Spells.UnlockAllSpells();
        float speed = player.MovementSpeed;
        play.Game.Spells.CastForPreview(SurvivorSpells.Haste.Id);
        Assert.True(player.MovementSpeed > speed);
        play.Hold(0.5f, MenuKey.Right);
        play.Draw();

        Assert.True(player.TryBeginMovementOverride());
        Assert.False(player.TryBeginMovementOverride());
        Vector2 before = player.Position;
        play.Game.Spells.CastForPreview(SurvivorSpells.Teleport.Id);
        play.Game.Spells.CastForPreview(SurvivorSpells.Dash.Id);
        play.Hold(0.2f, MenuKey.Right);
        Assert.Equal(before, player.Position);
        player.EndMovementOverride();

        play.Input.MouseWorld = player.Position + new Vector2(0f, 150f);
        play.Action(KeyAction.FreeMouse);
        play.Action(KeyAction.FreeMouse);
        play.Game.Spells.CastForPreview(SurvivorSpells.Teleport.Id);
        play.Tick(0.1f);
        Assert.NotEqual(before, player.Position);
        Assert.Throws<ArgumentException>(() => player.ApplyHitKnockback(new Vector2(float.NaN, 0f)));
    }

    [Fact]
    public void AShieldTakesTheHitsUntilItBreaks()
    {
        SurvivorPlay play = Quiet();
        int health = play.Game.PlayerHealth.CurrentHealth;
        play.Game.Player.Buffs.GrantShield(2, 60f);
        play.Tick(Step);
        play.Game.DamagePlayer(1, Vector2.One);
        play.Tick(3f);
        Assert.Equal(1, play.Game.Player.Buffs.Shield);
        play.Game.DamagePlayer(1, Vector2.One);
        Assert.Equal(0, play.Game.Player.Buffs.Shield);
        Assert.Equal(health, play.Game.PlayerHealth.CurrentHealth);
        play.Game.Player.Buffs.GrantInvulnerability(5f);
        Assert.Equal(0, play.Game.Player.Buffs.AbsorbDamage(3));
    }

    [Fact]
    public void EveryPickupIsDrawnAndDoesItsJob()
    {
        SurvivorPlay play = Quiet();
        foreach (SurvivorPickupKind kind in Enum.GetValues<SurvivorPickupKind>())
            SurvivorPickup.Spawn(play.World, play.Game.Player.Position + new Vector2(200f, 60f * (int)kind), kind);

        play.Tick(Step);
        Assert.True(play.Draw() > 0);
        play.Tick(21f);
        Assert.DoesNotContain(play.World.Entities, entity => entity is SurvivorPickup);

        play.Game.PlayerHealth.TakeDamage(2);
        int hurt = play.Game.PlayerHealth.CurrentHealth;
        SurvivorPickup.Spawn(play.World, play.Game.Player.Position, SurvivorPickupKind.Heart);
        play.Tick(0.1f);
        Assert.Equal(hurt + 1, play.Game.PlayerHealth.CurrentHealth);

        play.World.Orbs.Spawn(play.Game.Player.Position + new Vector2(800f, 0f), 1);
        play.Game.CollectPickup(SurvivorPickupKind.Magnet, Vector2.Zero);
        play.Tick(4f);
        Assert.Equal(0, play.World.Orbs.Count);

        SurvivorEnemyBase near = Dummy(play, SurvivorEnemies.ExampleChaser, new Vector2(150f, 0f), 0.1f);
        SurvivorEnemyBase far = Dummy(play, SurvivorEnemies.ExampleChaser, new Vector2(3000f, 0f), 0.1f);
        play.Tick(Step);
        play.Game.CollectPickup(SurvivorPickupKind.Bomb, play.Game.Player.Position);
        Assert.False(near.IsAlive);
        Assert.True(far.IsAlive);

        play.Game.CollectPickup(SurvivorPickupKind.Chest, play.Game.Player.Position);
        Assert.True(play.IsOpen("SurvivorUpgradeMenu"));
        play.Game.CollectPickup(SurvivorPickupKind.Heart, Vector2.Zero);
        Assert.Equal(hurt + 1, play.Game.PlayerHealth.CurrentHealth);
    }

    [Fact]
    public void EveryEliteModifierChangesTheFight()
    {
        SurvivorPlay play = Quiet();
        play.Game.Player.Buffs.GrantInvulnerability(1000f);
        SurvivorEnemyBase vampiric = Dummy(play, SurvivorEnemies.BigChaser, new Vector2(600f, 0f), 10f, SurvivorEliteModifier.Vampiric);
        vampiric.TakeDamage(vampiric.MaxHealth / 2);
        int wounded = vampiric.CurrentHealth;
        play.Tick(3f);
        Assert.True(vampiric.CurrentHealth > wounded);
        Assert.True(play.Draw() > 0);

        SurvivorEnemyBase splitting = Dummy(play, SurvivorEnemies.ExampleChaser, new Vector2(-600f, 0f), 1f, SurvivorEliteModifier.Splitting);
        int count = play.World.Enemies.Count;
        splitting.TakeDamage(100000);
        play.Tick(Step * 2f);
        Assert.True(play.World.Enemies.Count > count);

        foreach (SurvivorEliteModifier modifier in Enum.GetValues<SurvivorEliteModifier>())
            Assert.False(string.IsNullOrEmpty(SurvivorElites.Name(modifier)));
    }

    [Fact]
    public void AVolatileEliteExplodesWhenItDies()
    {
        SurvivorPlay play = Quiet();
        SurvivorEnemyBase exploding = Dummy(play, SurvivorEnemies.ExampleChaser, new Vector2(98f, 0f), 1f, SurvivorEliteModifier.Volatile);
        int health = play.Game.PlayerHealth.CurrentHealth;
        exploding.TakeDamage(100000);
        for (int i = 0; i < 90; i++)
        {
            if (play.IsOpen("SurvivorUpgradeMenu"))
                play.Press(MenuKey.Right, MenuKey.Confirm);

            play.Tick(Step);
        }

        Assert.True(play.Game.PlayerHealth.CurrentHealth < health);
    }

    [Fact]
    public void AShamanHealsAndLinksItsAllies()
    {
        SurvivorPlay play = Quiet();
        play.Game.Player.Buffs.GrantInvulnerability(1000f);
        SurvivorEnemyBase shaman = Dummy(play, SurvivorEnemies.Shaman, new Vector2(300f, 0f), 50f);
        SurvivorEnemyBase ally = Dummy(play, SurvivorEnemies.BigChaser, new Vector2(330f, 40f), 50f);
        ally.TakeDamage(ally.MaxHealth / 2);
        int wounded = ally.CurrentHealth;
        for (int i = 0; i < 600 && ally.CurrentHealth <= wounded; i++)
            play.Tick(Step);

        Assert.True(ally.CurrentHealth > wounded);
        int linked = play.Draw();
        play.Tick(1f);
        Assert.True(shaman.IsAlive);
        Assert.NotEqual(linked, play.Draw());
    }

    [Fact]
    public void EnemiesHandleEveryShove()
    {
        SurvivorPlay play = Quiet();
        SurvivorEnemyBase enemy = Dummy(play, SurvivorEnemies.ExampleChaser, new Vector2(500f, 0f), 50f);
        Vector2 position = enemy.Position;
        enemy.RepulseFrom(position, 200f);
        play.Tick(0.2f);
        Assert.True(enemy.Position.Y < position.Y);
        enemy.LaunchToward(enemy.Position);
        enemy.Pull(new Vector2(0f, 50f));
        play.Tick(0.1f);
        Assert.True(float.IsFinite(enemy.Position.X));
        Assert.False(enemy.IsHurt);
        enemy.Heal(5);
        enemy.TakeDamage(100000);
        Assert.Equal(0, enemy.TakeDamage(1));
        enemy.Heal(5);
        Assert.False(enemy.IsAlive);
    }

    [Fact]
    public void SpawnPatternsSurroundThePlayer()
    {
        SurvivorPlay play = Quiet();
        SurvivorSpawnDirector director = play.Game.SpawnDirector;
        foreach (SurvivorSpawnPattern pattern in Enum.GetValues<SurvivorSpawnPattern>())
        {
            play.World.Clear(entity => entity is SurvivorEnemyBase);
            director.SpawnPattern(SurvivorEnemies.Bat, 1, pattern, 500f);
            director.SpawnPattern(SurvivorEnemies.Bat, 6, pattern, 500f, elite: true);
            Assert.Equal(7, play.World.Enemies.Count);
            Assert.All(play.World.Enemies.Enemies, enemy => Assert.InRange(Vector2.Distance(enemy.Position, play.Game.Player.Position), 400f, 900f));
        }

        director.EnemyLimitOverride = 0;
        Assert.False(director.TrySpawnMinion(SurvivorEnemies.Bat, Vector2.Zero));
        director.EnemyLimitOverride = 100;
        Assert.True(director.TrySpawnMinion(SurvivorEnemies.Bat, Vector2.Zero));

        play.World.Clear(entity => entity is SurvivorEnemyBase);
        SurvivorEnemyBase stray = Dummy(play, SurvivorEnemies.Bat, new Vector2(9000f, 0f), 1f);
        play.Hold(2f, MenuKey.Right);
        Assert.InRange(Vector2.Distance(stray.Position, play.Game.Player.Position), 0f, 2000f);
        director.SpawnElite(SurvivorEnemies.Bat, null);
        play.Tick(Step);
        Assert.Contains(play.Hud.VisibleTexts, text => text.StartsWith("ELITE", StringComparison.Ordinal));
    }

    [Fact]
    public void AnInvalidEnemyListStopsTheSpawns()
    {
        SurvivorPlay play = Quiet();
        SurvivorSpawnDirector empty = play.World.Add(new SurvivorSpawnDirector(play.Game, play.Game.Player, Array.Empty<SurvivorEnemyDefinition>(), Array.Empty<SurvivorEnemyDefinition>()));
        Assert.False(empty.Processing);
        SurvivorSpawnDirector broken = play.World.Add(new SurvivorSpawnDirector(play.Game, play.Game.Player, new[] { new SurvivorEnemyDefinition() }, Array.Empty<SurvivorEnemyDefinition>()));
        Assert.False(broken.Processing);
        Assert.Equal(2, play.Services.Log.Failures.Count);
        broken.SpawnMixed(0);
        empty.SpawnMixed(3);
        Assert.Equal(0, play.World.Enemies.Count);

        SurvivorEnemyBase enemy = play.World.Add(new ExampleChaserEnemy { Speed = 0f });
        Assert.False(enemy.Processing);
        Assert.Equal(3, play.Services.Log.Failures.Count);
        SurvivorPlayerController player = play.World.Add(new SurvivorPlayerController { MoveSpeed = 0f });
        Assert.False(player.Processing);
    }

    [Fact]
    public void ACrowdedMixPicksVoicesByPriority()
    {
        FakeServices services = new();
        RecordingSurvivorAudio audio = new() { KeepsPlaying = true };
        SurvivorWorld world = new(audio, null, 1);
        SurvivorCue quiet = Cue(SurvivorSound.EnemyHit, priority: 1, voices: 2);
        SurvivorCue loud = Cue(SurvivorSound.LevelUp, priority: 5, voices: 100);
        SurvivorCue faint = Cue(SurvivorSound.Pickup, priority: 0, voices: 100);
        SurvivorSounds sounds = new(world, audio, new[] { quiet, loud, faint, new SurvivorCue { Id = "Nothing" }, new SurvivorCue { Id = nameof(SurvivorSound.Heartbeat) } });
        Assert.Equal(2, services.Log.Failures.Count);
        sounds.Play(SurvivorSound.Heartbeat);
        sounds.Play(SurvivorSound.LevelUp, 0f);
        Assert.Empty(audio.Played);

        void Play(SurvivorSound sound)
        {
            services.Clock.UnscaledTime += 1f;
            world.Tick(Step, Step);
            sounds.Play(sound);
        }

        Play(SurvivorSound.EnemyHit);
        Play(SurvivorSound.EnemyHit);
        Play(SurvivorSound.EnemyHit);
        Assert.Equal(audio.Played[0].Voice, audio.Played[2].Voice);
        Assert.NotEqual(audio.Played[0].Voice, audio.Played[1].Voice);
        for (int i = 0; i < 60; i++)
            Play(SurvivorSound.LevelUp);

        Assert.Equal(63, audio.Played.Count);
        int voices = audio.Played.Select(played => played.Voice).Distinct().Count();
        Assert.True(voices < 60);
        Play(SurvivorSound.Pickup);
        Assert.Equal(63, audio.Played.Count);
    }

    [Fact]
    public void TheMusicStopsAndStartsAgain()
    {
        RecordingSurvivorAudio audio = new();
        SurvivorMusic music = new(audio);
        music.Tick(1f, 1f, false);
        Assert.Empty(audio.Layers);
        music.Play("Survivor");
        music.Play("Survivor");
        Assert.Equal("Survivor", audio.Song);
        music.Layered = false;
        music.Layered = false;
        Assert.Equal(string.Empty, audio.Song);
        music.Layered = true;
        Assert.Equal("Survivor", audio.Song);
    }

    [Fact]
    public void AVoiceCastWaitsForTheEndOfTheCooldown()
    {
        SurvivorPlay play = Quiet();
        SurvivorSpellController spells = play.Game.Spells;
        Dummy(play, SurvivorEnemies.BigChaser, new Vector2(400f, 0f), 100f);
        string fireball = SurvivorSpells.Fireball.Id;
        spells.SetSpellLevel(fireball, 1);
        play.Tick(Step);
        Assert.True(spells.SimulateVoiceCast(play.Game.Player.Position));
        while (spells.CooldownRemaining(fireball) <= 0f)
            Assert.True(spells.SimulateVoiceCast(play.Game.Player.Position));

        play.Tick(spells.CooldownRemaining(fireball) - 0.2f);
        Assert.InRange(spells.CooldownRemaining(fireball), 0.01f, 0.35f);
        play.Services.UFeel.Utterances.Enqueue(Say("fireball"));
        play.Tick(0.4f);
        Assert.True(spells.CooldownRemaining(fireball) > 1f);
    }

    [Fact]
    public void AnEchoNeedsAnEarlierSpell()
    {
        SurvivorPlay play = Quiet();
        SurvivorSpellController spells = play.Game.Spells;
        spells.UnlockAllSpells();
        spells.CastForPreview(SurvivorSpells.Echo.Id);
        Assert.Equal(0f, spells.CooldownRemaining(SurvivorSpells.Echo.Id));
        spells.CastForPreview(SurvivorSpells.Grapple.Id);
        Assert.Equal(0f, spells.CooldownRemaining(SurvivorSpells.Grapple.Id));

        SurvivorEnemyBase target = Dummy(play, SurvivorEnemies.BigChaser, new Vector2(300f, 0f), 100f);
        play.Tick(Step);
        spells.CastForPreview(SurvivorSpells.Grapple.Id);
        play.Tick(2f);
        target.TakeDamage(1000000);
        play.World.Clear(entity => entity is SurvivorEnemyBase);
        play.Tick(Step);
        spells.CastForPreview(SurvivorSpells.Echo.Id);
        Assert.Equal(0f, spells.CooldownRemaining(SurvivorSpells.Echo.Id));
        spells.CastForPreview(SurvivorSpells.ArcaneNova.Id);
        spells.CastForPreview(SurvivorSpells.Echo.Id);
        Assert.True(spells.CooldownRemaining(SurvivorSpells.Echo.Id) > 0f);
    }

    [Fact]
    public void AnEvolutionIsChosenByNamingItsTwoSpells()
    {
        SurvivorPlay play = Quiet();
        SurvivorSpellController spells = play.Game.Spells;
        spells.UnlockAllSpells();
        spells.MaximizeSpellLevels();
        play.Game.Stats.Maximize();
        for (int i = 0; i < 200; i++)
        {
            play.Game.CollectExperience(1000);
            play.Tick(0.1f);
            FakeUiLayer upgrade = play.Shown("SurvivorUpgradeMenu");
            if (upgrade.VisibleTexts.FirstOrDefault(text => text.Contains(" + ", StringComparison.Ordinal)) is string phrase)
            {
                string[] names = phrase.ToLowerInvariant().Split(" + ");
                play.Services.UFeel.Utterances.Enqueue(Say(string.Join(' ', names)));
                play.Tick(1.2f);
                play.Services.UFeel.Utterances.Enqueue(Say("choose"));
                play.Tick(1.2f);
                Assert.Contains(spells.Evolutions, evolution => spells.SpellLevel(evolution.Evolved!.Id) == 1);
                return;
            }

            play.Press(MenuKey.Right, MenuKey.Confirm);
        }

        Assert.Fail("No evolution was offered.");
    }

    [Fact]
    public void TheSpeechLanguageCanChangeDuringARun()
    {
        SurvivorPlay play = Quiet();
        SurvivorSpellDefinition spell = play.Game.Spells.SpellDefinitions.First(definition => play.Game.Spells.SpellLevel(definition.Id) > 0);
        play.Services.UFeel.UnknownWords.Add("choisir");
        play.Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French);
        play.Tick(Step);
        Assert.Contains(play.Services.Log.Warnings, warning => warning.Contains("choisir", StringComparison.Ordinal));
        Assert.Contains(spell.FrenchDisplayName, play.Hud.VisibleTexts);
        Assert.Equal("\"choisir\"", play.Game.Spells.ChoosePrompt);
        play.Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.German);
        Assert.Equal("\"wählen\"", play.Game.Spells.ChoosePrompt);
        play.Press(MenuKey.Pause);
        play.Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.English);
        play.Tick(Step);
        Assert.True(play.IsOpen("SurvivorMenu"));
    }

    [Fact]
    public void ABlizzardFreezesOnItsThirdHit()
    {
        SurvivorPlay play = Quiet();
        play.Game.Player.Buffs.GrantInvulnerability(100f);
        play.Game.Spells.UnlockAllSpells();
        SurvivorEnemyBase enemy = Dummy(play, SurvivorEnemies.ExampleChaser, new Vector2(160f, 0f), 100f);
        SurvivorEnemyBase elite = Dummy(play, SurvivorEnemies.ExampleChaser, new Vector2(160f, 60f), 100f, SurvivorEliteModifier.Vampiric);
        play.Tick(Step);
        play.Game.Spells.CastForPreview(SurvivorSpells.Blizzard.Id);
        play.Tick(2.6f);
        Assert.True(enemy.Statuses.MoveSpeedMultiplier < 1f);
        Assert.False(enemy.Statuses.BlocksAttacks);
        play.Tick(1.3f);
        Assert.True(enemy.Statuses.BlocksAttacks);
        Assert.Equal(0f, enemy.Statuses.MoveSpeedMultiplier);
        Assert.False(elite.Statuses.BlocksAttacks);
        play.Tick(1.2f);
        Assert.False(enemy.Statuses.BlocksAttacks);
    }

    [Fact]
    public void ATauntWinsOverConfusionAndDecoys()
    {
        SurvivorPlay play = Quiet();
        SurvivorEnemyBase enemy = Dummy(play, SurvivorEnemies.BigChaser, new Vector2(500f, 0f), 100f);
        Dummy(play, SurvivorEnemies.BigChaser, new Vector2(900f, 0f), 100f);
        play.Tick(Step);
        enemy.ApplyStatus(SurvivorStatuses.Confusion, 1f, 1f, null);
        play.Tick(0.2f);
        Assert.True(enemy.IsConfused);
        enemy.ApplyStatus(new SurvivorTargetingStatus { Target = SurvivorEnemyTarget.Player }, 1f, 1f, null);
        Assert.False(enemy.IsConfused);
        float distance = enemy.Position.X;
        play.Tick(0.5f);
        Assert.True(enemy.Position.X < distance);
    }

    [Fact]
    public void KillingEveryEnemyEmptiesTheArena()
    {
        SurvivorPlay play = Quiet();
        for (int i = 0; i < 5; i++)
            Dummy(play, SurvivorEnemies.Bat, new Vector2(700f, i * 60f), 10f);

        play.Press(MenuKey.Debug);
        FakeUiLayer debug = play.Shown("SurvivorDebugMenu");
        for (int category = 0; category < 12 && !debug.VisibleTexts.Contains("Kill all enemies"); category++)
            play.Press(MenuKey.Tab);

        play.Hover(debug, debug.Labelled("Kill all enemies"));
        play.Press(MenuKey.Confirm);
        play.Tick(0.1f);
        Assert.Equal(0, play.World.Enemies.Count);
    }

    [Theory]
    [InlineData("menu", "SurvivorMainMenu")]
    [InlineData("stages", "SurvivorTableScreen")]
    [InlineData("bestiary", "SurvivorBestiary")]
    [InlineData("spellbook", "SurvivorSpellbook")]
    [InlineData("menu-debug", "SurvivorDebugMenu")]
    [InlineData("stats", "SurvivorStatsMenu")]
    [InlineData("upgrade", "SurvivorUpgradeMenu")]
    [InlineData("results", "SurvivorResults")]
    [InlineData("pause", "SurvivorMenu")]
    public void AScreenIgnoresTheKeysUnderAnotherOne(string preview, string layer)
    {
        SurvivorPlay play = new(new[] { $"--survivor-preview={preview}" });
        play.Tick(0.5f);
        FakeUiLayer screen = play.Shown(layer);
        object overlay = new();
        UiFocus.Capture(overlay);
        play.Press(MenuKey.Back, MenuKey.Right, MenuKey.Confirm);
        Assert.False(screen.IsClosed);
        UiFocus.Release(overlay);
    }

    [Fact]
    public void TheVoiceOverlayShowsTheHeldSpell()
    {
        SurvivorPlay play = Quiet();
        SurvivorEvolutionDefinition evolution = SurvivorEvolutions.All[0];
        play.Game.Spells.UnlockAllSpells();
        play.Game.Spells.UnlockAllEvolutions();
        ISurvivorOverlay voice = play.Ui.VoiceOverlay(play.Game.Spells.Voice);
        voice.Visible = true;
        string slow = evolution.FirstSpell!.CooldownSeconds >= evolution.SecondSpell!.CooldownSeconds ? evolution.FirstSpell.EnglishCommandPhrases[0] : evolution.SecondSpell.EnglishCommandPhrases[0];
        play.Services.UFeel.Utterances.Enqueue(Say(slow));
        List<string> shown = new();
        for (int i = 0; i < 60; i++)
        {
            play.Tick(Step);
            voice.Tick(Step);
            shown.AddRange(play.Shown("SurvivorVoiceDebug").VisibleTexts);
        }

        Assert.Contains(shown, text => text.Contains(" - held ", StringComparison.Ordinal));
        Assert.Contains(shown, text => text.Contains("heard ", StringComparison.Ordinal));
    }

    [Fact]
    public void TheHudFollowsTheWindowAndKnowsItsSpells()
    {
        SurvivorPlay play = Quiet();
        FakeUiNode level = play.Hud.Labelled("Level 1");
        float before = level.Global.X;
        play.Hud.Size = new Vector2(1280f, 720f);
        play.Tick(Step);
        Assert.NotEqual(before, level.Global.X);
        ISurvivorHud hud = play.Ui.Hud(play.Game, 5, play.Game.Spells.SpellDefinitions, spell => spell.DisplayName, _ => false);
        Assert.Throws<KeyNotFoundException>(() => hud.SetSpellLevel("nothing", 1));
        Assert.Throws<KeyNotFoundException>(() => hud.SetSpellCooldown("nothing", 0f, 1f));
    }

    [Fact]
    public void MenusNeedEntriesAndABackChoice()
    {
        SurvivorPlay play = new();
        MenuEntry[] one = { new("One") };
        Assert.Throws<ArgumentOutOfRangeException>(() => play.Ui.Menu("Test", Array.Empty<MenuEntry>(), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => play.Ui.Menu("Test", one, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => play.Ui.Dial("Test", string.Empty, one, 1, 0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => play.Ui.MainMenu("Test", string.Empty, one, new[] { 1 }, 1, 0, -1));
        Assert.Throws<ArgumentException>(() => play.Ui.Debug(Array.Empty<SurvivorDebugCategory>(), 0, 0));
    }

    public static TheoryData<string, SurvivorSpellDefinition[]> BadCatalogs => new()
    {
        { "needs at least one spell", Array.Empty<SurvivorSpellDefinition>() },
        { "incomplete spell", new SurvivorSpellDefinition[] { null! } },
        { "incomplete spell", new[] { Spell("a", spell => spell.DisplayName = string.Empty) } },
        { "incomplete spell", new[] { Spell("a", spell => spell.Effect = null) } },
        { "incomplete spell", new[] { Spell("a", spell => spell.CooldownSeconds = 0f) } },
        { "incomplete spell", new[] { Spell("a", spell => spell.CooldownSeconds = float.PositiveInfinity) } },
        { "may only contain", new[] { Spell("a b") } },
        { "Duplicate", new[] { Spell("a"), Spell("a", spell => spell.EnglishCommandPhrases = new[] { "other" }) } },
        { "invalid effect", new[] { Spell("a", spell => spell.Effect = new SurvivorShieldSpellEffect { Duration = 0f }) } },
        { "speech phrases", new[] { Spell("a", spell => spell.GermanCommandPhrases = Array.Empty<string>()) } },
        { "speech phrases", new[] { Spell("a", spell => spell.FrenchCommandPhrases = new[] { " " }) } },
        { "more than once", new[] { Spell("a"), Spell("b", spell => spell.EnglishCommandPhrases = new[] { "word a" }) } },
        { "more than once", new[] { Spell("a", spell => spell.EnglishCommandPhrases = new[] { "choose" }) } },
        { "unknown cast", new[] { Spell("a", spell => spell.CastCue = "Silence") } },
        { "unknown cast", new[] { Spell("a", spell => spell.ImpactCue = "Silence") } },
    };

    [Theory]
    [MemberData(nameof(BadCatalogs))]
    public void ABadSpellCatalogIsRefused(string message, SurvivorSpellDefinition[] catalog)
    {
        AssertRefused(message, catalog, Array.Empty<SurvivorEvolutionDefinition>());
    }

    [Fact]
    public void ABadEvolutionIsRefused()
    {
        SurvivorSpellDefinition first = Spell("a");
        SurvivorSpellDefinition second = Spell("b");
        SurvivorSpellDefinition evolved = Spell("c");
        SurvivorEvolutionDefinition[] wrong =
        {
            null!,
            new(),
            new() { FirstSpell = first, Evolved = evolved },
            new() { FirstSpell = first, SecondSpell = second },
            new() { FirstSpell = first, SecondSpell = first, Evolved = evolved },
            new() { FirstSpell = evolved, SecondSpell = second, Evolved = evolved },
            new() { FirstSpell = first, SecondSpell = evolved, Evolved = evolved },
        };
        Assert.All(wrong, evolution => AssertRefused("needs two different base spells", new[] { first, second }, new[] { evolution }));
        AssertRefused("Duplicate", new[] { first, second }, new[] { new SurvivorEvolutionDefinition { FirstSpell = first, SecondSpell = second, Evolved = first } });
    }

    [Fact]
    public void FullTelegraphsStrikeAtOnce()
    {
        SurvivorPlay play = Quiet();
        int struck = 0;
        for (int i = 0; i < 97; i++)
            play.World.Telegraphs.Circle(Vector2.Zero, 10f, 5f, Rgba.White, () => struck++);

        Assert.Equal(1, struck);
        play.Tick(5.1f);
        Assert.Equal(97, struck);
    }

    [Fact]
    public void ADecoyExplodesOnlyOnce()
    {
        SurvivorPlay play = Quiet();
        play.Game.Spells.UnlockAllSpells();
        play.Game.Spells.CastForPreview(SurvivorSpells.Decoy.Id);
        SurvivorDecoy decoy = Assert.Single(play.World.Entities.OfType<SurvivorDecoy>());
        play.Tick(0.5f);
        play.Draw();
        play.Audio.Played.Clear();
        decoy.TakeHit(1000);
        decoy.TakeHit(1000);
        Assert.False(decoy.IsAttracting);
        play.Tick(6f);
        Assert.DoesNotContain(decoy, play.World.Entities);
    }

    [Fact]
    public void AnEndlessRunIsOverRatherThanLost()
    {
        SurvivorStageDefinition endless = SurvivorStages.All.Single(stage => stage.Endless);
        SurvivorPlay play = new(new[] { $"--survivor-stage={endless.Id}" });
        Assert.Equal(endless, play.Game.Stage);
        play.StartRun();
        play.Tick(0.5f);
        play.Game.DamagePlayer(1000, Vector2.One);
        play.Tick(0.1f);
        Assert.Contains("Run over", play.Shown("SurvivorResults").VisibleTexts);
    }

    [Fact]
    public void TheDebugEventsHappenInTheRun()
    {
        foreach ((string button, string shown) in new[] { ("Treasure", "TREASURE!"), ("Double XP", "DOUBLE XP!"), ("Magnet", "MAGNET!"), ("Lose", "Defeat") })
        {
            SurvivorPlay play = Quiet();
            play.Press(MenuKey.Debug);
            FakeUiLayer debug = play.Shown("SurvivorDebugMenu");
            for (int category = 0; category < 12 && !debug.VisibleTexts.Contains(button); category++)
                play.Press(MenuKey.Tab);

            play.Click(debug, debug.Labelled(button));
            play.Tick(0.1f);
            FakeUiLayer result = button == "Lose" ? play.Shown("SurvivorResults") : play.Hud;
            Assert.Contains(result.VisibleTexts, text => text.Contains(shown, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void LosingTheFocusPausesTheRun()
    {
        SurvivorPlay play = Quiet();
        play.Game.OnFocusLost();
        FakeUiLayer pause = play.Shown("SurvivorMenu");
        play.Game.OnFocusLost();
        Assert.False(pause.IsClosed);
    }

    [Fact]
    public void ProgressSurvivesARestart()
    {
        FakeServices services = new();
        SurvivorMetaProgress.Reset();
        SurvivorMetaProgress.AddEssence(120);
        SurvivorMetaProgress.MarkCleared("verdant_grove");
        SurvivorMetaProgress.RecordEncounters(new Dictionary<string, int> { ["bat"] = 4 });
        SurvivorMetaProgress.RecordSpells(new[] { ("fireball", 7, 2) });
        Assert.True(SurvivorMetaProgress.Buy(SurvivorMetaUpgrade.Vitality));
        int essence = SurvivorMetaProgress.Essence;

        Restart();
        Assert.Equal(essence, SurvivorMetaProgress.Essence);
        Assert.Equal(1, SurvivorMetaProgress.Rank(SurvivorMetaUpgrade.Vitality));
        Assert.True(SurvivorMetaProgress.IsCleared("verdant_grove"));
        Assert.Equal(4, SurvivorMetaProgress.KillsOf("bat"));
        Assert.Equal(7, SurvivorMetaProgress.CastsOf("fireball"));
        Assert.Equal(2, SurvivorMetaProgress.SpellKillsOf("fireball"));

        services.Preferences.SetString("GameHub.Survivor.Meta.Kills", "bat,:3,slime:many,wyrm:-2");
        Restart();
        Assert.False(SurvivorMetaProgress.HasMet("bat"));
        Assert.Equal(0, SurvivorMetaProgress.KillsOf("wyrm"));
    }

    [Fact]
    public void ALongWalkForgetsTheOldestFloor()
    {
        SurvivorFloorCache cache = new(SurvivorFloor.Create(SurvivorTerrain.Rift, 3));
        TextCanvas canvas = new();
        for (int i = 0; i < 30; i++)
        {
            SurvivorRect view = new(new Vector2(i * 1900f, 0f), new Vector2(1920f, 1080f));
            canvas.View = new UiRect(view.Position, view.Size);
            canvas.Begin();
            cache.Draw(canvas, view);
            canvas.End();
            Assert.True(canvas.Triangles > 0);
        }
    }

    private static void AssertRefused(string message, SurvivorSpellDefinition[] catalog, SurvivorEvolutionDefinition[] evolutions)
    {
        SurvivorPlay play = Quiet();
        play.Services.Log.Failures.Clear();
        SurvivorSpellController spells = play.World.Add(new SurvivorSpellController(play.Game.Player, play.Game.PlayerHealth, play.Game.Spells.Voice, catalog, evolutions));
        Assert.False(spells.Processing);
        Assert.Contains(message, Assert.Single(play.Services.Log.Failures), StringComparison.Ordinal);
        Assert.False(spells.BeginRunAsync().Result);
    }

    private static SurvivorSpellDefinition Spell(string id, Action<SurvivorSpellDefinition>? change = null)
    {
        string[] phrases = { $"word {id}" };
        SurvivorSpellDefinition spell = new()
        {
            Id = id,
            DisplayName = id,
            EnglishCommandPhrases = phrases,
            FrenchCommandPhrases = phrases,
            GermanCommandPhrases = phrases,
            Effect = new SurvivorShieldSpellEffect(),
        };
        change?.Invoke(spell);
        return spell;
    }

    private static SurvivorPlay Quiet()
    {
        SurvivorPlay play = new();
        play.StartRun();
        play.Game.SpawnDirector.SpawningEnabled = false;
        play.World.Clear(entity => entity is SurvivorEnemyBase);
        return play;
    }

    private static SurvivorEnemyBase Dummy(SurvivorPlay play, SurvivorEnemyDefinition definition, Vector2 offset, float health, SurvivorEliteModifier? elite = null)
    {
        return play.Game.SpawnDirector.SpawnDummy(definition, play.Game.Player.Position + offset, 1f, health, elite);
    }

    private static void Look(SurvivorPlay play, float x, float y)
    {
        play.Services.UFeel.EyeTracking = new EyeTrackingResult(EyeTrackingStatus.Valid, 0f, 0f, 0f, 0f, 1f, EyeTrackingDirection.None, x, y, 1f, 1f, EyeState.Tracked);
    }

    private static void Restart()
    {
        typeof(SurvivorMetaProgress).GetField("loaded", BindingFlags.NonPublic | BindingFlags.Static)!.SetValue(null, false);
    }

    private static SurvivorCue Cue(SurvivorSound sound, int priority, int voices) =>
        new() { Id = sound.ToString(), Variants = new[] { "one", "two" }, Priority = priority, MaxVoices = voices };

    private static SpeechUtterance Say(string text) =>
        new(1, true, text, text.Split(' ').Select((word, i) => new SpeechWord(word, 0.95f, i, i + 1)).ToArray(), 0.2f, 0.1f, 0);
}
