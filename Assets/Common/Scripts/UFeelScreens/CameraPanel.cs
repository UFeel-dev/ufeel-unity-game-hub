using GameHub.Platform;
using TMPro;
using UFeel;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class CameraPanel : ICameraPanel
    {
        private const float Width = 420f;
        private const float Padding = 18f;
        private const float Gap = 14f;
        private const float Offset = 24f;
        private const float PanelOpacity = 0.96f;
        private const float Inner = Width - (2f * Padding);
        private const float Column = (Inner - Gap) / 2f;
        private const float FaceLine = 2f;
        private const float LineHeight = 28f;
        private const float VariabilityWidth = 80f;

        private readonly RectTransform root;
        private readonly RawImage image;
        private readonly RectTransform face;
        private readonly StatView emotion;
        private readonly StatView eyes;
        private readonly StatView speech;
        private readonly StatView heartRate;
        private readonly StatView processing;
        private readonly StatView variability;
        private readonly TextMeshProUGUI status;

        private Vector2Int frameSize;

        public CameraPanel(UiKit kit, Transform parent)
        {
            root = UiKit.NewRect("Camera", parent);

            Image panel = kit.NewRounded("Panel", root, Theme.Fade(Theme.Backdrop, PanelOpacity), 14f);
            UiLayout.Stretch(panel.rectTransform);

            image = UiKit.NewRect("Frame", root).gameObject.AddComponent<RawImage>();
            image.raycastTarget = false;
            image.uvRect = new Rect(0f, 1f, 1f, -1f);
            face = FaceOutline(kit, image.rectTransform);

            emotion = Stat(kit, "Emotion");
            eyes = Stat(kit, "Eye tracking");
            speech = Stat(kit, "Speech");
            heartRate = Stat(kit, "Heart rate");
            processing = Stat(kit, "Processing time", false, Inner - VariabilityWidth - Gap);
            variability = Stat(kit, "HRV", true, VariabilityWidth);
            status = kit.NewText("Status", root, Theme.Tiny, false, TextAlignmentOptions.MidlineLeft, Theme.Warning);
            status.overflowMode = TextOverflowModes.Ellipsis;

            Layout();
            root.gameObject.SetActive(false);
        }

        public bool IsVisible => root.gameObject.activeSelf;

        public void Toggle()
        {
            root.gameObject.SetActive(!IsVisible);
        }

        public void Tick()
        {
            if (!IsVisible)
                return;

            Texture2D? frame = UFeelAPI.CameraFeed.Frame;
            image.texture = frame;
            Vector2Int size = frame != null ? new Vector2Int(frame.width, frame.height) : Vector2Int.zero;
            if (size != frameSize)
            {
                frameSize = size;
                Layout();
            }

            IUFeel ufeel = HubServices.UFeel;
            EmotionResult emotions = ufeel.Emotions;
            emotion.Set(CameraReadout.Emotion(emotions));
            ShowFace(emotions.Face);
            eyes.Set(ufeel.EyeTracking.Directions.ToString());
            speech.Set(CameraReadout.Speech(ufeel));
            heartRate.Set(CameraReadout.HeartRate(ufeel));
            processing.Set(CameraReadout.ProcessingTime(ufeel));
            string? hrv = CameraReadout.HeartRateVariability(ufeel);
            variability.Root.gameObject.SetActive(hrv != null);
            variability.Set(hrv ?? string.Empty);
            status.text = CameraReadout.Status(ufeel);
        }

        private static RectTransform FaceOutline(UiKit kit, Transform parent)
        {
            RectTransform outline = UiKit.NewRect("Face", parent);
            (Vector2 Min, Vector2 Max, Vector2 Size)[] edges =
            {
                (new Vector2(0f, 1f), Vector2.one, new Vector2(0f, FaceLine)),
                (Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, FaceLine)),
                (Vector2.zero, new Vector2(0f, 1f), new Vector2(FaceLine, 0f)),
                (new Vector2(1f, 0f), Vector2.one, new Vector2(FaceLine, 0f)),
            };

            foreach ((Vector2 min, Vector2 max, Vector2 size) in edges)
            {
                Image edge = kit.NewSolid("Edge", outline, Theme.Accent);
                edge.raycastTarget = false;
                edge.rectTransform.anchorMin = min;
                edge.rectTransform.anchorMax = max;
                edge.rectTransform.anchoredPosition = Vector2.zero;
                edge.rectTransform.sizeDelta = size;
            }

            outline.gameObject.SetActive(false);
            return outline;
        }

        private void ShowFace(FaceBox? box)
        {
            face.gameObject.SetActive(box.HasValue && image.enabled);
            if (box is not FaceBox value)
                return;

            face.anchorMin = new Vector2(value.X, 1f - value.Y - value.Height);
            face.anchorMax = new Vector2(value.X + value.Width, 1f - value.Y);
            face.offsetMin = Vector2.zero;
            face.offsetMax = Vector2.zero;
        }

        private StatView Stat(UiKit kit, string caption)
        {
            StatView stat = new(kit, root, caption, false, Theme.Body);
            stat.Root.sizeDelta = new Vector2(Column, stat.Height);
            return stat;
        }

        private StatView Stat(UiKit kit, string caption, bool alignRight, float width)
        {
            StatView stat = new(kit, root, caption, alignRight, Theme.Small);
            stat.Root.sizeDelta = new Vector2(width, stat.Height);
            return stat;
        }

        private void Layout()
        {
            float imageHeight = frameSize.x > 0 ? Inner * frameSize.y / frameSize.x : 0f;
            image.enabled = imageHeight > 0f;
            Vector2 topLeft = new(0f, 1f);
            UiLayout.Place(image.rectTransform, topLeft, topLeft, new Vector2(Padding, -Padding), new Vector2(Inner, imageHeight));

            float top = Padding + (imageHeight > 0f ? imageHeight + Gap : 0f);
            StatView[] stats = { emotion, eyes, speech, heartRate };
            for (int i = 0; i < stats.Length; i++)
            {
                float x = Padding + (i % 2 * (Column + Gap));
                float y = top + (i / 2 * (stats[i].Height + Gap));
                UiLayout.Place(stats[i].Root, topLeft, topLeft, new Vector2(x, -y), stats[i].Root.sizeDelta);
            }

            float extrasTop = top + (2f * (emotion.Height + Gap));
            UiLayout.Place(processing.Root, topLeft, topLeft, new Vector2(Padding, -extrasTop), processing.Root.sizeDelta);
            UiLayout.Place(variability.Root, topLeft, topLeft, new Vector2(Padding + Inner - VariabilityWidth, -extrasTop), variability.Root.sizeDelta);

            float statusTop = extrasTop + processing.Height;
            UiLayout.Place(status.rectTransform, topLeft, topLeft, new Vector2(Padding, -statusTop), new Vector2(Inner, LineHeight));

            float height = statusTop + LineHeight + Padding;
            UiLayout.Place(root, Vector2.one, Vector2.one, new Vector2(-Offset, -Offset), new Vector2(Width, height));
        }
    }
}
