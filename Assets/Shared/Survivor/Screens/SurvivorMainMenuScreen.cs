using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorMainMenuScreen : ISurvivorMenuScreen
    {
        private const int ConfirmAction = 1;
        private const int BackAction = 2;
        private const float Width = 620f;
        private const float Padding = 36f;
        private const float TitleHeight = 60f;
        private const float ListGap = 18f;
        private const float RowHeight = 52f;
        private const float GroupGap = 16f;
        private const float RowInset = 22f;
        private const float GlowSpeed = 14f;

        private readonly MenuRepeat repeat = new();
        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly IKeyBar keyBar;
        private readonly UiSkin skin;
        private readonly IReadOnlyList<MenuEntry> entries;
        private readonly IUiText[] labels;
        private readonly IUiText[] details;
        private readonly IUiNode[] hits;
        private readonly UiRect[] rows;
        private readonly float[] glow;
        private readonly UiRect frame;
        private readonly int backSelection;
        private readonly int coinEntry;
        private bool dirty = true;
        private bool pointerReady;

        public SurvivorMainMenuScreen(ISurvivorUiBackend backend, string heading, string subtitle, IReadOnlyList<MenuEntry> entries, IReadOnlyList<int> groups, int backSelection, int selected, int coinEntry)
        {
            if (entries.Count == 0 || (uint)backSelection >= (uint)entries.Count)
                throw new ArgumentOutOfRangeException(nameof(backSelection));

            this.entries = entries;
            this.backSelection = backSelection;
            this.coinEntry = coinEntry;
            skin = UiSkin.Current;
            layer = backend.Layer("SurvivorMainMenu", UiLayerOrder.Screen);
            layer.Scrim(0.45f).Show(true);
            drawing = layer.Drawing(new UiRect(Vector2.Zero, layer.Size));

            int[] sizes = GroupSizes(groups, entries.Count);
            float height = (2f * Padding) + TitleHeight + ListGap + (entries.Count * RowHeight) + ((sizes.Length - 1) * GroupGap);
            frame = UiRect.Centered(layer.Size, new Vector2(Width, height));
            const float innerWidth = Width - (2f * Padding);
            UiRect titleRow = new(frame.X + Padding + RowInset, frame.Y + Padding, innerWidth - (2f * RowInset), TitleHeight);
            IUiText title = layer.Text(titleRow, UiType.Title, true, TextAlign.Left, skin.Ink);
            title.Text = heading;
            IUiText best = layer.Text(titleRow, UiType.Small, false, TextAlign.Right, skin.InkDim);
            best.Text = subtitle;

            rows = new UiRect[entries.Count];
            labels = new IUiText[entries.Count];
            details = new IUiText[entries.Count];
            hits = new IUiNode[entries.Count];
            glow = new float[entries.Count];
            float y = frame.Y + Padding + TitleHeight + ListGap;
            int index = 0;
            foreach (int size in sizes)
            {
                for (int i = 0; i < size; i++, index++)
                {
                    rows[index] = new UiRect(frame.X + Padding, y, innerWidth, RowHeight);
                    UiRect text = new(rows[index].X + RowInset, y, innerWidth - (2f * RowInset), RowHeight);
                    labels[index] = layer.Text(text, UiType.Heading, true, TextAlign.Left, skin.InkDim);
                    labels[index].Text = entries[index].Label;
                    details[index] = layer.Text(text, UiType.Small, index == coinEntry, TextAlign.Right, index == coinEntry ? SurvivorSigil.Gold : skin.InkDim);
                    details[index].Text = entries[index].Detail;
                    hits[index] = layer.Group(rows[index]);
                    y += RowHeight;
                }

                y += GroupGap;
            }

            Selected = Math.Clamp(selected, 0, entries.Count - 1);
            glow[Selected] = 1f;
            Color();

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint(SurvivorLocalization.Text("Select", "Sélectionner"), 0, KeyHint.Up, KeyHint.Down),
                new KeyHint(SurvivorLocalization.Text("Choose", "Choisir"), ConfirmAction, HintKey.Confirm),
                new KeyHint(SurvivorLocalization.Text("Back", "Retour"), BackAction, HintKey.Back),
            });
        }

        public int Selected { get; private set; }

        public int? Tick(float deltaTime)
        {
            layer.Mouse.Tick();
            Animate(deltaTime);
            if (!UiFocus.IsFree)
                return null;

            int clicked = keyBar.Clicked(layer.Mouse);
            if (clicked == ConfirmAction)
                return Confirm(Selected);

            if (clicked == BackAction)
                return backSelection;

            for (int i = 0; i < hits.Length; i++)
            {
                if (!layer.Mouse.IsOver(hits[i]))
                    continue;

                if (layer.Mouse.Moved && pointerReady && i != Selected)
                    Select(i);

                if (layer.Mouse.Pressed)
                    return Confirm(i);
            }

            pointerReady = true;
            int step = repeat.Step((MenuKeys.Down(true) ? 1 : 0) - (MenuKeys.Up(true) ? 1 : 0), deltaTime);
            if (step != 0)
                Select((Selected + entries.Count + step) % entries.Count);

            if (MenuKeys.Confirm())
                return Confirm(Selected);

            if (!MenuKeys.Back())
                return null;

            HubServices.Sounds.Play(SoundCue.MenuBack);
            return backSelection;
        }

        public void Close() => layer.Close();

        private static int[] GroupSizes(IReadOnlyList<int> groups, int count)
        {
            int total = 0;
            foreach (int size in groups)
                total += size;

            if (total != count)
                return new[] { count };

            int[] sizes = new int[groups.Count];
            for (int i = 0; i < sizes.Length; i++)
                sizes[i] = groups[i];

            return sizes;
        }

        private static int Confirm(int index)
        {
            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            return index;
        }

        private void Select(int index)
        {
            Selected = index;
            HubServices.Sounds.Play(SoundCue.MenuMove);
        }

        private void Animate(float deltaTime)
        {
            float blend = 1f - MathF.Exp(-GlowSpeed * deltaTime);
            for (int i = 0; i < glow.Length; i++)
            {
                float target = i == Selected ? 1f : 0f;
                float next = MathF.Abs(target - glow[i]) < 0.01f ? target : glow[i] + ((target - glow[i]) * blend);
                if (next == glow[i])
                    continue;

                glow[i] = next;
                dirty = true;
            }

            if (!dirty)
                return;

            Color();
            Draw();
        }

        private void Color()
        {
            for (int i = 0; i < labels.Length; i++)
                labels[i].Color = skin.InkDim.Lerp(skin.Ink, glow[i]);
        }

        private void Draw()
        {
            dirty = false;
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            SurvivorSigil.Panel(canvas, frame, skin);
            SurvivorSigil.Divider(canvas, new Vector2(frame.X + Padding, frame.Y + Padding + TitleHeight + 2f), Width - (2f * Padding), skin.Accent);
            for (int i = 0; i < rows.Length; i++)
            {
                if (glow[i] <= 0.01f)
                    continue;

                canvas.Rect(rows[i], new Rgba(skin.Accent, 0.2f * glow[i]));
                SurvivorSigil.Hexagon(canvas, new Vector2(rows[i].X + 2f, rows[i].Center.Y), 5f, new Rgba(skin.Accent, glow[i]));
            }

            if ((uint)coinEntry < (uint)entries.Count && entries[coinEntry].Detail.Length > 0)
            {
                IUiText detail = details[coinEntry];
                float width = detail.Measure(detail.Text).X;
                UiRect row = rows[coinEntry];
                SurvivorSigil.Coin(canvas, new Vector2(row.X + row.Width - RowInset - width - 14f, row.Center.Y), 7f);
            }

            canvas.End();
        }
    }
}
