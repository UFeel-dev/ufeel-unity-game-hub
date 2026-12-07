using System.Collections.Generic;

namespace GameHub.Common
{
    public static class UiLayerWidgets
    {
        public static IUiTable Table(this IUiLayer layer, UiRect rect, IReadOnlyList<TableColumn> columns, float rowHeight, bool showHeader = true, IUiNode? parent = null)
        {
            return new UiTable(layer, rect, columns, rowHeight, showHeader, parent);
        }

        public static IUiChipGrid ChipGrid(this IUiLayer layer, UiRect rect, IReadOnlyList<ChipSection> sections, int columns, float chipHeight = 38f, IUiNode? parent = null)
        {
            return new UiChipGrid(layer, rect, sections, columns, chipHeight, parent);
        }

        public static IUiButton Button(this IUiLayer layer, string text, float fontSize = UiType.Tiny, IUiNode? parent = null)
        {
            return new UiButton(layer, text, fontSize, parent);
        }
    }
}
