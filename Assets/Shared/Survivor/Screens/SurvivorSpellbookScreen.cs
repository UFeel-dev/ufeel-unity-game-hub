using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellbookScreen : ISurvivorSpellbookScreen
    {
        private const int BackAction = 1;
        private const float Padding = 40f;
        private const float TitleHeight = 60f;
        private const float TabHeight = 48f;
        private const float TabGap = 10f;
        private const float SectionGap = 24f;
        private const float ListWidth = 360f;
        private const float RowHeight = 52f;
        private const float PreviewWidth = 560f;
        private const float PreviewHeight = 340f;
        private const float LockSize = 72f;

        private readonly IUiLayer layer;
        private readonly IReadOnlyList<SurvivorSpellbookPage> pages;
        private readonly IUiButton[] tabs;
        private readonly IUiTable list;
        private readonly ISurvivorDrawing drawing;
        private readonly IUiIcon previewLock;
        private readonly IUiText nameLabel;
        private readonly IUiText phraseLabel;
        private readonly IUiText descriptionLabel;
        private readonly IUiText effectsCaption;
        private readonly IUiText effectsLabel;
        private readonly IUiText pairCaption;
        private readonly IUiText pairLabel;
        private readonly IUiNode panel;
        private readonly UiRect tilesArea;
        private readonly IKeyBar keyBar;
        private List<IUiNode> tiles = new();
        private SurvivorSpellPreview? preview;
        private int shown = -1;

        public SurvivorSpellbookScreen(ISurvivorUiBackend backend, IReadOnlyList<SurvivorSpellbookPage> pages, int page = 0)
        {
            this.pages = pages;
            layer = backend.Layer("SurvivorSpellbook", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            UiRect frame = UiRect.Centered(viewport, new Vector2(MathF.Min(1640f, viewport.X * 0.94f), MathF.Min(660f, viewport.Y * 0.9f)));
            panel = layer.Rounded(frame, new Rgba(UiPalette.Backdrop, 0.96f), 20f);
            float width = frame.Width - (2f * Padding);

            IUiText title = layer.Text(new UiRect(Padding + 12f, Padding, width * 0.6f, TitleHeight), UiType.Title, true, TextAlign.Left, UiPalette.Text, panel);
            title.Text = SurvivorLocalization.Text("Spellbook", "Grimoire");

            int known = pages.Sum(entry => entry.Entries.Count(spell => spell.Known));
            int total = pages.Sum(entry => entry.Entries.Count);
            IUiText info = layer.Text(new UiRect(Padding + (width * 0.4f), Padding, (width * 0.6f) - 12f, TitleHeight), UiType.Heading, true, TextAlign.Right, UiPalette.Warning, panel);
            info.Text = $"{Number(known)}/{Number(total)}";

            float y = Padding + TitleHeight + 12f;
            tabs = new IUiButton[pages.Count];
            float tabWidth = (width - ((pages.Count - 1) * TabGap)) / pages.Count;
            for (int i = 0; i < pages.Count; i++)
            {
                int pageKnown = pages[i].Entries.Count(spell => spell.Known);
                tabs[i] = layer.Button($"{pages[i].Title}  {Number(pageKnown)}/{Number(pages[i].Entries.Count)}", UiType.Small, panel);
                tabs[i].Rect = new UiRect(Padding + (i * (tabWidth + TabGap)), y, tabWidth, TabHeight);
            }

            y += TabHeight + SectionGap;
            list = layer.Table(new UiRect(Padding, y, ListWidth, frame.Height - y - Padding), new TableColumn[] { new(string.Empty) }, RowHeight, showHeader: false, parent: panel);

            const float detailX = Padding + ListWidth + 40f;
            float detailWidth = frame.Width - detailX - Padding;
            IUiBox previewBox = layer.Rounded(new UiRect(detailX, y, PreviewWidth, PreviewHeight), new Rgba(UiPalette.Text, 0.04f), 16f, panel);
            IUiNode clip = layer.Group(new UiRect(0f, 0f, PreviewWidth, PreviewHeight), true, previewBox);
            drawing = backend.Drawing(layer, new UiRect(0f, 0f, PreviewWidth, PreviewHeight), clip);
            previewLock = layer.Icon(new UiRect((PreviewWidth - LockSize) / 2f, (PreviewHeight - LockSize) / 2f, LockSize, LockSize), UiIcon.Lock, UiPalette.TextFaint, previewBox);

            const float textX = detailX + PreviewWidth + 32f;
            float textWidth = MathF.Max(1f, detailWidth - PreviewWidth - 32f);
            nameLabel = layer.Text(new UiRect(textX, y, textWidth, TitleHeight), UiType.Title, true, TextAlign.Left, UiPalette.Text, panel);
            phraseLabel = layer.Text(new UiRect(textX, y + TitleHeight, textWidth, 36f), UiType.Body, true, TextAlign.Left, UiPalette.Accent, panel);
            descriptionLabel = layer.Text(new UiRect(textX, y + TitleHeight + 44f, textWidth, 100f), UiType.Body, false, TextAlign.TopLeft, UiPalette.Text, panel);
            descriptionLabel.Wrap = true;
            effectsCaption = layer.Text(new UiRect(textX, y + TitleHeight + 150f, textWidth, 24f), UiType.Tiny, true, TextAlign.Left, UiPalette.Accent, panel);
            effectsCaption.Text = SurvivorLocalization.Text("EFFECTS", "EFFETS");
            effectsLabel = layer.Text(new UiRect(textX, y + TitleHeight + 176f, textWidth, 36f), UiType.Body, false, TextAlign.TopLeft, UiPalette.TextDim, panel);
            pairCaption = layer.Text(new UiRect(textX, y + TitleHeight + 220f, textWidth, 24f), UiType.Tiny, true, TextAlign.Left, SurvivorLocalization.RarityColor(SurvivorUpgradeRarity.Legendary), panel);
            pairCaption.Text = SurvivorLocalization.Text("EVOLVED FROM", "ÉVOLUTION DE");
            pairLabel = layer.Text(new UiRect(textX, y + TitleHeight + 246f, textWidth, 36f), UiType.Body, false, TextAlign.TopLeft, UiPalette.TextDim, panel);
            tilesArea = new UiRect(detailX, y + PreviewHeight + SectionGap, detailWidth, SurvivorTiles.Height);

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

            if (preview != null)
            {
                preview.Tick(deltaTime);
                preview.Draw(drawing.Canvas, new Vector2(PreviewWidth, PreviewHeight));
            }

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

        public void Close()
        {
            preview?.Dispose();
            preview = null;
            layer.Close();
        }

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        private void ShowPage(int index)
        {
            Page = index;
            for (int i = 0; i < tabs.Length; i++)
                tabs[i].Active = i == Page;

            List<TableRow> rows = new();
            foreach (SurvivorSpellbookEntry entry in pages[Page].Entries)
            {
                TableCell cell = entry.Known
                    ? TableCell.Iconed(UiIcon.Circle, entry.Name, entry.Color, true)
                    : TableCell.Iconed(UiIcon.Lock, "???", UiPalette.TextFaint);
                rows.Add(new TableRow(new[] { cell }, entry.Known));
            }

            list.SetRows(rows, 0);
            shown = -1;
            ShowEntry(0);
        }

        private void ShowEntry(int index)
        {
            shown = index;
            foreach (IUiNode tile in tiles)
                tile.Remove();

            tiles = new List<IUiNode>();
            preview?.Dispose();
            preview = null;
            SurvivorSpellbookEntry? entry = index >= 0 && index < pages[Page].Entries.Count ? pages[Page].Entries[index] : null;
            bool known = entry?.Known == true;
            previewLock.Visible = !known;
            nameLabel.Text = known ? entry!.Name : "???";
            phraseLabel.Text = known && entry!.Phrase.Length > 0 ? SurvivorLocalization.Text("SAY", "DITES") + $" \"{entry.Phrase.ToUpperInvariant()}\"" : string.Empty;
            descriptionLabel.Text = known ? entry!.Description : string.Empty;
            effectsLabel.Text = known ? entry!.Effects : string.Empty;
            effectsCaption.Visible = known && entry!.Effects.Length > 0;
            pairLabel.Text = known ? entry!.Pair : string.Empty;
            pairCaption.Visible = known && entry!.Pair.Length > 0;

            SurvivorMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            canvas.End();
            if (!known)
                return;

            tiles = SurvivorTiles.Add(layer, tilesArea, entry!.Tiles, panel);
            preview = entry.Preview?.Invoke();
        }
    }
}
