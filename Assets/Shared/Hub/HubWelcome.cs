using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Hub
{
    public sealed class HubWelcome
    {
        public const string SeenKey = "GameHub.Hub.WelcomeSeen";

        private const float ScrimOpacity = 0.85f;
        private const float Width = 1100f;
        private const float Height = 672f;
        private const float ControlsTop = 196f;
        private const float RowHeight = 48f;
        private const int ContinueAction = 1;

        private readonly IUiLayer layer;
        private readonly IUiNode page;
        private readonly IUiText subtitle;
        private readonly IUiText[] controlKeys;
        private readonly IScrim scrim;
        private readonly IKeyBar keys;

        private HubWelcome(IUiLayers layers)
        {
            layer = layers.Layer(nameof(HubWelcome), UiLayerOrder.Screen, false);
            scrim = layer.Scrim(ScrimOpacity);
            scrim.Show(true);
            page = layer.Group(UiRect.Centered(layer.Size, new Vector2(Width, Height)));

            IUiText title = layer.Text(new UiRect(0f, 0f, Width, 96f), UiType.Display, true, TextAlign.Center, UiPalette.Text, page);
            title.Text = "Welcome to the Game Hub";
            subtitle = layer.Text(new UiRect(0f, 104f, Width, 48f), UiType.Heading, false, TextAlign.Center, UiPalette.TextDim, page);

            (string Keys, string Action)[] controls = Controls();
            controlKeys = new IUiText[controls.Length];
            for (int i = 0; i < controls.Length; i++)
            {
                float y = ControlsTop + (i * RowHeight);
                controlKeys[i] = layer.Text(new UiRect((Width / 2f) - 420f, y, 400f, 44f), UiType.Body, true, TextAlign.Right, UiPalette.Accent, page);
                IUiText action = layer.Text(new UiRect((Width / 2f) + 20f, y, 500f, 44f), UiType.Body, false, TextAlign.Left, UiPalette.Text, page);
                action.Text = controls[i].Action;
            }

            keys = layer.KeyBar();
            keys.SetHints(new[] { new KeyHint("Continue", ContinueAction, HintKey.Confirm) });
            ShowKeys();
            UiFocus.Capture(this);
        }

        public static HubWelcome? ShowOnFirstVisit(IUiLayers layers)
        {
            return !AutomatedRun.IsOn && HubServices.Preferences.GetInt(SeenKey, 0) == 0 ? new HubWelcome(layers) : null;
        }

        public bool Tick(float deltaTime)
        {
            layer.Mouse.Tick();
            scrim.Tick(deltaTime);
            bool onTop = UiFocus.IsTop(this);
            page.Visible = onTop;
            keys.SetVisible(onTop);
            if (!onTop)
                return false;

            page.Rect = UiRect.Centered(layer.Size, new Vector2(Width, Height));
            ShowKeys();
            if (!UiFocus.Has(this))
                return false;

            if (!MenuKeys.Confirm() && !HubServices.Keys.Down(MenuKey.Space) && keys.Clicked(layer.Mouse) != ContinueAction)
                return false;

            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            Close();
            HubServices.Preferences.SetInt(SeenKey, 1);
            HubServices.Preferences.Save();
            return true;
        }

        public void Close()
        {
            UiFocus.Release(this);
            layer.Close();
        }

        private static (string Keys, string Action)[] Controls()
        {
            IHubKeys keys = HubServices.Keys;
            bool gamepad = keys.UsesGamepad;
            string move = gamepad
                ? "Left stick"
                : keys.Label(KeyAction.MoveForward) + keys.Label(KeyAction.MoveLeft) + keys.Label(KeyAction.MoveBack) + keys.Label(KeyAction.MoveRight);
            return new[]
            {
                (move, "Move"),
                (keys.Label(KeyAction.Jump), "Jump"),
                (gamepad ? "Right stick" : "Mouse", "Look around"),
                (keys.Label(KeyAction.FreeMouse), "Use the room menu"),
                (keys.Label(KeyAction.Interact), "Use the console, enter a door"),
                (keys.Label(KeyAction.EnterRoom), "Enter the chosen room without walking"),
                (gamepad ? PadBindings.Label(PadBindings.Pause, keys.PadStyle) : "Esc", "Pause, settings and controls"),
                (keys.Label(KeyAction.EmotionCalibration), "Calibrate emotions"),
                (keys.Label(KeyAction.EyeTrackingCalibration), "Calibrate eye tracking"),
                (keys.Label(KeyAction.CameraPanel), "Camera and sensor data"),
            };
        }

        private void ShowKeys()
        {
            subtitle.Text = $"Pick a room on the console, walk to its door and press {HubServices.Keys.Label(KeyAction.Interact)}.";
            (string Keys, string Action)[] controls = Controls();
            for (int i = 0; i < controls.Length; i++)
                controlKeys[i].Text = controls[i].Keys;
        }
    }
}
