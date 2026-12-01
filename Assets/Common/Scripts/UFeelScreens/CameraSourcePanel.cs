using System;
using System.Collections.Generic;
using System.Linq;
using UFeel;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class CameraSourcePanel
    {
        private const int Rows = 6;
        private const float ScrimOpacity = 0.86f;
        private const int RefreshAction = 1;
        private const int CloseAction = 2;
        private const string InUse = "In use";
        private const string HighResolution = "1280×720";

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Use", 0, "Enter"),
            new("Refresh", RefreshAction, "R"),
            new("Close", CloseAction, "Esc"),
        };

        private readonly Scrim scrim;
        private readonly ListScreen screen;
        private readonly KeyBar keys;
        private readonly List<MenuEntry> entries = new();
        private readonly List<string?> ids = new();

        private IReadOnlyList<CameraDevice> cameras = Array.Empty<CameraDevice>();
        private bool loading;
        private string? message;
        private CursorLockMode previousLockState;
        private bool previousCursorVisible;

        public CameraSourcePanel(UiKit kit, Transform parent)
        {
            scrim = new Scrim(kit, parent, ScrimOpacity);
            screen = new ListScreen(kit, parent, "Camera", Rows);
            keys = new KeyBar(kit, parent);
            keys.Set(Hints);
            keys.SetVisible(false);
        }

        public bool IsVisible { get; private set; }

        private int ResolutionRow => ids.Count;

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
            Render(true);
            Refresh();
        }

        public void Hide()
        {
            if (!IsVisible)
                return;

            IsVisible = false;
            UiFocus.Release(this);
            Cursor.lockState = previousLockState;
            Cursor.visible = previousCursorVisible;
            scrim.Show(false, Fader.DefaultSeconds);
            screen.Hide();
            keys.SetVisible(false);
        }

        public void Tick(float deltaTime, PointerInput mouse)
        {
            scrim.Tick(deltaTime);
            screen.Tick(deltaTime);
            if (!IsVisible || !UiFocus.Has(this))
                return;

            int clicked = keys.Clicked(mouse);
            if (clicked == CloseAction)
            {
                GameSounds.Play(SoundCue.MenuBack);
                Hide();
                return;
            }

            if (clicked == RefreshAction || LayoutInput.GetKeyDown(KeyCode.R))
            {
                GameSounds.Play(SoundCue.MenuConfirm);
                Refresh();
                return;
            }

            switch (screen.List.HandleInput(deltaTime, mouse))
            {
                case MenuAction.Back:
                    Hide();
                    break;
                case MenuAction.Confirmed when !loading && UFeelAPI.IsAvailable:
                    int selected = screen.List.Selected;
                    if (selected == ResolutionRow)
                        Select(UFeelAPI.Cameras.SelectedId, !UFeelAPI.Cameras.IsHighResolution, entries[selected].Label);
                    else
                        Select(ids[selected], UFeelAPI.Cameras.IsHighResolution, entries[selected].Label);
                    break;
            }
        }

        private void Render(bool resetSelection)
        {
            if (!IsVisible)
                return;

            string? selectedId = UFeelAPI.Cameras.SelectedId;
            bool selectedListed = cameras.Any(camera => camera.Id == selectedId);
            int inUse = -1;
            entries.Clear();
            ids.Clear();
            foreach (CameraDevice camera in cameras)
            {
                bool used = selectedId is null ? camera.IsDefault : camera.Id == selectedId;
                inUse = used ? entries.Count : inUse;
                entries.Add(new MenuEntry(camera.Name, used ? InUse : string.Empty, CameraCaption(camera)));
                ids.Add(camera.IsDefault ? null : camera.Id);
            }

            entries.Add(new MenuEntry("Resolution", UFeelAPI.Cameras.IsHighResolution ? HighResolution : "Default"));

            int selected = resetSelection ? Math.Max(0, inUse) : Math.Min(screen.List.Selected, entries.Count - 1);
            screen.Show("Camera", entries, selected);
            string? unplugged = selectedId != null && !selectedListed && cameras.Count > 0 ? "The chosen camera is unplugged" : null;
            string? footer = UFeelAPI.DemoVideo != null ? "Demo video instead of the camera" : message ?? unplugged;
            screen.SetFooter(loading ? "Loading..." : footer ?? string.Empty);
        }

        private static string CameraCaption(CameraDevice camera)
        {
            if (camera.IsDefault && camera.IsInfrared)
                return "Default, infrared";
            if (camera.IsDefault)
                return "Default";
            return camera.IsInfrared ? "Infrared" : string.Empty;
        }

        private async void Refresh(string? notice = null)
        {
            loading = true;
            message = UFeelAPI.IsAvailable ? notice : "UFeel is unavailable";
            Render(false);

            try
            {
                cameras = await UFeelAPI.Cameras.GetAsync();
                if (UFeelAPI.IsAvailable && cameras.Count == 0)
                    message = "No camera found";
            }
            catch (OperationCanceledException)
            {
            }
            catch (InvalidOperationException exception)
            {
                message = exception.Message;
                Debug.LogException(exception);
            }
            finally
            {
                loading = false;
            }

            Render(true);
        }

        private async void Select(string? id, bool highResolution, string label)
        {
            loading = true;
            message = null;
            Render(false);
            bool selected = true;

            try
            {
                selected = await UFeelAPI.Cameras.SelectAsync(id, highResolution);
            }
            catch (OperationCanceledException)
            {
            }
            catch (InvalidOperationException exception)
            {
                message = exception.Message;
                Debug.LogException(exception);
            }
            finally
            {
                loading = false;
            }

            if (!selected)
                Refresh($"\"{label}\" is unavailable");
            else
                Render(false);
        }
    }
}
