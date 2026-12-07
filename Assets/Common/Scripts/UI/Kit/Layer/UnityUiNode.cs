using UnityEngine;

namespace GameHub.Common
{
    public class UnityUiNode : IUiNode
    {
        private UiRect rect;
        private CanvasGroup? group;

        public UnityUiNode(RectTransform transform, UiRect rect)
        {
            Transform = transform;
            Rect = rect;
        }

        public RectTransform Transform { get; }

        public UiRect Rect
        {
            get => rect;
            set
            {
                rect = value;
                Place(Transform, value);
            }
        }

        public bool Visible
        {
            get => Transform.gameObject.activeSelf;
            set => Transform.gameObject.SetActive(value);
        }

        public float Alpha
        {
            get => group != null ? group.alpha : 1f;
            set
            {
                if (group == null)
                {
                    group = Transform.gameObject.AddComponent<CanvasGroup>();
                    group.blocksRaycasts = false;
                    group.interactable = false;
                }

                group.alpha = value;
            }
        }

        public float Scale
        {
            get => Transform.localScale.x;
            set => Transform.localScale = new Vector3(value, value, 1f);
        }

        public static void Place(RectTransform transform, UiRect rect)
        {
            transform.anchorMin = new Vector2(0f, 1f);
            transform.anchorMax = new Vector2(0f, 1f);
            transform.pivot = new Vector2(0.5f, 0.5f);
            transform.anchoredPosition = new Vector2(rect.X + (rect.Width / 2f), -(rect.Y + (rect.Height / 2f)));
            transform.sizeDelta = new Vector2(rect.Width, rect.Height);
        }

        public void Remove() => Object.Destroy(Transform.gameObject);
    }
}
