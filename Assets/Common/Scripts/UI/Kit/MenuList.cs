using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class MenuList : IMenuList, IMenuListView
    {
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
        private readonly MenuListState state;

        public MenuList(UiKit kit, RectTransform area, int visibleRows, float rowHeight, float labelSize)
        {
            this.area = area;
            for (int i = 0; i < visibleRows; i++)
                rows.Add(new Row(kit, area, i, rowHeight, labelSize));
            state = new MenuListState(this, visibleRows);
        }

        public int Selected => state.Selected;

        public bool UseVerticalKeys { get => state.UseVerticalKeys; set => state.UseVerticalKeys = value; }

        public bool UseGaze { get => state.UseGaze; set => state.UseGaze = value; }

        public bool AllowBack { get => state.AllowBack; set => state.AllowBack = value; }

        public bool PlaysSounds { get => state.PlaysSounds; set => state.PlaysSounds = value; }

        public bool GammaBlend { get; set; }

        public UiSkin? Skin { get; set; }

        private UiSkin ActiveSkin => Skin ?? UiSkin.Current;

        public void SetItems(IReadOnlyList<MenuEntry> source, int selection) => state.SetItems(source, selection);

        public void SetItem(int index, MenuEntry item) => state.SetItem(index, item);

        public MenuAction HandleInput(float deltaTime, IPointer mouse) => state.HandleInput(deltaTime, mouse);

        public MenuAction HandlePointerInput(float deltaTime, IPointer mouse) => state.HandlePointerInput(deltaTime, mouse);

        public MenuAction HandleGazeInput() => state.HandleGazeInput();

        public void Select(int index) => state.Select(index);

        public MenuAction Step(int step) => state.Step(step);

        public void Tick(float deltaTime)
        {
            float blend = 1f - Mathf.Exp(-AnimationSpeed * deltaTime);
            for (int i = 0; i < rows.Count; i++)
                rows[i].Animate(state.First + i == Selected, blend, ActiveSkin, GammaBlend);
        }

        bool IMenuListView.IsUnder(IPointer mouse) => ((PointerInput)mouse).IsOver(area);

        float IMenuListView.DistanceTo(int row, IPointer mouse) => ((PointerInput)mouse).DistanceTo(rows[row].Rect);

        (bool Above, bool Below) IMenuListView.PointsBeyond(IPointer mouse)
        {
            Rect bounds = area.rect;
            float rowHeight = bounds.height / rows.Count;
            Vector2 local = ((PointerInput)mouse).LocalIn(area);
            if (!area.gameObject.activeInHierarchy || local.x < bounds.xMin || local.x > bounds.xMax)
                return default;

            return (local.y > bounds.yMax && local.y < bounds.yMax + rowHeight, local.y < bounds.yMin && local.y > bounds.yMin - rowHeight);
        }

        void IMenuListView.Refresh(bool snap)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                rows[i].Bind(state.EntryAt(i));
                if (snap)
                    rows[i].Animate(state.First + i == Selected, 1f, ActiveSkin, GammaBlend);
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
                bar = UiKit.NewImage("Cursor", Rect, kit.Sprites[marker == UiIcon.None ? UiIcon.Play : marker], Theme.Accent);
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
                    bar.sprite = sprites[marker == UiIcon.None ? UiIcon.Play : marker];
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
