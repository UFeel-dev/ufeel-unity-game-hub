using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class GazeMarker
    {
        private const float Size = 36f;
        private const float Opacity = 0.5f;
        private const float Follow = 8f;

        private readonly Image ring;
        private readonly Image fill;

        private Vector2 anchor = new(0.5f, 0.5f);

        public GazeMarker(UiKit kit, Transform canvas)
        {
            ring = UiKit.NewImage("Gaze", canvas, kit.Sprites[UiIcon.Ring], Theme.Fade(Theme.Accent, Opacity));
            ring.rectTransform.sizeDelta = Vector2.one * Size;
            fill = UiKit.NewImage("Fill", ring.rectTransform, kit.Sprites[UiIcon.Circle], Theme.Fade(Theme.Accent, Opacity));
            UiLayout.Place(fill.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * Size);
            ring.gameObject.SetActive(false);
        }

        /// <param name="point">Normalized to the screen, origin top-left. Null hides the marker.</param>
        public void Set((float X, float Y)? point, float progress, float deltaTime)
        {
            bool wasShown = ring.gameObject.activeSelf;
            ring.gameObject.SetActive(point.HasValue);
            if (!point.HasValue)
                return;

            Vector2 target = new(point.Value.X, 1f - point.Value.Y);
            anchor = wasShown ? Vector2.Lerp(anchor, target, 1f - Mathf.Exp(-Follow * deltaTime)) : target;
            ring.rectTransform.anchorMin = anchor;
            ring.rectTransform.anchorMax = anchor;
            ring.rectTransform.anchoredPosition = Vector2.zero;
            fill.rectTransform.localScale = Vector3.one * Mathf.Clamp01(progress);
        }
    }
}
