using System;
using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class MenuListState
    {
        private const float RepeatDelay = 0.35f;
        private const float RepeatInterval = 0.07f;
        private const float PointerReach = 60f;

        private readonly IMenuListView view;
        private readonly int rowCount;
        private readonly List<MenuEntry> items = new();
        private readonly HandListScroll handScroll = new();
        private readonly PointerPick pick = new(PointerReach);
        private MenuKey? repeatKey;
        private float repeatTimer;

        public MenuListState(IMenuListView view, int rowCount)
        {
            this.view = view;
            this.rowCount = rowCount;
        }

        public int Selected { get; private set; }

        public int First { get; private set; }

        public bool UseVerticalKeys { get; set; } = true;

        public bool UseGaze { get; set; } = true;

        public bool AllowBack { get; set; } = true;

        public bool PlaysSounds { get; set; } = true;

        public MenuEntry? EntryAt(int row) => First + row < items.Count ? items[First + row] : null;

        public void SetItems(IReadOnlyList<MenuEntry> source, int selection)
        {
            items.Clear();
            items.AddRange(source);
            Selected = Math.Clamp(selection, 0, Math.Max(0, items.Count - 1));
            First = 0;
            Refresh(true);
        }

        public void SetItem(int index, MenuEntry item)
        {
            items[index] = item;
            Refresh(false);
        }

        public void Select(int index)
        {
            Selected = Math.Clamp(index, 0, Math.Max(0, items.Count - 1));
            Refresh(false);
        }

        public MenuAction Step(int step) => WithSound(Move(step));

        public MenuAction HandleInput(float deltaTime, IPointer mouse) => WithSound(ReadInput(deltaTime, mouse));

        public MenuAction HandlePointerInput(float deltaTime, IPointer mouse) => WithSound(AllowBack && MenuKeys.GestureBack() ? MenuAction.Back : ReadPointer(deltaTime, mouse));

        public MenuAction HandleGazeInput()
        {
            EyeControl.Listen();
            return WithSound(AllowBack && MenuKeys.GestureBack() ? MenuAction.Back : ReadGaze());
        }

        private MenuAction WithSound(MenuAction action)
        {
            SoundCue? cue = action switch
            {
                MenuAction.Moved or MenuAction.Decrease or MenuAction.Increase => SoundCue.MenuMove,
                MenuAction.Confirmed => SoundCue.MenuConfirm,
                MenuAction.Back => SoundCue.MenuBack,
                _ => null,
            };
            if (PlaysSounds && cue is SoundCue heard)
                HubServices.Sounds.Play(heard);
            return action;
        }

        private MenuAction ReadInput(float deltaTime, IPointer mouse)
        {
            if (UseGaze)
                EyeControl.Listen();
            if (AllowBack && MenuKeys.Back())
                return MenuAction.Back;
            if (MenuKeys.Confirm() || HubServices.Keys.Down(MenuKey.Space))
                return items.Count > 0 ? MenuAction.Confirmed : MenuAction.None;

            MenuAction action = ReadGaze();
            if (action == MenuAction.None)
                action = ReadPointer(deltaTime, mouse);
            return action == MenuAction.None ? ReadArrows(deltaTime) : action;
        }

        private MenuAction ReadGaze() => EyeControl.Take() switch
        {
            GazeAction.Previous => Move(-1),
            GazeAction.Next => Move(1),
            GazeAction.Open when items.Count > 0 => MenuAction.Confirmed,
            _ => MenuAction.None,
        };

        private MenuAction ReadArrows(float deltaTime)
        {
            MenuKey? key = HeldArrow();
            bool pressed = key != repeatKey;
            repeatTimer = pressed ? RepeatDelay : repeatTimer - deltaTime;
            repeatKey = key;
            if (!pressed)
            {
                if (repeatTimer > 0f)
                    return MenuAction.None;

                repeatTimer = RepeatInterval;
            }

            return key switch
            {
                MenuKey.Up => Move(-1),
                MenuKey.Down => Move(1),
                MenuKey.Left => MenuAction.Decrease,
                MenuKey.Right => MenuAction.Increase,
                _ => MenuAction.None,
            };
        }

        private MenuKey? HeldArrow()
        {
            if (UseVerticalKeys && MenuKeys.Up(true))
                return MenuKey.Up;
            if (UseVerticalKeys && MenuKeys.Down(true))
                return MenuKey.Down;
            if (MenuKeys.Left(true))
                return MenuKey.Left;
            return MenuKeys.Right(true) ? MenuKey.Right : null;
        }

        private MenuAction Move(int step)
        {
            if (items.Count < 2)
                return MenuAction.None;

            Selected = (Selected + step + items.Count) % items.Count;
            Refresh(false);
            return MenuAction.Moved;
        }

        private MenuAction ReadPointer(float deltaTime, IPointer mouse)
        {
            (bool above, bool below) = view.PointsBeyond(mouse);
            int scroll = handScroll.Tick(deltaTime, above && First > 0, below && First + rowCount < items.Count);
            if (scroll != 0)
            {
                Selected = scroll < 0 ? First - 1 : First + rowCount;
                Refresh(false);
                return MenuAction.Moved;
            }

            if (mouse.Scroll != 0f && view.IsUnder(mouse))
                return Move(mouse.Scroll > 0f ? -1 : 1);

            pick.Clear();
            for (int row = 0; row < rowCount && First + row < items.Count; row++)
                pick.Offer(First + row, view.DistanceTo(row, mouse));
            if (pick.Index < 0)
                return MenuAction.None;

            if (mouse.Pressed)
            {
                Selected = pick.Index;
                return MenuAction.Confirmed;
            }

            if (!mouse.Moved || Selected == pick.Index)
                return MenuAction.None;

            Selected = pick.Index;
            return MenuAction.Moved;
        }

        private void Refresh(bool snap)
        {
            First = Math.Clamp(First, Math.Max(0, Selected - rowCount + 1), Selected);
            view.Refresh(snap);
        }
    }
}
