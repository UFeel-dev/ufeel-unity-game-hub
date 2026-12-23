using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class MenuList : IMenuList
    {
        private const float RepeatDelay = 0.35f;
        private const float RepeatInterval = 0.07f;
        private const float AnimationSpeed = 18f;
        private const float CursorSize = 22f;
        private const float TextInset = 22f;
        private const float SelectedShift = 6f;
        private const float LineHeight = 1.25f;
        private const float IconSize = 26f;
        private const float IconGap = 12f;
        private const float RightColumn = 140f;
        private static readonly Vector2 PlateSize = new(36f, 50f);

        private readonly RectTransform area;
        private readonly List<Row> rows = new();
        private readonly List<MenuEntry> items = new();

        private readonly HandListScroll handScroll = new();
        private readonly PointerPick pick = new(60f);

        private int windowStart;
        private int repeatDirection;
        private float repeatTimer;

        public MenuList(UiKit kit, RectTransform area, int visibleRows, float rowHeight, float labelSize)
        {
            this.area = area;
            for (int i = 0; i < visibleRows; i++)
                rows.Add(new Row(kit, area, i, rowHeight, labelSize));
        }

        public int Selected { get; private set; }

        public bool UseVerticalKeys { get; set; } = true;

        public bool UseGaze { get; set; } = true;

        public bool AllowBack { get; set; } = true;

        public bool PlaysSounds { get; set; } = true;

        public bool GammaBlend { get; set; }

        public UiSkin? Skin { get; set; }

        private UiSkin ActiveSkin => Skin ?? UiSkin.Current;

        public void SetItems(IReadOnlyList<MenuEntry> source, int selection)
        {
            items.Clear();
            for (int i = 0; i < source.Count; i++)
                items.Add(source[i]);
            Selected = items.Count == 0 ? 0 : Mathf.Clamp(selection, 0, items.Count - 1);
            windowStart = 0;
            Refresh(true);
        }

        public void SetItem(int index, MenuEntry item)
        {
            items[index] = item;
            Refresh(false);
        }

        MenuAction IMenuList.HandleInput(float deltaTime, IPointer mouse) => HandleInput(deltaTime, (PointerInput)mouse);

        public MenuAction HandleInput(float deltaTime, PointerInput mouse)
        {
            MenuAction action = ReadInput(deltaTime, mouse);
            Feedback(action);
            return action;
        }

        public MenuAction HandlePointerInput(float deltaTime, PointerInput mouse)
        {
            MenuAction action = AllowBack && MenuKeys.GestureBack() ? MenuAction.Back : HandlePointer(deltaTime, mouse);
            Feedback(action);
            return action;
        }

        public MenuAction HandleGazeInput()
        {
            EyeControl.Listen();
            MenuAction action = AllowBack && MenuKeys.GestureBack() ? MenuAction.Back : ReadGaze();
            Feedback(action);
            return action;
        }

        public void Select(int index)
        {
            if (items.Count == 0)
                return;

            Selected = Mathf.Clamp(index, 0, items.Count - 1);
            Refresh(false);
        }

        public MenuAction Step(int step)
        {
            MenuAction action = Move(step);
            Feedback(action);
            return action;
        }

        public void Tick(float deltaTime)
        {
            float blend = 1f - Mathf.Exp(-AnimationSpeed * deltaTime);
            for (int i = 0; i < rows.Count; i++)
                rows[i].Animate(windowStart + i == Selected, blend, ActiveSkin, GammaBlend);
        }

        private MenuAction ReadInput(float deltaTime, PointerInput mouse)
        {
            if (UseGaze)
                EyeControl.Listen();
            if (AllowBack && MenuKeys.Back())
                return MenuAction.Back;
            if (MenuKeys.Confirm() || LayoutInput.GetKeyDown(KeyCode.Space))
                return items.Count > 0 ? MenuAction.Confirmed : MenuAction.None;

            MenuAction gazeAction = ReadGaze();
            if (gazeAction != MenuAction.None)
                return gazeAction;

            MenuAction pointerAction = HandlePointer(deltaTime, mouse);
            if (pointerAction != MenuAction.None)
                return pointerAction;

            int direction = Direction();
            if (direction == 0)
            {
                repeatDirection = 0;
                return MenuAction.None;
            }

            if (direction != repeatDirection)
            {
                repeatDirection = direction;
                repeatTimer = RepeatDelay;
                return Apply(direction);
            }

            repeatTimer -= deltaTime;
            if (repeatTimer > 0f)
                return MenuAction.None;

            repeatTimer = RepeatInterval;
            return Apply(direction);
        }

        private MenuAction ReadGaze()
        {
            return EyeControl.Take() switch
            {
                GazeAction.Previous => Move(-1),
                GazeAction.Next => Move(1),
                GazeAction.Open when items.Count > 0 => MenuAction.Confirmed,
                _ => MenuAction.None,
            };
        }

        private MenuAction Move(int step)
        {
            if (items.Count < 2)
                return MenuAction.None;

            Selected = (Selected + step + items.Count) % items.Count;
            Refresh(false);
            return MenuAction.Moved;
        }

        private void Feedback(MenuAction action)
        {
            if (!PlaysSounds)
                return;

            switch (action)
            {
                case MenuAction.Moved:
                case MenuAction.Decrease:
                case MenuAction.Increase:
                    GameSounds.Play(SoundCue.MenuMove);
                    break;
                case MenuAction.Confirmed:
                    GameSounds.Play(SoundCue.MenuConfirm);
                    break;
                case MenuAction.Back:
                    GameSounds.Play(SoundCue.MenuBack);
                    break;
            }
        }

        private int Direction()
        {
            if (UseVerticalKeys && MenuKeys.Up(true))
                return 1;
            if (UseVerticalKeys && MenuKeys.Down(true))
                return 2;
            if (MenuKeys.Left(true))
                return 3;
            return MenuKeys.Right(true) ? 4 : 0;
        }

        private MenuAction Apply(int direction)
        {
            return direction switch
            {
                1 => Move(-1),
                2 => Move(1),
                3 => MenuAction.Decrease,
                _ => MenuAction.Increase,
            };
        }

        private MenuAction HandlePointer(float deltaTime, PointerInput mouse)
        {
            (bool above, bool below) = PointsBeyond(mouse);
            int scroll = handScroll.Tick(deltaTime, above && windowStart > 0, below && windowStart + rows.Count < items.Count);
            if (scroll != 0)
            {
                Selected = scroll < 0 ? windowStart - 1 : windowStart + rows.Count;
                Refresh(false);
                return MenuAction.Moved;
            }

            if (mouse.Scroll != 0f && mouse.IsOver(area))
                return Move(mouse.Scroll > 0f ? -1 : 1);

            pick.Clear();
            for (int i = 0; i < rows.Count && windowStart + i < items.Count; i++)
                pick.Offer(windowStart + i, mouse.DistanceTo(rows[i].Rect));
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

        private (bool Above, bool Below) PointsBeyond(PointerInput mouse)
        {
            Rect bounds = area.rect;
            float rowHeight = bounds.height / rows.Count;
            Vector2 local = mouse.LocalIn(area);
            if (!area.gameObject.activeInHierarchy || local.x < bounds.xMin || local.x > bounds.xMax)
                return default;

            return (local.y > bounds.yMax && local.y < bounds.yMax + rowHeight, local.y < bounds.yMin && local.y > bounds.yMin - rowHeight);
        }

        private void Refresh(bool snap)
        {
            if (Selected < windowStart)
                windowStart = Selected;
            else if (Selected >= windowStart + rows.Count)
                windowStart = Selected - rows.Count + 1;

            for (int i = 0; i < rows.Count; i++)
            {
                int index = windowStart + i;
                rows[i].Bind(index < items.Count ? items[index] : null);
                if (snap)
                    rows[i].Animate(index == Selected, 1f, ActiveSkin, GammaBlend);
            }
        }

        private sealed class Row
        {
            private readonly RectTransform content;
            private readonly Image highlight;
            private readonly Image bar;
            private readonly TextMeshProUGUI label;
            private readonly TextMeshProUGUI caption;
            private readonly TextMeshProUGUI detail;
            private readonly Image icon;
            private readonly Image plate;
            private readonly TextMeshProUGUI plateNumber;
            private readonly SpriteLibrary sprites;

            private float selection;
            private bool isEnabled = true;
            private Color plateColor;
            private UiIcon marker;

            public Row(UiKit kit, RectTransform parent, int index, float height, float labelSize)
            {
                sprites = kit.Sprites;
                Rect = UiKit.NewRect("Row", parent);
                UiLayout.Row(Rect, index * height, height);

                highlight = kit.NewSolid("Highlight", Rect, Color.clear);
                UiLayout.Stretch(highlight.rectTransform);
                marker = UiSkin.Current.MarkerIcon;
                bar = UiKit.NewImage("Cursor", Rect, kit.Sprites.Icon(marker) ?? kit.Sprites.Play, Theme.Accent);
                UiLayout.Place(bar.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(CursorSize, CursorSize));
                bar.preserveAspect = true;

                content = UiKit.NewRect("Content", Rect);
                UiLayout.Stretch(content);
                content.offsetMin = new Vector2(TextInset, 0f);
                content.offsetMax = new Vector2(-TextInset, 0f);

                label = kit.NewText("Label", content, labelSize, true, TextAlignmentOptions.MidlineLeft, Theme.Text);
                label.overflowMode = TextOverflowModes.Ellipsis;
                caption = kit.NewText("Caption", content, Theme.Small, false, TextAlignmentOptions.TopLeft, Theme.TextFaint);
                caption.overflowMode = TextOverflowModes.Ellipsis;
                detail = kit.NewText("Detail", content, Theme.Body, true, TextAlignmentOptions.MidlineRight, Theme.TextDim);
                UiLayout.Stretch(detail.rectTransform);
                icon = UiKit.NewImage("Icon", content, kit.Sprites.Solid, Theme.TextDim);
                UiLayout.Place(icon.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(IconSize, IconSize));
                icon.preserveAspect = true;
                plate = kit.NewSolid("Plate", content, Color.white);
                UiLayout.Place(plate.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, PlateSize);
                plateNumber = kit.NewText("Number", plate.rectTransform, Theme.Body, true, TextAlignmentOptions.Center, Theme.Backdrop);
                UiLayout.Stretch(plateNumber.rectTransform);
            }

            public RectTransform Rect { get; }

            public void Bind(MenuEntry? item)
            {
                Rect.gameObject.SetActive(item.HasValue);
                if (!item.HasValue)
                    return;

                bool hasCaption = !string.IsNullOrEmpty(item.Value.Caption);
                isEnabled = item.Value.IsEnabled;
                label.text = item.Value.Label;
                caption.text = item.Value.Caption;
                bool hasPlate = item.Value.Plate.HasValue;
                detail.text = hasPlate ? string.Empty : item.Value.Detail;
                plate.gameObject.SetActive(hasPlate);
                if (hasPlate)
                {
                    plateColor = item.Value.Plate!.Value.ToColor();
                    plate.color = plateColor;
                    plateNumber.text = item.Value.Detail;
                    plateNumber.color = plateColor.grayscale * plateColor.a < 0.35f ? Theme.Text : Theme.Backdrop;
                }

                icon.gameObject.SetActive(item.Value.Icon != null);
                if (item.Value.Icon != null)
                    icon.sprite = (Sprite)item.Value.Icon;
                detail.margin = new Vector4(0f, 0f, item.Value.Icon != null ? IconSize + IconGap : 0f, 0f);
                label.alignment = hasCaption ? TextAlignmentOptions.BottomLeft : TextAlignmentOptions.MidlineLeft;
                UiLayout.Stretch(label.rectTransform);
                UiLayout.Stretch(caption.rectTransform);
                if (hasCaption)
                {
                    float height = Rect.rect.height;
                    label.rectTransform.offsetMin = new Vector2(0f, Mathf.Min(height * 0.48f, height - (label.fontSize * LineHeight)));
                    caption.rectTransform.offsetMax = new Vector2(0f, -Rect.rect.height * 0.56f);
                }
                bool hasRight = !string.IsNullOrEmpty(item.Value.Detail) || item.Value.Icon != null || hasPlate;
                label.margin = new Vector4(0f, 0f, hasRight ? RightColumn : 0f, 0f);
            }

            public void Animate(bool isSelected, float blend, UiSkin skin, bool gammaBlend)
            {
                selection = Mathf.Lerp(selection, isSelected ? 1f : 0f, blend);
                if (skin.MarkerIcon != marker)
                {
                    marker = skin.MarkerIcon;
                    bar.sprite = sprites.Icon(marker) ?? sprites.Play;
                }

                Color accent = isEnabled ? skin.Accent.ToColor() : Theme.TextFaint;
                Color plate = Theme.Fade(accent, (skin.Panel == UiPanelShape.Chamfered ? 0.2f : 0.05f) * selection);
                highlight.color = gammaBlend ? Common.GammaBlend.Apply(plate) : plate;
                bar.color = Theme.Fade(accent, selection);
                label.color = isEnabled ? Color.Lerp(Theme.TextDim, Theme.Text, selection) : Color.Lerp(Theme.TextFaint, Theme.TextDim, selection * 0.5f);
                caption.color = Color.Lerp(Theme.TextFaint, Theme.TextDim, selection);
                icon.color = isEnabled ? Theme.TextDim : Theme.TextFaint;
                content.anchoredPosition = new Vector2(SelectedShift * selection, 0f);
            }
        }
    }
}
