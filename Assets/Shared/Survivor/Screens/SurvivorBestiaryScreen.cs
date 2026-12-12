using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorBestiaryScreen : ISurvivorBestiaryScreen
    {
        private const int BackAction = 1;
        private const float Padding = 40f;
        private const float TitleHeight = 60f;
        private const float TabHeight = 48f;
        private const float TabGap = 10f;
        private const float SectionGap = 24f;
        private const float ListWidth = 400f;
        private const float RowHeight = 52f;
        private const float PreviewSize = 300f;
        private const float LockSize = 72f;

        private readonly IUiLayer layer;
        private readonly IReadOnlyList<SurvivorBestiaryPage> pages;
        private readonly IUiButton[] tabs;
        private readonly IUiTable list;
        private readonly ISurvivorDrawing preview;
        private readonly IUiIcon previewLock;
        private readonly IUiText nameLabel;
        private readonly IUiText abilityLabel;
        private readonly IUiText counterCaption;
        private readonly IUiText counterLabel;
        private readonly IUiNode panel;
        private readonly UiRect tilesArea;
        private readonly IKeyBar keyBar;
        private SurvivorFigures? figures;
        private int shown = -1;

        public SurvivorBestiaryScreen(ISurvivorUiBackend backend, IReadOnlyList<SurvivorBestiaryPage> pages, int page = 0)
        {
            this.pages = pages;
            layer = backend.Layer("SurvivorBestiary", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            UiRect frame = UiRect.Centered(viewport, new Vector2(MathF.Min(1640f, viewport.X * 0.94f), MathF.Min(650f, viewport.Y * 0.88f)));
            UiSkin skin = UiSkin.Current;
            layer.Scrim(0.45f).Show(true);
            ISurvivorDrawing chrome = backend.Drawing(layer, new UiRect(Vector2.Zero, viewport));
            panel = layer.Group(frame);
            float width = frame.Width - (2f * Padding);

            IUiText title = layer.Text(new UiRect(Padding + 12f, Padding, width * 0.6f, TitleHeight), UiType.Title, true, TextAlign.Left, skin.Ink, panel);
            title.Text = SurvivorLocalization.Text("Bestiary", "Bestiaire");

            int known = pages.Sum(entry => entry.Entries.Count(enemy => enemy.Known));
            int total = pages.Sum(entry => entry.Entries.Count);
            IUiText info = layer.Text(new UiRect(Padding + (width * 0.4f), Padding, (width * 0.6f) - 12f, TitleHeight), UiType.Heading, false, TextAlign.Right, UiPalette.TextDim, panel);
            info.Text = $"{Number(known)}/{Number(total)}";

            float y = Padding + TitleHeight + 20f;
            tabs = new IUiButton[pages.Count];
            float tabX = Padding;
            for (int i = 0; i < pages.Count; i++)
            {
                int pageKnown = pages[i].Entries.Count(enemy => enemy.Known);
                tabs[i] = layer.Button(pageKnown < pages[i].Entries.Count ? $"{pages[i].Title}  {Number(pageKnown)}/{Number(pages[i].Entries.Count)}" : pages[i].Title, UiType.Body, panel);
                tabs[i].Tab = true;
                float tabWidth = tabs[i].PreferredWidth(18f);
                tabs[i].Rect = new UiRect(tabX, y, tabWidth, TabHeight);
                tabX += tabWidth + TabGap;
            }

            y += TabHeight + SectionGap;
            float bodyHeight = frame.Height - y - Padding;
            list = layer.Table(new UiRect(Padding, y, ListWidth, bodyHeight), new TableColumn[] { new(string.Empty) }, RowHeight, showHeader: false, parent: panel);

            const float detailX = Padding + ListWidth + 40f;
            float detailWidth = frame.Width - detailX - Padding;
            SurvivorMeshCanvas chromeCanvas = chrome.Canvas;
            chromeCanvas.Begin();
            SurvivorSigil.Panel(chromeCanvas, frame, skin);
            SurvivorSigil.Divider(chromeCanvas, new Vector2(frame.X + Padding, frame.Y + Padding + TitleHeight + 4f), width, skin.Accent);
            SurvivorSigil.Chamfer(chromeCanvas, new UiRect(frame.X + detailX, frame.Y + y, PreviewSize, PreviewSize), 14f, new Rgba(UiPalette.Backdrop, 0.6f), new Rgba(skin.Accent, 0.25f), 1.5f);
            chromeCanvas.End();
            IUiNode previewBox = layer.Group(new UiRect(detailX, y, PreviewSize, PreviewSize), false, panel);
            IUiNode clip = layer.Group(new UiRect(0f, 0f, PreviewSize, PreviewSize), true, previewBox);
            preview = backend.Drawing(layer, new UiRect(0f, 0f, PreviewSize, PreviewSize), clip);
            previewLock = layer.Icon(new UiRect((PreviewSize - LockSize) / 2f, (PreviewSize - LockSize) / 2f, LockSize, LockSize), UiIcon.Lock, UiPalette.TextFaint, previewBox);

            const float textX = detailX + PreviewSize + 32f;
            float textWidth = MathF.Max(1f, detailWidth - PreviewSize - 32f);
            nameLabel = layer.Text(new UiRect(textX, y, textWidth, TitleHeight), UiType.Title, true, TextAlign.Left, UiPalette.Text, panel);
            abilityLabel = layer.Text(new UiRect(textX, y + TitleHeight + 8f, textWidth, 120f), UiType.Body, false, TextAlign.TopLeft, UiPalette.Text, panel);
            abilityLabel.Wrap = true;
            counterCaption = layer.Text(new UiRect(textX, y + TitleHeight + 140f, textWidth, 24f), UiType.Small, false, TextAlign.Left, UiPalette.TextDim, panel);
            counterCaption.Text = SurvivorLocalization.Text("Counter", "Parade");
            counterLabel = layer.Text(new UiRect(textX, y + TitleHeight + 166f, textWidth, 70f), UiType.Body, false, TextAlign.TopLeft, UiPalette.Text, panel);
            counterLabel.Wrap = true;
            tilesArea = new UiRect(detailX, y + PreviewSize + SectionGap, detailWidth, SurvivorTiles.Height);

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint(SurvivorLocalization.Text("Select", "Sélectionner"), 0, KeyHint.Up, KeyHint.Down),
                new KeyHint(SurvivorLocalization.Text("Page", "Page"), 0, KeyHint.Left, KeyHint.Right),
                new KeyHint(SurvivorLocalization.Text("Back", "Retour"), BackAction, HintKey.Back),
            });
            ShowPage(Math.Clamp(page, 0, pages.Count - 1));
            backend.ShowCursor(true);
        }

        public int Page { get; private set; }

        public int? Tick(float deltaTime)
        {
            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            list.Tick(deltaTime);
            foreach (IUiButton tab in tabs)
                tab.Tick(deltaTime, mouse);

            if (!UiFocus.IsFree)
                return null;

            if (keyBar.Clicked(mouse) == BackAction)
                return 0;

            for (int i = 0; i < tabs.Length; i++)
            {
                if (tabs[i].Clicked(mouse) && i != Page)
                {
                    HubServices.Sounds.Play(SoundCue.MenuMove);
                    ShowPage(i);
                }
            }

            TableEvent result = list.HandleInput(deltaTime, mouse);
            switch (result.Action)
            {
                case TableAction.Back:
                    return 0;
                case TableAction.Decrease:
                case TableAction.Increase:
                    HubServices.Sounds.Play(SoundCue.MenuMove);
                    ShowPage((Page + (result.Action == TableAction.Increase ? 1 : pages.Count - 1)) % pages.Count);
                    break;
            }

            if (list.Selected != shown)
                ShowEntry(list.Selected);

            return null;
        }

        public void Close() => layer.Close();

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        private void ShowPage(int index)
        {
            Page = index;
            for (int i = 0; i < tabs.Length; i++)
                tabs[i].Active = i == Page;

            List<TableRow> rows = new();
            foreach (SurvivorBestiaryEntry entry in pages[Page].Entries)
            {
                TableCell cell = TableCell.Iconed(UiIcon.Lock, "???", UiPalette.TextFaint);
                if (entry.Known)
                    cell = entry.Ring is Rgba ring ? TableCell.Iconed(UiIcon.Ring, entry.Name, ring, true) : TableCell.Plain(entry.Name, bold: true);
                rows.Add(new TableRow(new[] { cell }, entry.Known));
            }

            list.SetRows(rows, 0);
            shown = -1;
            ShowEntry(0);
        }

        private void ShowEntry(int index)
        {
            shown = index;
            figures?.Remove();
            figures = null;
            SurvivorBestiaryEntry? entry = index >= 0 && index < pages[Page].Entries.Count ? pages[Page].Entries[index] : null;
            bool known = entry?.Known == true;
            previewLock.Visible = !known;
            nameLabel.Text = known ? entry!.Name : "???";
            abilityLabel.Text = known ? entry!.Ability : string.Empty;
            counterLabel.Text = known ? entry!.Counter : string.Empty;
            counterCaption.Visible = known && entry!.Counter.Length > 0;

            SurvivorMeshCanvas canvas = preview.Canvas;
            canvas.View = new SurvivorRect(Vector2.Zero, new Vector2(PreviewSize, PreviewSize));
            canvas.Begin();
            if (known)
            {
                List<(string, string)> items = new();
                foreach ((string caption, string value, _) in entry!.Tiles)
                    items.Add((value, caption));

                figures = new SurvivorFigures(layer, items, 26f, UiPalette.Text, UiPalette.TextDim, panel);
                figures.Place(tilesArea.X, tilesArea.Y + 8f);
                canvas.PushTransform(new Vector2(PreviewSize, PreviewSize) / 2f, 0f, Vector2.One);
                if (entry.Create != null)
                    SurvivorStill.Draw(entry.Create(), canvas, entry.PreviewScale);

                if (entry.Ring is Rgba ring)
                    canvas.Circle(Vector2.Zero, 30f * entry.PreviewScale, ring, false, 3f, true);

                canvas.PopTransform();
            }

            canvas.End();
        }
    }
}
