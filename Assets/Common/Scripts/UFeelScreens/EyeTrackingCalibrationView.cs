using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class EyeTrackingCalibrationView : IEyeTrackingCalibrationView
    {
        private const float ScrimOpacity = 0.94f;
        private const float RingSize = 64f;
        private const float DiscSize = 40f;
        private const float CoreSize = 10f;

        private static readonly KeyHint[] Hints = { new("Cancel", 0, HintKey.Back) };

        private readonly GameObject root;
        private readonly RectTransform target;
        private readonly Image ring;
        private readonly TextMeshProUGUI instruction;
        private readonly TextMeshProUGUI status;

        public EyeTrackingCalibrationView(UiKit kit, Transform parent)
        {
            RectTransform rect = UiKit.NewRect("EyeTrackingCalibration", parent);
            UiLayout.Stretch(rect);
            root = rect.gameObject;

            Image scrim = kit.NewSolid("Scrim", rect, Theme.Fade(Theme.Backdrop, ScrimOpacity));
            UiLayout.Stretch(scrim.rectTransform);

            Vector2 center = new(0.5f, 0.5f);
            TextMeshProUGUI title = kit.NewText("Title", rect, Theme.Title, true, TextAlignmentOptions.Center, Theme.Text);
            UiLayout.Place(title.rectTransform, center, new Vector2(0f, 110f), new Vector2(1200f, 60f));
            title.text = "Eye-tracking calibration";

            instruction = kit.NewText("Instruction", rect, Theme.Body, false, TextAlignmentOptions.Center, Theme.Text);
            UiLayout.Place(instruction.rectTransform, center, new Vector2(0f, -110f), new Vector2(1400f, 40f));
            status = kit.NewText("Status", rect, Theme.Small, false, TextAlignmentOptions.Center, Theme.TextDim);
            UiLayout.Place(status.rectTransform, center, new Vector2(0f, -156f), new Vector2(1400f, 32f));

            target = UiKit.NewRect("Target", rect);
            target.sizeDelta = Vector2.one * RingSize;
            ring = UiKit.NewImage("Ring", target, kit.Sprites[UiIcon.Ring], Theme.Accent);
            UiLayout.Stretch(ring.rectTransform);
            Image disc = UiKit.NewImage("Disc", target, kit.Sprites[UiIcon.Circle], Theme.Fade(Theme.Accent, 0.3f));
            UiLayout.Place(disc.rectTransform, center, Vector2.zero, Vector2.one * DiscSize);
            Image core = UiKit.NewImage("Core", target, kit.Sprites[UiIcon.Circle], Theme.Text);
            UiLayout.Place(core.rectTransform, center, Vector2.zero, Vector2.one * CoreSize);

            RectTransform bottom = UiKit.NewRect("Keys", rect);
            UiLayout.Place(bottom, center, new Vector2(-130f, -270f), Vector2.zero);
            KeyBar keys = new(kit, bottom);
            keys.Set(Hints);
        }

        public void SetVisible(bool visible) => root.SetActive(visible);

        public void Draw(float x, float y, float pulse, string instructionText, string statusText)
        {
            UiLayout.Place(target, new Vector2(x, 1f - y), Vector2.zero, Vector2.one * RingSize);
            target.localScale = Vector3.one * (1f + (0.12f * pulse));
            ring.color = Theme.Fade(Theme.Accent, 0.6f + (0.4f * pulse));
            instruction.text = instructionText;
            status.text = statusText;
        }
    }
}
