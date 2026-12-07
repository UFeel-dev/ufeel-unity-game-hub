using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorResultsScreen : ISurvivorScreen
    {
        private const int ConfirmAction = 1;
        private const float Padding = 40f;
        private const float TitleHeight = 64f;
        private const float SectionGap = 22f;
        private const float ColumnGap = 32f;
        private const float RowHeight = 44f;
        private const float ButtonHeight = 56f;
        private const float ButtonWidth = 240f;
        private const float ButtonGap = 16f;
        private const float EnemyShare = 0.32f;

        private readonly IUiLayer layer;
        private readonly IUiTable spellTable;
        private readonly IUiTable enemyTable;
        private readonly IUiButton[] buttons;
        private readonly IKeyBar keyBar;
        private int selected;

        public SurvivorResultsScreen(IUiLayers layers, SurvivorRunResult result)
        {
            layer = layers.Layer("SurvivorResults", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            UiRect frame = UiRect.Centered(viewport, new Vector2(MathF.Min(1600f, viewport.X * 0.94f), MathF.Min(900f, viewport.Y * 0.88f)));
            IUiBox panel = layer.Rounded(frame, new Rgba(UiPalette.Backdrop, 0.95f), 20f);
            float width = frame.Width - (2f * Padding);

            (string heading, Rgba tint) = result.Outcome switch
            {
                SurvivorRunOutcome.Victory => (SurvivorLocalization.Text("Victory", "Victoire"), UiPalette.Accent),
                SurvivorRunOutcome.Defeat => (SurvivorLocalization.Text("Defeat", "Défaite"), UiPalette.Danger),
                _ => (SurvivorLocalization.Text("Run over", "Fin de partie"), UiPalette.Warning),
            };
            IUiText title = layer.Text(new UiRect(Padding + 12f, Padding, width * 0.6f, TitleHeight), UiType.Title, true, TextAlign.Left, tint, panel);
            title.Text = heading;

            IUiText stage = layer.Text(new UiRect(Padding + (width * 0.4f), Padding, (width * 0.6f) - 12f, TitleHeight), UiType.Heading, true, TextAlign.Right, result.IsNewBest ? UiPalette.Warning : UiPalette.TextDim, panel);
            stage.Text = result.IsNewBest ? $"{result.Stage} - {SurvivorLocalization.Text("new best", "nouveau record")}" : result.Stage;

            float y = Padding + TitleHeight + 16f;
            SurvivorTiles.Add(
                layer,
                new UiRect(Padding, y, width, SurvivorTiles.Height),
                new (string, string, Rgba)[]
                {
                    ("Score", Number(result.Score), UiPalette.Warning),
                    (SurvivorLocalization.Text("Time", "Temps"), SurvivorLocalization.Time(result.Seconds), UiPalette.Text),
                    (SurvivorLocalization.Text("Kills", "Éliminations"), Number(result.Kills), UiPalette.Text),
                    (SurvivorLocalization.Text("Level", "Niveau"), Number(result.Level), UiPalette.Accent),
                    ("Essence", $"+{Number(result.Essence)}", UiPalette.Warning),
                },
                panel);

            y += SurvivorTiles.Height + SectionGap;
            float tableHeight = MathF.Max(RowHeight, frame.Height - y - Padding - ButtonHeight - SectionGap);
            float enemyWidth = (width - ColumnGap) * EnemyShare;
            float spellWidth = width - ColumnGap - enemyWidth;
            spellTable = layer.Table(new UiRect(Padding, y, spellWidth, tableHeight), SurvivorStatsView.SpellColumns(), RowHeight, parent: panel);
            spellTable.Interactive = false;
            spellTable.SetRows(SurvivorStatsView.SpellRows(result.Spells), 0);

            TableColumn[] enemyColumns =
            {
                new(SurvivorLocalization.Text("Enemy", "Ennemi"), Weight: 1f),
                new(SurvivorLocalization.Text("Kills", "Élim."), 90f, Align: TextAlign.Right),
            };
            enemyTable = layer.Table(new UiRect(Padding + spellWidth + ColumnGap, y, enemyWidth, tableHeight), enemyColumns, RowHeight, parent: panel);
            enemyTable.Interactive = false;
            enemyTable.SetRows(EnemyRows(result.Enemies), 0);

            string[] labels = { SurvivorLocalization.Text("Retry", "Recommencer"), "Menu" };
            buttons = new IUiButton[labels.Length];
            float buttonsWidth = (labels.Length * ButtonWidth) + ((labels.Length - 1) * ButtonGap);
            float buttonX = frame.X + ((frame.Width - buttonsWidth) / 2f);
            float buttonY = frame.Y + frame.Height - Padding - ButtonHeight;
            for (int i = 0; i < labels.Length; i++)
            {
                buttons[i] = layer.Button(labels[i], UiType.Body);
                buttons[i].Rect = new UiRect(buttonX + (i * (ButtonWidth + ButtonGap)), buttonY, ButtonWidth, ButtonHeight);
            }

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint(SurvivorLocalization.Text("Select", "Sélectionner"), 0, KeyHint.Left, KeyHint.Right),
                new KeyHint(SurvivorLocalization.Text("Confirm", "Valider"), ConfirmAction, HintKey.Confirm),
            });
            Select(SurvivorResultsChoice.Retry);
        }

        public int? Tick(float deltaTime)
        {
            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            spellTable.HandleInput(deltaTime, mouse);
            enemyTable.HandleInput(deltaTime, mouse);
            spellTable.Tick(deltaTime);
            enemyTable.Tick(deltaTime);
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Tick(deltaTime, mouse);
                if (buttons[i].IsHovered(mouse) && mouse.Moved && selected != i)
                    Select(i);
            }

            if (!UiFocus.IsFree)
                return null;

            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].Clicked(mouse))
                    return Choose(i);
            }

            if (MenuKeys.Left(false))
                Select((selected + buttons.Length - 1) % buttons.Length);
            else if (MenuKeys.Right(false))
                Select((selected + 1) % buttons.Length);

            if (keyBar.Clicked(mouse) == ConfirmAction || MenuKeys.Confirm())
                return Choose(selected);

            return MenuKeys.Back() ? Choose(SurvivorResultsChoice.Menu) : null;
        }

        public void Close() => layer.Close();

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        private static List<TableRow> EnemyRows(IReadOnlyList<SurvivorEnemyTally> enemies)
        {
            List<TableRow> rows = new();
            foreach (SurvivorEnemyTally enemy in enemies)
            {
                bool boss = enemy.Tier == SurvivorEnemyTier.Boss;
                rows.Add(new TableRow(new[]
                {
                    TableCell.Plain(enemy.Name, boss ? UiPalette.Danger : UiPalette.Text, boss),
                    TableCell.Plain(Number(enemy.Kills), bold: true),
                }));
            }

            if (rows.Count == 0)
                rows.Add(new TableRow(new[] { TableCell.Plain("-", UiPalette.TextFaint), TableCell.Empty }));

            return rows;
        }

        private static int Choose(int index)
        {
            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            return index;
        }

        private void Select(int index)
        {
            if (index != selected)
                HubServices.Sounds.Play(SoundCue.MenuMove);

            selected = index;
            for (int i = 0; i < buttons.Length; i++)
                buttons[i].Active = i == selected;
        }
    }
}
