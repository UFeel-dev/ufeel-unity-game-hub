using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorFigures
    {
        private const float UnitGap = 7f;

        private readonly List<(IUiText Value, IUiText? Unit, float Width)> items = new();
        private readonly float gap;
        private readonly float height;

        public SurvivorFigures(IUiLayer layer, IReadOnlyList<(string Value, string Unit)> figures, float valueSize, Rgba ink, Rgba dim, IUiNode? parent = null)
        {
            gap = valueSize * 1.5f;
            height = valueSize * 1.4f;
            float unitSize = valueSize * 0.8f;
            foreach ((string value, string unit) in figures)
            {
                IUiText valueText = layer.Text(default, valueSize, true, TextAlign.Left, ink, parent);
                valueText.Text = value;
                float width = valueText.Measure(value).X;
                IUiText? unitText = null;
                if (unit.Length > 0)
                {
                    unitText = layer.Text(default, unitSize, false, TextAlign.Left, dim, parent);
                    unitText.Text = unit;
                    width += UnitGap + unitText.Measure(unit).X;
                }

                items.Add((valueText, unitText, width));
                Width += width;
            }

            if (items.Count > 1)
                Width += gap * (items.Count - 1);
        }

        public float Width { get; }

        public void Place(float x, float top)
        {
            foreach ((IUiText value, IUiText? unit, float width) in items)
            {
                float valueWidth = value.Measure(value.Text).X;
                value.Rect = new UiRect(x, top, valueWidth + 4f, height);
                if (unit != null)
                    unit.Rect = new UiRect(x + valueWidth + UnitGap, top + (height * 0.06f), width - valueWidth - UnitGap + 4f, height);

                x += width + gap;
            }
        }

        public void Remove()
        {
            foreach ((IUiText value, IUiText? unit, _) in items)
            {
                value.Remove();
                unit?.Remove();
            }

            items.Clear();
        }
    }
}
