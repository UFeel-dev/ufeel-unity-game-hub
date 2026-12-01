using System.Collections.Generic;
using TMPro;
using UFeel;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class ConsentScreen
    {
        private const int Rows = 2;
        private const float ScrimOpacity = 0.94f;
        private const float Width = 900f;
        private const float HeaderHeight = 330f;
        private const float TextInset = 22f;
        private const int AcceptRow = 0;

        private const string Notice =
            "The games react to your emotions, gaze, voice and heart rate through your camera, microphone and heart-rate sensor.\n\n" +
            "Everything stays on this computer: nothing is sent, and no image or sound is saved.\n\n" +
            "Settings > Sensors > Privacy shows this again.";

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Confirm", 0, "Enter"),
        };

        private readonly Scrim scrim;
        private readonly ListScreen screen;
        private readonly KeyBar keys;
        private readonly List<MenuEntry> entries = new()
        {
            new MenuEntry("Accept"),
            new MenuEntry("Decline and quit"),
        };

        private CursorLockMode previousLockState;
        private bool previousCursorVisible;

        public ConsentScreen(UiKit kit, Transform parent)
        {
            scrim = new Scrim(kit, parent, ScrimOpacity);
            screen = new ListScreen(kit, parent, "Privacy", Rows, new Vector2(0.5f, 0.5f), Vector2.zero, Width, ListScreen.DefaultRowHeight, HeaderHeight);
            screen.List.AllowBack = false;

            TextMeshProUGUI notice = kit.NewText("Notice", screen.Header, Theme.Body, false, TextAlignmentOptions.TopLeft, Theme.TextDim);
            UiLayout.Stretch(notice.rectTransform);
            notice.margin = new Vector4(TextInset, 0f, TextInset, 0f);
            notice.text = Notice;

            keys = new KeyBar(kit, parent);
            keys.Set(Hints);
            keys.SetVisible(false);
        }

        public bool IsVisible { get; private set; }

        public void Show()
        {
            if (IsVisible)
                return;

            IsVisible = true;
            UiFocus.Capture(this);
            previousLockState = Cursor.lockState;
            previousCursorVisible = Cursor.visible;
            PointerInput.ShowCursor(true);
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetVisible(true);
            screen.Show("Privacy", entries, AcceptRow);
        }

        public bool Tick(float deltaTime, PointerInput mouse)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            if (!IsVisible)
                return false;

            UiFocus.KeepOnTop(this);
            if (!UiFocus.Has(this) || screen.List.HandleInput(deltaTime, mouse) != MenuAction.Confirmed)
                return false;

            if (screen.List.Selected != AcceptRow)
            {
                UFeelAPI.Consent.Withdraw();
                GameFlow.Quit();
                return false;
            }

            UFeelAPI.Consent.Give();
            Hide();
            return true;
        }

        private void Hide()
        {
            IsVisible = false;
            UiFocus.Release(this);
            Cursor.lockState = previousLockState;
            Cursor.visible = previousCursorVisible;
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
        }
    }
}
