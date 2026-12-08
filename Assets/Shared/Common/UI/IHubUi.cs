using System.Collections.Generic;

namespace GameHub.Common
{
    public interface IHubUi
    {
        object ChevronIcon { get; }

        object PlayIcon { get; }

        object ResetIcon { get; }

        object CheckedIcon { get; }

        object UncheckedIcon { get; }

        IScrim Scrim(float opacity);

        IListScreen ListScreen(string name, int rows, float width = 640f, float headerHeight = 0f);

        IKeyBar KeyBar();

        ITabStrip TabStrip(IListScreen screen, float height, IReadOnlyList<string> names);

        string Bold(string text);

        /// <summary>Shows the cursor and returns the state to restore.</summary>
        object CaptureCursor();

        void RestoreCursor(object state);
    }
}
