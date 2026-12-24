using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GameHub.Common;

namespace GameHub.Hub
{
    public sealed class DoorMenu
    {
        private const int MaxDigits = 3;
        private const string RootTitle = "Rooms";
        private const string BackLabel = "Back";
        private const string InProgressCaption = "In progress";
        private const string RoomSeparator = "      ";
        private const float InProgressPlateAlpha = 0.4f;

        private readonly IDoorMenuView view;
        private readonly IReadOnlyList<HubDoor> doors;
        private readonly Action<HubDoor, bool> chosen;
        private readonly List<DoorCategory<HubDoor>> categories = new();
        private DoorCategory<HubDoor>? openCategory;
        private string typed = string.Empty;

        /// <param name="chosen">Called with the door to go to, and whether the player walks there by itself.</param>
        public DoorMenu(IDoorMenuView view, IReadOnlyList<HubDoor> doors, Action<HubDoor, bool> chosen)
        {
            this.view = view;
            this.doors = doors;
            this.chosen = chosen;
            categories = CategoriesOf(doors);
            ShowRoot(0);
        }

        public bool IsInCategory => openCategory != null;

        public bool IsTyping => typed.Length > 0;

        public bool CanGoBack => IsInCategory || IsTyping;

        public static int RowsFor(IReadOnlyList<HubDoor> doors)
        {
            List<DoorCategory<HubDoor>> categories = CategoriesOf(doors);
            return categories.Select(category => category.Doors.Count + 1).Append(categories.Count).Max();
        }

        public void Handle(MenuAction action, bool handsFree)
        {
            switch (action)
            {
                case MenuAction.Confirmed when IsTyping:
                    GoToTyped();
                    break;
                case MenuAction.Confirmed:
                case MenuAction.Increase when !IsInCategory:
                    ConfirmSelection(handsFree);
                    break;
                case MenuAction.Back when IsTyping:
                    SetTyped(string.Empty);
                    break;
                case MenuAction.Back:
                case MenuAction.Decrease:
                    CloseCategory();
                    break;
            }
        }

        public void Type(int digit)
        {
            if (typed.Length < MaxDigits)
                SetTyped(typed + digit.ToString(CultureInfo.InvariantCulture));
        }

        public void Erase()
        {
            if (IsTyping)
                SetTyped(typed[..^1]);
        }

        private static List<DoorCategory<HubDoor>> CategoriesOf(IReadOnlyList<HubDoor> doors)
        {
            List<DoorCategory<HubDoor>> categories = new();
            foreach (HubDoor door in doors.Where(door => door.HasRoom).OrderBy(door => door.Id))
            {
                DoorCategory<HubDoor>? category = categories.Find(existing => existing.Name == door.Category);
                if (category == null)
                {
                    category = new DoorCategory<HubDoor>(door.Category);
                    categories.Add(category);
                }

                category.Doors.Add(door);
            }

            return categories;
        }

        private void ConfirmSelection(bool handsFree)
        {
            int index = view.Selected;
            if (openCategory == null)
            {
                if (index < categories.Count)
                    ShowCategory(categories[index], 0);
            }
            else if (index < openCategory.Doors.Count)
            {
                chosen(openCategory.Doors[index], handsFree);
            }
            else
            {
                CloseCategory();
            }
        }

        private void ShowRoot(int selected)
        {
            openCategory = null;
            view.Show(RootTitle, categories.ConvertAll(category => new MenuEntry(category.Name, string.Empty, string.Join(RoomSeparator, category.Doors.Select(door => door.Room)))), selected);
        }

        private void ShowCategory(DoorCategory<HubDoor> category, int selected)
        {
            openCategory = category;
            List<MenuEntry> entries = category.Doors.ConvertAll(door => new MenuEntry(
                door.Room,
                door.Number.ToString(CultureInfo.InvariantCulture),
                door.IsInProgress ? InProgressCaption : string.Empty,
                plate: door.Color.WithAlpha(door.IsInProgress ? InProgressPlateAlpha : 1f)));
            entries.Add(new MenuEntry(BackLabel));
            view.Show(category.Name, entries, selected);
        }

        private void CloseCategory()
        {
            if (openCategory != null)
                ShowRoot(categories.IndexOf(openCategory));
        }

        private void SetTyped(string value)
        {
            typed = value;
            if (IsTyping)
                Reveal(int.Parse(typed, NumberStyles.None, CultureInfo.InvariantCulture));

            view.ShowNumber(typed, false);
        }

        private void Reveal(int number)
        {
            foreach (DoorCategory<HubDoor> category in categories)
            {
                int index = category.Doors.FindIndex(door => door.Number == number);
                if (index < 0)
                    continue;

                if (category == openCategory)
                    view.SelectRow(index);
                else
                    ShowCategory(category, index);
                return;
            }
        }

        private void GoToTyped()
        {
            int number = int.Parse(typed, NumberStyles.None, CultureInfo.InvariantCulture);
            typed = string.Empty;
            HubDoor? door = doors.FirstOrDefault(door => door.Number == number);
            view.ShowNumber(door != null ? string.Empty : number.ToString(CultureInfo.InvariantCulture), door == null);
            if (door != null)
                chosen(door, false);
        }
    }
}
