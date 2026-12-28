using UnityEngine;
using UnityEngine.InputSystem;

namespace GameHub.Common
{
    public sealed class PointerInput : IUiPointer
    {
        private const float MoveThreshold = 0.5f;

        private Vector2? mousePosition;

        public Vector2 Screen { get; private set; }

        System.Numerics.Vector2 IUiPointer.Screen => new(Screen.x / UiCanvas.PixelScale, (UnityEngine.Screen.height - Screen.y) / UiCanvas.PixelScale);

        public bool CursorVisible => CursorState.Visible || HandControl.Point != null;

        public bool Moved { get; private set; }

        public bool Pressed { get; private set; }

        public bool Held { get; private set; }

        public float Scroll { get; private set; }

        public static void ShowCursor(bool visible)
        {
            CursorState.Set(CursorLockMode.None, visible);
        }

        public void Tick()
        {
            if (CursorState.Visible)
                HandControl.Listen();

            TickMouse();
            if (HandControl.Point is not { } hand)
                return;

            Vector2 position = new(hand.X * UnityEngine.Screen.width, (1f - hand.Y) * UnityEngine.Screen.height);
            Moved = HandControl.Moved;
            Screen = position;
            Pressed = HandControl.Pressed;
            Held = HandControl.Held;
        }

        private void TickMouse()
        {
            Mouse? mouse = Mouse.current;
            if (mouse == null || AutomatedRun.IsOn)
            {
                Moved = false;
                Pressed = false;
                Held = false;
                Scroll = 0f;
                return;
            }

            Vector2 position = mouse.position.ReadValue();
            Moved = (position - Screen).sqrMagnitude > MoveThreshold * MoveThreshold;
            Screen = position;
            Pressed = mouse.leftButton.wasPressedThisFrame;
            Held = mouse.leftButton.isPressed;
            Scroll = mouse.scroll.ReadValue().y;
            if (Pressed || Scroll != 0f || (mousePosition is { } previous && (position - previous).sqrMagnitude > MoveThreshold * MoveThreshold))
                HandControl.YieldToMouse();
            mousePosition = position;
        }

        public bool IsOver(RectTransform rect)
        {
            return rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, Screen, null);
        }

        public bool IsOver(IUiNode node) => node is UnityUiNode target && IsOver(target.Transform);

        public float DistanceTo(IUiNode node) => node is UnityUiNode target ? DistanceTo(target.Transform) : float.PositiveInfinity;

        public float DistanceTo(RectTransform rect)
        {
            if (!rect.gameObject.activeInHierarchy)
                return float.PositiveInfinity;

            Vector2 local = LocalIn(rect);
            Rect bounds = rect.rect;
            return Vector2.Distance(local, new Vector2(Mathf.Clamp(local.x, bounds.xMin, bounds.xMax), Mathf.Clamp(local.y, bounds.yMin, bounds.yMax)));
        }

        public Vector2 LocalIn(RectTransform rect)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, Screen, null, out Vector2 local);
            return local;
        }
    }
}
