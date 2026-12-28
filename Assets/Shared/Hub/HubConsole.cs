using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Hub
{
    public sealed class HubConsole
    {
        public static readonly Vector2 ScreenSize = new(1500f, 640f);

        private const int Columns = 3;
        private const float Margin = 40f;
        private const float ColumnWidth = 312f;
        private const float ColumnGap = 14f;
        private const float HeadingHeight = 46f;
        private const float RowHeight = 72f;
        private const float GroupGap = 18f;
        private const float PanelLeft = 1052f;
        private const float PanelWidth = 408f;
        private const float DisplayHeight = 126f;
        private const float KeyGap = 10f;
        private const float KeyWidth = (PanelWidth - (2f * KeyGap)) / 3f;
        private const float KeyHeight = 66f;
        private const float ButtonWidth = (PanelWidth - KeyGap) / 2f;
        private const float ButtonHeight = 82f;
        private const float Radius = 6f;
        private const float UnfinishedStrength = 0.5f;
        private const float DarkPlate = 0.32f;
        private const float CursorSize = 26f;

        private static readonly UiSkin Skin = UiSkin.Hub;
        private static readonly Rgba Idle = new(Skin.Ink, 0.09f);
        private static readonly Rgba Aimed = new(Skin.Ink, 0.28f);
        private static readonly Rgba Off = new(Skin.Ink, 0.04f);

        private readonly IUiLayer layer;
        private readonly DoorMenu menu;
        private readonly List<Control> controls = new();
        private readonly IUiBox plate;
        private readonly IUiText plateNumber;
        private readonly IUiText name;
        private readonly IUiText detail;
        private readonly IUiText prompt;
        private readonly IUiIcon cursor;
        private (Control? Aimed, string Typed, HubDoor? Target, Vector2? Aim, bool Drawn) shown;

        public HubConsole(IUiLayer layer, DoorMenu menu)
        {
            this.layer = layer;
            this.menu = menu;
            layer.Solid(new UiRect(Vector2.Zero, ScreenSize), Skin.Fill);
            AddRooms();
            layer.Solid(new UiRect(PanelLeft - 30f, Margin, 2f, ScreenSize.Y - (2f * Margin)), new Rgba(Skin.Ink, 0.16f));

            plate = layer.Rounded(new UiRect(PanelLeft, Margin, 78f, 108f), Skin.Ink, Radius);
            plateNumber = layer.Text(new UiRect(PanelLeft, Margin, 78f, 108f), UiType.Title, true, TextAlign.Center, Skin.Fill);
            name = layer.Text(new UiRect(PanelLeft + 98f, Margin + 10f, PanelWidth - 98f, 50f), 38f, true, TextAlign.Left, Skin.Ink);
            detail = layer.Text(new UiRect(PanelLeft + 98f, Margin + 60f, PanelWidth - 98f, 38f), UiType.Body, false, TextAlign.Left, Skin.InkDim);
            prompt = layer.Text(new UiRect(PanelLeft, Margin, PanelWidth, 108f), UiType.Heading, false, TextAlign.Left, Skin.Ink);
            prompt.Text = "Pick a room or type a number";
            AddKeys();
            cursor = layer.Icon(default, UiIcon.Ring, Skin.Ink);
        }

        public string? Hint { get; private set; }

        public bool Tick(Vector2? aim, bool pressed)
        {
            Control? aimed = aim is { } point ? controls.Find(control => control.Rect.Contains(point) && control.IsOn()) : null;
            if (aimed != null && pressed)
            {
                HubServices.Sounds.Play(SoundCue.MenuConfirm);
                aimed.Press();
                if (!aimed.IsOn())
                    aimed = null;
            }

            Hint = aimed?.Hint();
            (Control?, string, HubDoor?, Vector2?, bool) wanted = (aimed, menu.Typed, menu.Target, aim, true);
            if (shown == wanted)
                return false;

            shown = wanted;
            Refresh(aimed, aim);
            return true;
        }

        private void AddRooms()
        {
            float[] heights = menu.Categories.Select(category => HeadingHeight + (category.Doors.Count * RowHeight)).ToArray();
            float limit = heights.DefaultIfEmpty(0f).Max();
            int[] columns = ColumnsWithin(heights, limit);
            while (columns.Length > 0 && columns[0] >= Columns)
            {
                limit += RowHeight / 2f;
                columns = ColumnsWithin(heights, limit);
            }

            float top = Margin;
            for (int i = 0; i < heights.Length; i++)
            {
                if (i > 0 && columns[i] != columns[i - 1])
                    top = Margin;

                float left = Margin + ((columns[0] - columns[i]) * (ColumnWidth + ColumnGap));
                DoorCategory<HubDoor> category = menu.Categories[i];
                IUiText heading = layer.Text(new UiRect(left + 8f, top, ColumnWidth - 8f, HeadingHeight), 24f, false, TextAlign.Left, Skin.InkDim);
                heading.Text = category.Name;
                for (int row = 0; row < category.Doors.Count; row++)
                    AddRoom(category.Doors[row], new UiRect(left, top + HeadingHeight + (row * RowHeight), ColumnWidth, RowHeight - 4f));

                top += heights[i] + GroupGap;
            }
        }

        // Columns count from the right, which keeps the first one from being the tallest.
        private static int[] ColumnsWithin(float[] heights, float limit)
        {
            int[] columns = new int[heights.Length];
            int column = 0;
            float used = 0f;
            for (int i = heights.Length - 1; i >= 0; i--)
            {
                if (used > 0f && used + heights[i] > limit)
                {
                    column++;
                    used = 0f;
                }

                used += heights[i] + GroupGap;
                columns[i] = column;
            }

            return columns;
        }

        private void AddRoom(HubDoor door, UiRect rect)
        {
            Rgba color = PlateOf(door);
            IUiBox box = layer.Rounded(rect, Off, Radius);
            UiRect number = new(rect.X + 8f, rect.Y + 5f, 46f, rect.Height - 10f);
            layer.Rounded(number, color, 3f);
            layer.Text(number, 28f, true, TextAlign.Center, NumberInk(color)).Text = NumberOf(door);
            IUiText label = layer.Text(new UiRect(rect.X + 68f, rect.Y, rect.Width - 72f, rect.Height), 36f, true, TextAlign.Left, Skin.Ink);
            label.Text = door.Room;
            controls.Add(new Control(rect, box, label, () => menu.Go(door), () => true, () => $"Call {door.Room}") { Door = door });
        }

        private void AddKeys()
        {
            float top = Margin + DisplayHeight;
            for (int digit = 1; digit <= 9; digit++)
            {
                int column = (digit - 1) % 3;
                int row = (digit - 1) / 3;
                AddDigit(digit, new UiRect(PanelLeft + (column * (KeyWidth + KeyGap)), top + (row * (KeyHeight + KeyGap)), KeyWidth, KeyHeight));
            }

            top += 3f * (KeyHeight + KeyGap);
            AddDigit(0, new UiRect(PanelLeft, top, (2f * KeyWidth) + KeyGap, KeyHeight));
            AddKey("Erase", UiType.Body, new UiRect(PanelLeft + (2f * (KeyWidth + KeyGap)), top, KeyWidth, KeyHeight), menu.Erase, () => menu.IsTyping, () => "Erase");

            top += KeyHeight + KeyGap + 8f;
            AddKey("Call door", UiType.Heading, new UiRect(PanelLeft, top, ButtonWidth, ButtonHeight), menu.Call, () => menu.Target != null, () => $"Call {NameOf(menu.Target)}");
            AddKey("Enter now", UiType.Heading, new UiRect(PanelLeft + ButtonWidth + KeyGap, top, ButtonWidth, ButtonHeight), () => menu.Enter(menu.Target), () => menu.Target?.CanEnter == true, () => menu.Target?.SkipLabel ?? string.Empty);
        }

        private void AddDigit(int digit, UiRect rect)
        {
            string text = digit.ToString(CultureInfo.InvariantCulture);
            AddKey(text, 36f, rect, () => menu.Type(digit), () => true, () => $"Type {text}");
        }

        private void AddKey(string text, float size, UiRect rect, Action press, Func<bool> isOn, Func<string> hint)
        {
            IUiBox box = layer.Rounded(rect, Idle, Radius);
            IUiText label = layer.Text(rect, size, true, TextAlign.Center, Skin.Ink);
            label.Text = text;
            controls.Add(new Control(rect, box, label, press, isOn, hint));
        }

        private void Refresh(Control? aimed, Vector2? aim)
        {
            HubDoor? target = menu.Target;
            foreach (Control control in controls)
                Paint(control, control == aimed, target);

            bool typing = menu.IsTyping;
            bool filled = typing || target != null;
            prompt.Visible = !filled;
            plate.Visible = filled;
            plateNumber.Visible = filled;
            name.Visible = filled;
            detail.Visible = target != null;
            plate.Color = target is { HasRoom: true } ? PlateOf(target) : Skin.InkDim;
            plateNumber.Color = NumberInk(plate.Color);
            plateNumber.Text = typing ? menu.Typed : NumberOf(target);
            name.Text = target != null ? NameOf(target) : $"No door {menu.Typed}";
            name.Color = target != null ? Skin.Ink : UiPalette.Danger;
            detail.Text = DetailOf(target);

            cursor.Visible = aim != null;
            if (aim is { } point)
                cursor.Rect = new UiRect(point - new Vector2(CursorSize / 2f, CursorSize / 2f), new Vector2(CursorSize, CursorSize));
        }

        private static void Paint(Control control, bool aimed, HubDoor? target)
        {
            if (control.Door is { } door)
            {
                bool selected = door == target;
                control.Box.Color = selected ? Skin.Accent : Fill(aimed, new Rgba(Skin.Ink, 0f));
                control.Label.Color = selected ? Skin.Fill : InkOf(door);
                return;
            }

            bool on = control.IsOn();
            control.Box.Color = Fill(aimed, on ? Idle : Off);
            control.Label.Color = on ? Skin.Ink : UiPalette.TextFaint;
        }

        private static Rgba Fill(bool aimed, Rgba idle) => aimed ? Aimed : idle;

        private static Rgba PlateOf(HubDoor door)
        {
            float strength = door.IsInProgress ? UnfinishedStrength : 1f;
            return new Rgba(door.Color.R * strength, door.Color.G * strength, door.Color.B * strength);
        }

        private static Rgba NumberInk(Rgba plate) => (0.3f * plate.R) + (0.59f * plate.G) + (0.11f * plate.B) < DarkPlate ? Skin.Ink : Skin.Fill;

        private static Rgba InkOf(HubDoor door) => door.IsInProgress ? Skin.InkDim : Skin.Ink;

        private static string NumberOf(HubDoor? door) => door?.Number.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

        private static string NameOf(HubDoor? door) => door is { HasRoom: false } ? $"door {NumberOf(door)}" : door?.Room ?? string.Empty;

        private static string DetailOf(HubDoor? door)
        {
            if (door is not { HasRoom: true })
                return "No room";
            return door.IsInProgress ? "In progress" : door.Category;
        }

        private sealed class Control
        {
            public Control(UiRect rect, IUiBox box, IUiText label, Action press, Func<bool> isOn, Func<string> hint)
            {
                Rect = rect;
                Box = box;
                Label = label;
                Press = press;
                IsOn = isOn;
                Hint = hint;
            }

            public UiRect Rect { get; }

            public IUiBox Box { get; }

            public IUiText Label { get; }

            public Action Press { get; }

            public Func<bool> IsOn { get; }

            public Func<string> Hint { get; }

            public HubDoor? Door { get; init; }
        }
    }
}
