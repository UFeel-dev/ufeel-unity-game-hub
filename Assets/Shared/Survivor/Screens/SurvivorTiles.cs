using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorTiles
    {
        public const float Height = 48f;

        private const float FigureGap = 44f;
        private const float UnitGap = 7f;

        public static List<IUiNode> Add(IUiLayer layer, UiRect area, IReadOnlyList<(string Caption, string Value, Rgba Tint)> tiles, IUiNode? parent = null, float leadSize = UiType.Body)
        {
            List<IUiNode> nodes = new();
            float x = area.X;
            for (int i = 0; i < tiles.Count; i++)
            {
                if (tiles[i].Value is "" or "-")
                    continue;

                float size = i == 0 ? leadSize : UiType.Body;
                IUiText value = layer.Text(default, size, true, TextAlign.BottomLeft, tiles[i].Tint, parent);
                value.Text = tiles[i].Value;
                float valueWidth = value.Measure(value.Text).X;
                value.Rect = new UiRect(x, area.Y, valueWidth + 2f, Height);
                nodes.Add(value);
                x += valueWidth;

                string caption = tiles[i].Caption;
                if (caption.Length > 0)
                {
                    IUiText unit = layer.Text(default, UiType.Body, false, TextAlign.BottomLeft, UiPalette.TextDim, parent);
                    unit.Text = caption;
                    float unitWidth = unit.Measure(caption).X;
                    unit.Rect = new UiRect(x + UnitGap, area.Y - (size > UiType.Body ? 3f : 0f), unitWidth + 2f, Height);
                    nodes.Add(unit);
                    x += UnitGap + unitWidth;
                }

                x += FigureGap;
            }

            return nodes;
        }
    }
}
