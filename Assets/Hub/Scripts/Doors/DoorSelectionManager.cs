using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public sealed class DoorSelectionManager : MonoBehaviour, IDoorMenuView, IDoorStage
    {
        [SerializeField] private CarouselRotator carouselRotator;
        [SerializeField] private Transform doorHoldersParent;
        [SerializeField] private Transform? stairsRoot;

        private readonly Dictionary<int, DoorIdentifier> holders = new();
        private readonly Dictionary<int, HubDoor> doors = new();
        private readonly PointerInput mouse = new();

        private DoorPicker picker;
        private DoorMenu menu;
        private DoorSelection selection;
        private HubStairs? stairs;
        private CharacterController? rider;
        private DoorTrigger? labelledTrigger;
        private string? enterLabel;

        int IDoorMenuView.Selected => picker.List.Selected;

        bool IDoorStage.IsRotating => carouselRotator.IsRotatingToTarget;

        bool IDoorStage.AreStairsHidden => stairs == null || stairs.IsHidden;

        bool IDoorStage.AreStairsRaised => stairs == null || stairs.IsRaised;

        private static HubDoor ToShared(DoorIdentifier door)
        {
            door.TryGetComponent(out DoorReferences? references);
            Color color = references != null && references.Controller != null ? references.Controller.DoorColor : Color.white;
            bool inProgress = references != null && references.Trigger != null && references.Trigger.IsInProgress;
            return new HubDoor(door.DoorId, door.Number, door.DoorName ?? string.Empty, new Rgba(color.r, color.g, color.b), inProgress);
        }

        private void Awake()
        {
            foreach (Transform child in doorHoldersParent)
            {
                if (!child.TryGetComponent(out DoorIdentifier door))
                    continue;

                holders.Add(door.DoorId, door);
                doors.Add(door.DoorId, ToShared(door));
            }

            List<HubDoor> all = doors.Values.ToList();
            picker = new DoorPicker(UiKit.Shared, transform, DoorMenu.RowsFor(all));
            menu = new DoorMenu(this, all, GoTo);
            selection = new DoorSelection(this);
            if (stairsRoot != null)
                stairs = new HubStairs(stairsRoot);
        }

        private void Update()
        {
            stairs?.Tick(Time.deltaTime, Rider());
            selection.Tick();
            bool visible = SceneLoader.IsHubActive;
            picker.SetVisible(visible);
            if (!visible)
                return;

            float deltaTime = Time.unscaledDeltaTime;
            if (UiFocus.IsFree)
                HandControl.Listen();

            mouse.Tick();
            bool walking = SceneLoader.Instance != null && SceneLoader.Instance.IsWalkingIn;
            bool usingMenu = CursorState.Lock != CursorLockMode.Locked;
            picker.List.UseVerticalKeys = usingMenu;
            picker.List.UseGaze = !walking;
            picker.Tick(deltaTime, usingMenu || EyeControl.IsOn || HandControl.IsAwake);
            picker.SetHints(usingMenu, menu.IsInCategory, EyeControl.IsOn, GameSettings.HandControl, CurrentEnterLabel());
            picker.SetGaze(EyeControl.IsOn, walking);

            if (!UiFocus.IsFree)
                return;

            if (KeyBinds.Down(KeyAction.EyeControl))
                GameSettings.ToggleEyeControl();
            if (KeyBinds.Down(KeyAction.HandControl))
                GameSettings.ToggleHandControl();

            picker.List.AllowBack = menu.CanGoBack;
            HandleDigits();
            if (!walking)
                menu.Handle(picker.List.HandleGazeInput(), true);

            if (usingMenu)
                menu.Handle(picker.List.HandleInput(deltaTime, mouse), HandControl.Pressed);
            else if (HandControl.IsAwake)
                menu.Handle(picker.List.HandlePointerInput(deltaTime, mouse), HandControl.Pressed);
            else if (menu.IsTyping && MenuKeys.Confirm())
                menu.Handle(MenuAction.Confirmed, false);
            else if (menu.IsTyping && MenuKeys.Back())
                menu.Handle(MenuAction.Back, false);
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
                DoorIdentifier? door = labelledTrigger != null ? labelledTrigger.GetComponentInParent<DoorIdentifier>() : null;
                enterLabel = door != null ? doors[door.DoorId].EnterLabel : null;
            }

            return enterLabel;
        }

        private void HandleDigits()
        {
            for (int digit = 0; digit <= 9; digit++)
            {
                if (LayoutInput.GetKeyDown(KeyCode.Alpha0 + digit) || LayoutInput.GetKeyDown(KeyCode.Keypad0 + digit))
                    menu.Type(digit);
            }

            if (LayoutInput.GetKeyDown(KeyCode.Backspace))
                menu.Erase();
        }

        private void GoTo(HubDoor door, bool walkIn)
        {
            selection.Select(door.Id);
            if (SceneLoader.Instance == null)
                return;

            SceneLoader.Instance.StopWalking();
            if (walkIn && !door.IsInProgress && holders[door.Id].TryGetComponent(out DoorReferences references) && references.Trigger != null &&
                Rider() is { } body && body.TryGetComponent(out FirstPersonController player))
            {
                SceneLoader.Instance.WalkIn(player, references.Trigger, () => selection.IsReady(door.Id));
            }
        }

        private DoorChainController? Chain(int door) => holders[door].GetComponentInChildren<DoorChainController>();

        void IDoorMenuView.Show(string title, IReadOnlyList<MenuEntry> entries, int selected) => picker.Show(title, entries, selected);

        void IDoorMenuView.SelectRow(int index) => picker.List.Select(index);

        void IDoorMenuView.ShowNumber(string number, bool isMissing)
        {
            string footer = isMissing ? $"<color=#{Theme.Hex(Theme.Danger)}>No door {number}</color>" : $"Door <b>{number}</b>";
            picker.SetFooter(number.Length > 0 ? footer : string.Empty);
        }

        void IDoorStage.RotateTo(int door) => carouselRotator.RotateToDoor(door);

        void IDoorStage.Lower(int door)
        {
            if (Chain(door) is { } chain)
                chain.Extend();
        }

        void IDoorStage.Lift(int door)
        {
            if (Chain(door) is { } chain)
                chain.Retract();
        }

        void IDoorStage.MoveStairs(bool up)
        {
            if (up)
                stairs?.Rise();
            else
                stairs?.Sink();
        }

        void IDoorStage.UnloadRoom()
        {
            if (SceneLoader.Instance != null)
                SceneLoader.Instance.UnloadPendingRoom();
        }
    }
}
