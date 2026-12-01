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
        private const float BarWidth = 3f;
        private const float TextInset = 22f;
        private const float SelectedShift = 6f;
        private const float LineHeight = 1.25f;
        private const float IconSize = 26f;
        private const float IconGap = 12f;

        private readonly RectTransform area;
        private readonly List<Row> rows = new();
        private readonly List<MenuEntry> items = new();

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

        public bool AllowBack { get; set; } = true;

        public bool PlaysSounds { get; set; } = true;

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

        public void Select(int index)
        {
            if (items.Count == 0)
                return;

            Selected = Mathf.Clamp(index, 0, items.Count - 1);
            Refresh(false);
        }

        public int RowAt(float x, float y)
        {
            Vector2 screenPoint = new(x * Screen.width, (1f - y) * Screen.height);
            for (int i = 0; i < rows.Count && windowStart + i < items.Count; i++)
            {
                RectTransform rect = rows[i].Rect;
                if (rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, null))
                    return windowStart + i;
            }

            return -1;
        }

        void IGazeRows.SelectRow(int row) => Select(row);

        public (float X, float Y) RowCenter(int index)
        {
            Vector3[] corners = new Vector3[4];
            rows[Mathf.Clamp(index - windowStart, 0, rows.Count - 1)].Rect.GetWorldCorners(corners);
            Vector3 center = (corners[0] + corners[2]) / 2f;
            return (center.x / Screen.width, 1f - (center.y / Screen.height));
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
                rows[i].Animate(windowStart + i == Selected, blend);
        }

        private MenuAction ReadInput(float deltaTime, PointerInput mouse)
        {
            if (AllowBack && MenuKeys.Back())
                return MenuAction.Back;
            if (MenuKeys.Confirm() || LayoutInput.GetKeyDown(KeyCode.Space))
                return items.Count > 0 ? MenuAction.Confirmed : MenuAction.None;

            MenuAction pointerAction = HandlePointer(mouse);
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
            if (MenuKeys.Left())
                return 3;
            return MenuKeys.Right() ? 4 : 0;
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

        private MenuAction HandlePointer(PointerInput mouse)
        {
            if (mouse.Scroll != 0f && mouse.IsOver(area))
                return Move(mouse.Scroll > 0f ? -1 : 1);

            for (int i = 0; i < rows.Count && windowStart + i < items.Count; i++)
            {
                if (!mouse.IsOver(rows[i].Rect))
                    continue;

                if (mouse.Pressed)
                {
                    Selected = windowStart + i;
                    return MenuAction.Confirmed;
                }

                if (mouse.Moved && Selected != windowStart + i)
                {
                    Selected = windowStart + i;
                    return MenuAction.Moved;
                }
            }
            return MenuAction.None;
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
                    rows[i].Animate(index == Selected, 1f);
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

            private float selection;
            private bool isEnabled = true;

            public Row(UiKit kit, RectTransform parent, int index, float height, float labelSize)
            {
                Rect = UiKit.NewRect("Row", parent);
                UiLayout.Row(Rect, index * height, height);

                highlight = kit.NewSolid("Highlight", Rect, Color.clear);
                UiLayout.Stretch(highlight.rectTransform);
                bar = kit.NewSolid("Bar", Rect, Theme.Accent);
                UiLayout.Place(bar.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(BarWidth, height - 16f));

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
                detail.text = item.Value.Detail;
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
                bool hasRight = !string.IsNullOrEmpty(item.Value.Detail) || item.Value.Icon != null;
                label.margin = new Vector4(0f, 0f, hasRight ? 140f : 0f, 0f);
            }

            public void Animate(bool isSelected, float blend)
            {
                selection = Mathf.Lerp(selection, isSelected ? 1f : 0f, blend);
                Color accent = isEnabled ? Theme.Accent : Theme.TextFaint;
                highlight.color = Theme.Fade(accent, 0.06f * selection);
                bar.color = Theme.Fade(accent, selection);
                label.color = isEnabled ? Color.Lerp(Theme.TextDim, Theme.Text, selection) : Color.Lerp(Theme.TextFaint, Theme.TextDim, selection * 0.5f);
                caption.color = Color.Lerp(Theme.TextFaint, Theme.TextDim, selection);
                icon.color = isEnabled ? Theme.TextDim : Theme.TextFaint;
                content.anchoredPosition = new Vector2(SelectedShift * selection, 0f);
            }
        }
    }
}
