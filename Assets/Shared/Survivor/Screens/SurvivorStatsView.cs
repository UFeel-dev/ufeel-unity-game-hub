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

        public SurvivorStatsView(ISurvivorUiBackend backend, IUiLayer layer, UiRect area, SurvivorStatsSnapshot snapshot, IUiNode? parent = null)
        {
            root = layer.Group(area, parent: parent);
            float width = area.Width;
            SurvivorTiles.Add(layer, new UiRect(12f, 0f, width, SurvivorTiles.Height), Tiles(snapshot), root);

            const float top = SurvivorTiles.Height + SectionGap;
            float height = MathF.Max(RowHeight, area.Height - top);
            float statsWidth = (width - ColumnGap) * StatsShare;
            statsTable = layer.Table(
                new UiRect(0f, top, statsWidth, height),
                new TableColumn[]
                {
                    new(string.Empty),
                    new("Bonus", 100f, Align: TextAlign.Right),
                    new(SurvivorLocalization.Text("Cap", "Max"), 100f, Align: TextAlign.Right),
                },
                RowHeight,
                parent: root);
            statsTable.Interactive = false;
            statsTable.SetRows(StatRows(snapshot), 0);

            _ = new SurvivorSpellList(backend, layer, new UiRect(statsWidth + ColumnGap, top + 8f, width - statsWidth - ColumnGap - 12f, height - 8f), snapshot.Spells, parent: root);
        }

        public bool Visible
        {
            get => root.Visible;
            set => root.Visible = value;
        }

        public void Tick(float deltaTime, IUiPointer mouse)
        {
            statsTable.HandleInput(deltaTime, mouse);
            statsTable.Tick(deltaTime);
        }

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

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
                (SurvivorLocalization.Text("health", "vie"), $"{Number(snapshot.Health)}/{Number(snapshot.MaxHealth)}", UiPalette.Text),
                (string.Empty, SurvivorLocalization.Text($"Level {Number(snapshot.Level)}", $"Niveau {Number(snapshot.Level)}"), UiPalette.Text),
                (SurvivorLocalization.Text("kills", "éliminations"), Number(snapshot.Kills), UiPalette.Text),
                (string.Empty, SurvivorLocalization.Time(snapshot.Seconds), UiPalette.Text),
                ("score", Number(snapshot.Score), UiPalette.Text),
            };
        }
    }
}
