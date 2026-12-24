using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using GameHub.Survivor;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SurvivorPlayTests
{
    private const float Step = SurvivorPlay.Step;

    [Theory]
    [InlineData("menu", "SurvivorMainMenu", "Start")]
    [InlineData("stages", "SurvivorTableScreen", "Verdant Grove")]
    [InlineData("shop", "SurvivorTableScreen", "Second chance")]
    [InlineData("bestiary:1", "SurvivorBestiary", "Counter")]
    [InlineData("spellbook:3", "SurvivorSpellbook", "Spellbook")]
    [InlineData("menu-debug:1", "SurvivorDebugMenu", "Debug")]
    [InlineData("settings", "SurvivorSettingsMenu", "")]
    [InlineData("stats", "SurvivorStatsMenu", "Bonus")]
    [InlineData("stats:30", "SurvivorStatsMenu", "Bonus")]
    [InlineData("upgrade", "SurvivorUpgradeMenu", "Level 2")]
    [InlineData("results", "SurvivorResults", "Grove Warden")]
    [InlineData("results:40", "SurvivorResults", "Victory")]
    [InlineData("debug:2", "SurvivorDebugMenu", "Debug")]
    [InlineData("hud", "SurvivorHud", "Voice off")]
    [InlineData("pause", "SurvivorMenu", "Pause")]
    [InlineData("boss", "SurvivorHud", "GROVE WARDEN")]
    [InlineData("unknown", "SurvivorHud", "Level 1")]
    public void EveryPreviewShowsItsScreen(string preview, string layer, string text)
    {
        SurvivorPlay play = new(new[] { $"--survivor-preview={preview}" });
        play.Tick(0.5f);
        FakeUiLayer shown = play.Shown(layer);
        if (text.Length > 0)
            Assert.Contains(shown.VisibleTexts, shownText => shownText.Contains(text, StringComparison.Ordinal));
        play.Draw();
    }

    [Theory]
    [InlineData("stages", "SurvivorTableScreen", "SurvivorMainMenu")]
    [InlineData("shop", "SurvivorTableScreen", "SurvivorMainMenu")]
    [InlineData("bestiary", "SurvivorBestiary", "SurvivorMainMenu")]
    [InlineData("spellbook", "SurvivorSpellbook", "SurvivorMainMenu")]
    [InlineData("menu-debug", "SurvivorDebugMenu", "SurvivorMainMenu")]
    [InlineData("stats", "SurvivorStatsMenu", "SurvivorMenu")]
    [InlineData("results", "SurvivorResults", "SurvivorMainMenu")]
    [InlineData("pause", "SurvivorMenu", "SurvivorHud")]
    public void EveryPreviewGoesBack(string preview, string layer, string previous)
    {
        SurvivorPlay play = new(new[] { $"--survivor-preview={preview}" });
        FakeUiLayer opened = play.Shown(layer);
        play.Press(MenuKey.Back);
        Assert.True(opened.IsClosed);
        play.Shown(previous);
    }

    [Fact]
    public void ThePreviewedSettingsGoBackToTheMenu()
    {
        SurvivorPlay play = new(new[] { "--survivor-preview=settings" });
        play.LeaveSettings();
        play.Shown("SurvivorMainMenu");
    }

    [Fact]
    public void TheMainMenuIsDrivenByKeysMouseAndKeyBar()
    {
        SurvivorPlay play = new();
        FakeUiLayer menu = play.Shown("SurvivorMainMenu");
        FakeUiNode start = menu.Labelled("Start");
        play.Press(MenuKey.Down);
        Assert.NotEqual(start.Color, menu.Labelled("Stage").Color);
        play.Hold(1f, MenuKey.Down);
        play.Hover(menu, menu.Labelled("Spellbook"));
        play.ClickHint("SurvivorMainMenu", "Choose");
        Assert.True(play.IsOpen("SurvivorSpellbook"));
        play.ClickHint("SurvivorSpellbook", "Back");

        menu = play.Shown("SurvivorMainMenu");
        play.Click(menu, menu.Labelled("Upgrades"));
        Assert.Contains("Reach", play.Shown("SurvivorTableScreen").VisibleTexts);
        play.ClickHint("SurvivorTableScreen", "Back");
        play.Press(MenuKey.Up, MenuKey.Confirm);
        Assert.Contains("Hollow Crypt", play.Shown("SurvivorTableScreen").VisibleTexts);
        play.Press(MenuKey.Back);
        bool left = false;
        play.Services.Flow.HubLoading = () => left = true;
        play.Press(MenuKey.Back);
        Assert.True(left);
    }

    [Fact]
    public void ExitQuitsAndTheBackHintLeaves()
    {
        SurvivorPlay play = new();
        FakeUiLayer menu = play.Shown("SurvivorMainMenu");
        play.Click(menu, menu.Labelled("Exit"));
        Assert.True(play.Services.Flow.HasQuit);

        play = new SurvivorPlay();
        bool left = false;
        play.Services.Flow.HubLoading = () => left = true;
        play.ClickHint("SurvivorMainMenu", "Back");
        Assert.True(left);
    }

    [Fact]
    public void TheSecretCodeSwapsTheMenuForTheDial()
    {
        SurvivorPlay play = new();
        SurvivorMetaProgress.AddEssence(50);
        EnterCode(play);
        FakeUiLayer dial = play.Shown("SurvivorDial");
        Assert.Contains("Start", dial.VisibleTexts);
        Assert.Contains("50", dial.VisibleTexts);
        play.Hover(dial, dial.Labelled("Stage"));
        play.Press(MenuKey.Right, MenuKey.Right);
        play.Tick(1f);
        play.ClickHint("SurvivorDial", "Choose");
        Assert.True(play.IsOpen("SurvivorBestiary"));
        play.Press(MenuKey.Back);
        dial = play.Shown("SurvivorDial");
        play.Click(dial, dial.Labelled("Settings"));
        play.LeaveSettings();
        play.Press(MenuKey.Left);
        play.Press(MenuKey.Confirm);
        Assert.True(play.IsOpen("SurvivorSpellbook"));
        play.Press(MenuKey.Back);

        EnterCode(play);
        Assert.True(play.IsOpen("SurvivorMainMenu"));
        EnterCode(play);
        bool left = false;
        play.Services.Flow.HubLoading = () => left = true;
        play.ClickHint("SurvivorDial", "Back");
        Assert.True(left);

        play = new SurvivorPlay();
        EnterCode(play);
        play.Services.Flow.HubLoading = () => left = false;
        play.Press(MenuKey.Back);
        Assert.False(left);
    }

    [Fact]
    public void AWrongKeyRestartsTheSecretCode()
    {
        SurvivorSecretCode code = new();
        SurvivorCodeKey[] keys =
        {
            SurvivorCodeKey.Up, SurvivorCodeKey.B, SurvivorCodeKey.Up, SurvivorCodeKey.Up, SurvivorCodeKey.Up, SurvivorCodeKey.Down, SurvivorCodeKey.Down,
            SurvivorCodeKey.Left, SurvivorCodeKey.Right, SurvivorCodeKey.Left, SurvivorCodeKey.Right, SurvivorCodeKey.B,
        };
        Assert.All(keys, key => Assert.False(code.Feed(key)));
        Assert.True(code.Feed(SurvivorCodeKey.A));
        Assert.False(code.Feed(SurvivorCodeKey.A));
    }

    [Fact]
    public void OnlyUnlockedStagesCanBeChosen()
    {
        SurvivorPlay play = new();
        play.Press(MenuKey.Down, MenuKey.Confirm);
        FakeUiLayer stages = play.Shown("SurvivorTableScreen");
        Assert.Contains("New", stages.VisibleTexts);
        Assert.Contains(stages.VisibleTexts, text => text.StartsWith("Beat ", StringComparison.Ordinal));
        SurvivorStageDefinition second = SurvivorStages.All[1];
        play.ClickHint("SurvivorTableScreen", "Choose");
        Assert.True(play.IsOpen("SurvivorMainMenu"));
        Assert.Equal(SurvivorStages.All[0].Id, SurvivorMetaProgress.LastStage);

        SurvivorMetaProgress.MarkCleared(SurvivorStages.All[0].Id);
        play.Press(MenuKey.Confirm);
        play.Press(MenuKey.Down, MenuKey.Confirm);
        Assert.Equal(second.Id, SurvivorMetaProgress.LastStage);
        Assert.Equal(second, play.Game.Stage);
        Assert.Contains(second.DisplayName, play.Shown("SurvivorMainMenu").VisibleTexts);
    }

    [Fact]
    public void TheShopSellsWhatTheEssencePays()
    {
        SurvivorPlay play = new();
        SurvivorMetaProgress.AddEssence(70);
        play.Press(MenuKey.Down, MenuKey.Down, MenuKey.Confirm);
        Assert.Contains("70 essence", play.Shown("SurvivorTableScreen").VisibleTexts);
        play.Press(MenuKey.Confirm);
        Assert.Equal(1, SurvivorMetaProgress.Rank(SurvivorMetaUpgrade.Vitality));
        Assert.Contains("40 essence", play.Shown("SurvivorTableScreen").VisibleTexts);
        play.Press(MenuKey.Confirm);
        Assert.Equal(1, SurvivorMetaProgress.Rank(SurvivorMetaUpgrade.Vitality));
        SurvivorMetaProgress.AddEssence(1000);
        play.Press(MenuKey.Confirm, MenuKey.Confirm, MenuKey.Confirm);
        Assert.Equal(3, SurvivorMetaProgress.Rank(SurvivorMetaUpgrade.Vitality));
        Assert.Contains("Max", play.Shown("SurvivorTableScreen").VisibleTexts);
        play.Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French);
        play.Tick(Step);
        Assert.Contains("Max", play.Shown("SurvivorTableScreen").VisibleTexts);
    }

    [Fact]
    public void TheBestiaryShowsOnlyMetEnemies()
    {
        SurvivorPlay play = new();
        SurvivorMetaProgress.RecordEncounters(new Dictionary<string, int> { [SurvivorEnemies.All[0].Id] = 12 });
        play.Press(MenuKey.Down, MenuKey.Down, MenuKey.Down, MenuKey.Confirm);
        FakeUiLayer bestiary = play.Shown("SurvivorBestiary");
        Assert.Contains("???", bestiary.VisibleTexts);
        Assert.Contains("12", bestiary.VisibleTexts);
        Assert.Contains(SurvivorEnemies.All[0].DisplayName, bestiary.VisibleTexts);
        play.Press(MenuKey.Left);
        Assert.DoesNotContain("12", bestiary.VisibleTexts);
        play.Press(MenuKey.Right, MenuKey.Down);
        play.Click(bestiary, bestiary.Nodes.First(node => node.IsShown && node.Text.StartsWith("Bosses", StringComparison.Ordinal)));
        Assert.DoesNotContain(SurvivorEnemies.All[0].DisplayName, bestiary.VisibleTexts);
        play.ClickHint("SurvivorBestiary", "Back");
        Assert.True(play.IsOpen("SurvivorMainMenu"));
    }

    [Fact]
    public void EveryBestiaryEntryIsDrawnOnceMet()
    {
        SurvivorPlay play = new(new[] { "--survivor-preview=bestiary" });
        FakeUiLayer bestiary = play.Shown("SurvivorBestiary");
        HashSet<string> names = new();
        for (int page = 0; page < 5; page++)
        {
            for (int row = 0; row < 14; row++)
            {
                play.Press(MenuKey.Down);
                names.UnionWith(bestiary.VisibleTexts);
            }

            play.Press(MenuKey.Right);
        }

        Assert.All(SurvivorEnemies.All, enemy => Assert.Contains(enemy.DisplayName, names));
        Assert.All(SurvivorEnemies.All, enemy => Assert.Contains(enemy.Ability, names));
        Assert.Contains("Void Lich", names);
    }

    [Fact]
    public void TheSpellbookMovesByKeysAndMouse()
    {
        SurvivorPlay play = new(new[] { "--survivor-preview=spellbook" });
        FakeUiLayer book = play.Shown("SurvivorSpellbook");
        HashSet<string> seen = new(book.VisibleTexts);
        play.Press(MenuKey.Up);
        Assert.Equal(seen.Count, book.VisibleTexts.Distinct().Count());
        for (int i = 0; i < SurvivorSpells.All.Count + SurvivorEvolutions.All.Count; i++)
        {
            play.Press(MenuKey.Right);
            seen.UnionWith(book.VisibleTexts);
        }

        Assert.All(SurvivorSpells.All, spell => Assert.Contains(spell.DisplayName, seen));
        Assert.All(SurvivorEvolutions.All, evolution => Assert.Contains(evolution.Evolved!.DisplayName, seen));
        play.Press(MenuKey.Left, MenuKey.Down, MenuKey.Down, MenuKey.Down, MenuKey.Down, MenuKey.Down, MenuKey.Down, MenuKey.Down, MenuKey.Up);
        string[] before = book.VisibleTexts.ToArray();
        play.Backend.Pointer.Screen = new Vector2(388f, 461f);
        play.Backend.Pointer.Moved = true;
        play.Tick(Step);
        Assert.NotEqual(before, book.VisibleTexts.ToArray());
        play.Press(MenuKey.Back);
        Assert.True(play.IsOpen("SurvivorMainMenu"));
    }

    [Fact]
    public void UnknownSpellsStayHidden()
    {
        SurvivorPlay play = new();
        SurvivorMetaProgress.RecordSpells(new[] { (SurvivorSpells.Armageddon.Id, 2, 5) });
        play.Press(MenuKey.Up, MenuKey.Up, MenuKey.Up, MenuKey.Up, MenuKey.Confirm);
        FakeUiLayer book = play.Shown("SurvivorSpellbook");
        Assert.Contains("???", book.VisibleTexts);
        Assert.Contains("?", book.VisibleTexts);
        for (int i = 0; i < 60 && !book.VisibleTexts.Contains(SurvivorSpells.Armageddon.DisplayName); i++)
            play.Press(MenuKey.Right);

        Assert.Contains(SurvivorSpells.Armageddon.DisplayName, book.VisibleTexts);
        Assert.True(book.VisibleTexts.Count(text => text == "???") >= 2);
    }

    [Fact]
    public void ThePauseMenuOpensStatsAndSettings()
    {
        SurvivorPlay play = new();
        play.StartRun();
        play.Press(MenuKey.Pause);
        Assert.Equal(0f, play.Services.Clock.TimeScale);
        play.Shown("SurvivorMenu").Menu.Confirm("Stats");
        play.Tick(Step * 2f);
        play.ClickHint("SurvivorStatsMenu", "Back");
        play.Shown("SurvivorMenu").Menu.Confirm("Settings");
        play.Tick(Step * 2f);
        play.LeaveSettings();
        play.Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French);
        play.Tick(Step);
        play.ClickHint("SurvivorMenu", "Back");
        Assert.True(play.Game.IsPlaying);
        play.Press(MenuKey.Pause);
        play.Press(MenuKey.Back);
        Assert.True(play.Game.IsPlaying);
        play.Press(MenuKey.Pause);
        play.Shown("SurvivorMenu").Menu.SelectItem(3);
        play.ClickHint("SurvivorMenu", "Choose");
        Assert.True(play.IsOpen("SurvivorMainMenu"));
    }

    [Fact]
    public void AnUpgradeIsChosenWithTheKeyboard()
    {
        SurvivorPlay play = LevelUp(new SurvivorPlay());
        play.Press(MenuKey.Tab);
        play.Press(MenuKey.Down);
        play.Press(MenuKey.Confirm);
        FakeUiLayer upgrade = play.Shown("SurvivorUpgradeMenu");
        Assert.Contains("Cap", upgrade.VisibleTexts);
        play.Press(MenuKey.Confirm);
        Assert.True(play.IsOpen("SurvivorUpgradeMenu"));
        play.ClickHint("SurvivorUpgradeMenu", "Back");
        Assert.DoesNotContain("Cap", upgrade.VisibleTexts);
        play.Press(MenuKey.Up);
        play.Hold(1f, MenuKey.Right);
        play.Press(MenuKey.Left);
        play.Press(MenuKey.Confirm);
        Assert.True(play.Game.IsPlaying);
    }

    [Fact]
    public void TheStatsButtonOpensTheStats()
    {
        SurvivorPlay play = LevelUp(new SurvivorPlay());
        FakeUiLayer upgrade = play.Shown("SurvivorUpgradeMenu");
        play.Click(upgrade, upgrade.Labelled("Stats"));
        Assert.Contains("Cap", upgrade.VisibleTexts);
        play.Services.UFeel.Utterances.Enqueue(Say("choose"));
        play.Tick(0.3f);
        Assert.True(play.IsOpen("SurvivorUpgradeMenu"));
        play.Press(MenuKey.Back);
        Assert.DoesNotContain("Cap", upgrade.VisibleTexts);
    }

    [Fact]
    public void AnUpgradeIsChosenByVoice()
    {
        SurvivorPlay play = LevelUp(new SurvivorPlay());
        FakeUiLayer upgrade = play.Shown("SurvivorUpgradeMenu");
        FakeUiNode phrase = upgrade.Nodes.First(node => node.IsShown && node.FontSize == 34f);
        play.Services.UFeel.Utterances.Enqueue(Say(phrase.Text.ToLowerInvariant()));
        play.Tick(1.2f);
        Assert.Equal(42f, phrase.FontSize);
        play.Services.UFeel.Utterances.Enqueue(Say("choose"));
        play.Tick(1.2f);
        Assert.True(play.Game.IsPlaying);
    }

    [Fact]
    public void ShufflesRedrawTheCards()
    {
        SurvivorPlay play = new();
        SurvivorMetaProgress.AddEssence(10000);
        foreach (SurvivorMetaUpgrade upgrade in SurvivorMetaProgress.Upgrades)
        {
            while (SurvivorMetaProgress.Buy(upgrade))
            {
            }
        }

        LevelUp(play);
        FakeUiLayer first = play.Shown("SurvivorUpgradeMenu");
        play.Letter('r');
        Assert.True(first.IsClosed);
        FakeUiLayer second = play.Shown("SurvivorUpgradeMenu");
        play.Services.UFeel.Utterances.Enqueue(Say("shuffle"));
        play.Tick(1.2f);
        Assert.True(second.IsClosed);
        play.Letter('r');
        FakeUiLayer last = play.Shown("SurvivorUpgradeMenu");
        play.Letter('r');
        Assert.False(last.IsClosed);
        Assert.True(play.Game.PlayerHealth.MaxHealth >= 6);
        Assert.True(play.Game.Spells.SpellDefinitions.Count(spell => play.Game.Spells.SpellLevel(spell.Id) > 0) >= 3);
    }

    [Fact]
    public void ASecondChanceRevivesOnce()
    {
        SurvivorPlay play = new();
        SurvivorMetaProgress.AddEssence(10000);
        Assert.True(SurvivorMetaProgress.Buy(SurvivorMetaUpgrade.SecondChance));
        play.StartRun();
        play.Game.DamagePlayer(100, new Vector2(10f, 0f));
        play.Tick(0.1f);
        Assert.True(play.Game.IsPlaying);
        Assert.Contains("SECOND CHANCE", play.Hud.VisibleTexts);
        play.Tick(3f);
        SkipUpgrades(play);
        play.Game.DamagePlayer(100, new Vector2(10f, 0f));
        play.Tick(0.1f);
        Assert.Contains("Defeat", play.Shown("SurvivorResults").VisibleTexts);
    }

    [Fact]
    public void TheResultsRetryOrReturnToTheMenu()
    {
        SurvivorPlay play = new();
        play.StartRun();
        play.Game.DamagePlayer(100, new Vector2(10f, 0f));
        play.Tick(0.1f);
        FakeUiLayer results = play.Shown("SurvivorResults");
        play.Hover(results, results.Labelled("Menu"));
        play.Press(MenuKey.Left);
        play.Press(MenuKey.Right);
        play.Press(MenuKey.Left);
        play.ClickHint("SurvivorResults", "Confirm");
        Assert.True(play.Game.IsPlaying);
        play.Game.DamagePlayer(100, new Vector2(10f, 0f));
        play.Tick(0.1f);
        results = play.Shown("SurvivorResults");
        play.Click(results, results.Labelled("Menu"));
        Assert.True(play.IsOpen("SurvivorMainMenu"));
        Assert.Contains(play.Shown("SurvivorMainMenu").VisibleTexts, text => text.StartsWith("Best ", StringComparison.Ordinal) || text == "Start");
    }

    [Fact]
    public void ARunWithoutVoiceGoesBackToTheMenu()
    {
        SurvivorPlay play = new();
        play.Services.UFeel.LanguageLoading = Task.FromResult(false);
        play.Press(MenuKey.Confirm);
        play.Tick(0.2f);
        FakeUiLayer menu = play.Shown("SurvivorMainMenu");
        Assert.Contains("Voice unavailable", menu.VisibleTexts);
        Assert.Contains("Retry", menu.VisibleTexts);
        Assert.False(play.Game.IsPlaying);
    }

    [Fact]
    public void ALeftRunDoesNotEndTheNextOne()
    {
        SurvivorPlay play = new();
        TaskCompletionSource<bool> slow = new();
        play.Services.UFeel.LanguageLoading = slow.Task;
        play.StartRun();
        play.Press(MenuKey.Pause);
        play.Shown("SurvivorMenu").Menu.Confirm("Menu");
        play.Tick(Step * 2f);
        play.Services.UFeel.LanguageLoading = null;
        play.StartRun();

        slow.SetResult(true);
        play.Tick(0.2f);
        Assert.True(play.Game.IsPlaying);
        Assert.True(play.Game.Spells.IsVoiceInputEnabled);
    }

    [Fact]
    public void AVoiceFailureEndsAPausedRun()
    {
        SurvivorPlay play = new();
        TaskCompletionSource<bool> slow = new();
        play.Services.UFeel.LanguageLoading = slow.Task;
        play.StartRun();
        play.Press(MenuKey.Pause);

        slow.SetResult(false);
        play.Tick(0.2f);
        Assert.Contains("Voice unavailable", play.Shown("SurvivorMainMenu").VisibleTexts);
    }

    [Fact]
    public void TheDebugMenuIsDrivenByTheKeyboard()
    {
        SurvivorPlay play = new();
        play.StartRun();
        play.Press(MenuKey.Debug);
        FakeUiLayer debug = play.Shown("SurvivorDebugMenu");
        HashSet<string> headings = new();
        for (int category = 0; category < 12; category++)
        {
            headings.UnionWith(debug.VisibleTexts);
            play.Press(MenuKey.Down, MenuKey.Down, MenuKey.Right, MenuKey.Left, MenuKey.Confirm);
            debug = OpenDebug(play);

            play.Hold(2f, MenuKey.Down);
            play.Press(MenuKey.Confirm, MenuKey.Up);
            debug = OpenDebug(play);

            play.Press(MenuKey.Tab);
        }

        Assert.Contains("Voice overlay", headings);
        Assert.Contains("Perf overlay", headings);
        Assert.Contains("Muffle music", headings);
        play.Hold(Step, MenuKey.Shift, MenuKey.Tab);
        play.ClickHint("SurvivorDebugMenu", "Close");
        Assert.False(play.IsOpen("SurvivorDebugMenu"));
    }

    [Fact]
    public void TheDebugMenuIsDrivenByTheMouse()
    {
        SurvivorPlay play = new();
        play.StartRun();
        play.Press(MenuKey.Debug);
        FakeUiLayer debug = play.Shown("SurvivorDebugMenu");
        play.Click(debug, debug.Nodes.First(node => node.IsShown && node.Text == "Audio"));
        Assert.Contains("Muffle music", debug.VisibleTexts);
        int played = play.Audio.Played.Count;
        FakeUiNode chip = debug.Labelled("Cast fire");
        play.Hover(debug, chip);
        play.Click(debug, chip);
        Assert.True(play.Audio.Played.Count > played);
        Assert.Contains(debug.VisibleTexts, text => text.StartsWith("Playing ", StringComparison.Ordinal));
        play.Hover(debug, debug.Labelled("Song"));
        play.Click(debug, debug.Nodes.First(node => node.IsShown && node.Text == "Perf"));
        Assert.Contains("Perf overlay", debug.VisibleTexts);
        play.Press(MenuKey.Debug);
        Assert.False(play.IsOpen("SurvivorDebugMenu"));
    }

    [Fact]
    public void TheOverlaysShowPerformanceAndVoice()
    {
        SurvivorPlay play = new();
        play.StartRun();
        ISurvivorOverlay perf = play.Ui.PerfOverlay(play.Game);
        Assert.False(perf.Visible);
        perf.Tick(1f);
        perf.Visible = true;
        perf.Tick(1f);
        perf.Tick(0.01f);
        Assert.Contains(play.Shown("SurvivorPerf").VisibleTexts, text => text.Contains("Enemies ", StringComparison.Ordinal));

        ISurvivorOverlay voice = play.Ui.VoiceOverlay(play.Game.Spells.Voice);
        voice.Visible = true;
        Assert.True(voice.Visible);
        FakeUiLayer overlay = play.Shown("SurvivorVoiceDebug");
        for (int i = 0; i < 4; i++)
        {
            play.Services.UFeel.Utterances.Enqueue(Say("fireball"));
            play.Services.UFeel.Utterances.Enqueue(Say("fireball banana window table"));
            play.Services.UFeel.Utterances.Enqueue(Say("nothing at all"));
            play.Tick(1f);
            voice.Tick(1f);
        }

        string text = Assert.Single(overlay.VisibleTexts);
        Assert.StartsWith("Voice on", text, StringComparison.Ordinal);
        Assert.Contains("rejected", text, StringComparison.Ordinal);
        Assert.Contains("-> ", text, StringComparison.Ordinal);
        play.Action(KeyAction.ToggleVoiceInput);
        voice.Tick(1f);
        Assert.StartsWith("Voice off", Assert.Single(overlay.VisibleTexts), StringComparison.Ordinal);
        Assert.Contains("Voice off", play.Hud.VisibleTexts);
    }

    [Theory]
    [InlineData("verdant_grove")]
    [InlineData("ember_wastes")]
    [InlineData("hollow_crypt")]
    public void EveryBossUsesAllItsAttacksInThreePhases(string stage)
    {
        SurvivorPlay play = new(new[] { "--survivor-preview=boss", $"--survivor-stage={stage}" });
        Assert.Equal(stage, play.Game.Stage.Id);
        play.Tick(0.1f);
        SurvivorBossBase boss = Assert.IsAssignableFrom<SurvivorBossBase>(play.World.Enemies.Enemies.Single(enemy => enemy is SurvivorBossBase));
        boss.TakeDamage(1);
        Assert.Equal(1f, boss.HealthRatio);
        for (int phase = 0; phase < 3; phase++)
        {
            for (int i = 0; i < 6; i++)
            {
                play.Tick(4.3f);
                SkipUpgrades(play);
                Assert.True(play.Draw() > 100);
            }

            Assert.Equal(phase, boss.Phase);
            boss.TakeDamage((int)(boss.MaxHealth * 0.36f));
        }

        play.Tick(0.2f);
        Assert.False(play.Game.IsBossFight);
        play.Tick(4f);
        SkipUpgrades(play);
        play.Tick(3f);
        Assert.Contains("Victory", play.Shown("SurvivorResults").VisibleTexts);
        Assert.True(SurvivorMetaProgress.IsCleared(stage));
    }

    [Fact]
    public void ABossThatDiesMidAttackLeavesNothingRunning()
    {
        foreach (string stage in new[] { "verdant_grove", "ember_wastes", "hollow_crypt" })
        {
            foreach (float seconds in new[] { 4.2f, 7.5f, 11f })
            {
                SurvivorPlay play = new(new[] { "--survivor-preview=boss", $"--survivor-stage={stage}" });
                play.Tick(seconds);
                SurvivorBossBase boss = play.World.Enemies.Enemies.OfType<SurvivorBossBase>().Single();
                for (int i = 0; i < 300 && boss.IsAlive; i++)
                {
                    boss.TakeDamage(boss.MaxHealth);
                    play.Tick(Step);
                }

                Assert.False(boss.IsAlive);
                play.Tick(2f);
                play.Draw();
            }
        }
    }

    [Fact]
    public void AnUnknownStageArgumentFallsBackToTheFirst()
    {
        SurvivorPlay play = new(new[] { "--survivor-stage=nowhere" });
        Assert.Equal(SurvivorStages.All[0], play.Game.Stage);
    }

    [Fact]
    public void TheBenchmarkReportsAndQuits()
    {
        double now = 0;
        SurvivorPlay play = new(new[] { "--survivor-benchmark=30" }, milliseconds: () => now);
        for (int frame = 0; frame < 1000 && !play.Services.Flow.HasQuit; frame++)
        {
            now += 33;
            play.Tick(Step);
        }

        Assert.True(play.Services.Flow.HasQuit);
        Assert.False(play.Game.IsBossFight);
        Assert.True(play.IsOpen("SurvivorPerf"));
    }

    [Fact]
    public void ASimulationEndsWithTheRun()
    {
        SurvivorPlay play = new(new[] { "--survivor-sim" });
        play.Tick(5f);
        for (int i = 0; i < 200 && !play.Services.Flow.HasQuit; i++)
        {
            play.Game.DamagePlayer(100, play.Game.Player.Position + Vector2.UnitX);
            play.Tick(0.1f);
        }

        Assert.True(play.Services.Flow.HasQuit);
    }

    private static void EnterCode(SurvivorPlay play)
    {
        play.Press(MenuKey.Up, MenuKey.Up, MenuKey.Down, MenuKey.Down, MenuKey.Left, MenuKey.Right, MenuKey.Left, MenuKey.Right);
        play.Letter('b');
        play.Letter('a');
    }

    private static SurvivorPlay LevelUp(SurvivorPlay play)
    {
        play.StartRun();
        play.Game.CollectExperience(8);
        play.Tick(0.1f);
        Assert.True(play.IsOpen("SurvivorUpgradeMenu"));
        return play;
    }

    private static FakeUiLayer OpenDebug(SurvivorPlay play)
    {
        SkipUpgrades(play);
        if (play.IsOpen("SurvivorResults"))
            play.Press(MenuKey.Confirm);
        if (!play.IsOpen("SurvivorDebugMenu"))
            play.Press(MenuKey.Debug);
        return play.Shown("SurvivorDebugMenu");
    }

    private static void SkipUpgrades(SurvivorPlay play)
    {
        for (int i = 0; i < 30 && play.IsOpen("SurvivorUpgradeMenu"); i++)
            play.Press(MenuKey.Tab, MenuKey.Right, MenuKey.Confirm);
    }

    private static SpeechUtterance Say(string text) =>
        new(1, true, text, text.Split(' ').Select((word, i) => new SpeechWord(word, 0.95f, i, i + 1)).ToArray(), 0.2f, 0.1f, 0);

    [Fact]
    public void SpellsWaitWhileAPanelIsOpen()
    {
        SurvivorPlay play = new(debug: false);
        play.StartRun();
        object panel = new();
        UiFocus.Capture(panel);
        play.Services.UFeel.Utterances.Enqueue(Say("fireball"));
        play.Tick(0.1f);
        UiFocus.Release(panel);
        play.Tick(0.1f);
        Assert.Equal(0f, play.Game.Spells.CooldownRemaining(SurvivorSpells.Fireball.Id));

        play.Services.UFeel.Utterances.Enqueue(Say("fireball"));
        play.Tick(0.1f);
        Assert.True(play.Game.Spells.CooldownRemaining(SurvivorSpells.Fireball.Id) > 0f);
    }

    [Fact]
    public void TheUpgradesFollowTheLanguage()
    {
        SurvivorPlay play = new(debug: false);
        play.Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French).Wait();
        LevelUp(play);
        string[] french = Texts();

        play.Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.English).Wait();
        play.Tick(0.1f);
        string[] english = Texts();

        Assert.Equal(french.Length, english.Length);
        Assert.NotEqual(french, english);
        play.Services.UFeel.SetSpeechLanguageAsync(SpeechLanguage.French).Wait();
        play.Tick(0.1f);
        Assert.Equal(french, Texts());

        string[] Texts() => play.Shown("SurvivorUpgradeMenu").VisibleTexts.ToArray();
    }
}
