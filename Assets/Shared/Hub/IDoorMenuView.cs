using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Hub
{
    public interface IDoorMenuView
    {
        int Selected { get; }

        void Show(string title, IReadOnlyList<MenuEntry> entries, int selected);

        void SelectRow(int index);

        void ShowNumber(string number, bool isMissing);
    }
}
