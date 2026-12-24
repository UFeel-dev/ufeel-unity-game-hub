using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameHub.Platform;

namespace GameHub.Common
{
    public abstract class DevicePanel
    {
        private const int Rows = 6;
        private const float ScrimOpacity = 0.86f;
        private const int RefreshAction = 1;
        private const int CloseAction = 2;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Use", 0, HintKey.Confirm),
            new("Refresh", RefreshAction, "R"),
            new("Close", CloseAction, HintKey.Back),
        };

        private readonly IHubUi ui;
        private readonly string title;
        private readonly IScrim scrim;
        private readonly IListScreen screen;
        private readonly IKeyBar keys;
        private readonly List<MenuEntry> entries = new();

        private DeviceRows rows = DeviceRows.Empty;
        private bool loading;
        private int request;
        private string? message;
        private object? cursor;

        protected DevicePanel(IHubUi ui, string title)
        {
            this.ui = ui;
            this.title = title;
            scrim = ui.Scrim(ScrimOpacity);
            screen = ui.ListScreen(title, Rows);
            keys = ui.KeyBar();
            keys.SetHints(Hints);
            keys.SetVisible(false);
        }

        public bool IsVisible { get; private set; }

        protected abstract string NoDevice { get; }

        protected virtual string? Notice => null;

        public void Toggle()
        {
            if (IsVisible)
                Hide();
            else
                Show();
        }

        public void Show()
        {
            if (IsVisible)
                return;

            IsVisible = true;
            UiFocus.Capture(this);
            cursor = ui.CaptureCursor();
            scrim.Show(true, Fader.DefaultSeconds);
            keys.SetVisible(true);
            Render(true);
            Refresh();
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

        public void OnDevicesChanged()
        {
            if (IsVisible)
                Refresh();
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

            if (!loading && ExtraRowsChanged())
                Render(false);

            int clicked = keys.Clicked(mouse);
            if (clicked == CloseAction)
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                Hide();
                return;
            }

            if (clicked == RefreshAction || HubServices.Keys.LetterDown('r'))
            {
                HubServices.Sounds.Play(SoundCue.MenuConfirm);
                Refresh();
                return;
            }

            switch (screen.List.HandleInput(deltaTime, mouse))
            {
                case MenuAction.Back:
                    Hide();
                    break;
                case MenuAction.Confirmed when !loading && HubServices.UFeel.IsAvailable && entries.Count > 0:
                    Use(screen.List.Selected);
                    break;
            }
        }

        protected abstract Task<int> LoadAsync();

        protected abstract DeviceRows Describe();

        protected abstract Task<bool> UseDeviceAsync(string? id);

        protected virtual IEnumerable<MenuEntry> ExtraRows() => Array.Empty<MenuEntry>();

        protected virtual bool ExtraRowsChanged() => false;

        protected virtual Task<bool> UseExtraRowAsync(int row) => Task.FromResult(true);

        private void Render(bool resetSelection)
        {
            if (!IsVisible)
                return;

            rows = Describe();
            entries.Clear();
            entries.AddRange(rows.Entries);
            entries.AddRange(ExtraRows());
            int selected = resetSelection ? Math.Max(0, rows.InUseRow) : Math.Min(screen.List.Selected, Math.Max(0, entries.Count - 1));
            screen.Show(title, entries, selected);
            screen.SetFooter(loading ? "Loading..." : Notice ?? message ?? rows.Footer ?? string.Empty);
        }

        private async void Refresh(string? notice = null)
        {
            int current = ++request;
            loading = true;
            message = HubServices.UFeel.IsAvailable ? notice : "UFeel is unavailable";
            Render(false);
            int found = -1;

            try
            {
                found = await LoadAsync();
            }
            catch (OperationCanceledException)
            {
            }
            catch (InvalidOperationException exception)
            {
                message = exception.Message;
                HubServices.Log.Exception(exception);
            }

            if (current != request)
                return;

            loading = false;
            if (found == 0 && HubServices.UFeel.IsAvailable)
                message = NoDevice;
            Render(true);
        }

        private async void Use(int row)
        {
            string label = entries[row].Label;
            int current = ++request;
            loading = true;
            message = null;
            Render(false);
            bool used = true;

            try
            {
                used = row < rows.Ids.Count ? await UseDeviceAsync(rows.Ids[row]) : await UseExtraRowAsync(row - rows.Ids.Count);
            }
            catch (OperationCanceledException)
            {
            }
            catch (InvalidOperationException exception)
            {
                message = exception.Message;
                HubServices.Log.Exception(exception);
            }

            if (current != request)
                return;

            loading = false;
            if (used)
                Render(false);
            else
                Refresh($"\"{label}\" is unavailable");
        }
    }
}
