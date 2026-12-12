using System;
using System.Collections.Generic;

namespace GameHub.Common
{
    public sealed partial class UiTable
    {
        private sealed class RowView
        {
            private readonly IUiBox rule;
            private readonly IUiBox highlight;
            private readonly IUiBox edge;
            private readonly IUiIcon cursor;
            private readonly CellView[] cells;
            private float selection;
            private float hover;
            private bool enabled = true;

            public RowView(IUiLayer layer, IUiNode parent, float top, float height, float width, float[] x, float[] widths, IReadOnlyList<TableColumn> columns)
            {
                Root = layer.Group(new UiRect(0f, top, width, height), false, parent);
                rule = layer.Solid(new UiRect(0f, height - 1f, width, 1f), Rgba.Transparent, Root);
                highlight = layer.Solid(new UiRect(0f, 0f, width, height - 1f), Rgba.Transparent, Root);
                edge = layer.Solid(new UiRect(0f, 0f, width, 1.5f), Rgba.Transparent, Root);
                cursor = layer.Icon(new UiRect(-CursorSize + 4f, (height - CursorSize) / 2f, CursorSize, CursorSize), UiSkin.Current.MarkerIcon, Rgba.Transparent, Root);

                cells = new CellView[columns.Count];
                for (int i = 0; i < columns.Count; i++)
                    cells[i] = new CellView(layer, Root, new UiRect(x[i] + CellPadding, 0f, Math.Max(1f, widths[i] - (2f * CellPadding)), height), columns[i].Align);
            }

            public IUiNode Root { get; }

            public void Bind(TableRow? row)
            {
                Root.Visible = row != null;
                if (row == null)
                    return;

                enabled = row.Enabled;
                rule.Color = UiPalette.Text.WithAlpha(0.045f);
                for (int i = 0; i < cells.Length; i++)
                    cells[i].Bind(i < row.Cells.Count ? row.Cells[i] : TableCell.Empty, enabled);
            }

            public void Animate(bool isSelected, bool isHovered, float blend, float deltaTime, IUiPointer? mouse)
            {
                selection += ((isSelected ? 1f : 0f) - selection) * blend;
                hover += ((isHovered ? 1f : 0f) - hover) * blend;
                UiSkin skin = UiSkin.Current;
                Rgba accent = enabled ? skin.Accent : UiPalette.TextFaint;
                bool banded = skin.Panel == UiPanelShape.Chamfered;
                highlight.Color = accent.WithAlpha((banded ? 0.2f : 0.07f) * Math.Max(selection, hover * HoverStrength));
                edge.Color = banded ? accent.WithAlpha(0.75f * selection) : Rgba.Transparent;
                cursor.Color = accent.WithAlpha(selection);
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
