using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmSongSelect
    {
        private const int VisibleRows = 8;
        private const float RowHeight = 84f;
        private const float ListWidth = 620f;
        private const float PanelWidth = 660f;
        private const float SliderTop = 340f;
        private const float SliderGap = 58f;
        private const float SliderLabel = 170f;
        private const float SliderValue = 80f;
        private const float GraphTop = 470f;
        private const float GraphHeight = 200f;
        private const float DensityTop = 712f;
        private const float DensityHeight = 48f;
        private const float BestTop = 784f;
        private const float HeartSize = 40f;
        private const float HeartPulse = 0.22f;
        private const float TraceWidth = 260f;
        private const float TraceHeight = 60f;
        private const float FallbackBpm = 60f;
        private const float MinTitleSize = 30f;

        private static readonly Rgba Plate = new(UiPalette.Text, 0.07f);
        private static readonly Rgba Track = new(UiPalette.Text, 0.12f);

        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly IUiDrawing drawing;
        private readonly IUiText[] titles = new IUiText[VisibleRows];
        private readonly IUiText[] artists = new IUiText[VisibleRows];
        private readonly IUiText[] lengths = new IUiText[VisibleRows];
        private readonly IUiText[] grades = new IUiText[VisibleRows];
        private readonly IUiText songTitle;
        private readonly IUiText artist;
        private readonly IUiText meta;
        private readonly IUiText[] sliderLabels = new IUiText[2];
        private readonly IUiText[] sliderValues = new IUiText[2];
        private readonly IUiText markerLabel;
        private readonly IUiText restingLabel;
        private readonly IUiText peakLabel;
        private readonly IUiText analyzing;
        private readonly IUiText[] best = new IUiText[5];
        private readonly IUiText bpm;
        private readonly IUiText resting;
        private readonly EcgSweep trace = new();
        private readonly List<Vector2> curve = new(3);
        private readonly float[] sliderShare = new float[2];
        private readonly Rgba[] sliderColor = new Rgba[2];
        private UiRect listArea;
        private Vector2 laidOut;
        private float panelX;
        private IReadOnlyList<RhythmSongRow> rows = Array.Empty<RhythmSongRow>();
        private int first;
        private int dragging = -1;
        private bool scalingFocused;
        private Rgba curveColor = UiPalette.Accent;
        private Vector2 marker;
        private bool live;
        private ChartSet? densitySet;
        private float densityLow;
        private float densityHigh;
        private float densityProgress;
        private float heartScale = 1f;
        private bool heartReading;

        public RhythmSongSelect(IUiLayers layers)
        {
            layer = layers.Layer("RhythmSongs", UiLayerOrder.Screen);
            root = layer.Group(new UiRect(Vector2.Zero, layer.Size));
            drawing = layer.Drawing(new UiRect(Vector2.Zero, layer.Size), root);
            for (int i = 0; i < VisibleRows; i++)
            {
                titles[i] = Text(default, UiType.Heading, true, TextAlign.Left, UiPalette.Text);
                artists[i] = Text(default, UiType.Small, false, TextAlign.Left, UiPalette.TextDim);
                lengths[i] = Text(default, UiType.Small, false, TextAlign.Right, UiPalette.TextDim);
                grades[i] = Text(default, UiType.Body, true, TextAlign.Right, UiPalette.Text);
            }

            songTitle = Text(default, UiType.Title, true, TextAlign.Left, UiPalette.Text);
            artist = Text(default, UiType.Body, false, TextAlign.Left, UiPalette.TextDim);
            meta = Text(default, UiType.Small, false, TextAlign.Left, UiPalette.TextDim);
            string[] names = { "Base", "Scaling" };
            for (int i = 0; i < 2; i++)
            {
                sliderLabels[i] = Text(default, UiType.Body, false, TextAlign.Left, UiPalette.TextDim);
                sliderLabels[i].Text = names[i];
                sliderValues[i] = Text(default, UiType.Body, true, TextAlign.Right, UiPalette.Text);
            }

            markerLabel = Text(default, UiType.Small, true, TextAlign.Center, UiPalette.Text);
            restingLabel = Text(default, UiType.Tiny, false, TextAlign.Left, UiPalette.TextDim);
            peakLabel = Text(default, UiType.Tiny, false, TextAlign.Right, UiPalette.TextDim);
            analyzing = Text(default, UiType.Small, false, TextAlign.Left, UiPalette.TextDim);
            analyzing.Text = "Analyzing";
            for (int i = 0; i < best.Length; i++)
                best[i] = Text(default, UiType.Body, false, TextAlign.Left, UiPalette.TextDim);

            bpm = Text(default, 48f, true, TextAlign.Left, UiPalette.Text);
            resting = Text(default, UiType.Small, false, TextAlign.Left, UiPalette.TextDim);
            Arrange();
            SetVisible(false);
        }

        public RhythmSkin Skin { get; set; } = RhythmSkin.Monitor;

        public int Selected { get; private set; }

        public IUiPointer Mouse => layer.Mouse;

        public void SetVisible(bool visible)
        {
            root.Visible = visible;
            dragging = -1;
        }

        public void SetSongs(IReadOnlyList<RhythmSongRow> songRows, int selected)
        {
            rows = songRows;
            Selected = Math.Clamp(selected, 0, Math.Max(0, rows.Count - 1));
            RefreshRows();
        }

        public bool Step(int direction)
        {
            if (rows.Count == 0)
                return false;

            int next = (((Selected + direction) % rows.Count) + rows.Count) % rows.Count;
            if (next == Selected)
                return false;

            Selected = next;
            RefreshRows();
            return true;
        }

        public bool Select(int index)
        {
            if (index == Selected || index < 0 || index >= rows.Count)
                return false;

            Selected = index;
            RefreshRows();
            return true;
        }

        public int? PressedRow()
        {
            if (!root.Visible || !layer.Mouse.Pressed || !listArea.Contains(layer.Mouse.Screen))
                return null;

            int index = first + (int)((layer.Mouse.Screen.Y - listArea.Y) / RowHeight);
            return index < rows.Count ? index : null;
        }

        public float? Drag(bool scaling)
        {
            int slider = scaling ? 1 : 0;
            IUiPointer mouse = layer.Mouse;
            if (!mouse.Held)
            {
                dragging = -1;
                return null;
            }

            UiRect bar = SliderBar(slider);
            if (mouse.Pressed && bar.Grow(16f).Contains(mouse.Screen))
                dragging = slider;

            if (dragging != slider)
                return null;

            return Math.Clamp((mouse.Screen.X - bar.X) / bar.Width, 0f, 1f);
        }

        public void SetFocus(bool scaling) => scalingFocused = scaling;

        public void ShowEmpty()
        {
            songTitle.Text = "No songs";
            artist.Text = string.Empty;
            meta.Text = string.Empty;
            ShowBest(default);
        }

        public void ShowSong(string title, string songArtist, float length, double tempo, SongRecord record)
        {
            songTitle.FontSize = UiType.Title;
            songTitle.Text = title;
            float width = songTitle.Measure(title).X;
            if (width > PanelWidth)
                songTitle.FontSize = MathF.Max(MinTitleSize, UiType.Title * PanelWidth / width);

            artist.Text = songArtist;
            meta.Text = string.Format(CultureInfo.InvariantCulture, "{0}     {1:0} BPM", RhythmSongRow.Clock(length), tempo);
            ShowBest(record);
        }

        public void SetDifficulty(float baseLevel, float scaling, float restingBpm, float exertion, bool hasLiveRate)
        {
            const float span = DifficultySettings.MaxLevel - DifficultySettings.MinLevel;
            float top = DifficultySettings.Level(baseLevel, scaling, 1f);
            sliderShare[0] = (baseLevel - DifficultySettings.BaseMin) / (DifficultySettings.BaseMax - DifficultySettings.BaseMin);
            sliderShare[1] = (scaling - DifficultySettings.ScalingMin) / (DifficultySettings.ScalingMax - DifficultySettings.ScalingMin);
            sliderColor[0] = RhythmColors.Level(baseLevel);
            sliderColor[1] = RhythmColors.Level(top);
            sliderValues[0].Text = baseLevel.ToString("0.0", CultureInfo.InvariantCulture);
            sliderValues[1].Text = scaling.ToString("0.0", CultureInfo.InvariantCulture);

            UiRect graph = Graph;
            curve.Clear();
            curve.Add(GraphPoint(graph, 0f, (baseLevel - DifficultySettings.MinLevel) / span));
            if (scaling > 0f && baseLevel + scaling > DifficultySettings.MaxLevel)
                curve.Add(GraphPoint(graph, (DifficultySettings.MaxLevel - baseLevel) / scaling, 1f));

            curve.Add(GraphPoint(graph, 1f, (top - DifficultySettings.MinLevel) / span));
            curveColor = RhythmColors.Level(top);
            restingLabel.Text = string.Format(CultureInfo.InvariantCulture, "{0:0}", restingBpm);
            peakLabel.Text = string.Format(CultureInfo.InvariantCulture, "{0:0} BPM", restingBpm + DifficultySettings.HeartRateSpan);

            float level = DifficultySettings.Level(baseLevel, scaling, exertion);
            marker = GraphPoint(graph, exertion, (level - DifficultySettings.MinLevel) / span);
            live = hasLiveRate;
            markerLabel.Text = level.ToString("0.0", CultureInfo.InvariantCulture);
            markerLabel.Color = hasLiveRate ? RhythmColors.Level(level) : UiPalette.TextDim;
            float labelY = marker.Y - 40f < graph.Y ? marker.Y + 12f : marker.Y - 40f;
            markerLabel.Rect = new UiRect(Math.Clamp(marker.X - 40f, graph.X, graph.X + graph.Width - 80f), labelY, 80f, 28f);
        }

        public void SetDensity(ChartSet? set, float baseLevel, float scaling, float progress)
        {
            densitySet = set;
            densityLow = baseLevel;
            densityHigh = DifficultySettings.Level(baseLevel, scaling, 1f);
            densityProgress = progress;
            analyzing.Visible = set == null;
        }

        public void TickHeart(float deltaTime, float value, bool hasReading, float pulse, float restingBpm)
        {
            heartReading = hasReading;
            heartScale = 1f + (HeartPulse * pulse);
            bpm.Text = hasReading ? MathF.Round(value).ToString(CultureInfo.InvariantCulture) : "--";
            resting.Text = string.Format(CultureInfo.InvariantCulture, "Resting {0:0}", restingBpm);
            trace.Advance(deltaTime, hasReading ? value : FallbackBpm, !hasReading);
        }

        public void Tick()
        {
            layer.Mouse.Tick();
            if (layer.Size != laidOut)
                Arrange();
            if (!root.Visible)
                return;

            for (int i = 0; i < 2; i++)
            {
                bool focused = (i == 1) == scalingFocused;
                sliderLabels[i].Color = focused ? UiPalette.Text : UiPalette.TextDim;
                sliderLabels[i].Bold = focused;
            }

            Draw();
        }

        public void Close() => layer.Close();

        private UiRect Graph => new(panelX, GraphTop, PanelWidth, GraphHeight);

        private static Vector2 GraphPoint(UiRect graph, float x, float y) => new(graph.X + (graph.Width * x), graph.Y + graph.Height - (graph.Height * Math.Clamp(y, 0f, 1f)));

        private UiRect SliderBar(int slider)
        {
            float left = panelX + SliderLabel;
            return new UiRect(left, SliderTop + (slider * SliderGap) - 2f, PanelWidth - SliderLabel - SliderValue - 24f, 4f);
        }

        private void Arrange()
        {
            laidOut = layer.Size;
            float before = panelX;
            panelX = laidOut.X - UiType.Margin - PanelWidth;
            root.Rect = new UiRect(Vector2.Zero, laidOut);
            drawing.Rect = root.Rect;
            listArea = new UiRect(UiType.Margin, ((laidOut.Y - (VisibleRows * RowHeight)) / 2f) - 20f, ListWidth, VisibleRows * RowHeight);
            for (int i = 0; i < VisibleRows; i++)
            {
                float y = listArea.Y + (i * RowHeight);
                titles[i].Rect = new UiRect(listArea.X + 20f, y + 8f, ListWidth - 150f, 40f);
                artists[i].Rect = new UiRect(listArea.X + 20f, y + 46f, ListWidth - 150f, 28f);
                lengths[i].Rect = new UiRect(listArea.X + ListWidth - 120f, y + 12f, 100f, 34f);
                grades[i].Rect = new UiRect(listArea.X + ListWidth - 120f, y + 44f, 100f, 30f);
            }

            songTitle.Rect = new UiRect(panelX, 170f, PanelWidth, 60f);
            artist.Rect = new UiRect(panelX, 232f, PanelWidth, 34f);
            meta.Rect = new UiRect(panelX, 270f, PanelWidth, 30f);
            for (int i = 0; i < 2; i++)
            {
                float y = SliderTop + (i * SliderGap) - 18f;
                sliderLabels[i].Rect = new UiRect(panelX, y, SliderLabel, 36f);
                sliderValues[i].Rect = new UiRect(panelX + PanelWidth - SliderValue, y, SliderValue, 36f);
            }

            restingLabel.Rect = new UiRect(panelX, GraphTop + GraphHeight + 6f, 200f, 24f);
            peakLabel.Rect = new UiRect(panelX + PanelWidth - 200f, GraphTop + GraphHeight + 6f, 200f, 24f);
            analyzing.Rect = new UiRect(panelX, DensityTop + 8f, PanelWidth, 28f);
            float heartY = laidOut.Y - 170f;
            bpm.Rect = new UiRect(UiType.Margin + HeartSize + 14f, heartY - 30f, 140f, 56f);
            resting.Rect = new UiRect(UiType.Margin + HeartSize + 14f, heartY + 22f, 240f, 28f);

            Vector2 shift = new(panelX - before, 0f);
            marker += shift;
            markerLabel.Rect = markerLabel.Rect.Offset(shift);
            for (int i = 0; i < curve.Count; i++)
                curve[i] += shift;
            foreach (IUiText text in best)
                text.Rect = text.Rect.Offset(shift);
        }

        private void RefreshRows()
        {
            first = Math.Clamp(Selected - (VisibleRows / 2), 0, Math.Max(0, rows.Count - VisibleRows));
            for (int i = 0; i < VisibleRows; i++)
            {
                int index = first + i;
                bool shown = index < rows.Count;
                titles[i].Visible = shown;
                artists[i].Visible = shown;
                lengths[i].Visible = shown;
                grades[i].Visible = shown && rows[index].Record.HasRecord;
                if (!shown)
                    continue;

                RhythmSongRow row = rows[index];
                bool selected = index == Selected;
                titles[i].Text = row.Title;
                titles[i].Color = selected ? UiPalette.Text : UiPalette.TextDim;
                artists[i].Text = row.Artist;
                lengths[i].Text = RhythmSongRow.Clock(row.Length);
                if (row.Record.HasRecord)
                {
                    grades[i].Text = GradeCalculator.Label(row.Record.Grade);
                    grades[i].Color = RhythmColors.Grade(row.Record.Grade);
                }
            }
        }

        private void ShowBest(SongRecord record)
        {
            foreach (IUiText text in best)
                text.Visible = record.HasRecord;

            if (!record.HasRecord)
                return;

            string[] parts =
            {
                "Best",
                GradeCalculator.Label(record.Grade),
                string.Format(CultureInfo.InvariantCulture, "{0:0.00}%", record.Accuracy * 100f),
                record.Score.ToString("N0", CultureInfo.InvariantCulture),
                string.Format(CultureInfo.InvariantCulture, "at {0:0.0} / {1:0.0}", record.Base, record.Scaling),
            };

            float x = panelX;
            for (int i = 0; i < parts.Length; i++)
            {
                IUiText text = best[i];
                text.Text = parts[i];
                text.Bold = i is 1 or 2;
                text.Color = i switch
                {
                    1 => RhythmColors.Grade(record.Grade),
                    2 => UiPalette.Text,
                    _ => UiPalette.TextDim,
                };
                text.Rect = new UiRect(x, BestTop, 300f, 36f);
                x += text.Measure(parts[i]).X + 22f;
            }
        }

        private void Draw()
        {
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            int selectedRow = Selected - first;
            if (selectedRow >= 0 && selectedRow < VisibleRows && Selected < rows.Count)
                canvas.Rect(new UiRect(listArea.X, listArea.Y + (selectedRow * RowHeight), ListWidth, RowHeight - 6f), Plate);

            for (int i = 0; i < 2; i++)
            {
                UiRect bar = SliderBar(i);
                bool focused = (i == 1) == scalingFocused;
                float knobX = bar.X + (bar.Width * Math.Clamp(sliderShare[i], 0f, 1f));
                canvas.Rect(bar, Track);
                canvas.Rect(new UiRect(bar.X, bar.Y, knobX - bar.X, bar.Height), sliderColor[i]);
                canvas.Circle(new Vector2(knobX, bar.Y + 2f), focused ? 11f : 8f, focused ? UiPalette.Text : UiPalette.TextDim, true, -1f, true);
            }

            DrawGraph(canvas);
            DrawDensity(canvas);
            DrawHeart(canvas);
            canvas.End();
        }

        private void DrawGraph(UiMeshCanvas canvas)
        {
            UiRect graph = Graph;
            RhythmShapes.Strip(canvas, graph, Skin);

            if (curve.Count >= 2)
            {
                Span<Vector2> line = stackalloc Vector2[curve.Count];
                for (int i = 0; i < curve.Count; i++)
                    line[i] = curve[i];
                canvas.Polyline(line, curveColor, 3f, true);
            }

            canvas.Line(new Vector2(marker.X, graph.Y), new Vector2(marker.X, graph.Y + graph.Height), new Rgba(UiPalette.Text, live ? 0.2f : 0.08f), 1f);
            canvas.Circle(marker, 7f, live ? UiPalette.Text : UiPalette.TextDim, true, -1f, true);
        }

        private void DrawDensity(UiMeshCanvas canvas)
        {
            UiRect area = new(panelX, DensityTop, PanelWidth, DensityHeight);
            if (densitySet == null)
            {
                canvas.Rect(new UiRect(area.X, area.Y + area.Height - 2f, area.Width * Math.Clamp(densityProgress, 0f, 1f), 2f), UiPalette.Accent);
                return;
            }

            ChartLayer low = densitySet.LayerFor(densityLow);
            ChartLayer high = densitySet.LayerFor(densityHigh);
            int measures = densitySet.Analysis.MeasureCount;
            int peak = 1;
            for (int measure = 0; measure < measures; measure++)
                peak = Math.Max(peak, high.NotesInMeasure(measure));

            Rgba color = RhythmColors.Level(densityHigh);
            float width = area.Width / Math.Max(1, measures);
            float bottom = area.Y + area.Height;
            for (int measure = 0; measure < measures; measure++)
            {
                float x = area.X + (measure * width);
                float bar = MathF.Max(1f, width - 1f);
                float highHeight = MathF.Max(1f, area.Height * high.NotesInMeasure(measure) / peak);
                float lowHeight = MathF.Max(1f, area.Height * low.NotesInMeasure(measure) / peak);
                canvas.Rect(new UiRect(x, bottom - highHeight, bar, highHeight), new Rgba(color, 0.22f));
                canvas.Rect(new UiRect(x, bottom - lowHeight, bar, lowHeight), new Rgba(color, 0.85f));
            }
        }

        private void DrawHeart(UiMeshCanvas canvas)
        {
            float heartY = layer.Size.Y - 170f;
            Rgba heartColor = heartReading ? RhythmColors.Red : new Rgba(RhythmColors.Red, 0.4f);
            RhythmShapes.HeartIcon(canvas, new Vector2(UiType.Margin + (HeartSize / 2f), heartY), HeartSize * heartScale, heartColor);
            if (Skin == RhythmSkin.Monitor)
                trace.Draw(canvas, new UiRect(UiType.Margin + 220f, heartY - (TraceHeight / 2f), TraceWidth, TraceHeight), new Rgba(RhythmColors.Trace, heartReading ? 1f : 0.4f), 2.5f);
        }

        private IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color)
        {
            return layer.Text(rect, size, bold, align, color, root);
        }
    }
}
