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
        private const int Columns = 8;
        private const float Width = 1560f;
        private const float Height = 780f;
        private const float Cell = 52f;
        private const float CellGap = 8f;
        private const float GridLeft = 110f;
        private const float DetailLeft = 950f;
        private const float DetailWidth = 550f;
        private const float PreviewTop = 140f;
        private const float PreviewWidth = 550f;
        private const float PreviewHeight = 300f;
        private const float LinkRow = 684f;
        private const float SlotRadius = 28f;

        private readonly MenuRepeat repeat = new();
        private readonly IUiLayer layer;
        private readonly ISurvivorDrawing drawing;
        private readonly ISurvivorDrawing previewDrawing;
        private readonly IUiIcon previewLock;
        private readonly IKeyBar keyBar;
        private readonly UiSkin skin;
        private readonly UiRect frame;
        private readonly List<SurvivorSpellbookEntry> cells = new();
        private readonly Vector2[] centers;
        private readonly IUiNode[] hits;
        private readonly IUiText nameLabel;
        private readonly IUiText roleLabel;
        private readonly IUiText phraseLabel;
        private readonly IUiText descriptionLabel;
        private readonly IUiText linkCaption;
        private readonly IUiText[] slotLabels = new IUiText[3];
        private readonly (string Id, bool Known)[] slots = new (string, bool)[3];
        private SurvivorFigures? figures;
        private SurvivorFigures? record;
        private SurvivorSpellPreview? preview;
        private bool pointerReady;

        public SurvivorSpellbookScreen(ISurvivorUiBackend backend, IReadOnlyList<SurvivorSpellbookPage> pages, int page = 0)
        {
            skin = UiSkin.Current;
            layer = backend.Layer("SurvivorSpellbook", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            layer.Scrim(0.5f).Show(true);
            frame = UiRect.Centered(viewport, new Vector2(Width, Height));
            drawing = backend.Drawing(layer, new UiRect(Vector2.Zero, viewport));
            foreach (SurvivorSpellbookPage group in pages)
                cells.AddRange(group.Entries);

            float x = frame.X;
            float y = frame.Y;
            IUiText title = Text(new UiRect(x + 60f, y + 40f, 400f, 60f), 48f, true, TextAlign.Left, skin.Ink, SurvivorLocalization.Text("Spellbook", "Grimoire"));
            float titleWidth = title.Measure(title.Text).X;
            int known = cells.Count(cell => cell.Known);
            Text(new UiRect(x + 60f + titleWidth + 18f, y + 50f, 200f, 50f), 26f, false, TextAlign.Left, skin.InkDim, $"{Number(known)}/{Number(cells.Count)}");

            const float stepX = (1.7320508f * Cell) + CellGap;
            const float stepY = (1.5f * Cell) + CellGap;
            int rows = (cells.Count + Columns - 1) / Columns;
            float gridHeight = ((rows - 1) * stepY) + (2f * Cell);
            float gridTop = y + 140f + ((Height - 140f - 40f - gridHeight) / 2f) + Cell;
            centers = new Vector2[cells.Count];
            hits = new IUiNode[cells.Count];
            for (int i = 0; i < cells.Count; i++)
            {
                int row = i / Columns;
                int column = i % Columns;
                centers[i] = new Vector2(x + GridLeft + (column * stepX) + (row % 2 == 1 ? stepX / 2f : 0f), gridTop + (row * stepY));
                hits[i] = layer.Group(new UiRect(centers[i] - new Vector2(stepX / 2f, Cell * 0.8f), new Vector2(stepX, Cell * 1.6f)));
                if (!cells[i].Known && !cells[i].IsEvolution)
                    Text(new UiRect(centers[i] - new Vector2(30f, 20f), new Vector2(60f, 40f)), 28f, true, TextAlign.Center, new Rgba(UiPalette.TextFaint, 0.8f), "?");
            }

            float detail = x + DetailLeft;
            nameLabel = Text(new UiRect(detail + 104f, y + 44f, DetailWidth - 104f, 52f), 40f, true, TextAlign.Left, skin.Ink, string.Empty);
            roleLabel = Text(new UiRect(detail + 106f, y + 96f, 200f, 30f), 21f, false, TextAlign.Left, skin.InkDim, string.Empty);
            phraseLabel = Text(new UiRect(detail + 106f, y + 96f, 300f, 30f), 21f, true, TextAlign.Left, skin.Accent, string.Empty);

            UiRect previewRect = new(detail, y + PreviewTop, PreviewWidth, PreviewHeight);
            IUiNode clip = layer.Group(previewRect, true);
            previewDrawing = backend.Drawing(layer, new UiRect(0f, 0f, PreviewWidth, PreviewHeight), clip);
            previewLock = layer.Icon(new UiRect(previewRect.Center - new Vector2(32f, 32f), new Vector2(64f, 64f)), UiIcon.Lock, UiPalette.TextFaint);

            descriptionLabel = Text(new UiRect(detail, y + 540f, DetailWidth, 80f), 22f, false, TextAlign.TopLeft, skin.InkDim, string.Empty);
            descriptionLabel.Wrap = true;
            linkCaption = Text(new UiRect(detail, y + LinkRow - 66f, DetailWidth, 26f), UiType.Tiny, false, TextAlign.Left, skin.InkDim, SurvivorLocalization.Text("Evolution", "Évolution"));
            for (int i = 0; i < slotLabels.Length; i++)
                slotLabels[i] = Text(new UiRect(SlotX(i) - 95f, y + LinkRow + SlotRadius + 6f, 190f, 30f), 20f, true, TextAlign.Center, skin.Ink, string.Empty);

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint(SurvivorLocalization.Text("Select", "Sélectionner"), 0, KeyHint.Up, KeyHint.Down, KeyHint.Left, KeyHint.Right),
                new KeyHint(SurvivorLocalization.Text("Back", "Retour"), BackAction, HintKey.Back),
            });
            Show(Math.Clamp(page, 0, Math.Max(0, cells.Count - 1)));
            backend.ShowCursor(true);
        }

        public int Page { get; private set; }

        public int? Tick(float deltaTime)
        {
            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            bool ready = pointerReady;
            pointerReady = true;
            if (preview != null)
            {
                preview.Tick(deltaTime);
                preview.Draw(previewDrawing.Canvas, new Vector2(PreviewWidth, PreviewHeight));
            }

            if (!UiFocus.IsFree)
                return null;

            if (keyBar.Clicked(mouse) == BackAction || MenuKeys.Back())
                return 0;

            if (mouse.Moved && ready)
            {
                for (int i = 0; i < hits.Length; i++)
                {
                    if (i != Page && mouse.IsOver(hits[i]))
                    {
                        Move(i);
                        break;
                    }
                }
            }

            int horizontal = (MenuKeys.Right(true) ? 1 : 0) - (MenuKeys.Left(true) ? 1 : 0);
            int vertical = (MenuKeys.Down(true) ? Columns : 0) - (MenuKeys.Up(true) ? Columns : 0);
            int step = repeat.Step(horizontal != 0 ? horizontal : vertical, deltaTime);
            if (step is 1 or -1)
                Move((Page + cells.Count + step) % cells.Count);
            else if (step < 0 && Page + step >= 0)
                Move(Page + step);
            else if (step > 0)
                Move(Math.Min(cells.Count - 1, Page + step));

            return null;
        }

        public void Close()
        {
            preview?.Dispose();
            preview = null;
            layer.Close();
        }

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        private static string LinkName(string name, bool known) => known ? name : "???";

        private float SlotX(int index) => frame.X + DetailLeft + 70f + (index * 205f);

        private IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, string text)
        {
            IUiText label = layer.Text(rect, size, bold, align, color);
            label.Text = text;
            return label;
        }

        private void Move(int index)
        {
            if (index == Page)
                return;

            HubServices.Sounds.Play(SoundCue.MenuMove);
            Show(index);
        }

        private void Show(int index)
        {
            Page = index;
            preview?.Dispose();
            preview = null;
            figures?.Remove();
            record?.Remove();
            figures = null;
            record = null;
            SurvivorMeshCanvas previewCanvas = previewDrawing.Canvas;
            previewCanvas.Begin();
            previewCanvas.End();

            SurvivorSpellbookEntry entry = cells[index];
            bool known = entry.Known;
            float detail = frame.X + DetailLeft;
            nameLabel.Text = known ? entry.Name : "???";
            roleLabel.Text = known ? entry.Role : string.Empty;
            bool saysName = string.Equals(entry.Phrase, entry.Name, StringComparison.OrdinalIgnoreCase);
            phraseLabel.Text = known && !saysName && entry.Phrase.Length > 0 ? SurvivorLocalization.Text("Say", "Dites") + $" \"{entry.Phrase}\"" : string.Empty;
            phraseLabel.Rect = new UiRect(roleLabel.Rect.X + roleLabel.Measure(roleLabel.Text).X + 32f, phraseLabel.Rect.Y, 320f, phraseLabel.Rect.Height);
            descriptionLabel.Text = known ? entry.Description : string.Empty;
            previewLock.Visible = !known;
            if (known)
            {
                figures = new SurvivorFigures(layer, entry.Figures, 24f, skin.Ink, skin.InkDim);
                figures.Place(detail, frame.Y + PreviewTop + PreviewHeight + 18f);
                record = new SurvivorFigures(layer, entry.Record, 20f, skin.InkDim, UiPalette.TextFaint);
                record.Place(detail, frame.Y + PreviewTop + PreviewHeight + 56f);
                preview = entry.Preview?.Invoke();
            }

            SurvivorSpellbookLink? link = known ? entry.Link : null;
            linkCaption.Visible = link != null;
            if (link != null)
            {
                (string Id, string Name, bool Known)[] recipe = entry.IsEvolution
                    ? new[] { (link.FirstId, link.FirstName, link.FirstKnown), (link.SecondId, link.SecondName, link.SecondKnown), (entry.Id, entry.Name, true) }
                    : new[] { (entry.Id, entry.Name, true), (link.FirstId, link.FirstName, link.FirstKnown), (link.SecondId, link.SecondName, link.SecondKnown) };
                for (int i = 0; i < recipe.Length; i++)
                {
                    slots[i] = (recipe[i].Id, recipe[i].Known);
                    slotLabels[i].Text = LinkName(recipe[i].Name, recipe[i].Known);
                    slotLabels[i].Color = recipe[i].Known ? skin.Ink : UiPalette.TextFaint;
                }
            }
            else
            {
                foreach (IUiText label in slotLabels)
                    label.Text = string.Empty;
            }

            Draw();
        }

        private void Draw()
        {
            SurvivorMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            SurvivorSigil.Panel(canvas, frame, skin);
            SurvivorSigil.Divider(canvas, new Vector2(frame.X + 60f, frame.Y + 116f), DetailLeft - 110f, skin.Accent);
            for (int i = 0; i < cells.Count; i++)
            {
                if (i != Page)
                    DrawCell(canvas, i);
            }

            DrawCell(canvas, Page);

            SurvivorSpellbookEntry entry = cells[Page];
            float detail = frame.X + DetailLeft;
            Vector2 medallion = new(detail + 46f, frame.Y + 82f);
            SurvivorSigil.Medallion(canvas, medallion, 44f, entry.Known ? entry.Color : UiPalette.TextFaint, skin.Fill, false, false);
            if (entry.Known || entry.IsEvolution)
                SurvivorGlyphs.Draw(canvas, entry.Id, medallion, 20f, entry.Known ? entry.Color : new Rgba(UiPalette.TextFaint, 0.6f), 3.6f);

            SurvivorSigil.Chamfer(canvas, new UiRect(detail, frame.Y + PreviewTop, PreviewWidth, PreviewHeight), 14f, new Rgba(UiPalette.Backdrop, 0.6f), new Rgba(skin.Accent, 0.25f), 1.5f);

            if (entry.Known && entry.Link != null)
            {
                float row = frame.Y + LinkRow;
                for (int i = 0; i < slots.Length; i++)
                    LinkHex(canvas, new Vector2(SlotX(i), row), slots[i].Id, slots[i].Known, i == 2);

                Rgba sign = skin.InkDim;
                Vector2 plus = new((SlotX(0) + SlotX(1)) / 2f, row);
                canvas.Line(plus - new Vector2(9f, 0f), plus + new Vector2(9f, 0f), sign, 2.5f, true);
                canvas.Line(plus - new Vector2(0f, 9f), plus + new Vector2(0f, 9f), sign, 2.5f, true);
                Vector2 equals = new((SlotX(1) + SlotX(2)) / 2f, row);
                canvas.Line(equals + new Vector2(-9f, -4.5f), equals + new Vector2(9f, -4.5f), sign, 2.5f, true);
                canvas.Line(equals + new Vector2(-9f, 4.5f), equals + new Vector2(9f, 4.5f), sign, 2.5f, true);
            }

            canvas.End();
        }

        private void LinkHex(SurvivorMeshCanvas canvas, Vector2 center, string id, bool known, bool evolution)
        {
            Rgba color = SurvivorGlyphs.Color(id);
            Rgba edge = evolution ? SurvivorSigil.Gold : color;
            SurvivorSigil.Hexagon(canvas, center, SlotRadius, known ? SurvivorSigil.Mix(skin.Fill, color, 0.12f) : new Rgba(UiPalette.Backdrop, 0.9f));
            SurvivorSigil.HexagonOutline(canvas, center, SlotRadius, new Rgba(edge, known ? 0.65f : 0.35f), 1.5f);
            SurvivorGlyphs.Draw(canvas, id, center, 13f, known ? color : new Rgba(UiPalette.TextFaint, 0.6f), 2.6f);
        }

        private void DrawCell(SurvivorMeshCanvas canvas, int index)
        {
            SurvivorSpellbookEntry entry = cells[index];
            Vector2 center = centers[index];
            if (index == Page)
            {
                Rgba accent = entry.Known ? entry.Color : UiPalette.TextDim;
                SurvivorSigil.Medallion(canvas, center, Cell + 2f, accent, skin.Fill, true, false);
                if (entry.Known || entry.IsEvolution)
                    SurvivorGlyphs.Draw(canvas, entry.Id, center, 20f, entry.Known ? entry.Color : new Rgba(UiPalette.TextFaint, 0.6f), 3.4f);
                return;
            }

            if (!entry.Known && !entry.IsEvolution)
            {
                SurvivorSigil.Hexagon(canvas, center, Cell, new Rgba(UiPalette.Backdrop, 0.85f));
                SurvivorSigil.HexagonOutline(canvas, center, Cell, new Rgba(UiPalette.TextFaint, 0.35f), 1.5f);
                return;
            }

            bool locked = !entry.Known;
            float shade = entry.IsEvolution ? 0.55f : 0.35f;
            SurvivorSigil.Hexagon(canvas, center, Cell, SurvivorSigil.Mix(skin.Fill, entry.Color, locked ? 0.03f : 0.1f, 0.95f));
            SurvivorSigil.HexagonOutline(canvas, center, Cell, new Rgba(entry.IsEvolution ? SurvivorSigil.Gold : entry.Color, locked ? 0.25f : shade), 1.5f);
            if (entry.IsEvolution)
                SurvivorSigil.HexagonOutline(canvas, center, Cell - 6f, new Rgba(SurvivorSigil.Gold, locked ? 0.12f : 0.25f), 1f);

            SurvivorGlyphs.Draw(canvas, entry.Id, center, 20f, locked ? new Rgba(UiPalette.TextFaint, 0.45f) : new Rgba(entry.Color, 0.9f), 3f);
        }
    }
}
