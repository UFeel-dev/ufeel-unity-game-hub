using TMPro;
using UFeel;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class EmotionCalibrationView : IEmotionCalibrationView
    {
        private const float ScrimOpacity = 0.94f;
        private const float FrameTop = 170f;
        private const float MaxFrameWidth = 640f;
        private const float MaxFrameHeight = 420f;
        private const float ProgressWidth = 640f;
        private const float ProgressHeight = 8f;

        private static readonly KeyHint[] Hints = { new("Cancel", 0, HintKey.Back) };

        private readonly GameObject root;
        private readonly RawImage frame;
        private readonly TextMeshProUGUI emotion;
        private readonly TextMeshProUGUI instruction;
        private readonly TextMeshProUGUI status;
        private readonly RectTransform progressFill;

        private Vector2Int frameSize;

        public EmotionCalibrationView(UiKit kit, Transform parent)
        {
            RectTransform rect = UiKit.NewRect("EmotionCalibration", parent);
            UiLayout.Stretch(rect);
            root = rect.gameObject;

            Image scrim = kit.NewSolid("Scrim", rect, Theme.Fade(Theme.Backdrop, ScrimOpacity));
            UiLayout.Stretch(scrim.rectTransform);

            Vector2 top = new(0.5f, 1f);
            Vector2 center = new(0.5f, 0.5f);
            TextMeshProUGUI title = kit.NewText("Title", rect, Theme.Title, true, TextAlignmentOptions.Center, Theme.Text);
            UiLayout.Place(title.rectTransform, top, top, new Vector2(0f, -Theme.Margin), new Vector2(1200f, 60f));
            title.text = "Emotion calibration";

            frame = UiKit.NewRect("Frame", rect).gameObject.AddComponent<RawImage>();
            frame.raycastTarget = false;
            frame.uvRect = new Rect(1f, 1f, -1f, -1f);

            emotion = kit.NewText("Emotion", rect, Theme.Display, true, TextAlignmentOptions.Center, Theme.Accent);
            UiLayout.Place(emotion.rectTransform, center, new Vector2(0f, -150f), new Vector2(1200f, 90f));
            instruction = kit.NewText("Instruction", rect, Theme.Body, false, TextAlignmentOptions.Center, Theme.Text);
            UiLayout.Place(instruction.rectTransform, center, new Vector2(0f, -225f), new Vector2(1400f, 40f));

            Image track = kit.NewSolid("Progress", rect, Theme.Line);
            UiLayout.Place(track.rectTransform, center, new Vector2(0f, -280f), new Vector2(ProgressWidth, ProgressHeight));
            progressFill = kit.NewSolid("Fill", track.rectTransform, Theme.Accent).rectTransform;
            UiLayout.Stretch(progressFill);

            status = kit.NewText("Status", rect, Theme.Small, false, TextAlignmentOptions.Center, Theme.TextDim);
            UiLayout.Place(status.rectTransform, center, new Vector2(0f, -320f), new Vector2(1400f, 32f));

            KeyBar keys = new(kit, rect);
            keys.Set(Hints);

            LayoutFrame();
        }

        public void SetVisible(bool visible) => root.SetActive(visible);

        public void Draw(string emotionText, string instructionText, string statusText, float progress)
        {
            Texture2D? texture = UFeelAPI.CameraFeed.Frame;
            frame.texture = texture;
            Vector2Int size = texture != null ? new Vector2Int(texture.width, texture.height) : Vector2Int.zero;
            if (size != frameSize)
            {
                frameSize = size;
                LayoutFrame();
            }

            emotion.text = emotionText;
            instruction.text = instructionText;
            status.text = statusText;
            progressFill.anchorMax = new Vector2(progress, 1f);
            progressFill.offsetMax = Vector2.zero;
        }

        private void LayoutFrame()
        {
            Vector2 size = Vector2.zero;
            if (frameSize.x > 0 && frameSize.y > 0)
            {
                float scale = Mathf.Min(MaxFrameWidth / frameSize.x, MaxFrameHeight / frameSize.y);
                size = new Vector2(frameSize.x * scale, frameSize.y * scale);
            }

            frame.enabled = size.x > 0f;
            Vector2 top = new(0.5f, 1f);
            UiLayout.Place(frame.rectTransform, top, top, new Vector2(0f, -FrameTop), size);
        }
    }
}
