using System.Collections.Generic;

namespace GameHub.Common
{
    public interface IListScreen
    {
        IMenuList List { get; }

        void Show(string heading, IReadOnlyList<MenuEntry> entries, int selected);

        void SetVisible(bool visible);

        void SetFooter(string text);

        void SetHeaderText(string text);

        void Hide();

        void Tick(float deltaTime);
    }
}
