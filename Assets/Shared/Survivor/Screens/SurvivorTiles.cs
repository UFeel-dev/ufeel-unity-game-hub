using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorTiles
    {
        public const float Height = 72f;

        public static List<IUiNode> Add(IUiLayer layer, UiRect area, IReadOnlyList<(string Caption, string Value, Rgba Tint)> tiles, IUiNode? parent = null)
        {
            List<IUiNode> nodes = new();
            float tileWidth = area.Width / tiles.Count;
            for (int i = 0; i < tiles.Count; i++)
            {
                IUiBox tile = layer.Rounded(new UiRect(area.X + (i * tileWidth) + 4f, area.Y, tileWidth - 8f, Height), new Rgba(UiPalette.Text, 0.04f), 12f, parent);
                IUiText value = layer.Text(new UiRect(0f, 4f, tileWidth - 8f, 40f), UiType.Heading, true, TextAlign.Center, tiles[i].Tint, tile);
                value.Text = tiles[i].Value;
                IUiText caption = layer.Text(new UiRect(0f, 42f, tileWidth - 8f, 24f), UiType.Tiny, false, TextAlign.Center, UiPalette.TextDim, tile);
                caption.Text = tiles[i].Caption.ToUpperInvariant();
                nodes.Add(tile);
            }

            return nodes;
        }
    }
}
