using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public interface ISurvivorUi
    {
        IHubUi Hub { get; }

        ISurvivorHud Hud(SurvivorGameManager game, int maxHealth, IReadOnlyList<SurvivorSpellDefinition> spells, Func<SurvivorSpellDefinition, string> spellName, Func<SurvivorSpellDefinition, bool> isEvolution);

        ISurvivorOverlay PerfOverlay(SurvivorGameManager game);

        ISurvivorOverlay VoiceOverlay(SurvivorSpeechCommandAdapter voice);

        ISurvivorMenuScreen Menu(string heading, IReadOnlyList<MenuEntry> entries, int backSelection, string details = "", int selected = 0);

        ISurvivorMenuScreen MainMenu(string heading, string subtitle, IReadOnlyList<MenuEntry> entries, IReadOnlyList<int> groups, int backSelection, int selected, int coinEntry);

        ISurvivorMenuScreen Dial(string heading, string subtitle, IReadOnlyList<MenuEntry> entries, int backSelection, int selected, int coinEntry);

        ISurvivorTableScreen Table(string title, IReadOnlyList<TableColumn> columns, IReadOnlyList<TableRow> rows, int selected, string confirmLabel, Vector2 size);

        ISurvivorScreen Settings();

        ISurvivorScreen Stats(SurvivorStatsSnapshot snapshot);

        ISurvivorUpgradeScreen Upgrade(IReadOnlyList<SurvivorUpgradeCard> cards, int level, string choosePrompt, SurvivorStatsSnapshot snapshot, string? shufflePrompt);

        ISurvivorScreen Results(SurvivorRunResult result);

        ISurvivorBestiaryScreen Bestiary(IReadOnlyList<SurvivorBestiaryPage> pages, int page);

        ISurvivorSpellbookScreen Spellbook(IReadOnlyList<SurvivorSpellbookPage> pages, int page);

        ISurvivorDebugScreen Debug(IReadOnlyList<SurvivorDebugCategory> categories, int tab, int row);

        void ShowCursor(bool visible);
    }
}
