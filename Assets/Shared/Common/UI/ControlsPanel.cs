using System;
using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class ControlsPanel
    {
        private const float ScrimOpacity = 0.9f;
        private const float TabsHeight = 52f;
        private const float Width = 860f;
        private const int BackAction = 1;
        private const int CancelAction = 2;
        private const string Reserved = "Esc, Enter, arrows, digits and Backspace are reserved";

        private static readonly KeyHint[] Hints =
        {
            new("Category", 0, HintKey.Tabs),
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Change", 0, HintKey.Confirm),
            new("Back", BackAction, HintKey.Back),
        };

        private static readonly KeyHint[] ListeningHints =
        {
            new("Press a key", 0),
            new("Cancel", CancelAction, HintKey.Back),
        };

        private readonly IHubUi ui;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly ITabStrip tabs;
        private readonly IKeyBar keys;
        private readonly List<MenuEntry> entries = new();

        private KeyAction? listening;

        public ControlsPanel(IHubUi ui)
        {
            this.ui = ui;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen("KeyBindings", RowCount, Width, TabsHeight);
            string[] names = new string[KeyActionNames.Categories.Count];
            for (int i = 0; i < names.Length; i++)
                names[i] = KeyActionNames.Categories[i].Name;
            tabs = ui.TabStrip(screen, TabsHeight, names);
            keys = ui.KeyBar();
            keys.SetVisible(false);
        }

        public bool IsVisible { get; private set; }

        private static int RowCount
        {
            get
            {
                int count = 0;
                foreach ((_, KeyAction[] actions) in KeyActionNames.Categories)
                    count = Math.Max(count, actions.Length + 1);
                return count;
            }
        }

        private KeyAction[] Actions => KeyActionNames.Categories[tabs.Selected].Actions;

        public void Show()
        {
            if (IsVisible)
                return;

            IsVisible = true;
            listening = null;
            UiFocus.Capture(this);
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetHints(Hints);
            keys.SetVisible(true);
            tabs.SelectTab(0);
            ShowCategory();
        }

        public void Hide()
        {
            if (!IsVisible)
                return;

            IsVisible = false;
            listening = null;
            HubServices.Keys.IsCapturing = false;
            UiFocus.Release(this);
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
        }

        public void Tick(float deltaTime, IPointer mouse)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            tabs.Tick(deltaTime);
            if (!IsVisible)
                return;

            bool onTop = UiFocus.IsTop(this);
            screen.SetVisible(onTop);
            keys.SetVisible(onTop);
            if (!UiFocus.Has(this))
                return;

            if (listening.HasValue)
            {
                Listen(listening.Value, mouse);
                return;
            }

            if (keys.Clicked(mouse) == BackAction)
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                Hide();
                return;
            }

            if (tabs.HandleInput(mouse))
            {
                ShowCategory();
                return;
            }

            switch (screen.List.HandleInput(deltaTime, mouse))
            {
                case MenuAction.Back:
                    Hide();
                    break;
                case MenuAction.Confirmed:
                    Confirm(screen.List.Selected);
                    break;
            }
        }

        private static string Keys(KeyAction action)
        {
            string key = HubServices.Keys.KeyLabel(action);
            string button = HubServices.Keys.PadLabel(action);
            return button.Length == 0 ? key : $"{key}   {button}";
        }

        private void Confirm(int row)
        {
            if (row == Actions.Length)
            {
                HubServices.Keys.ResetBindings();
                Refresh("Default keys restored");
                return;
            }

            listening = Actions[row];
            HubServices.Keys.IsCapturing = true;
            keys.SetHints(ListeningHints);
            Refresh(Reserved);
        }

        private void Listen(KeyAction action, IPointer mouse)
        {
            if (keys.Clicked(mouse) == CancelAction || MenuKeys.Back())
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                StopListening(string.Empty);
                return;
            }

            if (HubServices.Keys.BindPressedKey(action) is not KeyBindResult result)
                return;

            if (result.IsReserved)
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                screen.SetFooter($"{result.KeyLabel} is reserved");
                return;
            }

            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            StopListening(result.Swapped is KeyAction swapped
                ? $"{KeyActionNames.Of(swapped)} moved to {HubServices.Keys.KeyLabel(swapped)}"
                : string.Empty);
        }

        private void StopListening(string footer)
        {
            listening = null;
            HubServices.Keys.IsCapturing = false;
            keys.SetHints(Hints);
            Refresh(footer);
        }

        private void ShowCategory()
        {
            Rebuild();
            screen.Show("Key bindings", entries, 0);
            screen.SetFooter(string.Empty);
            tabs.Layout();
        }

        private void Refresh(string footer)
        {
            Rebuild();
            for (int i = 0; i < entries.Count; i++)
                screen.List.SetItem(i, entries[i]);
            screen.SetFooter(footer);
        }

        private void Rebuild()
        {
            entries.Clear();
            foreach (KeyAction action in Actions)
                entries.Add(new MenuEntry(KeyActionNames.Of(action), listening == action ? "Press a key" : Keys(action)));

            entries.Add(new MenuEntry("Reset to defaults", icon: ui.ResetIcon));
        }
    }
}
