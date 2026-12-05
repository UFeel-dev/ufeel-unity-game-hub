using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Common
{
    public interface IUiLayer
    {
        Vector2 Size { get; }

        IUiPointer Mouse { get; }

        IHubUi Hub { get; }

        IUiNode Group(UiRect rect, bool clip = false, IUiNode? parent = null);

        IUiBox Solid(UiRect rect, Rgba color, IUiNode? parent = null);

        IUiBox Rounded(UiRect rect, Rgba color, float radius, IUiNode? parent = null);

        IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, IUiNode? parent = null);

        IUiIcon Icon(UiRect rect, UiIcon icon, Rgba color, IUiNode? parent = null);

        IUiTable Table(UiRect rect, IReadOnlyList<TableColumn> columns, float rowHeight, bool showHeader = true, IUiNode? parent = null);

        IUiChipGrid ChipGrid(UiRect rect, IReadOnlyList<ChipSection> sections, int columns, float chipHeight = 38f, IUiNode? parent = null);

        IUiButton Button(string text, float fontSize = UiType.Tiny, IUiNode? parent = null);

        IUiMenuList MenuList(UiRect rect, int visibleRows, float rowHeight, float labelSize);

        IUiGazeMarker GazeMarker();

        IKeyBar KeyBar();

        IScrim Scrim(float opacity);

        void Close();
    }
}
