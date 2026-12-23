using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public class DoorSelectionManager : MonoBehaviour
    {
        private const int MaxDigits = 3;
        private const string CategorySeparator = " - ";
        private const string OtherCategory = "Other";
        private const string RootTitle = "Rooms";
        private const string BackLabel = "Back";
        private const string InProgressCaption = "In progress";
        private const string RoomSeparator = "      ";
        private const float InProgressPlateAlpha = 0.4f;

        [SerializeField] private CarouselRotator carouselRotator;
        [SerializeField] private Transform doorHoldersParent;
        [SerializeField] private Transform? stairsRoot;

        private readonly List<DoorCategory<DoorIdentifier>> categories = new();
        private readonly List<MenuEntry> entries = new();
        private readonly PointerInput mouse = new();

        private DoorPicker picker;
        private HubStairs? stairs;
        private CharacterController? rider;
        private DoorCategory<DoorIdentifier>? openCategory;
        private DoorChainController? loweredChain;
        private Coroutine? lowering;
        private string typed = string.Empty;
        private string? notice;
        private DoorTrigger? labelledTrigger;
        private string? enterLabel;

        private static (string Category, string Room) SplitName(string doorName)
        {
            int separator = doorName.IndexOf(CategorySeparator, StringComparison.Ordinal);
            return separator < 0
                ? (OtherCategory, doorName)
                : (doorName[..separator], doorName[(separator + CategorySeparator.Length)..]);
        }

        private static Color DoorColor(DoorIdentifier door)
        {
            return door.TryGetComponent(out DoorReferences references) && references.Controller != null ? references.Controller.DoorColor : Color.white;
        }

        private static bool IsInProgress(DoorIdentifier door)
        {
            return door.TryGetComponent(out DoorReferences references) && references.Trigger != null && references.Trigger.IsInProgress;
        }

        private static string? EnterLabel(DoorTrigger? trigger)
        {
            if (trigger == null || trigger.IsInProgress)
                return null;

            DoorIdentifier? door = trigger.GetComponentInParent<DoorIdentifier>();
            return door != null && !string.IsNullOrEmpty(door.DoorName) ? $"Enter {SplitName(door.DoorName).Room}" : "Enter";
        }

        private void Awake()
        {
            BuildCategories();
            int rows = categories.Count;
            foreach (DoorCategory<DoorIdentifier> category in categories)
                rows = Math.Max(rows, category.Doors.Count + 1);

            picker = new DoorPicker(UiKit.Shared, transform, rows);
            ShowRoot(0);
            if (stairsRoot != null)
                stairs = new HubStairs(stairsRoot);
        }

        private void Update()
        {
            stairs?.Tick(Time.deltaTime, Rider());
            bool visible = SceneLoader.IsHubActive;
            picker.SetVisible(visible);
            if (!visible)
                return;

            float deltaTime = Time.unscaledDeltaTime;
            if (UiFocus.IsFree)
                HandControl.Listen();

            mouse.Tick();
            bool walking = SceneLoader.Instance != null && SceneLoader.Instance.IsWalkingIn;
            bool usingMenu = Cursor.lockState != CursorLockMode.Locked;
            picker.List.UseVerticalKeys = usingMenu;
            picker.List.UseGaze = !walking;
            picker.Tick(deltaTime, usingMenu || EyeControl.IsOn || HandControl.IsAwake);
            picker.SetHints(usingMenu, openCategory != null, EyeControl.IsOn, GameSettings.HandControl, CurrentEnterLabel());
            picker.SetGaze(EyeControl.IsOn, walking);

            if (!UiFocus.IsFree)
                return;

            if (KeyBinds.Down(KeyAction.EyeControl))
                GameSettings.ToggleEyeControl();
            if (KeyBinds.Down(KeyAction.HandControl))
                GameSettings.ToggleHandControl();

            picker.List.AllowBack = openCategory != null || typed.Length > 0;
            HandleDigits();
            if (!walking)
                HandleMenu(picker.List.HandleGazeInput(), true);

            if (usingMenu)
                HandleMenu(picker.List.HandleInput(deltaTime, mouse), HandControl.Pressed);
            else if (HandControl.IsAwake)
                HandleMenu(picker.List.HandlePointerInput(deltaTime, mouse), HandControl.Pressed);
            else if (typed.Length > 0 && MenuKeys.Confirm())
                GoToTyped();
            else if (typed.Length > 0 && MenuKeys.Back())
                SetTyped(string.Empty);
        }

        private CharacterController? Rider()
        {
            if (rider == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag(Tags.Player);
                if (player != null)
                    player.TryGetComponent(out rider);
            }

            return rider;
        }

        private string? CurrentEnterLabel()
        {
            if (DoorTrigger.InRange != labelledTrigger)
            {
                labelledTrigger = DoorTrigger.InRange;
                enterLabel = EnterLabel(labelledTrigger);
            }

            return enterLabel;
        }

        private void HandleMenu(MenuAction action, bool handsFree)
        {
            switch (action)
            {
                case MenuAction.Confirmed when typed.Length > 0:
                    GoToTyped();
                    break;
                case MenuAction.Confirmed:
                case MenuAction.Increase when openCategory == null:
                    ConfirmSelection(handsFree);
                    break;
                case MenuAction.Back when typed.Length > 0:
                    SetTyped(string.Empty);
                    break;
                case MenuAction.Back:
                case MenuAction.Decrease:
                    CloseCategory();
                    break;
            }
        }

        private void ConfirmSelection(bool handsFree)
        {
            if (entries.Count == 0)
                return;

            int index = picker.List.Selected;
            if (openCategory == null)
                ShowCategory(categories[index], 0);
            else if (index < openCategory.Doors.Count)
                GoTo(openCategory.Doors[index], handsFree);
            else
                CloseCategory();
        }

        private void BuildCategories()
        {
            List<DoorIdentifier> doors = new();
            foreach (Transform child in doorHoldersParent)
            {
                if (child.TryGetComponent(out DoorIdentifier identifier) && !string.IsNullOrEmpty(identifier.DoorName))
                    doors.Add(identifier);
            }

            doors.Sort((left, right) => left.DoorId.CompareTo(right.DoorId));
            foreach (DoorIdentifier door in doors)
            {
                string name = SplitName(door.DoorName).Category;
                DoorCategory<DoorIdentifier>? category = categories.Find(existing => existing.Name == name);
                if (category == null)
                {
                    category = new DoorCategory<DoorIdentifier>(name);
                    categories.Add(category);
                }

                category.Doors.Add(door);
            }
        }

        private void ShowRoot(int selected)
        {
            openCategory = null;
            entries.Clear();
            foreach (DoorCategory<DoorIdentifier> category in categories)
            {
                List<string> rooms = category.Doors.ConvertAll(door => SplitName(door.DoorName).Room);
                entries.Add(new MenuEntry(category.Name, string.Empty, string.Join(RoomSeparator, rooms)));
            }

            picker.Show(RootTitle, entries, selected);
        }

        private void ShowCategory(DoorCategory<DoorIdentifier> category, int selected)
        {
            openCategory = category;
            entries.Clear();
            foreach (DoorIdentifier door in category.Doors)
            {
                bool inProgress = IsInProgress(door);
                Color color = DoorColor(door);
                Rgba plate = new(color.r, color.g, color.b, inProgress ? InProgressPlateAlpha : 1f);
                string caption = inProgress ? InProgressCaption : string.Empty;
                entries.Add(new MenuEntry(SplitName(door.DoorName).Room, door.Number.ToString(CultureInfo.InvariantCulture), caption, plate: plate));
            }

            entries.Add(new MenuEntry(BackLabel));
            picker.Show(category.Name, entries, selected);
        }

        private void CloseCategory()
        {
            if (openCategory != null)
                ShowRoot(categories.IndexOf(openCategory));
        }

        private void HandleDigits()
        {
            for (int digit = 0; digit <= 9; digit++)
            {
                bool pressed = LayoutInput.GetKeyDown(KeyCode.Alpha0 + digit) || LayoutInput.GetKeyDown(KeyCode.Keypad0 + digit);
                if (pressed && typed.Length < MaxDigits)
                    SetTyped(typed + digit.ToString(CultureInfo.InvariantCulture));
            }

            if (typed.Length > 0 && LayoutInput.GetKeyDown(KeyCode.Backspace))
                SetTyped(typed[..^1]);
        }

        private void SetTyped(string value)
        {
            typed = value;
            notice = null;
            if (int.TryParse(typed, NumberStyles.None, CultureInfo.InvariantCulture, out int number))
                Reveal(number);

            RefreshFooter();
        }

        private void Reveal(int number)
        {
            foreach (DoorCategory<DoorIdentifier> category in categories)
            {
                int index = category.Doors.FindIndex(door => door.Number == number);
                if (index < 0)
                    continue;

                if (category == openCategory)
                    picker.List.Select(index);
                else
                    ShowCategory(category, index);
                return;
            }
        }

        private void GoToTyped()
        {
            int number = int.Parse(typed, NumberStyles.None, CultureInfo.InvariantCulture);
            typed = string.Empty;
            DoorIdentifier? door = FindDoor(number);
            if (door != null)
                GoTo(door, false);
            else
                notice = $"<color=#{Theme.Hex(Theme.Danger)}>No door {number}</color>";

            RefreshFooter();
        }

        private void RefreshFooter()
        {
            picker.SetFooter(typed.Length > 0 ? $"Door <b>{typed}</b>" : notice ?? string.Empty);
        }

        private DoorIdentifier? FindDoor(int number)
        {
            foreach (Transform child in doorHoldersParent)
            {
                if (child.TryGetComponent(out DoorIdentifier identifier) && identifier.Number == number)
                    return identifier;
            }

            return null;
        }

        private void GoTo(DoorIdentifier door, bool walkIn)
        {
            if (lowering != null)
                StopCoroutine(lowering);

            DoorChainController? chain = door.GetComponentInChildren<DoorChainController>();
            lowering = StartCoroutine(Select(door, chain));
            if (SceneLoader.Instance == null)
                return;

            SceneLoader.Instance.StopWalking();
            if (walkIn && !IsInProgress(door) && door.TryGetComponent(out DoorReferences references) && references.Trigger != null &&
                Rider() is { } body && body.TryGetComponent(out FirstPersonController player))
            {
                SceneLoader.Instance.WalkIn(player, references.Trigger, () => loweredChain == chain && (stairs == null || stairs.IsRaised));
            }
        }

        private IEnumerator Select(DoorIdentifier door, DoorChainController? chain)
        {
            if (loweredChain != null && loweredChain != chain)
            {
                loweredChain.Retract();
                loweredChain = null;
                if (SceneLoader.Instance != null)
                    SceneLoader.Instance.UnloadPendingRoom();

                if (stairs != null)
                {
                    stairs.Sink();
                    yield return new WaitUntil(() => stairs.IsHidden);
                }
            }

            carouselRotator.RotateToDoor(door.DoorId);
            yield return new WaitUntil(() => !carouselRotator.IsRotatingToTarget);
            lowering = null;
            if (chain == null)
                yield break;

            chain.Extend();
            loweredChain = chain;
            if (stairs != null)
                stairs.Rise();
        }
    }
}
