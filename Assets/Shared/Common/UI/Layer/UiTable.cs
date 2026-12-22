using System;
using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    public sealed partial class UiTable : IUiTable
    {
        private const float CellPadding = 12f;
        private const float RepeatDelay = 0.35f;
        private const float RepeatInterval = 0.07f;
        private const float AnimationSpeed = 18f;
        private const float CursorSize = 22f;
        private const float HoverStrength = 0.6f;
        private const float ScrollbarWidth = 4f;
        private const float ScrollbarGap = 6f;

        private readonly IUiNode root;
        private readonly List<RowView> views = new();
        private readonly List<TableRow> rows = new();
        private readonly PointerPick pick = new(60f);
        private readonly IUiBox scrollTrack;
        private readonly IUiBox scrollThumb;
        private readonly float listTop;
        private readonly float rowHeight;

        private int windowStart;
        private int repeatDirection;
        private float repeatTimer;
        private IUiPointer? pointer;

        public UiTable(IUiLayer layer, UiRect area, IReadOnlyList<TableColumn> columns, float rowHeight, bool showHeader = true, IUiNode? parent = null)
        {
            this.rowHeight = rowHeight;
            root = layer.Group(area, false, parent);

            float width = area.Width - ScrollbarWidth - ScrollbarGap;
            (float[] x, float[] widths) = Layout(columns, width);
            if (showHeader)
            {
                for (int i = 0; i < columns.Count; i++)
                {
                    UiRect rect = new(x[i] + CellPadding, 0f, Math.Max(1f, widths[i] - (2f * CellPadding)), UiType.TableHeader);
                    IUiText header = layer.Text(rect, UiType.Tiny, false, Vertical(columns[i].Align), UiPalette.TextDim, root);
                    header.Text = columns[i].Header;
                }

                layer.Solid(new UiRect(0f, UiType.TableHeader - 1f, width, 1f), UiPalette.Line, root);
                listTop = UiType.TableHeader;
            }

            VisibleRows = Math.Max(1, (int)MathF.Floor((area.Height - listTop + 0.5f) / rowHeight));
            for (int i = 0; i < VisibleRows; i++)
                views.Add(new RowView(layer, root, listTop + (i * rowHeight), rowHeight, width, x, widths, columns));

            scrollTrack = layer.Solid(new UiRect(area.Width - ScrollbarWidth, listTop, ScrollbarWidth, VisibleRows * rowHeight), UiPalette.Line, root);
            scrollThumb = layer.Solid(default, UiPalette.TextFaint, scrollTrack);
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

        public int VisibleRows { get; }

        public int Count => rows.Count;

        public int Selected { get; private set; }

        public bool Interactive { get; set; } = true;

        public bool HasFocus { get; set; } = true;

        public bool AllowBack { get; set; } = true;

        public bool Wraps { get; set; } = true;

        public bool PlaysSounds { get; set; } = true;

        public void Remove() => root.Remove();

        public void SetRows(IReadOnlyList<TableRow> rows, int selected)
        {
            this.rows.Clear();
            this.rows.AddRange(rows);
            Selected = this.rows.Count == 0 ? 0 : Math.Clamp(selected, 0, this.rows.Count - 1);
            windowStart = Math.Clamp(windowStart, 0, Math.Max(0, this.rows.Count - VisibleRows));
            Refresh(true);
        }

        public void SetRow(int index, TableRow row)
        {
            rows[index] = row;
            Refresh(false);
        }

        public void SelectRow(int index)
        {
            if (rows.Count == 0)
                return;

            Selected = Math.Clamp(index, 0, rows.Count - 1);
            Refresh(false);
        }

        public TableEvent HandleInput(float deltaTime, IUiPointer mouse)
        {
            pointer = mouse;
            if (rows.Count == 0)
                return default;

            if (!Interactive)
            {
                if (mouse.Scroll != 0f && mouse.IsOver(root))
                    Scroll(mouse.Scroll > 0f ? -1 : 1);

                return default;
            }

            TableEvent result = ReadInput(deltaTime, mouse);
            Feedback(result.Action);
            return result;
        }

        public void Tick(float deltaTime)
        {
            float blend = 1f - MathF.Exp(-AnimationSpeed * deltaTime);
            for (int i = 0; i < views.Count; i++)
                views[i].Animate(Interactive && HasFocus && windowStart + i == Selected, IsHovered(views[i]), blend, deltaTime, pointer);
        }

        private static (float[] X, float[] Widths) Layout(IReadOnlyList<TableColumn> columns, float width)
        {
            float fixedWidth = 0f;
            float weights = 0f;
            foreach (TableColumn column in columns)
            {
                if (column.Width > 0f)
                    fixedWidth += column.Width;
                else
                    weights += column.Weight;
            }

            float flexible = Math.Max(0f, width - fixedWidth);
            float[] x = new float[columns.Count];
            float[] widths = new float[columns.Count];
            float cursor = 0f;
            for (int i = 0; i < columns.Count; i++)
            {
                widths[i] = columns[i].Width > 0f ? columns[i].Width : flexible * columns[i].Weight / Math.Max(0.0001f, weights);
                x[i] = cursor;
                cursor += widths[i];
            }

            return (x, widths);
        }

        private static TextAlign Vertical(TextAlign align)
        {
            return align switch
            {
                TextAlign.Center or TextAlign.Top or TextAlign.Bottom => TextAlign.Center,
                TextAlign.Right or TextAlign.TopRight or TextAlign.BottomRight => TextAlign.Right,
                _ => TextAlign.Left,
            };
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

        private TableEvent ReadInput(float deltaTime, IUiPointer mouse)
        {
            if (mouse.Scroll != 0f && mouse.IsOver(root))
            {
                Scroll(mouse.Scroll > 0f ? -1 : 1);
                return default;
            }

            pick.Clear();
            for (int i = 0; i < views.Count && windowStart + i < rows.Count; i++)
                pick.Offer(i, mouse.DistanceTo(views[i].Root));
            if (pick.Index >= 0)
            {
                RowView view = views[pick.Index];
                int index = windowStart + pick.Index;
                if (mouse.Pressed)
                {
                    HasFocus = true;
                    Selected = index;
                    Refresh(false);
                    (int column, int button) = view.ButtonAt(mouse);
                    if (column < 0)
                        return new TableEvent(TableAction.Confirmed, index, fromPointer: true);

                    TableAction action = rows[index].Cells[column].Kind switch
                    {
                        TableCellKind.Stepper => button == 0 ? TableAction.Decrease : TableAction.Increase,
                        TableCellKind.Switch => TableAction.Confirmed,
                        _ => TableAction.Button,
                    };
                    return new TableEvent(action, index, column, button, true);
                }

                if (mouse.Moved && (Selected != index || !HasFocus))
                {
                    HasFocus = true;
                    Selected = index;
                    Refresh(false);
                    return new TableEvent(TableAction.Moved, index, fromPointer: true);
                }
            }

            if (!HasFocus)
                return default;

            if (AllowBack && MenuKeys.Back())
                return new TableEvent(TableAction.Back, Selected);

            if (MenuKeys.Confirm() || HubServices.Keys.Down(MenuKey.Space))
                return new TableEvent(TableAction.Confirmed, Selected);

            int direction = Direction();
            if (direction == 0)
            {
                repeatDirection = 0;
                return default;
            }

            if (direction != repeatDirection)
            {
                repeatDirection = direction;
                repeatTimer = RepeatDelay;
                return Apply(direction);
            }

            repeatTimer -= deltaTime;
            if (repeatTimer > 0f)
                return default;

            repeatTimer = RepeatInterval;
            return Apply(direction);
        }

        private TableEvent Apply(int direction)
        {
            return direction switch
            {
                1 => Move(-1),
                2 => Move(1),
                3 => new TableEvent(TableAction.Decrease, Selected),
                _ => new TableEvent(TableAction.Increase, Selected),
            };
        }

        private TableEvent Move(int step)
        {
            int next = Selected + step;
            if (!Wraps && (next < 0 || next >= rows.Count))
                return new TableEvent(next < 0 ? TableAction.ExitUp : TableAction.ExitDown, Selected);

            if (rows.Count < 2)
                return default;

            Selected = (next + rows.Count) % rows.Count;
            Refresh(false);
            return new TableEvent(TableAction.Moved, Selected);
        }

        private void Scroll(int step)
        {
            int maximum = Math.Max(0, rows.Count - VisibleRows);
            windowStart = Math.Clamp(windowStart + step, 0, maximum);
            Selected = Math.Clamp(Selected, windowStart, windowStart + VisibleRows - 1);
            Refresh(false, keepWindow: true);
        }

        private void Feedback(TableAction action)
        {
            if (!PlaysSounds)
                return;

            switch (action)
            {
                case TableAction.Moved:
                    HubServices.Sounds.Play(SoundCue.MenuMove);
                    break;
                case TableAction.Back:
                    HubServices.Sounds.Play(SoundCue.MenuBack);
                    break;
            }
        }

        private bool IsHovered(RowView view)
        {
            return Interactive && pointer != null && pointer.CursorVisible && pointer.IsOver(view.Root);
        }

        private void Refresh(bool snap, bool keepWindow = false)
        {
            if (!keepWindow)
            {
                if (Selected < windowStart)
                    windowStart = Selected;
                else if (Selected >= windowStart + VisibleRows)
                    windowStart = Selected - VisibleRows + 1;
            }

            for (int i = 0; i < views.Count; i++)
            {
                int index = windowStart + i;
                views[i].Bind(index < rows.Count ? rows[index] : null);
                if (snap)
                    views[i].Animate(Interactive && HasFocus && index == Selected, IsHovered(views[i]), 1f, 0f, pointer);
            }

            bool scrolls = rows.Count > VisibleRows;
            scrollTrack.Visible = scrolls;
            if (!scrolls)
                return;

            float trackHeight = VisibleRows * rowHeight;
            float thumbHeight = Math.Max(24f, trackHeight * VisibleRows / rows.Count);
            float progress = (float)windowStart / (rows.Count - VisibleRows);
            scrollThumb.Rect = new UiRect(0f, (trackHeight - thumbHeight) * progress, ScrollbarWidth, thumbHeight);
        }
    }
}
