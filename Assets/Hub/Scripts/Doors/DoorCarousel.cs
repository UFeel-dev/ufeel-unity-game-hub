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
        private const float CardHeight = 300f;
        private const float CardRadius = 24f;
        private const float CardOpacity = 0.88f;
        private const float HintGap = 48f;
        private const string Instructions = "Look at a side to change room, at the middle to open it";

        private readonly RectTransform root;
        private readonly TextMeshProUGUI heading;
        private readonly TextMeshProUGUI title;
        private readonly TextMeshProUGUI caption;
        private readonly Side previous;
        private readonly Side next;

        public DoorCarousel(UiKit kit, Transform canvas)
        {
            root = UiKit.NewRect("Carousel", canvas);
            UiLayout.Stretch(root);
            previous = new Side(kit, root, 0f, 90f);
            next = new Side(kit, root, 1f - (GazeMenuInput.SideZone / 2f), -90f);

            Vector2 center = new(0.5f, 0.5f);
            Image card = kit.NewRounded("Card", root, Theme.Fade(Theme.Backdrop, CardOpacity), CardRadius);
            UiLayout.Place(card.rectTransform, center, Vector2.zero, new Vector2(CardWidth, CardHeight));
            heading = kit.NewText("Heading", card.rectTransform, Theme.Heading, false, TextAlignmentOptions.Center, Theme.TextDim);
            UiLayout.Row(heading.rectTransform, 36f, 44f);
            title = kit.NewText("Title", card.rectTransform, Theme.Display, true, TextAlignmentOptions.Center, Theme.Text);
            UiLayout.Row(title.rectTransform, 96f, 90f);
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

        public void Set(string menuTitle, IReadOnlyList<MenuEntry> entries, int selected, int direction, float stepProgress)
        {
            int count = entries.Count;
            MenuEntry entry = count > 0 ? entries[Mathf.Clamp(selected, 0, count - 1)] : new MenuEntry(string.Empty);
            heading.text = menuTitle;
            title.text = entry.Label;
            caption.text = string.IsNullOrEmpty(entry.Detail) ? entry.Caption : DoorCaption(entry);
            previous.Set(count > 1 ? entries[(selected - 1 + count) % count].Label : null, direction < 0 ? stepProgress : 0f);
            next.Set(count > 1 ? entries[(selected + 1) % count].Label : null, direction > 0 ? stepProgress : 0f);
        }

        private static string DoorCaption(MenuEntry entry)
        {
            return string.IsNullOrEmpty(entry.Caption) ? $"Door {entry.Detail}" : $"Door {entry.Detail} · {entry.Caption}";
        }

        private sealed class Side
        {
            private const float IdleOpacity = 0.04f;
            private const float ActiveOpacity = 0.2f;
            private const float ArrowSize = 48f;
            private const float LabelWidth = 380f;

            private readonly Image zone;
            private readonly Image arrow;
            private readonly TextMeshProUGUI label;

            public Side(UiKit kit, RectTransform parent, float left, float angle)
            {
                zone = kit.NewSolid("Side", parent, Theme.Fade(Theme.Accent, IdleOpacity));
                zone.rectTransform.anchorMin = new Vector2(left, 0f);
                zone.rectTransform.anchorMax = new Vector2(left + (GazeMenuInput.SideZone / 2f), 1f);
                zone.rectTransform.offsetMin = Vector2.zero;
                zone.rectTransform.offsetMax = Vector2.zero;

                Vector2 center = new(0.5f, 0.5f);
                arrow = UiKit.NewImage("Arrow", zone.rectTransform, kit.Sprites.Triangle, Theme.TextDim);
                UiLayout.Place(arrow.rectTransform, center, new Vector2(0f, 48f), Vector2.one * ArrowSize);
                arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
                label = kit.NewText("Label", zone.rectTransform, Theme.Heading, false, TextAlignmentOptions.Top, Theme.TextDim);
                UiLayout.Place(label.rectTransform, center, new Vector2(0f, -40f), new Vector2(LabelWidth, 90f));
            }

            public void Set(string? name, float progress)
            {
                zone.gameObject.SetActive(name != null);
                label.text = name ?? string.Empty;
                zone.color = Theme.Fade(Theme.Accent, Mathf.Lerp(IdleOpacity, ActiveOpacity, progress));
                arrow.color = Color.Lerp(Theme.TextDim, Theme.Accent, progress);
            }
        }
    }
}
