using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class UnityUiTinted : UnityUiNode, IUiBox, IUiText, IUiIcon
    {
        private readonly Graphic graphic;
        private readonly UiKit kit;
        private UiIcon icon;
        private bool bold;
        private TextAlign align;
        private int outline;
        private Rgba color;

        public UnityUiTinted(Graphic graphic, UiRect rect, UiKit kit, UiIcon icon = UiIcon.None)
            : base(graphic.rectTransform, rect)
        {
            this.graphic = graphic;
            this.kit = kit;
            this.icon = icon;
            color = graphic.color.ToRgba();
        }

        public UnityUiTinted(TextMeshProUGUI label, UiRect rect, UiKit kit, bool bold, TextAlign align)
            : this(label, rect, kit)
        {
            this.bold = bold;
            this.align = align;
        }

        public bool GammaBlend { get; set; }

        public Rgba Color
        {
            get => color;
            set
            {
                color = value;
                graphic.color = GammaBlend ? Common.GammaBlend.Apply(value.ToColor()) : value.ToColor();
            }
        }

        public string Text
        {
            get => Label.text ?? string.Empty;
            set => Label.text = value;
        }

        public bool Wrap
        {
            get => Label.textWrappingMode != TextWrappingModes.NoWrap;
            set => Label.textWrappingMode = value ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        }

        public bool Bold
        {
            get => bold;
            set
            {
                bold = value;
                kit.ApplyFont(Label, value);
            }
        }

        public TextAlign Align
        {
            get => align;
            set
            {
                align = value;
                Label.alignment = Alignment(value);
            }
        }

        public float FontSize
        {
            get => Label.fontSize;
            set => Label.fontSize = value;
        }

        public int Outline
        {
            get => outline;
            set
            {
                outline = value;
                Label.outlineWidth = Mathf.Clamp(value * 2f / Mathf.Max(1f, Label.fontSize), 0f, 0.5f);
                Label.outlineColor = new Color32(0, 0, 0, 255);
            }
        }

        public UiIcon Icon
        {
            get => icon;
            set
            {
                icon = value;
                ((Image)graphic).sprite = kit.Sprites.Icon(value);
            }
        }

        private TextMeshProUGUI Label => (TextMeshProUGUI)graphic;

        public static TextAlignmentOptions Alignment(TextAlign align) => align switch
        {
            TextAlign.TopLeft => TextAlignmentOptions.TopLeft,
            TextAlign.Top => TextAlignmentOptions.Top,
            TextAlign.TopRight => TextAlignmentOptions.TopRight,
            TextAlign.Left => TextAlignmentOptions.Left,
            TextAlign.Center => TextAlignmentOptions.Center,
            TextAlign.Right => TextAlignmentOptions.Right,
            TextAlign.BottomLeft => TextAlignmentOptions.BottomLeft,
            TextAlign.Bottom => TextAlignmentOptions.Bottom,
            _ => TextAlignmentOptions.BottomRight,
        };

        public System.Numerics.Vector2 Measure(string text, float maxWidth = -1f)
        {
            Vector2 size = Label.GetPreferredValues(text, maxWidth < 0f ? float.PositiveInfinity : maxWidth, float.PositiveInfinity);
            return new System.Numerics.Vector2(size.x, size.y);
        }
    }
}
