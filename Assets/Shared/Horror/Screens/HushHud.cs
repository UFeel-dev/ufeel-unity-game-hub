using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushHud
    {
        private const float FlashFade = 1.2f;
        private const float FlashPeak = 0.85f;
        private const float ObjectiveTop = 36f;
        private const float PromptBottom = 160f;
        private const float LineHeight = 40f;

        private readonly IUiLayer layer;
        private readonly IUiBox flash;
        private readonly IUiText objective;
        private readonly IUiText prompt;
        private Vector2 laidOut;
        private float flashLevel;

        public HushHud(IUiLayers layers)
        {
            layer = layers.Layer("HushHud", UiLayerOrder.Hud);
            flash = layer.Solid(default, new Rgba(UiPalette.Danger, 0f));
            objective = layer.Text(default, UiType.Body, false, TextAlign.Center, UiPalette.TextDim);
            prompt = layer.Text(default, UiType.Body, false, TextAlign.Center, UiPalette.Text);
        }

        public void Flash() => flashLevel = FlashPeak;

        public void Update(string objectiveText, string promptText, float deltaTime)
        {
            Layout();
            objective.Text = objectiveText;
            prompt.Text = promptText;
            flashLevel = HorrorMath.Approach(flashLevel, 0f, FlashFade, deltaTime);
            flash.Color = new Rgba(UiPalette.Danger, flashLevel);
            flash.Visible = flashLevel > 0.01f;
        }

        public void Clear()
        {
            objective.Text = string.Empty;
            prompt.Text = string.Empty;
            flash.Visible = false;
        }

        public void Close() => layer.Close();

        private void Layout()
        {
            Vector2 size = layer.Size;
            if (size == laidOut)
                return;

            laidOut = size;
            flash.Rect = new UiRect(Vector2.Zero, size);
            objective.Rect = new UiRect(0f, ObjectiveTop, size.X, LineHeight);
            prompt.Rect = new UiRect(0f, size.Y - PromptBottom, size.X, LineHeight);
        }
    }
}
