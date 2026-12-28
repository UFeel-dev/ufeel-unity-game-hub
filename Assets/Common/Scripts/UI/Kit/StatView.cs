using TMPro;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class StatView
    {
        private const float CaptionScale = 0.5f;

        private readonly TextMeshProUGUI value;
        private readonly string caption;
        private readonly bool captionFirst;

        public StatView(UiKit kit, Transform parent, string caption, bool alignRight, float valueSize = Theme.Heading, bool captionFirst = false)
        {
            Root = UiKit.NewRect(caption.Length > 0 ? caption : "Stat", parent);
            Root.sizeDelta = new Vector2(Root.sizeDelta.x, valueSize * 1.3f);

            value = kit.NewText("Value", Root, valueSize, true, alignRight ? TextAlignmentOptions.BottomRight : TextAlignmentOptions.BottomLeft, Theme.Text);
            value.overflowMode = TextOverflowModes.Ellipsis;
            UiLayout.Stretch(value.rectTransform);

            int captionSize = Mathf.RoundToInt(Mathf.Max(Theme.Small, valueSize * CaptionScale));
            this.caption = caption.Length == 0 ? string.Empty : $"<size={captionSize}><color=#{Theme.Hex(Theme.TextDim)}>{caption}</color></size>";
            this.captionFirst = captionFirst;
        }

        public RectTransform Root { get; }

        public float Height => Root.sizeDelta.y;

        public void Set(string text)
        {
            value.text = Compose(text);
        }

        public void Set(string text, Color color)
        {
            value.text = Compose(text);
            value.color = color;
        }

        private string Compose(string text)
        {
            if (caption.Length == 0)
                return text;

            return captionFirst ? $"{caption} {text}" : $"{text} {caption}";
        }
    }
}
