using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class PlayersPanel
    {
        public const string Notice =
            "UFeel can recognize your face and load your own calibrations.\n" +
            "Your face stays on this computer as numbers, with no picture.";

        private const string Title = "Players";
        private const int Rows = 6;
        private const float ScrimOpacity = 0.86f;
        private const float Width = 760f;
        private const float HeaderHeight = 120f;
        private const int CloseAction = 1;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Confirm", 0, HintKey.Confirm),
            new("Close", CloseAction, HintKey.Back),
        };

        private readonly IHubUi ui;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly IKeyBar keys;
        private readonly List<MenuEntry> entries = new();
        private readonly List<(PlayerRow Row, uint Player)> actions = new();

        private (bool Supported, bool Enabled, bool Remembering, int Progress, uint Player, IReadOnlyList<uint> Players) shown;
        private (PlayerRow Row, uint Player)? armed;
        private bool busy;
        private string message = string.Empty;
        private object? cursor;

        public PlayersPanel(IHubUi ui)
        {
            this.ui = ui;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen(Title, Rows, Width, HeaderHeight);
            screen.SetHeaderText(Notice);
            keys = ui.KeyBar();
            keys.SetHints(Hints);
            keys.SetVisible(false);
        }

        private enum PlayerRow
        {
            Recognize,
            Remember,
            Player,
            Everyone,
        }

        public bool IsVisible { get; private set; }

        public static string Name(uint player) => FormattableString.Invariant($"Player {player}");

        public void Show()
        {
            if (IsVisible)
                return;

            IsVisible = true;
            armed = null;
            message = string.Empty;
            UiFocus.Capture(this);
            cursor = ui.CaptureCursor();
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetVisible(true);
            Render(0);
        }

        public void Hide()
        {
            if (!IsVisible)
                return;

            HubServices.UFeel.CancelRememberingPlayer();
            IsVisible = false;
            UiFocus.Release(this);
            if (cursor != null)
                ui.RestoreCursor(cursor);
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            entries.Clear();
            keys.SetVisible(false);
        }

        public void Tick(float deltaTime, IPointer mouse)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            if (!IsVisible || !UiFocus.Has(this))
                return;

            if (keys.Clicked(mouse) == CloseAction)
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                Hide();
                return;
            }

            switch (screen.List.HandleInput(deltaTime, mouse))
            {
                case MenuAction.Back:
                    Hide();
                    return;
                case MenuAction.Decrease or MenuAction.Increase when actions[screen.List.Selected].Row == PlayerRow.Recognize:
                case MenuAction.Confirmed:
                    Use(actions[screen.List.Selected]);
                    break;
            }

            if (armed != null && armed != actions[screen.List.Selected])
            {
                armed = null;
                Render(screen.List.Selected);
            }
            else if (shown != Read())
            {
                Render(screen.List.Selected);
            }
        }

        private static (bool Supported, bool Enabled, bool Remembering, int Progress, uint Player, IReadOnlyList<uint> Players) Read()
        {
            IUFeel ufeel = HubServices.UFeel;
            return (
                ufeel.IsPlayerRecognitionSupported,
                ufeel.IsPlayerRecognitionEnabled,
                ufeel.IsRememberingPlayer,
                (int)MathF.Round(ufeel.PlayerRecognition.RememberProgress * 100f),
                ufeel.PlayerId,
                ufeel.Players);
        }

        private static string RememberCaption(IUFeel ufeel)
        {
            if (!ufeel.IsRememberingPlayer)
                return "Face the camera, closer than anyone else";

            return "Look at the camera, press again to cancel";
        }

        private void Use((PlayerRow Row, uint Player) action)
        {
            IUFeel ufeel = HubServices.UFeel;
            if (!ufeel.IsPlayerRecognitionSupported)
                return;

            message = string.Empty;
            switch (action.Row)
            {
                case PlayerRow.Recognize:
                    ufeel.IsPlayerRecognitionEnabled = !ufeel.IsPlayerRecognitionEnabled;
                    break;
                case PlayerRow.Remember when ufeel.IsRememberingPlayer:
                    ufeel.CancelRememberingPlayer();
                    break;
                case PlayerRow.Remember when ufeel.IsPlayerRecognitionEnabled:
                    Run(RememberAsync);
                    break;
                case PlayerRow.Player or PlayerRow.Everyone when armed == action:
                    armed = null;
                    Run(() => action.Row == PlayerRow.Everyone ? ufeel.ForgetEveryPlayerAsync() : ufeel.ForgetPlayerAsync(action.Player));
                    break;
                case PlayerRow.Player or PlayerRow.Everyone when !busy:
                    armed = action;
                    break;
            }

            Render(screen.List.Selected);
        }

        private static async Task<bool> RememberAsync()
        {
            await HubServices.UFeel.RememberPlayerAsync();
            return true;
        }

        private async void Run(Func<Task<bool>> change)
        {
            if (busy)
                return;

            busy = true;
            try
            {
                if (!await change())
                    message = "The files of this player could not be changed";
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception exception) when (exception is InvalidOperationException or IOException)
            {
                message = exception.Message;
                HubServices.Log.Exception(exception);
            }

            busy = false;
            if (IsVisible)
                Render(screen.List.Selected);
        }

        private void Render(int selected)
        {
            IUFeel ufeel = HubServices.UFeel;
            shown = Read();
            int previous = entries.Count;
            entries.Clear();
            actions.Clear();

            bool supported = ufeel.IsPlayerRecognitionSupported;
            bool enabled = supported && ufeel.IsPlayerRecognitionEnabled;
            Add(PlayerRow.Recognize, new MenuEntry("Recognize players", enabled ? "On" : "Off", supported ? string.Empty : "Unavailable", isEnabled: supported));
            Add(PlayerRow.Remember, new MenuEntry(
                "Remember me",
                ufeel.IsRememberingPlayer ? FormattableString.Invariant($"{shown.Progress}%") : string.Empty,
                enabled ? RememberCaption(ufeel) : string.Empty,
                isEnabled: enabled));

            foreach (uint player in ufeel.Players)
            {
                bool playing = enabled && player == ufeel.PlayerId;
                Add(PlayerRow.Player, new MenuEntry(Name(player), playing ? "Playing" : string.Empty, ForgetCaption(PlayerRow.Player, player), ui.ResetIcon), player);
            }

            if (ufeel.Players.Count > 1)
                Add(PlayerRow.Everyone, new MenuEntry("Forget everyone", caption: ForgetCaption(PlayerRow.Everyone, 0), icon: ui.ResetIcon));

            if (entries.Count != previous)
            {
                screen.Show(Title, entries, Math.Min(selected, entries.Count - 1));
            }
            else
            {
                for (int i = 0; i < entries.Count; i++)
                    screen.List.SetItem(i, entries[i]);
            }

            screen.SetFooter(message);
        }

        private string ForgetCaption(PlayerRow row, uint player)
        {
            if (armed == (row, player))
                return "Press again to confirm";

            return row == PlayerRow.Player ? "Forget the face and calibrations" : "Remove every face and player calibration";
        }

        private void Add(PlayerRow row, MenuEntry entry, uint player = 0)
        {
            entries.Add(entry);
            actions.Add((row, player));
        }
    }
}
