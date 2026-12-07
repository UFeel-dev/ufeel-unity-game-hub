using System;
using System.Collections.Generic;

namespace GameHub.Common
{
    public sealed partial class UiTable
    {
        private sealed class RowView
        {
            private readonly IUiBox stripe;
            private readonly IUiBox highlight;
            private readonly IUiBox bar;
            private readonly CellView[] cells;
            private float selection;
            private float hover;
            private bool enabled = true;

            public RowView(IUiLayer layer, IUiNode parent, float top, float height, float width, float[] x, float[] widths, IReadOnlyList<TableColumn> columns)
            {
                Root = layer.Group(new UiRect(0f, top, width, height), false, parent);
                stripe = layer.Solid(new UiRect(0f, 0f, width, height), Rgba.Transparent, Root);
                highlight = layer.Solid(new UiRect(0f, 0f, width, height), Rgba.Transparent, Root);
                bar = layer.Solid(new UiRect(0f, 6f, BarWidth, height - 12f), Rgba.Transparent, Root);

                cells = new CellView[columns.Count];
                for (int i = 0; i < columns.Count; i++)
                    cells[i] = new CellView(layer, Root, new UiRect(x[i] + CellPadding, 0f, Math.Max(1f, widths[i] - (2f * CellPadding)), height), columns[i].Align);
            }

            public IUiNode Root { get; }

            public void Bind(TableRow? row, int index)
            {
                Root.Visible = row != null;
                if (row == null)
                    return;

                enabled = row.Enabled;
                stripe.Color = index % 2 == 0 ? UiPalette.Text.WithAlpha(0.025f) : Rgba.Transparent;
                for (int i = 0; i < cells.Length; i++)
                    cells[i].Bind(i < row.Cells.Count ? row.Cells[i] : TableCell.Empty, enabled);
            }

            public void Animate(bool isSelected, bool isHovered, float blend, float deltaTime, IUiPointer? mouse)
            {
                selection += ((isSelected ? 1f : 0f) - selection) * blend;
                hover += ((isHovered ? 1f : 0f) - hover) * blend;
                Rgba accent = enabled ? UiPalette.Accent : UiPalette.TextFaint;
                highlight.Color = accent.WithAlpha(0.08f * Math.Max(selection, hover * HoverStrength));
                bar.Color = accent.WithAlpha(selection);
                foreach (CellView cell in cells)
                    cell.Tick(deltaTime, mouse);
            }

            public (int Column, int Button) ButtonAt(IUiPointer mouse)
            {
                for (int i = 0; i < cells.Length; i++)
                {
                    int button = cells[i].ButtonAt(mouse);
                    if (button >= 0)
                        return (i, button);
                }

                return (-1, -1);
            }
        }
    }
}
