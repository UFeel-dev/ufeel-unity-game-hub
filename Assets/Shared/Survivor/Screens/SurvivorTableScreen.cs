using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorTableScreen : ISurvivorTableScreen
    {
        private const int ConfirmAction = 1;
        private const int BackAction = 2;
        private const float Padding = 40f;
        private const float TitleHeight = 60f;
        private const float TableGap = 16f;
        private const float RowHeight = 58f;

        private readonly IUiLayer layer;
        private readonly IUiTable table;
        private readonly IUiText info;
        private readonly IKeyBar keyBar;

        public SurvivorTableScreen(ISurvivorUiBackend layers, string heading, IReadOnlyList<TableColumn> columns, IReadOnlyList<TableRow> rows, int selected, string confirmLabel, Vector2 maximumSize)
        {
            layer = layers.Layer("SurvivorTableScreen", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            float width = MathF.Min(maximumSize.X, viewport.X * 0.94f);
            const float chrome = (2f * Padding) + TitleHeight + TableGap;
            float tableHeight = MathF.Min(UiType.TableHeight(rows.Count, RowHeight), MathF.Min(maximumSize.Y, viewport.Y * 0.88f) - chrome);
            UiRect frame = UiRect.Centered(viewport, new Vector2(width, chrome + tableHeight));
            float x = frame.X + Padding;
            float y = frame.Y + Padding;
            layer.Scrim(0.45f).Show(true);
            SurvivorSigil.Frame(layers, layer, frame, y + TitleHeight + 6f);
            float innerWidth = width - (2f * Padding);

            IUiText title = layer.Text(new UiRect(x + 12f, y, innerWidth * 0.6f, TitleHeight), UiType.Title, true, TextAlign.Left, UiSkin.Current.Ink);
            title.Text = heading;
            info = layer.Text(new UiRect(x + (innerWidth * 0.4f), y, innerWidth * 0.6f, TitleHeight), UiType.Heading, false, TextAlign.Right, SurvivorSigil.Gold);

            y += TitleHeight + TableGap;
            table = layer.Table(new UiRect(x, y, innerWidth, tableHeight), columns, RowHeight);
            table.SetRows(rows, selected);

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint(SurvivorLocalization.Text("Select", "Sélectionner"), 0, KeyHint.Up, KeyHint.Down),
                new KeyHint(confirmLabel, ConfirmAction, HintKey.Confirm),
                new KeyHint(SurvivorLocalization.Text("Back", "Retour"), BackAction, HintKey.Back),
            });
        }

        public int Selected => table.Selected;

        public void SetInfo(string text) => info.Text = text;

        public void SetRows(IReadOnlyList<TableRow> rows) => table.SetRows(rows, table.Selected);

        public int? Tick(float deltaTime)
        {
            layer.Mouse.Tick();
            table.Tick(deltaTime);
            if (!UiFocus.IsFree)
                return null;

            int clicked = keyBar.Clicked(layer.Mouse);
            if (clicked == ConfirmAction)
                return table.Selected;

            if (clicked == BackAction)
                return ISurvivorTableScreen.Back;

            TableEvent result = table.HandleInput(deltaTime, layer.Mouse);
            return result.Action switch
            {
                TableAction.Confirmed => result.Row,
                TableAction.Back => ISurvivorTableScreen.Back,
                _ => null,
            };
        }

        public void Close() => layer.Close();
    }
}
