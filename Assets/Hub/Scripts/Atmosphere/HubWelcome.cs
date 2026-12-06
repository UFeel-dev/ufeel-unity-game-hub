using GameHub.Common;
using TMPro;
using UnityEngine;

namespace GameHub.Hub
{
    public sealed class HubWelcome
    {
        private const string SeenKey = "GameHub.Hub.WelcomeSeen";
        private const float ScrimOpacity = 0.85f;
        private const float Width = 1100f;
        private const int ContinueAction = 1;

        private static readonly KeyHint[] Hints = { new("Continue", ContinueAction, HintKey.Confirm) };

        private readonly RectTransform canvas;
        private readonly Scrim scrim;
        private readonly KeyBar keys;
        private readonly PointerInput mouse = new();
        private readonly TextMeshProUGUI subtitle;
        private readonly TextMeshProUGUI[] controlKeys;
        private int keysVersion;

        private HubWelcome(UiKit kit, Transform owner)
        {
            canvas = UiCanvas.Create("HubWelcome", owner, UiCanvas.FullScreenGameOrder, false);
            scrim = new Scrim(kit, canvas, ScrimOpacity);
            scrim.Show(true);

            Vector2 center = new(0.5f, 0.5f);
            TextMeshProUGUI title = kit.NewText("Title", canvas, Theme.Display, true, TextAlignmentOptions.Center, Theme.Text);
            title.text = "Welcome to the Game Hub";
            UiLayout.Place(title.rectTransform, center, new Vector2(0f, 240f), new Vector2(Width, 96f));

            subtitle = kit.NewText("Subtitle", canvas, Theme.Heading, false, TextAlignmentOptions.Center, Theme.TextDim);
            UiLayout.Place(subtitle.rectTransform, center, new Vector2(0f, 160f), new Vector2(Width, 48f));

            (string Keys, string Action)[] controls = Controls();
            controlKeys = new TextMeshProUGUI[controls.Length];
            for (int i = 0; i < controls.Length; i++)
            {
                float y = 70f - (i * 48f);
                controlKeys[i] = kit.NewText("Key", canvas, Theme.Body, true, TextAlignmentOptions.MidlineRight, Theme.Accent);
                UiLayout.Place(controlKeys[i].rectTransform, center, new Vector2(1f, 0.5f), new Vector2(-20f, y), new Vector2(400f, 44f));
                TextMeshProUGUI action = kit.NewText("Action", canvas, Theme.Body, false, TextAlignmentOptions.MidlineLeft, Theme.Text);
                action.text = controls[i].Action;
                UiLayout.Place(action.rectTransform, center, new Vector2(0f, 0.5f), new Vector2(20f, y), new Vector2(500f, 44f));
            }

            ShowKeys();
            keys = new KeyBar(kit, canvas);
            keys.Set(Hints);
            UiFocus.Capture(this);
        }

        public static HubWelcome? ShowOnFirstVisit(UiKit kit, Transform owner)
        {
            return PlayerPrefs.GetInt(SeenKey, 0) == 0 ? new HubWelcome(kit, owner) : null;
        }

        public bool Tick(float deltaTime)
        {
            mouse.Tick();
            scrim.Tick(deltaTime);
            if (keysVersion != KeyBinds.Version)
                ShowKeys();
            if (!UiFocus.Has(this))
                return false;

            bool confirmed = MenuKeys.Confirm() || LayoutInput.GetKeyDown(KeyCode.Space) || keys.Clicked(mouse) == ContinueAction;
            if (!confirmed)
                return false;

            GameSounds.Play(SoundCue.MenuConfirm);
            Close();
            PlayerPrefs.SetInt(SeenKey, 1);
            PlayerPrefs.Save();
            return true;
        }

        public void Close()
        {
            UiFocus.Release(this);
            if (canvas != null)
                Object.Destroy(canvas.gameObject);
        }

        private void ShowKeys()
        {
            keysVersion = KeyBinds.Version;
            subtitle.text = $"Pick a room in the menu, walk to its door and press {KeyBinds.Label(KeyAction.Interact)}.";
            (string Keys, string Action)[] controls = Controls();
            for (int i = 0; i < controls.Length; i++)
                controlKeys[i].text = controls[i].Keys;
        }

        private static (string Keys, string Action)[] Controls()
        {
            bool gamepad = PadInput.IsActive;
            string move = gamepad
                ? "Left stick"
                : KeyBinds.Label(KeyAction.MoveForward) + KeyBinds.Label(KeyAction.MoveLeft) + KeyBinds.Label(KeyAction.MoveBack) + KeyBinds.Label(KeyAction.MoveRight);
            return new[]
            {
                (move, "Move"),
                (KeyBinds.Label(KeyAction.Jump), "Jump"),
                (gamepad ? "Right stick" : "Mouse", "Look around"),
                (KeyBinds.Label(KeyAction.FreeMouse), "Use the room menu"),
                (KeyBinds.Label(KeyAction.Interact), "Enter the door in front of you"),
                (gamepad ? PadInput.Label(PadBindings.Pause) : "Esc", "Pause, settings and controls"),
                (KeyBinds.Label(KeyAction.EmotionCalibration), "Calibrate emotions"),
                (KeyBinds.Label(KeyAction.EyeTrackingCalibration), "Calibrate eye tracking"),
                (KeyBinds.Label(KeyAction.CameraPanel), "Camera and sensor data"),
            };
        }
    }
}
