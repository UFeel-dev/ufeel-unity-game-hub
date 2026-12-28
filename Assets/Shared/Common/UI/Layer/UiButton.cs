using System;

namespace GameHub.Common
{
    public sealed class UiButton : IUiButton
    {
        public const float DefaultPadding = 12f;

        private const float AnimationSpeed = 18f;
        private const float Radius = 3f;
        private const float UnderlineHeight = 2f;

        private readonly IUiBox background;
        private readonly IUiText label;
        private readonly IUiBox underline;
        private float hover;

        public UiButton(IUiLayer layer, string text, float fontSize = UiType.Tiny, IUiNode? parent = null)
        {
            background = layer.Rounded(default, UiPalette.Text.WithAlpha(0.08f), Radius, parent);
            label = layer.Text(default, fontSize, true, TextAlign.Center, UiPalette.TextDim, background);
            label.Text = text;
            underline = layer.Solid(default, Rgba.Transparent, background);
            Paint();
        }

        public bool Enabled { get; set; } = true;

        public bool Active { get; set; }

        public bool Tab { get; set; }

        public Rgba Accent { get; set; } = UiSkin.Current.Accent;

        public UiRect Rect
        {
            get
            {
                return background.Rect;
            }

            set
            {
                background.Rect = value;
                label.Rect = new UiRect(0f, 0f, value.Width, value.Height);
                underline.Rect = new UiRect(0f, value.Height - UnderlineHeight, value.Width, UnderlineHeight);
            }
        }

        public bool Visible
        {
            get => background.Visible;
            set => background.Visible = value;
        }

        public float Alpha
        {
            get => background.Alpha;
            set => background.Alpha = value;
        }

        public float Scale
        {
            get => background.Scale;
            set => background.Scale = value;
        }

        public string Text
        {
            get => label.Text;
            set => label.Text = value;
        }

        public void Remove() => background.Remove();

        public float PreferredWidth(float padding = DefaultPadding) => label.Measure(label.Text).X + (2f * padding);

        public float DistanceTo(IUiPointer mouse) => mouse.DistanceTo(background);

        public bool IsHovered(IUiPointer mouse) => Enabled && mouse.IsOver(background);

        public bool Clicked(IUiPointer mouse) => mouse.Pressed && IsHovered(mouse);

        public void Tick(float deltaTime, IUiPointer? mouse)
        {
            bool hovered = mouse != null && IsHovered(mouse);
            hover += ((hovered ? 1f : 0f) - hover) * (1f - MathF.Exp(-AnimationSpeed * deltaTime));
            Paint();
        }

        private void Paint()
        {
            underline.Color = Rgba.Transparent;
            if (Tab)
                underline.Color = Active ? Accent : UiPalette.Line;

            if (!Enabled)
            {
                background.Color = Tab ? Rgba.Transparent : UiPalette.Text.WithAlpha(0.04f);
                label.Color = UiPalette.TextFaint;
                return;
            }

            if (Tab)
            {
                background.Color = UiPalette.Text.WithAlpha(0.05f * hover);
                label.Color = Active ? UiPalette.Text : UiPalette.TextDim.Lerp(UiPalette.Text, hover);
                return;
            }

            Rgba idle = Active ? Accent.WithAlpha(0.3f) : UiPalette.Text.WithAlpha(0.08f);
            background.Color = idle.Lerp(Accent.WithAlpha(0.45f), hover);
            label.Color = Active ? UiPalette.Text : UiPalette.TextDim.Lerp(UiPalette.Text, hover);
        }
    }
}
