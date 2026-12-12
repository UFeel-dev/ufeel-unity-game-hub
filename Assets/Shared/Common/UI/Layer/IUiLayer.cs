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

        IUiDrawing Drawing(UiRect rect, IUiNode? parent = null);

        IUiMenuList MenuList(UiRect rect, int visibleRows, float rowHeight, float labelSize);

        IUiGazeMarker GazeMarker();

        IKeyBar KeyBar();

        IScrim Scrim(float opacity);

        void Close();
    }
}
