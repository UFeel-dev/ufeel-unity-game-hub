using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorUi : ISurvivorUi
    {
        private readonly ISurvivorUiBackend backend;
        private readonly SurvivorSounds sounds;

        public SurvivorUi(ISurvivorUiBackend backend, SurvivorSounds sounds)
        {
            this.backend = backend;
            this.sounds = sounds;
            Hub = backend.Layer("SurvivorHubUi", UiLayerOrder.Screen).Hub;
        }

        public IHubUi Hub { get; }

        public ISurvivorHud Hud(SurvivorGameManager game, int maxHealth, IReadOnlyList<SurvivorSpellDefinition> spells, Func<SurvivorSpellDefinition, string> spellName, Func<SurvivorSpellDefinition, bool> isEvolution)
        {
            return new SurvivorHud(backend, game, maxHealth, spells, spellName, isEvolution);
        }

        public ISurvivorOverlay PerfOverlay(SurvivorGameManager game) => new SurvivorPerfOverlay(backend, game, backend.EngineLines);

        public ISurvivorOverlay VoiceOverlay(SurvivorSpeechCommandAdapter voice) => new SurvivorVoiceOverlay(backend, voice);

        public ISurvivorMenuScreen Menu(string heading, IReadOnlyList<MenuEntry> entries, int backSelection, string details = "", int selected = 0)
        {
            return new SurvivorMenuScreen(backend, heading, entries, backSelection, details, selected);
        }

        public ISurvivorMenuScreen MainMenu(string heading, string subtitle, IReadOnlyList<MenuEntry> entries, IReadOnlyList<int> groups, int backSelection, int selected, int coinEntry)
        {
            return new SurvivorMainMenuScreen(backend, heading, subtitle, entries, groups, backSelection, selected, coinEntry);
        }

        public ISurvivorMenuScreen Dial(string heading, string subtitle, IReadOnlyList<MenuEntry> entries, int backSelection, int selected, int coinEntry)
        {
            return new SurvivorDialScreen(backend, heading, subtitle, entries, backSelection, selected, coinEntry);
        }

        public ISurvivorTableScreen Table(string title, IReadOnlyList<TableColumn> columns, IReadOnlyList<TableRow> rows, int selected, string confirmLabel, Vector2 size)
        {
            return new SurvivorTableScreen(backend, title, columns, rows, selected, confirmLabel, size);
        }

        public ISurvivorScreen Settings() => new SurvivorSettingsScreen(backend);

        public ISurvivorScreen Stats(SurvivorStatsSnapshot snapshot) => new SurvivorStatsScreen(backend, snapshot);

        public ISurvivorUpgradeScreen Upgrade(IReadOnlyList<SurvivorUpgradeCard> cards, int level, string choosePrompt, SurvivorStatsSnapshot snapshot, string? shufflePrompt)
        {
            return new SurvivorUpgradeScreen(backend, sounds, cards, level, choosePrompt, snapshot, shufflePrompt);
        }

        public ISurvivorScreen Results(SurvivorRunResult result) => new SurvivorResultsScreen(backend, result);

        public ISurvivorBestiaryScreen Bestiary(IReadOnlyList<SurvivorBestiaryPage> pages, int page) => new SurvivorBestiaryScreen(backend, pages, page);

        public ISurvivorSpellbookScreen Spellbook(IReadOnlyList<SurvivorSpellbookPage> pages, int page) => new SurvivorSpellbookScreen(backend, pages, page);

        public ISurvivorDebugScreen Debug(IReadOnlyList<SurvivorDebugCategory> categories, int tab, int row) => new SurvivorDebugScreen(backend, sounds, categories, tab, row);

        public void ShowCursor(bool visible) => backend.ShowCursor(visible);
    }
}
