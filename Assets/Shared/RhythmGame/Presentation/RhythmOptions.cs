using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmOptions
    {
        public const int GameplayTab = 0;
        public const int TimingTab = 1;
        public const int DisplayTab = 2;
        public const int HeartRateTab = 3;
        public const int MaxRows = 5;

        private const float TitleTop = 80f;
        private const float TabsTop = 166f;
        private const float TabHeight = 52f;
        private const float TabPad = 20f;
        private const float TabGap = 8f;
        private const float ListTop = 258f;
        private const float ListWidth = 720f;
        private const float RowHeight = 76f;
        private const float PreviewWidth = 760f;
        private const float LanesHeight = 560f;
        private const float LaneWidth = 110f;
        private const float NoteSize = 76f;
        private const float JudgeInset = 120f;
        private const float PatternStep = 0.25f;
        private const float HitTime = 0.15f;
        private const float AxisHeight = 200f;
        private const float AxisInset = 60f;
        private const float AxisTick = 50f;
        private const float ThumbHeight = 240f;
        private const float ThumbGap = 20f;
        private const float ThumbLane = 46f;
        private const float ThumbNote = 34f;
        private const float GraphHeight = 300f;
        private const float PreviewBeat = 0.8f;
        private const float PulseDecay = 6f;
        private const float MonitorFlash = 0.35f;

        private static readonly string[] TabNames = { "Gameplay", "Timing", "Display", "Heart rate" };
        private static readonly string[] SkinNames = { "Monitor", "Standard" };
        private static readonly int[] Pattern = { 0, 2, 1, 3, 0, 3, 1, 2 };
        private static readonly Rgba Plate = new(UiPalette.Text, 0.07f);

        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly IUiMenuList list;
        private readonly IUiText[] tabs = new IUiText[TabNames.Length];
        private readonly UiRect[] tabRects = new UiRect[TabNames.Length];
        private readonly IUiText[] keyLabels = new IUiText[LaneMask.LaneCount];
        private readonly IUiText[] axisLabels = new IUiText[3];
        private readonly IUiText[] skinNames = new IUiText[SkinNames.Length];
        private readonly IUiText[] rateLabels = new IUiText[2];
        private readonly IUiText normalLabel;
        private readonly IUiText speedLabel;
        private readonly float previewX;
        private NoteStyle style = NoteStyle.Hearts;
        private float scrollSeconds = 0.9f;
        private bool showKeys;
        private int offsetMs;
        private RhythmSkin skin = RhythmSkin.Monitor;
        private float flash = 1f;
        private float restPercent = 100f;
        private float peakPercent = 100f;
        private float exertion;
        private bool live;
        private float time;

        public RhythmOptions(IUiLayers layers)
        {
            layer = layers.Layer("RhythmOptions", UiLayerOrder.Screen);
            Vector2 size = layer.Size;
            previewX = size.X - UiType.Margin - PreviewWidth;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, size));
            IUiText title = Text(new UiRect(UiType.Margin, TitleTop, 600f, 64f), UiType.Title, true, TextAlign.Left, UiPalette.Text);
            title.Text = "Options";

            float x = UiType.Margin;
            for (int i = 0; i < TabNames.Length; i++)
            {
                tabs[i] = Text(default, UiType.Body, true, TextAlign.Center, UiPalette.TextDim);
                float width = tabs[i].Measure(TabNames[i]).X + (TabPad * 2f);
                tabRects[i] = new UiRect(x, TabsTop, width, TabHeight);
                tabs[i].Rect = tabRects[i];
                tabs[i].Text = TabNames[i];
                x += width + TabGap;
            }

            list = layer.MenuList(new UiRect(UiType.Margin, ListTop, ListWidth, MaxRows * RowHeight), MaxRows, RowHeight, UiType.Heading);

            UiRect lanes = LanesArea;
            float judgeY = lanes.Y + lanes.Height - JudgeInset;
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
                keyLabels[lane] = Text(new UiRect(LaneCenter(lane) - (LaneWidth / 2f), judgeY + (NoteSize / 2f) + 6f, LaneWidth, 40f), UiType.Heading, true, TextAlign.Center, new Rgba(UiPalette.Text, 0.8f));

            UiRect axis = AxisArea;
            float labelY = axis.Y + (axis.Height / 2f) + 34f;
            string[] axisNames = { "Early", "0", "Late" };
            TextAlign[] axisAligns = { TextAlign.Left, TextAlign.Center, TextAlign.Right };
            float[] axisX = { axis.X + AxisInset, axis.X + (axis.Width / 2f) - 100f, axis.X + axis.Width - AxisInset - 200f };
            for (int i = 0; i < axisLabels.Length; i++)
            {
                axisLabels[i] = Text(new UiRect(axisX[i], labelY, 200f, 30f), UiType.Small, false, axisAligns[i], UiPalette.TextDim);
                axisLabels[i].Text = axisNames[i];
            }

            for (int i = 0; i < skinNames.Length; i++)
            {
                UiRect thumb = Thumb(i);
                skinNames[i] = Text(new UiRect(thumb.X, thumb.Y + thumb.Height + 12f, thumb.Width, 34f), UiType.Body, false, TextAlign.Left, UiPalette.TextDim);
                skinNames[i].Text = SkinNames[i];
            }

            UiRect graph = GraphArea;
            rateLabels[0] = Text(new UiRect(graph.X, graph.Y + graph.Height + 6f, 200f, 24f), UiType.Tiny, false, TextAlign.Left, UiPalette.TextDim);
            rateLabels[1] = Text(new UiRect(graph.X + graph.Width - 200f, graph.Y + graph.Height + 6f, 200f, 24f), UiType.Tiny, false, TextAlign.Right, UiPalette.TextDim);
            normalLabel = Text(new UiRect(graph.X + graph.Width - 208f, SpeedY(100f) - 26f, 200f, 24f), UiType.Tiny, false, TextAlign.Right, UiPalette.TextDim);
            normalLabel.Text = "100%";
            speedLabel = Text(default, UiType.Small, true, TextAlign.Center, UiPalette.Text);
            ShowPreview();
        }

        public int Tab { get; private set; }

        public int Selected => list.Selected;

        public IUiPointer Mouse => layer.Mouse;

        public IHubUi Ui => layer.Hub;

        public void ShowTab(int tab, IReadOnlyList<MenuEntry> entries, int selected)
        {
            Tab = tab;
            list.SetItems(entries, selected);
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].Color = i == tab ? UiPalette.Text : UiPalette.TextDim;
                tabs[i].Bold = i == tab;
            }

            ShowPreview();
        }

        public void SetItem(int index, MenuEntry entry) => list.SetItem(index, entry);

        public int? PressedTab()
        {
            if (!layer.Mouse.Pressed)
                return null;

            for (int i = 0; i < tabRects.Length; i++)
            {
                if (tabRects[i].Contains(layer.Mouse.Screen))
                    return i;
            }

            return null;
        }

        public RhythmSkin? PressedSkin()
        {
            if (Tab != DisplayTab || !layer.Mouse.Pressed)
                return null;

            for (int i = 0; i < SkinNames.Length; i++)
            {
                UiRect thumb = Thumb(i);
                if (new UiRect(thumb.X, thumb.Y, thumb.Width, thumb.Height + 50f).Contains(layer.Mouse.Screen))
                    return i == 0 ? RhythmSkin.Monitor : RhythmSkin.Standard;
            }

            return null;
        }

        public MenuAction HandleList(float deltaTime) => list.HandleInput(deltaTime, layer.Mouse);

        public void SetGameplay(NoteStyle noteStyle, int scrollTimeMs, IReadOnlyList<string> keys, bool keysShown)
        {
            style = noteStyle;
            scrollSeconds = scrollTimeMs / 1000f;
            showKeys = keysShown;
            for (int lane = 0; lane < keyLabels.Length; lane++)
                keyLabels[lane].Text = lane < keys.Count ? keys[lane] : string.Empty;

            ShowPreview();
        }

        public void SetOffset(int milliseconds) => offsetMs = milliseconds;

        public void SetDisplay(RhythmSkin displaySkin, int flashPercent)
        {
            skin = displaySkin;
            flash = flashPercent / 100f;
            for (int i = 0; i < skinNames.Length; i++)
            {
                bool chosen = (i == 0) == (skin == RhythmSkin.Monitor);
                skinNames[i].Color = chosen ? UiPalette.Text : UiPalette.TextDim;
                skinNames[i].Bold = chosen;
            }
        }

        public void SetHeartRate(int restSpeed, int peakSpeed, float restingBpm, float liveExertion, bool hasLiveRate)
        {
            restPercent = restSpeed;
            peakPercent = peakSpeed;
            exertion = Math.Clamp(liveExertion, 0f, 1f);
            live = hasLiveRate;
            rateLabels[0].Text = restingBpm.ToString("0", CultureInfo.InvariantCulture);
            rateLabels[1].Text = string.Format(CultureInfo.InvariantCulture, "{0:0} BPM", restingBpm + DifficultySettings.HeartRateSpan);

            UiRect graph = GraphArea;
            Vector2 marker = SpeedPoint(graph);
            float speed = restPercent + ((peakPercent - restPercent) * exertion);
            speedLabel.Text = string.Format(CultureInfo.InvariantCulture, "{0:0}%", speed);
            float labelY = marker.Y - 40f < graph.Y ? marker.Y + 12f : marker.Y - 40f;
            speedLabel.Rect = new UiRect(Math.Clamp(marker.X - 50f, graph.X, graph.X + graph.Width - 100f), labelY, 100f, 28f);
            ShowPreview();
        }

        public void Tick(float deltaTime)
        {
            time += deltaTime;
            layer.Mouse.Tick();
            list.Tick(deltaTime);
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            canvas.Rect(tabRects[Tab], Plate);
            switch (Tab)
            {
                case GameplayTab:
                    DrawLanes(canvas);
                    break;
                case TimingTab:
                    DrawAxis(canvas);
                    break;
                case DisplayTab:
                    DrawThumbs(canvas);
                    break;
                default:
                    DrawSpeed(canvas);
                    break;
            }

            canvas.End();
        }

        public void Close() => layer.Close();

        private UiRect LanesArea => new(previewX, ListTop, PreviewWidth, LanesHeight);

        private UiRect AxisArea => new(previewX, ListTop, PreviewWidth, AxisHeight);

        private UiRect GraphArea => new(previewX, ListTop, PreviewWidth, GraphHeight);

        private float Pulse
        {
            get
            {
                float phase = time / PreviewBeat;
                return MathF.Exp(-(phase - MathF.Floor(phase)) * PreviewBeat * PulseDecay);
            }
        }

        private float LaneCenter(int lane) => previewX + ((PreviewWidth - (LaneWidth * LaneMask.LaneCount)) / 2f) + ((lane + 0.5f) * LaneWidth);

        private UiRect Thumb(int index)
        {
            const float width = (PreviewWidth - ThumbGap) / 2f;
            return new UiRect(previewX + (index * (width + ThumbGap)), ListTop, width, ThumbHeight);
        }

        private float SpeedY(float percent)
        {
            UiRect graph = GraphArea;
            float share = (percent - TempoSettings.MinPercent) / (TempoSettings.MaxPercent - TempoSettings.MinPercent);
            return graph.Y + graph.Height - (graph.Height * Math.Clamp(share, 0f, 1f));
        }

        private Vector2 SpeedPoint(UiRect graph)
        {
            float speed = restPercent + ((peakPercent - restPercent) * exertion);
            return new Vector2(graph.X + (graph.Width * exertion), SpeedY(speed));
        }

        private void ShowPreview()
        {
            foreach (IUiText label in keyLabels)
                label.Visible = Tab == GameplayTab && showKeys;
            foreach (IUiText label in axisLabels)
                label.Visible = Tab == TimingTab;
            foreach (IUiText label in skinNames)
                label.Visible = Tab == DisplayTab;
            foreach (IUiText label in rateLabels)
                label.Visible = Tab == HeartRateTab;

            normalLabel.Visible = Tab == HeartRateTab;
            speedLabel.Visible = Tab == HeartRateTab && live;
        }

        private void DrawLanes(UiMeshCanvas canvas)
        {
            UiRect area = LanesArea;
            RhythmShapes.Strip(canvas, area, skin);
            float judgeY = area.Y + area.Height - JudgeInset;
            float travel = judgeY - area.Y;
            float loop = Pattern.Length * PatternStep;
            float now = time % loop;
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
            {
                float since = float.MaxValue;
                for (int i = 0; i < Pattern.Length; i++)
                {
                    if (Pattern[i] == lane)
                        since = MathF.Min(since, (((now - (i * PatternStep)) % loop) + loop) % loop);
                }

                float hit = since < HitTime ? 1f - (since / HitTime) : 0f;
                Rgba color = RhythmColors.Lane(lane);
                Rgba outline = new(UiPalette.Text.Lerp(color, hit), 0.45f + (0.45f * hit));
                RhythmShapes.Note(canvas, style, lane, new Vector2(LaneCenter(lane), judgeY), NoteSize, new Rgba(color, 0.32f * hit), outline, 2.5f);
            }

            for (int cycle = 0; cycle < 2; cycle++)
            {
                for (int i = 0; i < Pattern.Length; i++)
                {
                    float ahead = (i * PatternStep) + (cycle * loop) - now;
                    if (ahead <= 0f || ahead > scrollSeconds)
                        continue;

                    float y = judgeY - (travel * ahead / scrollSeconds);
                    float fade = Math.Clamp((y - area.Y) / (NoteSize / 2f), 0f, 1f);
                    RhythmShapes.Note(canvas, style, Pattern[i], new Vector2(LaneCenter(Pattern[i]), y), NoteSize, new Rgba(RhythmColors.Lane(Pattern[i]), fade));
                }
            }
        }

        private void DrawAxis(UiMeshCanvas canvas)
        {
            UiRect area = AxisArea;
            RhythmShapes.Strip(canvas, area, skin);
            float y = area.Y + (area.Height / 2f);
            float left = area.X + AxisInset;
            float width = area.Width - (AxisInset * 2f);
            const float range = RhythmSettings.MaxAudioOffsetMs;
            canvas.Line(new Vector2(left, y), new Vector2(left + width, y), new Rgba(UiPalette.Text, 0.3f), 1f);
            for (float ms = -range; ms <= range; ms += AxisTick)
            {
                float x = left + (width * (ms + range) / (2f * range));
                float half = ms == 0f ? 16f : 6f;
                canvas.Line(new Vector2(x, y - half), new Vector2(x, y + half), new Rgba(UiPalette.Text, ms == 0f ? 0.5f : 0.25f), 1f);
            }

            float markerX = left + (width * (Math.Clamp(offsetMs, -range, range) + range) / (2f * range));
            canvas.Circle(new Vector2(markerX, y), 9f, UiPalette.Text, true, -1f, true);
        }

        private void DrawThumbs(UiMeshCanvas canvas)
        {
            float pulse = Pulse;
            for (int i = 0; i < SkinNames.Length; i++)
            {
                UiRect thumb = Thumb(i);
                bool monitor = i == 0;
                canvas.Rect(thumb, monitor ? RhythmColors.Screen : RhythmColors.Plain);
                if (monitor)
                {
                    for (float x = thumb.X + 16f; x < thumb.X + thumb.Width; x += 16f)
                        canvas.Line(new Vector2(x, thumb.Y), new Vector2(x, thumb.Y + thumb.Height), RhythmColors.Grid, 1f);
                    for (float y = thumb.Y + 16f; y < thumb.Y + thumb.Height; y += 16f)
                        canvas.Line(new Vector2(thumb.X, y), new Vector2(thumb.X + thumb.Width, y), RhythmColors.Grid, 1f);

                    EcgSweep.DrawStatic(canvas, new UiRect(thumb.X + 16f, thumb.Y + 18f, thumb.Width - 32f, 56f), 3, RhythmColors.Trace, 2f);
                }

                DrawMiniField(canvas, thumb, monitor);
                float strength = flash * pulse * (monitor ? MonitorFlash : 1f) * 0.3f;
                if (strength > 0.002f)
                    canvas.Rect(thumb, new Rgba(RhythmColors.Level(RhythmHudLayoutEditor.DemoLevel), strength));

                if (monitor == (skin == RhythmSkin.Monitor))
                    canvas.Rect(new UiRect(thumb.X - 4f, thumb.Y - 4f, thumb.Width + 8f, thumb.Height + 8f), UiPalette.Text, false, 2f);
            }
        }

        private void DrawMiniField(UiMeshCanvas canvas, UiRect thumb, bool monitor)
        {
            float left = thumb.X + ((thumb.Width - (ThumbLane * LaneMask.LaneCount)) / 2f);
            float judgeY = thumb.Y + thumb.Height - 36f;
            canvas.Rect(new UiRect(left, thumb.Y + (monitor ? 84f : 0f), ThumbLane * LaneMask.LaneCount, judgeY - thumb.Y + 36f - (monitor ? 84f : 0f)), new Rgba(UiPalette.Text, 0.03f));
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
            {
                Vector2 center = new(left + ((lane + 0.5f) * ThumbLane), judgeY);
                RhythmShapes.Note(canvas, style, lane, center, ThumbNote, default, new Rgba(UiPalette.Text, 0.5f), 1.5f);
            }

            RhythmShapes.Note(canvas, style, 1, new Vector2(left + (1.5f * ThumbLane), judgeY - 60f), ThumbNote, RhythmColors.Lane(1));
            RhythmShapes.Note(canvas, style, 3, new Vector2(left + (3.5f * ThumbLane), judgeY - 100f), ThumbNote, RhythmColors.Lane(3));
        }

        private void DrawSpeed(UiMeshCanvas canvas)
        {
            UiRect graph = GraphArea;
            RhythmShapes.Strip(canvas, graph, skin);
            float normal = SpeedY(100f);
            canvas.Line(new Vector2(graph.X, normal), new Vector2(graph.X + graph.Width, normal), new Rgba(UiPalette.Text, 0.2f), 1f);
            canvas.Line(new Vector2(graph.X, SpeedY(restPercent)), new Vector2(graph.X + graph.Width, SpeedY(peakPercent)), UiPalette.Text, 3f, true);
            Vector2 marker = SpeedPoint(graph);
            canvas.Line(new Vector2(marker.X, graph.Y), new Vector2(marker.X, graph.Y + graph.Height), new Rgba(UiPalette.Text, live ? 0.2f : 0.08f), 1f);
            canvas.Circle(marker, 7f, live ? UiPalette.Text : UiPalette.TextDim, true, -1f, true);
        }

        private IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color)
        {
            return layer.Text(rect, size, bold, align, color);
        }
    }
}
