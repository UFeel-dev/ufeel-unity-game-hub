using System.Collections.Generic;

namespace GameHub.Common
{
    public interface IUiMenuList : IMenuList
    {
        void Place(UiRect rect);

        void SetItems(IReadOnlyList<MenuEntry> items, int selected);

        void SelectItem(int index);

        void Tick(float deltaTime);
    }
}
