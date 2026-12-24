using System;
using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class PlayerPanel
    {
        private const float ScrimOpacity = 0.86f;
        private const float Width = 760f;
        private const int NameRow = 0;
        private const int ForgetRow = 1;
        private const int CloseAction = 1;
        private const int SaveAction = 2;
        private const int CancelAction = 3;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Confirm", 0, HintKey.Confirm),
            new("Back", CloseAction, HintKey.Back),
        };

        private static readonly KeyHint[] TypingHints =
        {
            new("Save", SaveAction, HintKey.Confirm),
            new("Cancel", CancelAction, HintKey.Back),
        };

        private readonly IHubUi ui;
        private readonly Action<uint> forget;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly IKeyBar keys;
        private readonly MenuEntry[] entries = new MenuEntry[2];

        private uint player;
        private string? typed;
        private bool forgetArmed;

        public PlayerPanel(IHubUi ui, Action<uint> forget)
        {
            this.ui = ui;
            this.forget = forget;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen("Player", entries.Length, Width);
            keys = ui.KeyBar();
            keys.SetVisible(false);
        }

        public bool IsVisible { get; private set; }

        public void Show(uint shownPlayer)
        {
            if (IsVisible)
                return;

            IsVisible = true;
            player = shownPlayer;
            forgetArmed = false;
            UiFocus.Capture(this);
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetHints(Hints);
            keys.SetVisible(true);
            ShowPlayer(string.Empty);
        }

        public void Hide()
        {
            if (!IsVisible)
                return;

            StopTyping();
            IsVisible = false;
            UiFocus.Release(this);
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
        }

        public void Tick(float deltaTime, IPointer mouse)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            if (!IsVisible)
                return;

            bool onTop = UiFocus.IsTop(this);
            screen.SetVisible(onTop);
            keys.SetVisible(onTop);
            if (!UiFocus.Has(this))
                return;

            int clicked = keys.Clicked(mouse);
            if (typed != null)
            {
                Type(typed, clicked);
                return;
            }

            if (clicked == CloseAction)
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
                case MenuAction.Confirmed when screen.List.Selected == NameRow:
                    StartTyping();
                    return;
                case MenuAction.Confirmed when forgetArmed:
                    Hide();
                    forget(player);
                    return;
                case MenuAction.Confirmed:
                    forgetArmed = true;
                    Refresh();
                    return;
            }

            if (forgetArmed && screen.List.Selected != ForgetRow)
            {
                forgetArmed = false;
                Refresh();
            }
        }

        private void StartTyping()
        {
            typed = PlayerNames.Given(player);
            HubServices.Keys.IsCapturing = true;
            keys.SetHints(TypingHints);
            screen.SetFooter($"Leave it empty for {PlayerNames.Default(player)}");
            Refresh();
        }

        private void StopTyping()
        {
            if (typed == null)
                return;

            typed = null;
            HubServices.Keys.IsCapturing = false;
            keys.SetHints(Hints);
        }

        private void Type(string name, int clicked)
        {
            if (clicked == CancelAction || MenuKeys.Back())
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                StopTyping();
                ShowPlayer(string.Empty);
                return;
            }

            string next = PlayerNames.Type(name, HubServices.Keys.TypedText);
            if (clicked == SaveAction || MenuKeys.Confirm())
            {
                HubServices.Sounds.Play(SoundCue.MenuConfirm);
                bool saved = HubServices.UFeel.RenamePlayer(player, next.Trim());
                StopTyping();
                ShowPlayer(saved ? string.Empty : "The name could not be saved");
                return;
            }

            if (next == name)
                return;

            typed = next;
            Refresh();
        }

        private void ShowPlayer(string message)
        {
            Rebuild();
            screen.Show(PlayerNames.Of(player), entries, NameRow);
            screen.SetFooter(message);
        }

        private void Refresh()
        {
            Rebuild();
            for (int i = 0; i < entries.Length; i++)
                screen.List.SetItem(i, entries[i]);
        }

        private void Rebuild()
        {
            entries[NameRow] = typed == null ? new MenuEntry("Rename") : new MenuEntry("Name", $"{typed}|");
            entries[ForgetRow] = new MenuEntry(
                "Forget",
                caption: forgetArmed ? "Press again to confirm" : "Removes the face, name and calibrations",
                icon: ui.ResetIcon,
                isEnabled: typed == null);
        }
    }
}
