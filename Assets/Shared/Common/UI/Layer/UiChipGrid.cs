using System;
using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class UiChipGrid : IUiChipGrid
    {
        private const float TitleHeight = 30f;
        private const float Gap = 8f;
        private const float SectionGap = 10f;
        private const float ScrollStep = 60f;
        private const float RepeatDelay = 0.35f;
        private const float RepeatInterval = 0.08f;

        private readonly IUiNode root;
        private readonly IUiNode content;
        private readonly List<UiButton> chips = new();
        private readonly PointerPick pick = new(60f);
        private readonly List<(int Row, int Column)> cells = new();
        private readonly float chipHeight;
        private readonly float contentHeight;

        private float scroll;
        private int repeatDirection;
        private float repeatTimer;
        private IUiPointer? pointer;

        public UiChipGrid(IUiLayer layer, UiRect area, IReadOnlyList<ChipSection> sections, int columns, float chipHeight = 38f, IUiNode? parent = null)
        {
            this.chipHeight = chipHeight;
            root = layer.Group(area, true, parent);
            content = layer.Group(new UiRect(0f, 0f, area.Width, area.Height), false, root);

            float chipWidth = (area.Width - ((columns - 1) * Gap)) / columns;
            float y = 0f;
            int row = 0;
            foreach (ChipSection section in sections)
            {
                IUiText title = layer.Text(new UiRect(4f, y, area.Width, TitleHeight), UiType.Tiny, true, TextAlign.Left, UiPalette.TextFaint, content);
                title.Text = section.Title.ToUpperInvariant();
                y += TitleHeight;
                for (int i = 0; i < section.Items.Count; i++)
                {
                    int column = i % columns;
                    if (column == 0 && i > 0)
                    {
                        y += chipHeight + Gap;
                        row++;
                    }

                    UiButton chip = new(layer, section.Items[i], UiType.Tiny, content)
                    {
                        Rect = new UiRect(column * (chipWidth + Gap), y, chipWidth, chipHeight),
                    };
                    chips.Add(chip);
                    cells.Add((row, column));
                }

                y += chipHeight + SectionGap;
                row++;
            }

            contentHeight = y;
            Paint();
        }

        public UiRect Rect
        {
            get => root.Rect;
            set => root.Rect = value;
        }

        public bool Visible
        {
            get => root.Visible;
            set => root.Visible = value;
        }

        public float Alpha
        {
            get => root.Alpha;
            set => root.Alpha = value;
        }

        public float Scale
        {
            get => root.Scale;
            set => root.Scale = value;
        }

        public int Selected { get; private set; }

        public bool HasFocus { get; set; }

        public int? Marked { get; set; }

        public int Count => chips.Count;

        public void Remove() => root.Remove();

        public TableEvent HandleInput(float deltaTime, IUiPointer mouse)
        {
            pointer = mouse;
            if (chips.Count == 0)
                return default;

            if (mouse.Scroll != 0f && mouse.IsOver(root))
            {
                ScrollBy(mouse.Scroll > 0f ? -ScrollStep : ScrollStep);
                return default;
            }

            pick.Clear();
            for (int i = 0; i < chips.Count && mouse.IsOver(root); i++)
                pick.Offer(i, mouse.DistanceTo(chips[i]));
            if (pick.Index is int hit and >= 0)
            {
                if (mouse.Pressed)
                {
                    HasFocus = true;
                    Selected = hit;
                    Paint();
                    return new TableEvent(TableAction.Confirmed, hit, fromPointer: true);
                }

                if (mouse.Moved && (Selected != hit || !HasFocus))
                {
                    HasFocus = true;
                    Selected = hit;
                    Paint();
                    return new TableEvent(TableAction.Moved, hit, fromPointer: true);
                }
            }

            if (!HasFocus)
                return default;

            if (MenuKeys.Confirm() || HubServices.Keys.Down(MenuKey.Space))
                return new TableEvent(TableAction.Confirmed, Selected);

            int direction = Direction();
            if (direction == 0)
            {
                repeatDirection = 0;
                return default;
            }

            if (direction == repeatDirection)
            {
                repeatTimer -= deltaTime;
                if (repeatTimer > 0f)
                    return default;

                repeatTimer = RepeatInterval;
            }
            else
            {
                repeatDirection = direction;
                repeatTimer = RepeatDelay;
            }

            return Move(direction);
        }

        public void Tick(float deltaTime)
        {
            foreach (UiButton chip in chips)
                chip.Tick(deltaTime, pointer);
        }

        public void Paint()
        {
            for (int i = 0; i < chips.Count; i++)
                chips[i].Active = i == Marked || (HasFocus && i == Selected);
        }

        private static int Direction()
        {
            if (MenuKeys.Up(true))
                return 1;
            if (MenuKeys.Down(true))
                return 2;
            if (MenuKeys.Left(true))
                return 3;
            return MenuKeys.Right(true) ? 4 : 0;
        }

        private TableEvent Move(int direction)
        {
            (int row, int column) = cells[Selected];
            int next = Selected;
            switch (direction)
            {
                case 3:
                    next = Math.Max(0, Selected - 1);
                    break;
                case 4:
                    next = Math.Min(chips.Count - 1, Selected + 1);
                    break;
                default:
                    int targetRow = row + (direction == 1 ? -1 : 1);
                    if (direction == 1 && row == cells[0].Row)
                        return new TableEvent(TableAction.ExitUp, Selected);

                    next = Closest(targetRow, column, direction == 1 ? -1 : 1);
                    break;
            }

            if (next == Selected)
                return default;

            Selected = next;
            Paint();
            Reveal();
            HubServices.Sounds.Play(SoundCue.MenuMove);
            return new TableEvent(TableAction.Moved, Selected);
        }

        private int Closest(int targetRow, int column, int step)
        {
            int best = Selected;
            for (int candidateRow = targetRow; candidateRow >= cells[0].Row && candidateRow <= cells[cells.Count - 1].Row; candidateRow += step)
            {
                int bestDistance = int.MaxValue;
                for (int i = 0; i < cells.Count; i++)
                {
                    if (cells[i].Row != candidateRow)
                        continue;

                    int distance = Math.Abs(cells[i].Column - column);
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        best = i;
                    }
                }

                if (bestDistance != int.MaxValue)
                    return best;
            }

            return best;
        }

        private void Reveal()
        {
            float top = chips[Selected].Rect.Y;
            float height = root.Rect.Height;
            if (top - TitleHeight < scroll)
                ScrollBy(top - TitleHeight - scroll);
            else if (top + chipHeight > scroll + height)
                ScrollBy(top + chipHeight - scroll - height);
        }

        private void ScrollBy(float amount)
        {
            float height = root.Rect.Height;
            scroll = Math.Clamp(scroll + amount, 0f, Math.Max(0f, contentHeight - height));
            content.Rect = new UiRect(0f, -scroll, root.Rect.Width, height);
        }
    }
}
