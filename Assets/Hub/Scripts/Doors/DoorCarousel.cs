using System.Collections.Generic;
using GameHub.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Hub
{
    public sealed class DoorCarousel
    {
        private const float CardWidth = 820f;
        private const float CardHeight = 280f;
        private const float CardRadius = 8f;
        private const float CardOpacity = 0.88f;
        private const float HintGap = 48f;
        private const float SideWidth = 0.25f;
        private const float TitleTop = 96f;
        private const float TitleHeight = 90f;
        private const float PlateGap = 24f;
        private static readonly Vector2 PlateSize = new(48f, 66f);
        private const string Instructions = "Glance aside and back to change room, blink twice to open it, close your eyes for 1.5 s to go back";

        private readonly RectTransform root;
        private readonly TextMeshProUGUI heading;
        private readonly TextMeshProUGUI title;
        private readonly TextMeshProUGUI caption;
        private readonly Image plate;
        private readonly TextMeshProUGUI plateNumber;
        private readonly Side previous;
        private readonly Side next;

        public DoorCarousel(UiKit kit, Transform canvas)
        {
            root = UiKit.NewRect("Carousel", canvas);
            UiLayout.Stretch(root);
            previous = new Side(kit, root, 0f, 90f);
            next = new Side(kit, root, 1f - SideWidth, -90f);

            Vector2 center = new(0.5f, 0.5f);
            Image card = kit.NewRounded("Card", root, Theme.Fade(Theme.Backdrop, CardOpacity), CardRadius);
            UiLayout.Place(card.rectTransform, center, Vector2.zero, new Vector2(CardWidth, CardHeight));
            heading = kit.NewText("Heading", card.rectTransform, Theme.Heading, false, TextAlignmentOptions.Center, Theme.TextDim);
            UiLayout.Row(heading.rectTransform, 36f, 44f);
            title = kit.NewText("Title", card.rectTransform, Theme.Display, true, TextAlignmentOptions.Center, Theme.Text);
            UiLayout.Row(title.rectTransform, TitleTop, TitleHeight);
            plate = kit.NewSolid("Plate", card.rectTransform, Color.white);
            plateNumber = kit.NewText("Number", plate.rectTransform, Theme.Heading, true, TextAlignmentOptions.Center, Theme.Backdrop);
            UiLayout.Stretch(plateNumber.rectTransform);
            caption = kit.NewText("Caption", card.rectTransform, Theme.Body, false, TextAlignmentOptions.Center, Theme.TextDim);
            UiLayout.Row(caption.rectTransform, 204f, 40f);

            TextMeshProUGUI hint = kit.NewText("Hint", root, Theme.Small, false, TextAlignmentOptions.Center, Theme.TextDim);
            UiLayout.Place(hint.rectTransform, center, new Vector2(0f, -(CardHeight / 2f) - HintGap), new Vector2(CardWidth, 32f));
            hint.text = Instructions;
            root.gameObject.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            if (root.gameObject.activeSelf != visible)
                root.gameObject.SetActive(visible);
        }

        public void Set(string menuTitle, IReadOnlyList<MenuEntry> entries, int selected, int direction)
        {
            int count = entries.Count;
            MenuEntry entry = count > 0 ? entries[Mathf.Clamp(selected, 0, count - 1)] : new MenuEntry(string.Empty);
            heading.text = menuTitle;
            title.text = entry.Label;
            caption.text = entry.Caption;
            ShowPlate(entry);
            previous.Set(count > 1 ? entries[(selected - 1 + count) % count].Label : null, direction < 0);
            next.Set(count > 1 ? entries[(selected + 1) % count].Label : null, direction > 0);
        }

        private void ShowPlate(MenuEntry entry)
        {
            plate.gameObject.SetActive(entry.Plate.HasValue);
            float shift = 0f;
            if (entry.Plate.HasValue)
            {
                Color color = entry.Plate.Value.ToColor();
                plate.color = color;
                plateNumber.text = entry.Detail;
                plateNumber.color = color.grayscale * color.a < 0.35f ? Theme.Text : Theme.Backdrop;
                float textWidth = title.GetPreferredValues(entry.Label).x;
                shift = (PlateSize.x + PlateGap) / 2f;
                float plateX = -(PlateGap + textWidth) / 2f;
                UiLayout.Place(plate.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(plateX, -TitleTop - (TitleHeight / 2f)), PlateSize);
            }

            title.rectTransform.offsetMin = new Vector2(shift * 2f, title.rectTransform.offsetMin.y);
        }

        private sealed class Side
        {
            private const float IdleOpacity = 0.04f;
            private const float ActiveOpacity = 0.2f;
            private const float ArrowSize = 48f;
            private const float LabelWidth = 380f;

            private static readonly Color Accent = UiSkin.Hub.Accent.ToColor();

            private readonly Image zone;
            private readonly Image arrow;
            private readonly TextMeshProUGUI label;

            public Side(UiKit kit, RectTransform parent, float left, float angle)
            {
                zone = kit.NewSolid("Side", parent, Theme.Fade(Accent, Blend(IdleOpacity)));
                zone.rectTransform.anchorMin = new Vector2(left, 0f);
                zone.rectTransform.anchorMax = new Vector2(left + SideWidth, 1f);
                zone.rectTransform.offsetMin = Vector2.zero;
                zone.rectTransform.offsetMax = Vector2.zero;

                Vector2 center = new(0.5f, 0.5f);
                arrow = UiKit.NewImage("Arrow", zone.rectTransform, kit.Sprites[UiIcon.Triangle], Theme.TextDim);
                UiLayout.Place(arrow.rectTransform, center, new Vector2(0f, 48f), Vector2.one * ArrowSize);
                arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
                label = kit.NewText("Label", zone.rectTransform, Theme.Heading, false, TextAlignmentOptions.Top, Theme.TextDim);
                UiLayout.Place(label.rectTransform, center, new Vector2(0f, -40f), new Vector2(LabelWidth, 90f));
            }

            private static float Blend(float opacity)
            {
                return QualitySettings.activeColorSpace == ColorSpace.Linear ? Mathf.Pow(opacity, 2.2f) : opacity;
            }

            public void Set(string? name, bool active)
            {
                zone.gameObject.SetActive(name != null);
                label.text = name ?? string.Empty;
                zone.color = Theme.Fade(Accent, Blend(active ? ActiveOpacity : IdleOpacity));
                arrow.color = active ? Accent : Theme.TextDim;
            }
        }
    }
}
