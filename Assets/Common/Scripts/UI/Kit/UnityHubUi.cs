using System.Collections.Generic;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class UnityHubUi : IHubUi
    {
        private readonly UiKit kit;
        private readonly RectTransform canvas;

        public UnityHubUi(UiKit kit, RectTransform canvas)
        {
            this.kit = kit;
            this.canvas = canvas;
        }

        public object ChevronIcon => kit.Sprites[UiIcon.Chevron];

        public object PlayIcon => kit.Sprites[UiIcon.Play];

        public object ResetIcon => kit.Sprites[UiIcon.Reset];

        public object CheckedIcon => kit.Sprites[UiIcon.Checked];

        public object UncheckedIcon => kit.Sprites[UiIcon.Unchecked];

        public IScrim Scrim(float opacity) => new Scrim(kit, canvas, opacity);

        public IListScreen ListScreen(string name, int rows, float width = global::GameHub.Common.ListScreen.DefaultWidth, float headerHeight = 0f)
        {
            Vector2 center = new(0.5f, 0.5f);
            return new ListScreen(kit, canvas, name, rows, center, Vector2.zero, width, global::GameHub.Common.ListScreen.DefaultRowHeight, headerHeight);
        }

        public IKeyBar KeyBar() => new KeyBar(kit, canvas);

        public ITabStrip TabStrip(IListScreen screen, float height, IReadOnlyList<string> names)
        {
            return new TabStrip(kit, ((ListScreen)screen).Header, height, names);
        }

        public string Bold(string text) => $"<b>{text}</b>";

        public object CaptureCursor()
        {
            (CursorLockMode, bool) previous = (Cursor.lockState, Cursor.visible);
            PointerInput.ShowCursor(true);
            return previous;
        }

        public void RestoreCursor(object state)
        {
            (CursorLockMode lockState, bool visible) = ((CursorLockMode, bool))state;
            Cursor.lockState = lockState;
            Cursor.visible = visible;
        }
    }
}
