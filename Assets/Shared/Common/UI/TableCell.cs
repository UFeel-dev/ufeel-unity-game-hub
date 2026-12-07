using System;
using System.Collections.Generic;

namespace GameHub.Common
{
    public sealed class TableCell
    {
        private TableCell(TableCellKind kind)
        {
            Kind = kind;
        }

        public static TableCell Empty { get; } = new(TableCellKind.Text);

        public TableCellKind Kind { get; }

        public string Content { get; private init; } = string.Empty;

        public Rgba? Tint { get; private init; }

        public bool Bold { get; private init; }

        public UiIcon Icon { get; private init; }

        public int Filled { get; private init; }

        public int Total { get; private init; }

        public float Ratio { get; private init; }

        public bool On { get; private init; }

        public int Active { get; private init; } = -1;

        public IReadOnlyList<bool> Disabled { get; private init; } = Array.Empty<bool>();

        public IReadOnlyList<string> Labels { get; private init; } = Array.Empty<string>();

        public static TableCell Plain(string text, Rgba? tint = null, bool bold = false)
        {
            return new TableCell(TableCellKind.Text) { Content = text, Tint = tint, Bold = bold };
        }

        public static TableCell Iconed(UiIcon icon, string text, Rgba? iconTint = null, bool bold = false)
        {
            return new TableCell(TableCellKind.Icon) { Icon = icon, Content = text, Tint = iconTint, Bold = bold };
        }

        public static TableCell Pips(int filled, int total, Rgba tint, string text = "")
        {
            return new TableCell(TableCellKind.Pips) { Filled = filled, Total = total, Tint = tint, Content = text };
        }

        public static TableCell Bar(float ratio, string text, Rgba tint)
        {
            return new TableCell(TableCellKind.Bar) { Ratio = Math.Clamp(ratio, 0f, 1f), Content = text, Tint = tint };
        }

        public static TableCell Buttons(params string[] labels)
        {
            return new TableCell(TableCellKind.Buttons) { Labels = labels };
        }

        public static TableCell Buttons(IReadOnlyList<string> labels, int active, IReadOnlyList<bool>? disabled = null)
        {
            return new TableCell(TableCellKind.Buttons) { Labels = labels, Active = active, Disabled = disabled ?? Array.Empty<bool>() };
        }

        public static TableCell Stepper(string value)
        {
            return new TableCell(TableCellKind.Stepper) { Content = value };
        }

        public static TableCell Switch(bool on, string text)
        {
            return new TableCell(TableCellKind.Switch) { On = on, Content = text };
        }
    }
}
