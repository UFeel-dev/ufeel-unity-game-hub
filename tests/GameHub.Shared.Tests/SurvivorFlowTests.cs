using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SurvivorFlowTests
{
    private const float Step = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly FakeSurvivorUi ui = new();
    private readonly SurvivorWorld world = new(seed: 5);
    private readonly SurvivorGameManager game;

    public SurvivorFlowTests()
    {
        game = world.Add(new SurvivorGameManager(new SurvivorLaunch(Array.Empty<string>(), true, false), ui));
        Tick(0.5f);
    }

    [Fact]
    public void ARunGoesFromTheMenuToResultsAndBack()
    {
        StartRun();
        SkipUpgrades();
        game.OnFocusLost();
        Tick(0.1f);
        Assert.Equal("Pause", ui.CurrentName);
        Choose(1);
        Assert.Equal("Stats", ui.CurrentName);
        Choose(0);
        Assert.Equal("Pause", ui.CurrentName);
        Choose(0);
        Tick(1f);
        Assert.True(game.IsPlaying);

        Die();
        Assert.Equal("Results", ui.CurrentName);
        Choose(SurvivorResultsChoice.Retry);
        Tick(1f);
        Assert.True(game.IsPlaying);

        Die();
        Choose(SurvivorResultsChoice.Menu);
        Assert.Equal("Survivor", ui.CurrentName);
        StartRun();
        SkipUpgrades();
        game.OnFocusLost();
        Tick(0.1f);
        Assert.Equal("Pause", ui.CurrentName);
        Choose(3);
        Tick(1f);
        Assert.False(game.IsPlaying);
        Assert.True(world.Entities.All(entity => !entity.IsRemoved));
    }

    [Fact]
    public void AShuffledChestStillOffersSpellLevels()
    {
        while (SurvivorMetaProgress.Rank(SurvivorMetaUpgrade.Reroll) < SurvivorMetaProgress.MaxRank(SurvivorMetaUpgrade.Reroll))
        {
            SurvivorMetaProgress.AddEssence(1000);
            Assert.True(SurvivorMetaProgress.Buy(SurvivorMetaUpgrade.Reroll));
        }

        StartRun();
        SkipUpgrades();
        game.Spells.UnlockAllSpells();
        game.CollectPickup(SurvivorPickupKind.Chest, game.Player.Position);
        Assert.Equal("Upgrade", ui.CurrentName);
        for (int shuffle = 0; shuffle < SurvivorMetaProgress.MaxRank(SurvivorMetaUpgrade.Reroll); shuffle++)
        {
            services.Keys.Letters.Add('r');
            Tick(Step);
            services.Keys.Letters.Clear();
            Assert.All(ui.UpgradeCards, card => Assert.IsType<SurvivorSpellLevelUpgradeEffect>(card.Definition.Effect));
        }
    }

    [Fact]
    public void OnlyUnabsorbedHitsKnockThePlayerBack()
    {
        StartRun();
        SkipUpgrades();
        game.Player.Buffs.GrantShield(1000, 10f);
        Vector2 start = game.Player.Position;
        game.DamagePlayer(1, start + Vector2.UnitX);
        Tick(0.1f);
        Assert.Equal(start, game.Player.Position);

        game.Player.Buffs.Reset();
        Tick(2f);
        SkipUpgrades();
        start = game.Player.Position;
        game.DamagePlayer(1, start + Vector2.UnitX);
        Tick(0.1f);
        Assert.True(game.Player.Position.X < start.X);
    }

    [Fact]
    public void EnemiesLeftFarBehindComeBackAroundThePlayer()
    {
        StartRun();
        game.SpawnDirector.SpawnNow(SurvivorEnemies.All[0], 3);
        game.Player.Teleport(new Vector2(250000f, -90000f));
        Tick(1f);
        Assert.Equal(new Vector2(250000f, -90000f), game.Player.Position);
        Assert.NotEmpty(world.Enemies.Enemies);
        Assert.All(world.Enemies.Enemies, enemy => Assert.True(Vector2.Distance(enemy.Position, game.Player.Position) < 1900f));
        Assert.NotNull(world.Enemies.FindNearestEnemy(game.Player.Position, 1900f));
    }

    [Fact]
    public void ExperienceLeftBehindJoinsTheNewOrbs()
    {
        StartRun();
        for (int i = 0; i < 300; i++)
            world.Orbs.Spawn(new Vector2(3000f + (i * 100f), 0f), 1);

        Vector2 near = game.Player.Position + new Vector2(300f, 0f);
        world.Orbs.Spawn(near, 5);
        Assert.Equal(300, world.Orbs.Count);
        Assert.Equal(6, world.Orbs.TakeNear(near, 10f));
    }

    [Fact]
    public void LevelsCanBeSetAndFrozenFromTheDebugMenu()
    {
        StartRun();
        OpenDebug();
        IReadOnlyList<SurvivorDebugRow> rows = ui.DebugCategories.First(category => category.Name == "Player").Rows;
        rows.First(row => row.Label == "Level").Adjust!(9);
        rows.First(row => row.Label == "Gain levels").Set!(false);
        Choose(0);
        int level = game.Level;
        Assert.Equal(10, level);
        game.CollectExperience(1000);
        Tick(0.5f);
        Assert.Equal(level, game.Level);
        Assert.True(game.IsPlaying);
    }

    [Fact]
    public void EveryMainMenuScreenOpensAndReturns()
    {
        foreach (int entry in new[] { 1, 2, 3, 4, 5 })
        {
            Choose(entry);
            Assert.NotEqual("Survivor", ui.CurrentName);
            Choose(ISurvivorTableScreen.Back);
            Assert.Equal("Survivor", ui.CurrentName);
        }
    }

    [Fact]
    public void EveryDebugActionRunsDuringARun()
    {
        StartRun();
        OpenDebug();
        int categories = ui.DebugCategories.Count;
        for (int category = 0; category < categories; category++)
        {
            int rows = ui.DebugCategories[category].Rows.Count;
            for (int row = 0; row < rows; row++)
            {
                if (!game.IsRunInProgress)
                {
                    Choose(SurvivorResultsChoice.Retry);
                    Tick(0.5f);
                }

                if (ui.CurrentName != "Debug")
                    OpenDebug();

                RunRow(ui.DebugCategories[category].Rows[row]);
            }

            PickEveryChip(ui.DebugCategories[category]);
        }
    }

    [Fact]
    public void EveryMenuDebugActionRuns()
    {
        OpenDebug();
        foreach (SurvivorDebugCategory category in ui.DebugCategories.ToList())
        {
            foreach (SurvivorDebugRow row in category.Rows)
                Use(row, resume: false);

            PickEveryChip(category);
        }

        Choose(0);
        Assert.Equal("Survivor", ui.CurrentName);
    }

    private void RunRow(SurvivorDebugRow row)
    {
        Use(row, resume: true);
        if (ui.CurrentName == "Debug")
            Choose(0);

        Tick(0.5f);
        SkipUpgrades();
    }

    private void Use(SurvivorDebugRow row, bool resume)
    {
        _ = row.Value?.Invoke();
        _ = row.Current?.Invoke();
        if (row.Get != null && row.Set != null)
        {
            row.Set(!row.Get());
            Tick(Step);
            row.Set(!row.Get());
        }

        if (row.Adjust != null && row.IsEnabled())
        {
            _ = row.Adjust(1);
            _ = row.Adjust(-1);
        }

        foreach (SurvivorDebugButton button in row.Buttons)
        {
            if (button.IsEnabled?.Invoke() == false)
                continue;

            _ = button.Run?.Invoke();
            if (button.Resume != null && resume && ui.Current != null)
            {
                ui.Current.Pending = button.Resume;
                Choose(0);
                Tick(0.5f);
                return;
            }
        }
    }

    private void PickEveryChip(SurvivorDebugCategory category)
    {
        if (category.Grid == null || category.Pick == null)
            return;

        int count = category.Grid.Sum(section => section.Items.Count);
        for (int i = 0; i < count; i++)
            _ = category.Pick(i);

        Tick(0.2f);
    }

    private void StartRun()
    {
        Assert.Equal("Survivor", ui.CurrentName);
        Choose(0);
        Tick(1f);
        Assert.True(game.IsPlaying);
    }

    private void OpenDebug()
    {
        SkipUpgrades();
        services.Keys.Down.Add(MenuKey.Debug);
        for (int frame = 0; frame < 4 && ui.CurrentName != "Debug"; frame++)
            Tick(Step);

        services.Keys.Down.Remove(MenuKey.Debug);
        Assert.Equal("Debug", ui.CurrentName);
    }

    private void Die()
    {
        int opened = ui.Opened.Count;
        for (float elapsed = 0f; elapsed < 30f && !(ui.CurrentName == "Results" && ui.Opened.Count > opened); elapsed += Step)
        {
            SkipUpgrades();
            game.DamagePlayer(100, game.Player.Position + Vector2.UnitX);
            Tick(Step);
        }

        Assert.Equal("Results", ui.CurrentName);
        Tick(1f);
    }

    private void SkipUpgrades()
    {
        for (int i = 0; i < 50 && ui.CurrentName == "Upgrade" && !ui.Current!.Closed; i++)
            Choose(0);
    }

    private void Choose(int answer)
    {
        Assert.NotNull(ui.Current);
        ui.Current!.Answer = answer;
        Tick(Step * 2f);
    }

    private void Tick(float seconds)
    {
        for (float elapsed = 0f; elapsed < seconds; elapsed += Step)
        {
            float scaled = Step * services.Clock.TimeScale;
            services.Clock.UnscaledTime += Step;
            services.Clock.ScaledTime += scaled;
            services.Clock.Frame++;
            world.Tick(scaled, Step);
        }
    }
}
