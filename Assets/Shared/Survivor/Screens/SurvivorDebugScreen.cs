using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorDebugScreen : ISurvivorDebugScreen
    {
        public const int Closed = 0;

        private const int ResumeAction = 1;
        private const float Padding = 36f;
        private const float SidebarWidth = 230f;
        private const float SidebarRowHeight = 50f;
        private const float ColumnGap = 32f;
        private const float HeadingHeight = 56f;
        private const float StatusHeight = 40f;
        private const float RowHeight = 52f;
        private const float GridGap = 18f;
        private const float ControlsWidth = 440f;
        private const int GridColumns = 5;
        private const int CoarseStep = 10;

        private static readonly KeyHint[] Hints =
        {
            new("Category", 0, HintKey.NextTab),
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Adjust", 0, KeyHint.Left, KeyHint.Right),
            new("Faster", 0, HintKey.Fine),
            new("Run", 0, HintKey.Confirm),
            new("Close", ResumeAction, HintKey.Back),
        };

        private readonly IReadOnlyList<SurvivorDebugCategory> categories;
        private readonly SurvivorSounds sounds;
        private readonly IUiLayer layer;
        private readonly IScrim scrim;
        private readonly IUiTable sidebar;
        private readonly IUiText heading;
        private readonly IUiText status;
        private readonly IKeyBar keys;
        private readonly UiRect contentArea;

        private IUiNode? content;
        private IUiTable? table;
        private IUiChipGrid? grid;
        private int category;
        private int buttonFocus;
        private int focusedRow = -1;
        private int? marked;

        public SurvivorDebugScreen(IUiLayers layers, SurvivorSounds sounds, IReadOnlyList<SurvivorDebugCategory> categories, int tab, int row)
        {
            if (categories.Count == 0 || categories.Any(entry => entry.Rows.Count == 0 && entry.Grid == null))
                throw new ArgumentException("Every debug category needs rows or a grid.", nameof(categories));

            this.sounds = sounds;
            this.categories = categories;
            layer = layers.Layer("SurvivorDebugMenu", UiLayerOrder.Screen);
            scrim = layer.Scrim(0.6f);
            scrim.Show(true, Fader.DefaultSeconds);

            System.Numerics.Vector2 viewport = layer.Size;
            UiRect frame = UiRect.Centered(viewport, new System.Numerics.Vector2(MathF.Min(1640f, viewport.X * 0.95f), MathF.Min(960f, viewport.Y * 0.88f)));
            layer.Rounded(frame, UiPalette.Backdrop, 20f);

            IUiText title = layer.Text(new UiRect(frame.X + Padding + 12f, frame.Y + Padding, SidebarWidth, HeadingHeight), UiType.Title, true, TextAlign.Left, UiPalette.Text);
            title.Text = "Debug";

            float listTop = frame.Y + Padding + HeadingHeight + 12f;
            sidebar = layer.Table(
                new UiRect(frame.X + Padding, listTop, SidebarWidth, frame.Height - (listTop - frame.Y) - Padding),
                new[] { new TableColumn(string.Empty) },
                SidebarRowHeight,
                showHeader: false);
            sidebar.HasFocus = false;
            sidebar.AllowBack = false;
            sidebar.PlaysSounds = false;

            float contentX = frame.X + Padding + SidebarWidth + ColumnGap;
            float contentWidth = frame.End.X - Padding - contentX;
            heading = layer.Text(new UiRect(contentX + 12f, frame.Y + Padding, contentWidth, HeadingHeight), UiType.Heading, true, TextAlign.Left, UiPalette.Text);
            float contentTop = frame.Y + Padding + HeadingHeight + 12f;
            contentArea = new UiRect(contentX, contentTop, contentWidth, frame.End.Y - Padding - StatusHeight - contentTop);

            status = layer.Text(new UiRect(contentX + 12f, frame.End.Y - Padding - StatusHeight + 8f, contentWidth - 24f, StatusHeight), UiType.Small, false, TextAlign.Left, UiPalette.Accent);

            keys = layer.KeyBar();
            keys.SetHints(Hints);
            ShowCategory(Math.Clamp(tab, 0, categories.Count - 1), row);
        }

        public int Tab => category;

        public int Row => table?.Selected ?? 0;

        public Action? Pending { get; private set; }

        private SurvivorDebugCategory Current => categories[category];

        public int? Tick(float deltaTime)
        {
            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            scrim.Tick(deltaTime);
            sidebar.Tick(deltaTime);
            table?.Tick(deltaTime);
            grid?.Tick(deltaTime);
            if (!UiFocus.IsFree)
                return null;

            IHubKeys keyboard = HubServices.Keys;
            if (keyboard.Down(MenuKey.Debug) || keys.Clicked(mouse) == ResumeAction || MenuKeys.Back())
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                return Closed;
            }

            if (keyboard.Down(MenuKey.Tab))
            {
                int step = keyboard.Held(MenuKey.Shift) ? categories.Count - 1 : 1;
                HubServices.Sounds.Play(SoundCue.MenuMove);
                ShowCategory((category + step) % categories.Count, 0);
                return null;
            }

            TableEvent side = sidebar.HandleInput(deltaTime, mouse);
            sidebar.HasFocus = false;
            if (side.Action == TableAction.Confirmed && side.Row != category)
            {
                HubServices.Sounds.Play(SoundCue.MenuMove);
                ShowCategory(side.Row, 0);
                return null;
            }

            if (grid != null && HandleGrid(deltaTime, mouse))
                return null;

            return table == null ? null : HandleTable(deltaTime, mouse);
        }

        public void Close() => layer.Close();

        private static string OnOff(bool value) => value ? "On" : "Off";

        private bool HandleGrid(float deltaTime, IUiPointer mouse)
        {
            TableEvent result = grid!.HandleInput(deltaTime, mouse);
            switch (result.Action)
            {
                case TableAction.Moved when result.FromPointer && table != null:
                    table.HasFocus = false;
                    return true;
                case TableAction.ExitUp when table != null:
                    grid.HasFocus = false;
                    grid.Paint();
                    table.HasFocus = true;
                    table.SelectRow(table.Count - 1);
                    return true;
                case TableAction.Confirmed when Current.Pick != null:
                    if (table != null)
                        table.HasFocus = false;

                    marked = result.Row;
                    grid.Marked = marked;
                    grid.Paint();
                    Report(Current.Pick(result.Row));
                    return true;
                default:
                    return false;
            }
        }

        private int? HandleTable(float deltaTime, IUiPointer mouse)
        {
            TableEvent result = table!.HandleInput(deltaTime, mouse);
            if (result.Action == TableAction.None)
                return null;

            if (result.FromPointer && grid != null && result.Action == TableAction.Moved)
            {
                grid.HasFocus = false;
                grid.Paint();
            }

            if (result.Action == TableAction.ExitDown && grid != null)
            {
                table.HasFocus = false;
                grid.HasFocus = true;
                grid.Paint();
                return null;
            }

            if (table.Selected != focusedRow)
            {
                focusedRow = table.Selected;
                buttonFocus = 0;
                Refresh();
            }

            SurvivorDebugRow row = Current.Rows[result.Row];
            if (!row.IsEnabled() || result.Action == TableAction.Moved)
                return null;

            int amount = MenuKeys.Fine() ? CoarseStep : 1;
            switch (row.Kind)
            {
                case SurvivorDebugRowKind.Toggle when !result.FromPointer || result.Column >= 0:
                    row.Set!(!row.Get!());
                    Report($"{row.Label} {OnOff(row.Get!()).ToLowerInvariant()}");
                    break;
                case SurvivorDebugRowKind.Stepper when result.Action == TableAction.Decrease:
                    Report(row.Adjust!(-amount));
                    break;
                case SurvivorDebugRowKind.Stepper when result.Action == TableAction.Increase || (result.Action == TableAction.Confirmed && !result.FromPointer):
                    Report(row.Adjust!(amount));
                    break;
                case SurvivorDebugRowKind.Buttons when result.Action is TableAction.Decrease or TableAction.Increase:
                    int count = row.Buttons.Count;
                    buttonFocus = (buttonFocus + (result.Action == TableAction.Increase ? 1 : count - 1)) % count;
                    HubServices.Sounds.Play(SoundCue.MenuMove);
                    Refresh();
                    break;
                case SurvivorDebugRowKind.Buttons when result.Action == TableAction.Button:
                    return Press(row.Buttons[result.Button]);
                case SurvivorDebugRowKind.Buttons when result.Action == TableAction.Confirmed && !result.FromPointer:
                    return Press(row.Buttons[Math.Min(buttonFocus, row.Buttons.Count - 1)]);
            }

            return null;
        }

        private int? Press(SurvivorDebugButton button)
        {
            if (button.IsEnabled?.Invoke() == false)
            {
                sounds.Denied();
                return null;
            }

            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            if (button.Resume != null)
            {
                Pending = button.Resume;
                return Closed;
            }

            Report(button.Run!());
            return null;
        }

        private void Report(string text)
        {
            status.Text = text;
            Refresh();
        }

        private void ShowCategory(int index, int row)
        {
            category = index;
            focusedRow = -1;
            buttonFocus = 0;
            heading.Text = Current.Name;
            List<TableRow> names = new();
            for (int i = 0; i < categories.Count; i++)
            {
                bool active = i == category;
                names.Add(new TableRow(new[] { TableCell.Plain(categories[i].Name, active ? UiPalette.Accent : UiPalette.TextDim, active) }));
            }

            sidebar.SetRows(names, category);
            content?.Remove();
            content = layer.Group(contentArea);
            table = null;
            grid = null;
            float tableHeight = contentArea.Height;
            if (Current.Grid != null)
                tableHeight = Current.Rows.Count == 0 ? 0f : MathF.Min(UiType.TableHeight(Current.Rows.Count, RowHeight), contentArea.Height * 0.4f);

            if (Current.Rows.Count > 0)
            {
                table = layer.Table(
                    new UiRect(0f, 0f, contentArea.Width, tableHeight),
                    new TableColumn[]
                    {
                        new("Action"),
                        new("Value", Weight: 0.8f),
                        new("Controls", ControlsWidth, Align: TextAlign.Right),
                    },
                    RowHeight,
                    parent: content);
                table.AllowBack = false;
                table.Wraps = Current.Grid == null;
                table.PlaysSounds = true;
                table.SetRows(Rows(), row);
            }

            if (Current.Grid != null)
            {
                float top = tableHeight > 0f ? tableHeight + GridGap : 0f;
                grid = layer.ChipGrid(new UiRect(0f, top, contentArea.Width, contentArea.Height - top), Current.Grid, GridColumns, parent: content);
                grid.HasFocus = table == null;
                grid.Marked = marked;
                grid.Paint();
            }
        }

        private void Refresh()
        {
            if (table == null)
                return;

            List<TableRow> rows = Rows();
            for (int i = 0; i < rows.Count; i++)
                table.SetRow(i, rows[i]);
        }

        private List<TableRow> Rows()
        {
            List<TableRow> rows = new();
            int selected = table?.Selected ?? -1;
            for (int i = 0; i < Current.Rows.Count; i++)
            {
                SurvivorDebugRow row = Current.Rows[i];
                bool enabled = row.IsEnabled();
                TableCell controls = row.Kind switch
                {
                    SurvivorDebugRowKind.Toggle => TableCell.Switch(row.Get!(), OnOff(row.Get!())),
                    SurvivorDebugRowKind.Stepper => TableCell.Stepper(row.Current!()),
                    SurvivorDebugRowKind.Buttons => TableCell.Buttons(
                        row.Buttons.Select(button => button.Label).ToArray(),
                        i == selected ? buttonFocus : -1,
                        row.Buttons.Select(button => button.IsEnabled?.Invoke() == false).ToArray()),
                    _ => TableCell.Empty,
                };
                rows.Add(new TableRow(
                    new[]
                    {
                        TableCell.Plain(row.Label),
                        TableCell.Plain(row.Value?.Invoke() ?? string.Empty, UiPalette.TextDim),
                        controls,
                    },
                    enabled));
            }

            return rows;
        }
    }
}
