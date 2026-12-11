using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushEndScreen
    {
        private const int ReturnAction = 1;
        private const float TitleTop = 70f;
        private const float TitleHeight = 60f;
        private const float ChartTop = 160f;
        private const float ChartWidth = 1400f;
        private const float ChartHeight = 380f;
        private const float StatTop = 580f;
        private const float StatWidth = 300f;
        private const float StatGap = 40f;
        private const float ValueHeight = 44f;
        private const float CaptionHeight = 26f;
        private const int StatCount = 4;

        private static readonly KeyHint[] Hints = { new("Return to the hub", ReturnAction, HintKey.Confirm) };

        private readonly IUiLayer layer;
        private readonly IUiBox backdrop;
        private readonly IUiText title;
        private readonly HushTimelineChart chart;
        private readonly IUiText[] values = new IUiText[StatCount];
        private readonly IUiText[] captions = new IUiText[StatCount];
        private readonly IKeyBar keys;

        public HushEndScreen(IUiLayers layers)
        {
            layer = layers.Layer("HushEnd", UiLayerOrder.Screen);
            backdrop = layer.Solid(default, new Rgba(UiPalette.Backdrop, 0.94f));
            title = layer.Text(default, UiType.Title, true, TextAlign.Center, UiPalette.Text);
            title.Text = "You escaped";
            chart = new HushTimelineChart(layer, new UiRect(0f, 0f, ChartWidth, ChartHeight));
            string[] names = { "Peak bpm", "Afraid", "Scariest", "Caught" };
            for (int i = 0; i < StatCount; i++)
            {
                values[i] = layer.Text(default, UiType.Heading, true, TextAlign.BottomLeft, UiPalette.Text);
                captions[i] = layer.Text(default, UiType.Tiny, false, TextAlign.TopLeft, UiPalette.TextDim);
                captions[i].Text = names[i];
            }

            keys = layer.KeyBar();
            keys.SetHints(Hints);
            Show(false);
        }

        public bool IsShown { get; private set; }

        public void Show(HorrorSession session)
        {
            Layout();
            HorrorReport report = HorrorReport.From(session);
            values[0].Text = report.PeakBpm is float bpm ? bpm.ToString("0", CultureInfo.InvariantCulture) : "-";
            values[1].Text = string.Format(CultureInfo.InvariantCulture, "{0:0}%", report.FearShare * 100f);
            values[2].Text = report.StrongestScare is ScareKind kind ? HorrorSession.ScareLabel(kind) : string.Empty;
            values[3].Text = report.TimesCaught.ToString(CultureInfo.InvariantCulture);
            values[3].Color = report.TimesCaught > 0 ? UiPalette.Danger : UiPalette.Accent;
            Show(true);
            values[2].Visible = report.StrongestScare.HasValue;
            captions[2].Visible = report.StrongestScare.HasValue;
            chart.Show(session.Timeline, session.Baseline.RestingBpm, session.Time);
        }

        /// <summary>Returns true when the player asks to return to the hub.</summary>
        public bool Update()
        {
            if (!IsShown)
                return false;

            layer.Mouse.Tick();
            return MenuKeys.Confirm() || keys.Clicked(layer.Mouse) == ReturnAction;
        }

        public void Close() => layer.Close();

        private void Show(bool shown)
        {
            IsShown = shown;
            backdrop.Visible = shown;
            title.Visible = shown;
            chart.Visible = shown;
            foreach (IUiText value in values)
                value.Visible = shown;
            foreach (IUiText caption in captions)
                caption.Visible = shown;
            keys.SetVisible(shown);
        }

        private void Layout()
        {
            Vector2 size = layer.Size;
            backdrop.Rect = new UiRect(Vector2.Zero, size);
            title.Rect = new UiRect(0f, TitleTop, size.X, TitleHeight);
            chart.Rect = new UiRect((size.X - ChartWidth) / 2f, ChartTop, ChartWidth, ChartHeight);
            float left = (size.X - (StatCount * StatWidth) - ((StatCount - 1) * StatGap)) / 2f;
            for (int i = 0; i < StatCount; i++)
            {
                float x = left + (i * (StatWidth + StatGap));
                values[i].Rect = new UiRect(x, StatTop, StatWidth, ValueHeight);
                captions[i].Rect = new UiRect(x, StatTop + ValueHeight + 2f, StatWidth, CaptionHeight);
            }
        }
    }
}
