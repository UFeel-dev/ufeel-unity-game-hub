using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public sealed class FakeSurvivorUi : ISurvivorUi
{
    public IHubUi Hub { get; } = new FakeHubUi();

    public List<string> Opened { get; } = new();

    public FakeSurvivorScreen? Current { get; private set; }

    public string CurrentName => Opened.Count > 0 ? Opened[^1] : string.Empty;

    public IReadOnlyList<SurvivorDebugCategory> DebugCategories { get; private set; } = Array.Empty<SurvivorDebugCategory>();

    public IReadOnlyList<SurvivorUpgradeCard> UpgradeCards { get; private set; } = Array.Empty<SurvivorUpgradeCard>();

    public IReadOnlyList<SurvivorSpellbookPage> SpellbookPages { get; private set; } = Array.Empty<SurvivorSpellbookPage>();

    public ISurvivorHud Hud(SurvivorGameManager game, int maxHealth, IReadOnlyList<SurvivorSpellDefinition> spells, Func<SurvivorSpellDefinition, string> spellName, Func<SurvivorSpellDefinition, bool> isEvolution) => new FakeSurvivorHud();

    public ISurvivorOverlay PerfOverlay(SurvivorGameManager game) => new FakeSurvivorOverlay();

    public ISurvivorOverlay VoiceOverlay(SurvivorSpeechCommandAdapter voice) => new FakeSurvivorOverlay();

    public ISurvivorMenuScreen Menu(string heading, IReadOnlyList<MenuEntry> entries, int backSelection, int selected = 0) => Open<ISurvivorMenuScreen>(heading);

    public ISurvivorMenuScreen MainMenu(string heading, string subtitle, IReadOnlyList<MenuEntry> entries, IReadOnlyList<int> groups, int backSelection, int selected, int coinEntry) => Open<ISurvivorMenuScreen>(heading);

    public ISurvivorMenuScreen Dial(string heading, string subtitle, IReadOnlyList<MenuEntry> entries, int backSelection, int selected, int coinEntry) => Open<ISurvivorMenuScreen>(heading);

    public ISurvivorTableScreen Table(string title, IReadOnlyList<TableColumn> columns, IReadOnlyList<TableRow> rows, int selected, string confirmLabel, Vector2 size) => Open<ISurvivorTableScreen>(title);

    public ISurvivorScreen Settings() => Open<ISurvivorScreen>(nameof(Settings));

    public ISurvivorScreen Stats(SurvivorStatsSnapshot snapshot) => Open<ISurvivorScreen>(nameof(Stats));

    public ISurvivorUpgradeScreen Upgrade(IReadOnlyList<SurvivorUpgradeCard> cards, int level, string choosePrompt, SurvivorStatsSnapshot snapshot, string? shufflePrompt)
    {
        UpgradeCards = cards;
        return Open<ISurvivorUpgradeScreen>(nameof(Upgrade));
    }

    public ISurvivorScreen Results(SurvivorRunResult result) => Open<ISurvivorScreen>(nameof(Results));

    public ISurvivorBestiaryScreen Bestiary(IReadOnlyList<SurvivorBestiaryPage> pages, int page) => Open<ISurvivorBestiaryScreen>(nameof(Bestiary));

    public ISurvivorSpellbookScreen Spellbook(IReadOnlyList<SurvivorSpellbookPage> pages, int page)
    {
        SpellbookPages = pages;
        return Open<ISurvivorSpellbookScreen>(nameof(Spellbook));
    }

    public ISurvivorDebugScreen Debug(IReadOnlyList<SurvivorDebugCategory> categories, int tab, int row)
    {
        DebugCategories = categories;
        return Open<ISurvivorDebugScreen>(nameof(Debug));
    }

    public void ShowCursor(bool visible)
    {
    }

    private T Open<T>(string name)
        where T : class, ISurvivorScreen
    {
        Opened.Add(name);
        Current = typeof(T) == typeof(ISurvivorMenuScreen) ? new FakeSurvivorMenuScreen()
            : typeof(T) == typeof(ISurvivorTableScreen) ? new FakeSurvivorTableScreen()
            : typeof(T) == typeof(ISurvivorUpgradeScreen) ? new FakeSurvivorUpgradeScreen()
            : typeof(T) == typeof(ISurvivorBestiaryScreen) ? new FakeSurvivorBestiaryScreen()
            : typeof(T) == typeof(ISurvivorSpellbookScreen) ? new FakeSurvivorSpellbookScreen()
            : typeof(T) == typeof(ISurvivorDebugScreen) ? new FakeSurvivorDebugScreen()
            : new FakeSurvivorScreen();
        return (T)(object)Current;
    }
}

public class FakeSurvivorScreen : ISurvivorScreen
{
    public Action? Pending { get; set; }

    public int? Answer { get; set; }

    public bool Closed { get; private set; }

    public int? Tick(float deltaTime)
    {
        int? answer = Answer;
        Answer = null;
        return answer;
    }

    public void Close() => Closed = true;
}

public sealed class FakeSurvivorMenuScreen : FakeSurvivorScreen, ISurvivorMenuScreen
{
    public int Selected => 0;
}

public sealed class FakeSurvivorTableScreen : FakeSurvivorScreen, ISurvivorTableScreen
{
    public int Selected => 0;

    public void SetInfo(string text)
    {
    }

    public void SetRows(IReadOnlyList<TableRow> rows)
    {
    }
}

public sealed class FakeSurvivorUpgradeScreen : FakeSurvivorScreen, ISurvivorUpgradeScreen
{
    public int? HandleVoice(IReadOnlyList<string> commandIds, string chooseId) => null;
}

public sealed class FakeSurvivorBestiaryScreen : FakeSurvivorScreen, ISurvivorBestiaryScreen
{
    public int Page => 0;
}

public sealed class FakeSurvivorSpellbookScreen : FakeSurvivorScreen, ISurvivorSpellbookScreen
{
    public int Page => 0;
}

public sealed class FakeSurvivorDebugScreen : FakeSurvivorScreen, ISurvivorDebugScreen
{
    public int Tab => 0;

    public int Row => 0;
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

    public void SetGazeGrid(bool visible, int column, int row)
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
