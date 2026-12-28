using System.Collections.Generic;
using GameHub.Platform;
using TMPro;
using UFeel;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class CameraPanel : ICameraPanel
    {
        private const float Width = 480f;
        private const float Padding = 18f;
        private const float Gap = 10f;
        private const float Offset = 24f;
        private const float PanelOpacity = 0.96f;
        private const float Inner = Width - (2f * Padding);
        private const float LabelWidth = 210f;
        private const float RowHeight = 36f;
        private const float FaceLine = 2f;
        private const float LineHeight = 28f;
        private const int MaxRows = 13;

        private readonly RectTransform root;
        private readonly RawImage image;
        private readonly RectTransform face;
        private readonly UnityUiDrawing hands;
        private readonly TextMeshProUGUI[] labels = new TextMeshProUGUI[MaxRows];
        private readonly TextMeshProUGUI[] values = new TextMeshProUGUI[MaxRows];
        private readonly Image[] lines = new Image[MaxRows];
        private readonly List<(string Label, string Value)> rows = new();
        private readonly TextMeshProUGUI status;

        private Vector2Int frameSize;
        private int shownRows = -1;
        private bool shownStatus;

        public CameraPanel(UiKit kit, Transform parent)
        {
            root = UiKit.NewRect("Camera", parent);

            Image panel = kit.NewRounded("Panel", root, Theme.Fade(Theme.Backdrop, PanelOpacity), 14f);
            UiLayout.Stretch(panel.rectTransform);

            image = UiKit.NewRect("Frame", root).gameObject.AddComponent<RawImage>();
            image.raycastTarget = false;
            image.uvRect = new Rect(1f, 1f, -1f, -1f);
            face = FaceOutline(kit, image.rectTransform);
            hands = new UnityUiDrawing(UiKit.NewRect("Hands", image.rectTransform), default, kit);

            for (int i = 0; i < MaxRows; i++)
            {
                lines[i] = kit.NewSolid("Line", root, Theme.Line);
                lines[i].raycastTarget = false;
                labels[i] = kit.NewText("Label", root, Theme.Small, false, TextAlignmentOptions.MidlineLeft, Theme.TextDim);
                values[i] = kit.NewText("Value", root, Theme.Small, true, TextAlignmentOptions.MidlineRight, Theme.Text);
                values[i].overflowMode = TextOverflowModes.Ellipsis;
            }

            status = kit.NewText("Status", root, Theme.Tiny, false, TextAlignmentOptions.MidlineLeft, Theme.Warning);
            status.overflowMode = TextOverflowModes.Ellipsis;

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

            IUFeel ufeel = HubServices.UFeel;
            ShowFace(ufeel.Emotions.Face);
            CameraReadout.Rows(ufeel, rows);
            int count = Mathf.Min(rows.Count, MaxRows);
            for (int i = 0; i < count; i++)
            {
                labels[i].text = rows[i].Label;
                values[i].text = rows[i].Value;
            }

            status.text = CameraReadout.Status(ufeel);
            bool hasStatus = status.text.Length > 0;
            if (size != frameSize || count != shownRows || hasStatus != shownStatus)
            {
                frameSize = size;
                shownRows = count;
                shownStatus = hasStatus;
                Layout();
            }

            HandDrawing.OverCamera(hands, ufeel.HandTracking, ufeel.BodyTracking, image.rectTransform.rect.size.ToNumerics());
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

            face.anchorMin = new Vector2(1f - value.X - value.Width, 1f - value.Y - value.Height);
            face.anchorMax = new Vector2(1f - value.X, 1f - value.Y);
            face.offsetMin = Vector2.zero;
            face.offsetMax = Vector2.zero;
        }

        private void Layout()
        {
            float imageHeight = frameSize.x > 0 ? Inner * frameSize.y / frameSize.x : 0f;
            image.enabled = imageHeight > 0f;
            Vector2 topLeft = new(0f, 1f);
            UiLayout.Place(image.rectTransform, topLeft, topLeft, new Vector2(Padding, -Padding), new Vector2(Inner, imageHeight));

            float top = Padding + (imageHeight > 0f ? imageHeight + Gap : 0f);
            for (int i = 0; i < MaxRows; i++)
            {
                bool visible = i < shownRows;
                labels[i].gameObject.SetActive(visible);
                values[i].gameObject.SetActive(visible);
                lines[i].gameObject.SetActive(visible && i > 0);
                if (!visible)
                    continue;

                float y = top + (i * RowHeight);
                UiLayout.Place(lines[i].rectTransform, topLeft, topLeft, new Vector2(Padding, -y), new Vector2(Inner, 1f));
                UiLayout.Place(labels[i].rectTransform, topLeft, topLeft, new Vector2(Padding, -y), new Vector2(LabelWidth, RowHeight));
                UiLayout.Place(values[i].rectTransform, topLeft, topLeft, new Vector2(Padding + LabelWidth, -y), new Vector2(Inner - LabelWidth, RowHeight));
            }

            float bottom = top + (shownRows * RowHeight);
            status.gameObject.SetActive(shownStatus);
            if (shownStatus)
            {
                UiLayout.Place(status.rectTransform, topLeft, topLeft, new Vector2(Padding, -(bottom + 4f)), new Vector2(Inner, LineHeight));
                bottom += LineHeight + 4f;
            }

            UiLayout.Place(root, Vector2.one, Vector2.one, new Vector2(-Offset, -Offset), new Vector2(Width, bottom + Padding - 6f));
        }
    }
}
