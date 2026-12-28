using System;
using System.Collections.Generic;

namespace GameHub.Common
{
    public sealed partial class UiTable
    {
        private sealed class CellView
        {
            private const float IconSize = 22f;
            private const float PipSize = 12f;
            private const float PipGap = 5f;
            private const float ButtonGap = 6f;
            private const float MinimumButtonWidth = 52f;
            private const float StepperButtonWidth = 38f;
            private const float StepperWidth = 220f;
            private const float SwitchWidth = 46f;
            private const float SwitchHeight = 24f;
            private const float BarHeight = 6f;
            private const float BarValueWidth = 76f;

            private static readonly string[] StepperLabels = { "-", "+" };

            private readonly IUiLayer layer;
            private readonly IUiNode root;
            private readonly float width;
            private readonly float height;
            private readonly TextAlign align;
            private readonly IUiText label;
            private readonly List<IUiIcon> pips = new();
            private readonly List<UiButton> buttons = new();
            private IUiIcon? icon;
            private IUiBox? barTrack;
            private IUiBox? barFill;
            private IUiBox? switchTrack;
            private IUiBox? switchKnob;
            private TableCellKind kind;
            private int activeButtons;

            public CellView(IUiLayer layer, IUiNode parent, UiRect area, TextAlign align)
            {
                this.layer = layer;
                this.align = align;
                width = area.Width;
                height = area.Height;
                root = layer.Group(area, false, parent);
                label = layer.Text(new UiRect(0f, 0f, width, height), UiType.Small, false, Vertical(align), UiPalette.Text, root);
            }

            public void Bind(TableCell cell, bool enabled)
            {
                kind = cell.Kind;
                label.Visible = true;
                label.Bold = cell.Bold;
                label.Text = cell.Content;
                Rgba text = cell.Kind == TableCellKind.Text && cell.Tint is Rgba tint ? tint : UiPalette.Text;
                label.Color = enabled ? text : text.Lerp(UiPalette.TextFaint, 0.85f);
                label.Align = Vertical(align);
                label.Rect = new UiRect(0f, 0f, width, height);
                if (icon != null)
                    icon.Visible = false;
                foreach (IUiIcon pip in pips)
                    pip.Visible = false;
                if (barTrack != null)
                    barTrack.Visible = false;
                if (switchTrack != null)
                    switchTrack.Visible = false;
                foreach (UiButton button in buttons)
                    button.Visible = false;
                activeButtons = 0;

                switch (cell.Kind)
                {
                    case TableCellKind.Icon:
                        BindIcon(cell, enabled);
                        break;
                    case TableCellKind.Pips:
                        BindPips(cell, enabled);
                        break;
                    case TableCellKind.Bar:
                        BindBar(cell, enabled);
                        break;
                    case TableCellKind.Buttons:
                        label.Visible = false;
                        BindButtons(cell.Labels, enabled);
                        for (int i = 0; i < cell.Labels.Count; i++)
                        {
                            buttons[i].Active = i == cell.Active;
                            buttons[i].Enabled = enabled && (i >= cell.Disabled.Count || !cell.Disabled[i]);
                        }

                        break;
                    case TableCellKind.Stepper:
                        BindStepper(enabled);
                        break;
                    case TableCellKind.Switch:
                        BindSwitch(cell, enabled);
                        break;
                }
            }

            public int ButtonAt(IUiPointer mouse)
            {
                if (kind == TableCellKind.Switch)
                    return switchTrack != null && switchTrack.Visible && mouse.IsOver(switchTrack) ? 0 : -1;

                for (int i = 0; i < activeButtons; i++)
                {
                    if (buttons[i].IsHovered(mouse))
                        return i;
                }

                return -1;
            }

            public void Tick(float deltaTime, IUiPointer? mouse)
            {
                for (int i = 0; i < activeButtons; i++)
                    buttons[i].Tick(deltaTime, mouse);
            }

            private float StartX(float contentWidth)
            {
                return Vertical(align) switch
                {
                    TextAlign.Center => (width - contentWidth) / 2f,
                    TextAlign.Right => width - contentWidth,
                    _ => 0f,
                };
            }

            private void BindIcon(TableCell cell, bool enabled)
            {
                UiRect rect = new(0f, (height - IconSize) / 2f, IconSize, IconSize);
                icon ??= layer.Icon(rect, cell.Icon, UiPalette.Text, root);
                icon.Visible = true;
                icon.Icon = cell.Icon;
                Rgba tint = cell.Tint ?? UiPalette.TextDim;
                icon.Color = enabled ? tint : tint.Lerp(UiPalette.TextFaint, 0.6f);
                icon.Rect = rect;
                label.Align = TextAlign.Left;
                label.Rect = new UiRect(IconSize + 10f, 0f, Math.Max(1f, width - IconSize - 10f), height);
            }

            private void BindPips(TableCell cell, bool enabled)
            {
                while (pips.Count < cell.Total)
                    pips.Add(layer.Icon(default, UiSkin.Current.Marker == UiMarker.Hexagon ? UiIcon.Hexagon : UiIcon.Circle, UiPalette.Text, root));

                float pipsWidth = (cell.Total * (PipSize + PipGap)) - PipGap;
                float textWidth = cell.Content.Length > 0 ? label.Measure(cell.Content).X + 10f : 0f;
                float x = StartX(pipsWidth + textWidth);
                Rgba tint = cell.Tint ?? UiPalette.Accent;
                for (int i = 0; i < cell.Total; i++)
                {
                    pips[i].Visible = true;
                    pips[i].Color = i < cell.Filled && enabled ? tint : UiPalette.Text.WithAlpha(i < cell.Filled ? 0.4f : 0.2f);
                    pips[i].Rect = new UiRect(x + (i * (PipSize + PipGap)), (height - PipSize) / 2f, PipSize, PipSize);
                }

                label.Align = TextAlign.Left;
                label.Rect = new UiRect(x + pipsWidth + 10f, 0f, Math.Max(1f, textWidth), height);
            }

            private void BindBar(TableCell cell, bool enabled)
            {
                barTrack ??= layer.Solid(default, UiPalette.Line, root);
                barFill ??= layer.Solid(default, UiPalette.Accent, barTrack);
                barTrack.Visible = true;
                float trackWidth = Math.Max(1f, width - BarValueWidth - 8f);
                barTrack.Rect = new UiRect(0f, (height - BarHeight) / 2f, trackWidth, BarHeight);
                barFill.Rect = new UiRect(0f, 0f, trackWidth * cell.Ratio, BarHeight);
                barFill.Color = enabled ? cell.Tint ?? UiPalette.Accent : UiPalette.TextFaint;
                label.Align = TextAlign.Right;
                label.Rect = new UiRect(width - BarValueWidth, 0f, BarValueWidth, height);
            }

            private void BindButtons(IReadOnlyList<string> labels, bool enabled)
            {
                while (buttons.Count < labels.Count)
                    buttons.Add(new UiButton(layer, string.Empty, UiType.Tiny, root));

                activeButtons = labels.Count;
                float buttonHeight = Math.Min(34f, height - 12f);
                float[] widths = new float[labels.Count];
                float total = -ButtonGap;
                for (int i = 0; i < labels.Count; i++)
                {
                    buttons[i].Text = labels[i];
                    widths[i] = Math.Max(MinimumButtonWidth, buttons[i].PreferredWidth());
                    total += widths[i] + ButtonGap;
                }

                float x = StartX(total);
                for (int i = 0; i < labels.Count; i++)
                {
                    UiButton button = buttons[i];
                    button.Visible = true;
                    button.Enabled = enabled;
                    button.Active = false;
                    button.Rect = new UiRect(x, (height - buttonHeight) / 2f, widths[i], buttonHeight);
                    x += widths[i] + ButtonGap;
                }
            }

            private void BindStepper(bool enabled)
            {
                BindButtons(StepperLabels, enabled);
                float stepperWidth = Math.Min(width, StepperWidth);
                float x = StartX(stepperWidth);
                float buttonHeight = Math.Min(34f, height - 12f);
                buttons[0].Rect = new UiRect(x, (height - buttonHeight) / 2f, StepperButtonWidth, buttonHeight);
                buttons[1].Rect = new UiRect(x + stepperWidth - StepperButtonWidth, (height - buttonHeight) / 2f, StepperButtonWidth, buttonHeight);
                label.Align = TextAlign.Center;
                label.Rect = new UiRect(x + StepperButtonWidth, 0f, Math.Max(1f, stepperWidth - (2f * StepperButtonWidth)), height);
                label.Bold = true;
            }

            private void BindSwitch(TableCell cell, bool enabled)
            {
                const float knob = SwitchHeight - 6f;
                switchTrack ??= layer.Rounded(default, UiPalette.Line, SwitchHeight / 2f, root);
                switchKnob ??= layer.Rounded(default, UiPalette.Text, knob / 2f, switchTrack);
                switchTrack.Visible = true;
                float textWidth = label.Measure(cell.Content).X;
                float x = StartX(SwitchWidth + 10f + textWidth);
                switchTrack.Rect = new UiRect(x, (height - SwitchHeight) / 2f, SwitchWidth, SwitchHeight);
                switchKnob.Rect = new UiRect(cell.On ? SwitchWidth - knob - 3f : 3f, 3f, knob, knob);
                Rgba on = enabled ? UiPalette.Accent : UiPalette.TextFaint;
                switchTrack.Color = cell.On ? on.WithAlpha(0.55f) : UiPalette.Text.WithAlpha(0.12f);
                switchKnob.Color = cell.On ? UiPalette.Text : UiPalette.TextDim;
                label.Align = TextAlign.Left;
                label.Rect = new UiRect(x + SwitchWidth + 10f, 0f, Math.Max(1f, textWidth + 4f), height);
            }
        }
    }
}
