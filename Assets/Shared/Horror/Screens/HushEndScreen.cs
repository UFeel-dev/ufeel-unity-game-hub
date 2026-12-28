using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushEndScreen
    {
        private const int ReturnAction = 1;
        private const float TitleTop = 84f;
        private const float TitleHeight = 70f;
        private const float ChartTop = 200f;
        private const float ChartWidth = 1440f;
        private const float ChartHeight = 500f;
        private const float FiguresTop = 760f;
        private const float FigureHeight = 48f;
        private const float FigureGap = 56f;
        private const float UnitGap = 10f;

        private static readonly KeyHint[] Hints = { new("Lobby", ReturnAction, HintKey.Confirm) };

        private readonly UiSkin skin = UiSkin.Hush;
        private readonly IUiLayer layer;
        private readonly IUiBox backdrop;
        private readonly IUiText title;
        private readonly HushTimelineChart chart;
        private readonly List<IUiText> figures = new();
        private readonly IKeyBar keys;

        public HushEndScreen(IUiLayers layers)
        {
            layer = layers.Layer("HushEnd", UiLayerOrder.Screen);
            backdrop = layer.Solid(default, new Rgba(skin.Fill, 0.95f));
            title = layer.Text(default, 56f, false, TextAlign.Center, skin.Ink);
            title.Text = "You escaped";
            chart = new HushTimelineChart(layer, new UiRect(0f, 0f, ChartWidth, ChartHeight));
            keys = layer.KeyBar();
            keys.SetHints(Hints);
            Show(false);
        }

        public bool IsShown { get; private set; }

        public void Show(HorrorSession session)
        {
            HorrorReport report = HorrorReport.From(session);
            string scariest = report.StrongestScare is ScareKind kind ? HorrorSession.ScareLabel(kind) : string.Empty;
            Show(session.Timeline, session.Baseline.RestingBpm, session.Time, report.FearShare, report.TimesStartled, report.TimesCaught, scariest);
        }

        public void Show(AffectTimeline timeline, float restingBpm, float duration, float fearShare, int timesStartled, int timesCaught, string scariest)
        {
            Vector2 size = layer.Size;
            backdrop.Rect = new UiRect(Vector2.Zero, size);
            title.Rect = new UiRect(0f, TitleTop, size.X, TitleHeight);
            chart.Rect = new UiRect((size.X - ChartWidth) / 2f, ChartTop, ChartWidth, ChartHeight);
            List<(string Value, string Unit, Rgba Tint)> parts = new()
            {
                (string.Format(CultureInfo.InvariantCulture, "{0:0}%", fearShare * 100f), "afraid", skin.Ink),
                (timesStartled.ToString(CultureInfo.InvariantCulture), timesStartled == 1 ? "time startled" : "times startled", skin.Ink),
                (timesCaught.ToString(CultureInfo.InvariantCulture), timesCaught == 1 ? "time caught" : "times caught", timesCaught > 0 ? UiPalette.Danger : skin.Ink),
            };
            if (scariest.Length > 0)
                parts.Add((scariest, "scared you most", skin.Ink));

            PlaceFigures(parts, size.X);
            Show(true);
            chart.Show(timeline, restingBpm, duration, scariest);
        }

        public bool Update()
        {
            if (!IsShown)
                return false;

            layer.Mouse.Tick();
            return UiFocus.IsFree && (MenuKeys.Confirm() || keys.Clicked(layer.Mouse) == ReturnAction);
        }

        public void Close() => layer.Close();

        private void PlaceFigures(List<(string Value, string Unit, Rgba Tint)> parts, float width)
        {
            foreach (IUiText figure in figures)
                figure.Remove();
            figures.Clear();

            List<(IUiText Value, IUiText Unit, float ValueWidth, float UnitWidth)> placed = new();
            float total = 0f;
            foreach ((string value, string unit, Rgba tint) in parts)
            {
                IUiText valueText = layer.Text(default, 36f, true, TextAlign.BottomLeft, tint);
                IUiText unitText = layer.Text(default, 26f, false, TextAlign.BottomLeft, skin.InkDim);
                valueText.Text = value;
                unitText.Text = unit;
                float valueWidth = valueText.Measure(value).X;
                float unitWidth = unitText.Measure(unit).X;
                placed.Add((valueText, unitText, valueWidth, unitWidth));
                figures.Add(valueText);
                figures.Add(unitText);
                total += valueWidth + UnitGap + unitWidth;
            }

            total += (placed.Count - 1) * FigureGap;
            float x = (width - total) / 2f;
            foreach ((IUiText value, IUiText unit, float valueWidth, float unitWidth) in placed)
            {
                value.Rect = new UiRect(x, FiguresTop, valueWidth + 4f, FigureHeight);
                x += valueWidth + UnitGap;
                unit.Rect = new UiRect(x, FiguresTop - 3f, unitWidth + 4f, FigureHeight);
                x += unitWidth + FigureGap;
            }
        }

        private void Show(bool shown)
        {
            IsShown = shown;
            backdrop.Visible = shown;
            title.Visible = shown;
            chart.Visible = shown;
            foreach (IUiText figure in figures)
                figure.Visible = shown;
            keys.SetVisible(shown);
        }
    }
}
