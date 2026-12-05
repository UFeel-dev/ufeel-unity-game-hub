using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public sealed class FakeSurvivorUi : ISurvivorUi
{
    public IHubUi Hub { get; } = new FakeHubUi();

    public List<string> Opened { get; } = new();

    public ISurvivorHud Hud(SurvivorGameManager game, int maxHealth, IReadOnlyList<SurvivorSpellDefinition> spells, Func<SurvivorSpellDefinition, string> spellName, Func<SurvivorSpellDefinition, bool> isEvolution) => new FakeSurvivorHud();

    public ISurvivorOverlay PerfOverlay(SurvivorGameManager game) => new FakeSurvivorOverlay();

    public ISurvivorOverlay VoiceOverlay(SurvivorSpeechCommandAdapter voice) => new FakeSurvivorOverlay();

    public ISurvivorMenuScreen Menu(string heading, IReadOnlyList<MenuEntry> entries, int backSelection, string details = "", int selected = 0) => Open<ISurvivorMenuScreen>(heading);

    public ISurvivorTableScreen Table(string title, IReadOnlyList<TableColumn> columns, IReadOnlyList<TableRow> rows, int selected, string confirmLabel, Vector2 size) => Open<ISurvivorTableScreen>(title);

    public ISurvivorScreen Settings() => Open<ISurvivorScreen>(nameof(Settings));

    public ISurvivorScreen Stats(SurvivorStatsSnapshot snapshot) => Open<ISurvivorScreen>(nameof(Stats));

    public ISurvivorUpgradeScreen Upgrade(IReadOnlyList<SurvivorUpgradeCard> cards, int level, string choosePrompt, SurvivorStatsSnapshot snapshot, string? shufflePrompt) => Open<ISurvivorUpgradeScreen>(nameof(Upgrade));

    public ISurvivorScreen Results(SurvivorRunResult result) => Open<ISurvivorScreen>(nameof(Results));

    public ISurvivorBestiaryScreen Bestiary(IReadOnlyList<SurvivorBestiaryPage> pages, int page) => Open<ISurvivorBestiaryScreen>(nameof(Bestiary));

    public ISurvivorDebugScreen Debug(IReadOnlyList<SurvivorDebugCategory> categories, int tab, int row) => Open<ISurvivorDebugScreen>(nameof(Debug));

    public void ShowCursor(bool visible)
    {
    }

    private T Open<T>(string name)
        where T : class, ISurvivorScreen
    {
        Opened.Add(name);
        return (T)(object)new FakeSurvivorScreen();
    }
}

public sealed class FakeSurvivorScreen : ISurvivorMenuScreen, ISurvivorTableScreen, ISurvivorUpgradeScreen, ISurvivorBestiaryScreen, ISurvivorDebugScreen
{
    public int Selected => 0;

    public int Page => 0;

    public int Tab => 0;

    public int Row => 0;

    public Action? Pending => null;

    public int? Tick(float deltaTime) => null;

    public void Close()
    {
    }

    public void SetInfo(string text)
    {
    }

    public void SetRows(IReadOnlyList<TableRow> rows)
    {
    }

    public int? HandleVoice(IReadOnlyList<string> commandIds, string chooseId) => null;
}

public sealed class FakeSurvivorOverlay : ISurvivorOverlay
{
    public bool Visible { get; set; }

    public void Tick(float unscaledDelta)
    {
    }
}

public sealed class FakeSurvivorHud : ISurvivorHud
{
    public void SetBoss(string? name, float healthRatio)
    {
    }

    public void SetVisible(bool visible)
    {
    }

    public void RefreshLanguage()
    {
    }

    public void Tick(float deltaTime)
    {
    }

    public void SetCombo(int count)
    {
    }

    public void ShowBanner(string text, Rgba color)
    {
    }

    public void SetTarget(SurvivorEnemyBase? target)
    {
    }

    public void SetGaze((float X, float Y)? gazePoint, bool steering, float deltaTime)
    {
    }

    public void SetControlMode(bool mouseControl)
    {
    }

    public void SetVoiceInput(bool enabled)
    {
    }

    public void SetStats(float survivalTime, int score, int health, int maxHealth)
    {
    }

    public void SetProgression(int level, int experience, int experienceToNextLevel)
    {
    }

    public void SetWave(float survivalTime, SurvivorWaveEvent waveEvent)
    {
    }

    public void SetSpellCooldown(string spellId, float remaining, float duration)
    {
    }

    public void FlashSpell(string spellId)
    {
    }

    public void SetSpellLevel(string spellId, int level)
    {
    }
}
