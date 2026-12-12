using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorMenuScreen : ISurvivorMenuScreen
    {
        private const int ConfirmAction = 1;
        private const int BackAction = 2;
        private const float Padding = 36f;
        private const float TextInset = 22f;
        private const float TitleHeight = 56f;
        private const float DetailsGap = 10f;
        private const float ListGap = 18f;
        private const float RowHeight = 56f;
        private const float MinimumRowHeight = 30f;

        private readonly IUiLayer layer;
        private readonly IUiMenuList list;
        private readonly IKeyBar keyBar;
        private readonly int backSelection;

        public SurvivorMenuScreen(ISurvivorUiBackend layers, string heading, IReadOnlyList<MenuEntry> entries, int backSelection, string details = "", int selected = 0)
        {
            if (entries.Count == 0 || (uint)backSelection >= (uint)entries.Count)
                throw new ArgumentOutOfRangeException(nameof(backSelection));

            this.backSelection = backSelection;
            layer = layers.Layer("SurvivorMenu", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            float width = MathF.Min(720f, viewport.X * 0.9f);
            float innerWidth = width - (2f * Padding);
            layer.Scrim(0.45f).Show(true);
            ISurvivorDrawing chrome = layers.Drawing(layer, new UiRect(Vector2.Zero, viewport));
            IUiText title = layer.Text(default, UiType.Title, true, TextAlign.Left, UiSkin.Current.Ink);
            title.Text = heading;

            IUiText? detailsText = null;
            float detailsHeight = 0f;
            if (details.Length > 0)
            {
                detailsText = layer.Text(default, UiType.Small, false, TextAlign.TopLeft, UiPalette.TextDim);
                detailsText.Wrap = true;
                detailsText.Text = details;
                detailsHeight = detailsText.Measure(details, innerWidth - TextInset).Y + DetailsGap;
            }

            float fixedHeight = (2f * Padding) + TitleHeight + detailsHeight + ListGap;
            float rowHeight = Math.Clamp(((viewport.Y * 0.9f) - fixedHeight) / entries.Count, MinimumRowHeight, RowHeight);
            UiRect frame = UiRect.Centered(viewport, new Vector2(width, fixedHeight + (entries.Count * rowHeight)));
            SurvivorMeshCanvas canvas = chrome.Canvas;
            canvas.Begin();
            SurvivorSigil.Panel(canvas, frame, UiSkin.Current);
            SurvivorSigil.Divider(canvas, new Vector2(frame.X + Padding, frame.Y + Padding + TitleHeight + 2f), width - (2f * Padding), UiSkin.Current.Accent);
            canvas.End();

            float x = frame.X + Padding;
            float y = frame.Y + Padding;
            title.Rect = new UiRect(x + TextInset, y, innerWidth - TextInset, TitleHeight);
            y += TitleHeight;
            if (detailsText != null)
            {
                detailsText.Rect = new UiRect(x + TextInset, y, innerWidth - TextInset, detailsHeight);
                y += detailsHeight;
            }

            y += ListGap;
            list = layer.MenuList(new UiRect(x, y, innerWidth, entries.Count * rowHeight), entries.Count, rowHeight, UiType.Heading);
            list.AllowBack = false;
            list.SetItems(entries, Math.Clamp(selected, 0, entries.Count - 1));

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint(SurvivorLocalization.Text("Select", "Sélectionner"), 0, KeyHint.Up, KeyHint.Down),
                new KeyHint(SurvivorLocalization.Text("Choose", "Choisir"), ConfirmAction, HintKey.Confirm),
                new KeyHint(SurvivorLocalization.Text("Back", "Retour"), BackAction, HintKey.Back),
            });
        }

        public int Selected => list.Selected;

        public int? Tick(float deltaTime)
        {
            layer.Mouse.Tick();
            list.Tick(deltaTime);
            if (!UiFocus.IsFree)
                return null;

            int clicked = keyBar.Clicked(layer.Mouse);
            if (clicked == ConfirmAction)
                return list.Selected;

            if (clicked == BackAction)
                return backSelection;

            if (list.HandleInput(deltaTime, layer.Mouse) == MenuAction.Confirmed)
                return list.Selected;

            return MenuKeys.Back() ? backSelection : null;
        }

        public void Close() => layer.Close();
    }
}
