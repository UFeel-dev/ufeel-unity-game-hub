using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class ConsentScreen
    {
        public const string Notice =
            "The games react to your emotions, gaze, hands, body, voice and heart rate through your camera, microphone and heart-rate sensor.\n\n" +
            "Everything stays on this computer. Your calibrations are saved, but no image or sound.\n\n" +
            "Settings > Sensors > Privacy shows this again.";

        private const int Rows = 2;
        private const float ScrimOpacity = 0.94f;
        private const float Width = 900f;
        private const float HeaderHeight = 330f;
        private const int AcceptRow = 0;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Confirm", 0, HintKey.Confirm),
        };

        private static readonly MenuEntry[] Entries =
        {
            new("Accept"),
            new("Decline and quit"),
        };

        private readonly IHubUi ui;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly IKeyBar keys;

        private object? cursor;

        public ConsentScreen(IHubUi ui)
        {
            this.ui = ui;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen("Privacy", Rows, Width, HeaderHeight);
            screen.List.AllowBack = false;
            screen.SetHeaderText(Notice);
            keys = ui.KeyBar();
            keys.SetHints(Hints);
            keys.SetVisible(false);
        }

        public bool IsVisible { get; private set; }

        public void Show()
        {
            if (IsVisible)
                return;

            IsVisible = true;
            UiFocus.Capture(this);
            cursor = ui.CaptureCursor();
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetVisible(true);
            screen.Show("Privacy", Entries, AcceptRow);
        }

        /// <returns>True on the frame the player accepted.</returns>
        public bool Tick(float deltaTime, IPointer mouse)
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
                HubServices.UFeel.WithdrawConsent();
                GameFlow.Quit();
                return false;
            }

            HubServices.UFeel.GiveConsent();
            Hide();
            return true;
        }

        public void Hide()
        {
            if (!IsVisible)
                return;

            IsVisible = false;
            UiFocus.Release(this);
            if (cursor != null)
                ui.RestoreCursor(cursor);
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
        }
    }
}
