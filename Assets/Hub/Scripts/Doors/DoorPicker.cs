using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public sealed class DoorPicker
    {
        private const int MaxRows = 7;
        private const float Width = 480f;
        private const float RowHeight = 76f;
        private const float ShadeDepth = 760f;
        private const float ShadeOpacity = 0.85f;
        private const float KeyShadeDepth = 150f;
        private const float KeyShadeOpacity = 0.6f;
        private const float IdleAlpha = 0.55f;
        private const float FadeSpeed = 6f;

        private readonly RectTransform canvas;
        private readonly CanvasGroup menu;
        private readonly ListScreen screen;
        private readonly KeyBar keys;
        private readonly RectTransform menuRoot;
        private readonly DoorCarousel carousel;

        private (bool UsingMenu, bool InCategory, bool EyeControl, bool HandControl, string? EnterLabel, int KeysVersion)? shownHints;
        private string title = string.Empty;
        private IReadOnlyList<MenuEntry> entries = new List<MenuEntry>();

        public DoorPicker(UiKit kit, Transform owner, int rows)
        {
            canvas = UiCanvas.Create("DoorPicker", owner, UiCanvas.HubOrder);
            kit.NewShade("Shade", canvas, RectTransform.Edge.Left, ShadeDepth, ShadeOpacity);
            kit.NewShade("KeyShade", canvas, RectTransform.Edge.Bottom, KeyShadeDepth, KeyShadeOpacity);

            menuRoot = UiKit.NewRect("Menu", canvas);
            UiLayout.Stretch(menuRoot);
            menu = menuRoot.gameObject.AddComponent<CanvasGroup>();
            menu.interactable = false;
            menu.blocksRaycasts = false;

            screen = new ListScreen(kit, menuRoot, "Doors", Mathf.Clamp(rows, 1, MaxRows), new Vector2(0f, 0.5f), new Vector2(Theme.Margin - 22f, 0f), Width, RowHeight);
            screen.List.Skin = UiSkin.Hub;
            keys = new KeyBar(kit, canvas);

            carousel = new DoorCarousel(kit, canvas);
        }

        public MenuList List => screen.List;

        public void Show(string title, IReadOnlyList<MenuEntry> entries, int selected)
        {
            this.title = title;
            this.entries = entries;
            screen.Show(title, entries, selected);
        }

        public void SetVisible(bool visible)
        {
            if (canvas.gameObject.activeSelf != visible)
                canvas.gameObject.SetActive(visible);
        }

        public void SetFooter(string text)
        {
            screen.SetFooter(text);
        }

        public void SetHints(bool usingMenu, bool inCategory, bool eyeControl, bool handControl, string? enterLabel)
        {
            (bool, bool, bool, bool, string?, int) wanted = (usingMenu, inCategory, eyeControl, handControl, enterLabel, KeyBinds.Version);
            if (shownHints == wanted)
                return;

            shownHints = wanted;
            keys.Set(DoorHints.Build(usingMenu, inCategory, eyeControl, handControl, enterLabel, $"<color=#{Theme.Hex(Theme.Accent)}>on</color>"));
        }

        public void SetGaze(bool eyeControl, bool walking)
        {
            menuRoot.gameObject.SetActive(!eyeControl);
            carousel.SetVisible(eyeControl && !walking);
            if (eyeControl)
                carousel.Set(title, entries, screen.List.Selected, EyeControl.IsListening ? EyeControl.Current.Direction : 0);
        }

        public void Tick(float deltaTime, bool active)
        {
            screen.Tick(deltaTime);
            menu.alpha = Mathf.MoveTowards(menu.alpha, active ? 1f : IdleAlpha, FadeSpeed * deltaTime);
        }
    }
}
