using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorStatsView
    {
        private const float SectionGap = 22f;
        private const float ColumnGap = 32f;
        private const float RowHeight = 44f;
        private const float StatsShare = 0.36f;

        private readonly IUiNode root;
        private readonly IUiTable statsTable;
        private readonly IUiTable spellTable;

        public SurvivorStatsView(IUiLayer layer, UiRect area, SurvivorStatsSnapshot snapshot, IUiNode? parent = null)
        {
            root = layer.Group(area, parent: parent);
            float width = area.Width;
            SurvivorTiles.Add(layer, new UiRect(0f, 0f, width, SurvivorTiles.Height), Tiles(snapshot), root);

            const float top = SurvivorTiles.Height + SectionGap;
            float height = MathF.Max(RowHeight, area.Height - top);
            float statsWidth = (width - ColumnGap) * StatsShare;
            statsTable = layer.Table(
                new UiRect(0f, top, statsWidth, height),
                new TableColumn[]
                {
                    new(SurvivorLocalization.Text("Stat", "Stat")),
                    new("Bonus", 100f, Align: TextAlign.Right),
                    new(SurvivorLocalization.Text("Cap", "Max"), 100f, Align: TextAlign.Right),
                },
                RowHeight,
                parent: root);
            statsTable.Interactive = false;
            statsTable.SetRows(StatRows(snapshot), 0);

            spellTable = layer.Table(new UiRect(statsWidth + ColumnGap, top, width - statsWidth - ColumnGap, height), SpellColumns(), RowHeight, parent: root);
            spellTable.Interactive = false;
            spellTable.SetRows(SpellRows(snapshot.Spells), 0);
        }

        public bool Visible
        {
            get => root.Visible;
            set => root.Visible = value;
        }

        public static TableColumn[] SpellColumns() => new TableColumn[]
        {
            new(SurvivorLocalization.Text("Spell", "Sort"), Weight: 1.4f),
            new(SurvivorLocalization.Text("Level", "Niveau"), 100f),
            new(SurvivorLocalization.Text("Damage", "Dégâts"), 100f, Align: TextAlign.Right),
            new(SurvivorLocalization.Text("Kills", "Élim."), 80f, Align: TextAlign.Right),
            new(SurvivorLocalization.Text("Casts", "Lancers"), 90f, Align: TextAlign.Right),
            new(SurvivorLocalization.Text("Share", "Part"), Weight: 1f),
        };

        public static List<TableRow> SpellRows(IReadOnlyList<SurvivorSpellLine> spells)
        {
            List<TableRow> rows = new();
            int total = 0;
            foreach (SurvivorSpellLine spell in spells)
                total += spell.Damage;

            foreach (SurvivorSpellLine spell in spells)
            {
                float share = total > 0 ? (float)spell.Damage / total : 0f;
                rows.Add(new TableRow(new[]
                {
                    TableCell.Iconed(spell.IsEvolution ? UiIcon.Ring : UiIcon.Circle, spell.Name, spell.Color, true),
                    spell.IsEvolution
                        ? TableCell.Plain(SurvivorLocalization.Text("Evolved", "Évolué"), SurvivorLocalization.RarityColor(SurvivorUpgradeRarity.Legendary))
                        : TableCell.Pips(spell.Level, SurvivorSpellController.MaximumSpellLevel, spell.Color),
                    TableCell.Plain(Number(spell.Damage), bold: true),
                    TableCell.Plain(Number(spell.Kills), UiPalette.TextDim),
                    TableCell.Plain(Number(spell.Casts), UiPalette.TextDim),
                    TableCell.Bar(share, Percent(share), spell.Color),
                }));
            }

            if (rows.Count == 0)
                rows.Add(new TableRow(new[] { TableCell.Plain(SurvivorLocalization.Text("No spell yet", "Aucun sort"), UiPalette.TextFaint) }));

            return rows;
        }

        public void Tick(float deltaTime, IUiPointer mouse)
        {
            statsTable.HandleInput(deltaTime, mouse);
            spellTable.HandleInput(deltaTime, mouse);
            statsTable.Tick(deltaTime);
            spellTable.Tick(deltaTime);
        }

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        private static string Percent(float share) => $"{((int)MathF.Round(share * 100f)).ToString(CultureInfo.InvariantCulture)}%";

        private static List<TableRow> StatRows(SurvivorStatsSnapshot snapshot)
        {
            List<TableRow> rows = new();
            foreach ((SurvivorStat stat, float bonus) in snapshot.Stats)
            {
                float cap = SurvivorRunStats.Cap(stat);
                bool finite = !float.IsInfinity(cap) && !float.IsNaN(cap);
                bool capped = finite && bonus >= cap - 0.0001f;
                Rgba tint = bonus <= 0f ? UiPalette.TextFaint : UiPalette.Text;
                rows.Add(new TableRow(new[]
                {
                    TableCell.Plain(SurvivorLocalization.StatName(stat), UiPalette.TextDim),
                    TableCell.Plain(SurvivorLocalization.StatValue(stat, bonus), capped ? UiPalette.Accent : tint, true),
                    TableCell.Plain(finite ? SurvivorLocalization.StatValue(stat, cap) : "-", UiPalette.TextFaint),
                }));
            }

            return rows;
        }

        private static (string Caption, string Value, Rgba Tint)[] Tiles(SurvivorStatsSnapshot snapshot)
        {
            return new[]
            {
                (SurvivorLocalization.Text("Health", "Vie"), $"{Number(snapshot.Health)}/{Number(snapshot.MaxHealth)}", UiPalette.Danger),
                (SurvivorLocalization.Text("Level", "Niveau"), Number(snapshot.Level), UiPalette.Accent),
                (SurvivorLocalization.Text("Kills", "Éliminations"), Number(snapshot.Kills), UiPalette.Text),
                (SurvivorLocalization.Text("Time", "Temps"), SurvivorLocalization.Time(snapshot.Seconds), UiPalette.Text),
                ("Score", Number(snapshot.Score), UiPalette.Warning),
            };
        }
    }
}
