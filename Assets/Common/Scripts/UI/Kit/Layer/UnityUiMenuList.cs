using System.Collections.Generic;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class UnityUiMenuList : IUiMenuList
    {
        private readonly RectTransform area;
        private readonly MenuList list;

        public UnityUiMenuList(RectTransform area, MenuList list)
        {
            this.area = area;
            this.list = list;
        }

        public int Selected => list.Selected;

        public bool AllowBack { get => list.AllowBack; set => list.AllowBack = value; }

        public void Place(UiRect rect) => UnityUiNode.Place(area, rect);

        public void SetItem(int index, MenuEntry item) => list.SetItem(index, item);

        public void SetItems(IReadOnlyList<MenuEntry> items, int selected) => list.SetItems(items, selected);

        public void SelectItem(int index) => list.Select(index);

        public MenuAction HandleInput(float deltaTime, IPointer mouse) => list.HandleInput(deltaTime, (PointerInput)mouse);

        public void Tick(float deltaTime) => list.Tick(deltaTime);
    }
}
