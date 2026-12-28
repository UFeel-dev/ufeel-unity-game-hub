using System;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmHud
    {
        public const float TraceWidth = 300f;
        public const float TraceHeight = 72f;
        public const float TimingWidth = 260f;
        public const float TimingHeight = 22f;

        private const float Margin = 72f;
        private const float FigureWidth = 520f;
        private const float TraceTop = 56f;
        private const float HeartTop = 150f;
        private const float HeartSize = 40f;
        private const float HeartPulse = 0.22f;
        private const float FallbackBpm = 60f;
        private const float PopSeconds = 0.08f;
        private const float JudgementPop = 1.2f;
        private const float ComboPop = 1.08f;
        private const float JudgementHold = 0.45f;
        private const float JudgementFade = 0.25f;
        private const float ComboWidth = RhythmPlayfield.Width;
        private const float ComboHeight = 90f;
        private const float JudgementHeight = 56f;
        private const float TickLife = 2.5f;
        private const float AverageSpeed = 10f;
        private const int TickCount = 24;
        private const int AverageWindow = 12;

        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly IUiText bpm;
        private readonly IUiText score;
        private readonly IUiText accuracy;
        private readonly IUiText level;
        private readonly IUiText speed;
        private readonly IUiText combo;
        private readonly IUiText judgement;
        private readonly EcgSweep trace = new();
        private readonly float[] tickX = new float[TickCount];
        private readonly float[] tickAge = new float[TickCount];
        private readonly Rgba[] tickColor = new Rgba[TickCount];
        private readonly double[] recent = new double[AverageWindow];
        private readonly float[] elementY = new float[HudLayout.ElementCount];
        private Vector2 laidOut;
        private float center;
        private float height;
        private int nextTick;
        private int recentCount;
        private int recentCursor;
        private float markerX;
        private float judgementAge = float.MaxValue;
        private float comboAge = float.MaxValue;
        private long shownScore = -1;
        private int shownAccuracy = -1;
        private int shownCombo = -1;
        private int shownBpm = -1;
        private int shownLevel = int.MinValue;
        private int shownRate = -1;
        private float heartScale = 1f;
        private Rgba heartColor = RhythmColors.Red;
        private Rgba traceColor = RhythmColors.Trace;

        public RhythmHud(IUiLayer layer)
        {
            this.layer = layer;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, layer.Size));
            bpm = layer.Text(new UiRect(Margin + HeartSize + 12f, HeartTop - 30f, 200f, 60f), 52f, true, TextAlign.Left, UiPalette.Text);
            score = layer.Text(default, UiType.Title, true, TextAlign.Right, UiPalette.Text);
            accuracy = layer.Text(default, UiType.Body, false, TextAlign.Right, UiPalette.TextDim);
            level = layer.Text(default, UiType.Body, true, TextAlign.Right, UiPalette.Text);
            speed = layer.Text(default, UiType.Small, false, TextAlign.Right, UiPalette.TextDim);
            combo = layer.Text(default, 72f, true, TextAlign.Center, new Rgba(UiPalette.Text, 0.85f));
            judgement = layer.Text(default, 40f, true, TextAlign.Center, UiPalette.Text);
            judgement.Alpha = 0f;
            ApplyLayout();
            Arrange();
            ResetRun();
        }

        public RhythmSkin Skin { get; set; } = RhythmSkin.Monitor;

        public void SetVisible(bool visible)
        {
            drawing.Visible = visible;
            foreach (IUiText text in new[] { bpm, score, accuracy, level, speed, combo, judgement })
                text.Visible = visible;
        }

        public UiRect ElementRect(HudElement element)
        {
            float y = height - elementY[(int)element];
            return element switch
            {
                HudElement.Combo => new UiRect(center - (ComboWidth / 2f), y - (ComboHeight / 2f), ComboWidth, ComboHeight),
                HudElement.Judgement => new UiRect(center - (ComboWidth / 2f), y - (JudgementHeight / 2f), ComboWidth, JudgementHeight),
                _ => new UiRect(center - (TimingWidth / 2f), y - (TimingHeight / 2f), TimingWidth, TimingHeight),
            };
        }

        public void ApplyLayout()
        {
            for (int i = 0; i < HudLayout.ElementCount; i++)
                SetElementY((HudElement)i, HudLayout.Y((HudElement)i));
        }

        public void SetElementY(HudElement element, float y)
        {
            elementY[(int)element] = y;
            if (element == HudElement.Combo)
                combo.Rect = ElementRect(element);
            else if (element == HudElement.Judgement)
                judgement.Rect = ElementRect(element);
        }

        public void ResetRun()
        {
            judgementAge = float.MaxValue;
            comboAge = float.MaxValue;
            shownScore = -1;
            shownAccuracy = -1;
            shownCombo = -1;
            combo.Text = string.Empty;
            judgement.Alpha = 0f;
            for (int i = 0; i < TickCount; i++)
                tickAge[i] = TickLife;

            recentCount = 0;
            recentCursor = 0;
            markerX = 0f;
            trace.Reset();
        }

        public void ShowJudgement(in JudgementEvent judgementEvent)
        {
            judgement.Text = RhythmColors.JudgementLabel(judgementEvent.Judgement);
            judgement.Color = RhythmColors.Judgement(judgementEvent.Judgement);
            judgementAge = 0f;
            if (judgementEvent.IsTail || judgementEvent.Judgement == Judgement.Miss)
                return;

            tickX[nextTick] = Math.Clamp(Position(judgementEvent.Offset), -TimingWidth / 2f, TimingWidth / 2f);
            tickColor[nextTick] = RhythmColors.Judgement(judgementEvent.Judgement);
            tickAge[nextTick] = 0f;
            nextTick = (nextTick + 1) % TickCount;
            recent[recentCursor] = judgementEvent.Offset;
            recentCursor = (recentCursor + 1) % AverageWindow;
            recentCount = Math.Min(recentCount + 1, AverageWindow);
        }

        public void Tick(float deltaTime, ScoreKeeper keeper, bool holdJudgement = false)
        {
            UpdateScore(keeper);
            comboAge += deltaTime;
            combo.Scale = Lerp(ComboPop, 1f, Math.Min(comboAge / PopSeconds, 1f));
            if (!holdJudgement)
                judgementAge += deltaTime;

            judgement.Alpha = 1f - Math.Clamp((judgementAge - JudgementHold) / JudgementFade, 0f, 1f);
            judgement.Scale = Lerp(JudgementPop, 1f, Math.Min(judgementAge / PopSeconds, 1f));
            for (int i = 0; i < TickCount; i++)
                tickAge[i] = Math.Min(TickLife, tickAge[i] + deltaTime);

            double sum = 0d;
            for (int i = 0; i < recentCount; i++)
                sum += recent[i];

            float target = recentCount > 0 ? Position(sum / recentCount) : 0f;
            markerX += (target - markerX) * (1f - MathF.Exp(-AverageSpeed * deltaTime));
        }

        public void TickHeart(float deltaTime, float value, bool hasReading, float pulse, float levelValue, float rate, bool flat)
        {
            int rounded = (int)MathF.Round(value);
            int shown = hasReading ? rounded : -2;
            if (shown != shownBpm)
            {
                shownBpm = shown;
                bpm.Text = hasReading ? rounded.ToString(CultureInfo.InvariantCulture) : "--";
            }

            int tenths = (int)MathF.Round(levelValue * 10f);
            if (tenths != shownLevel)
            {
                shownLevel = tenths;
                level.Text = string.Format(CultureInfo.InvariantCulture, "Level {0:0.0}", tenths / 10f);
                level.Color = RhythmColors.Level(levelValue);
            }

            int hundredths = rate > 0f ? (int)MathF.Round(rate * 100f) : 0;
            if (hundredths != shownRate)
            {
                shownRate = hundredths;
                speed.Text = hundredths > 0 ? string.Format(CultureInfo.InvariantCulture, "Speed x{0:0.00}", hundredths / 100f) : string.Empty;
            }

            heartColor = flat ? UiPalette.Danger : RhythmColors.Red;
            heartScale = 1f + (HeartPulse * (flat ? 0f : pulse));
            traceColor = flat ? UiPalette.Danger : RhythmColors.Trace;
            trace.Advance(deltaTime, hasReading ? value : FallbackBpm, flat);
            Draw();
        }

        public void Fit()
        {
            if (layer.Size != laidOut)
                Arrange();
        }

        public void Draw()
        {
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            if (Skin == RhythmSkin.Monitor)
                trace.Draw(canvas, new UiRect(Margin, TraceTop, TraceWidth, TraceHeight), traceColor, 2.5f);

            RhythmShapes.HeartIcon(canvas, new Vector2(Margin + (HeartSize / 2f), HeartTop), HeartSize * heartScale, heartColor);
            DrawTiming(canvas, height - elementY[(int)HudElement.TimingBar]);
            canvas.End();
        }

        private void Arrange()
        {
            laidOut = layer.Size;
            center = laidOut.X / 2f;
            height = laidOut.Y;
            drawing.Rect = new UiRect(Vector2.Zero, laidOut);
            float left = laidOut.X - Margin - FigureWidth;
            score.Rect = new UiRect(left, 40f, FigureWidth, 60f);
            accuracy.Rect = new UiRect(left, 96f, FigureWidth, 34f);
            level.Rect = new UiRect(left, 138f, FigureWidth, 34f);
            speed.Rect = new UiRect(left, 172f, FigureWidth, 30f);
            for (int i = 0; i < HudLayout.ElementCount; i++)
                SetElementY((HudElement)i, elementY[i]);
        }

        private void DrawTiming(UiMeshCanvas canvas, float y)
        {
            DrawBand(canvas, y, HitWindows.Meh, Judgement.Meh);
            DrawBand(canvas, y, HitWindows.Good, Judgement.Good);
            DrawBand(canvas, y, HitWindows.Great, Judgement.Great);
            DrawBand(canvas, y, HitWindows.Perfect, Judgement.Perfect);
            canvas.Rect(new UiRect(center - 1f, y - (TimingHeight / 2f), 2f, TimingHeight), UiPalette.Text);
            for (int i = 0; i < TickCount; i++)
            {
                if (tickAge[i] >= TickLife)
                    continue;

                Rgba color = new(tickColor[i], 1f - (tickAge[i] / TickLife));
                canvas.Rect(new UiRect(center + tickX[i] - 1f, y - (TimingHeight / 2f) + 3f, 2f, TimingHeight - 6f), color);
            }

            float markerTop = y + (TimingHeight / 2f) + 3f;
            Span<Vector2> marker = stackalloc Vector2[] { new(center + markerX, markerTop), new(center + markerX + 5f, markerTop + 9f), new(center + markerX - 5f, markerTop + 9f) };
            canvas.Polygon(marker, UiPalette.Text);
        }

        private void DrawBand(UiMeshCanvas canvas, float y, double window, Judgement band)
        {
            float half = Position(window);
            canvas.Rect(new UiRect(center - half, y - 2f, half * 2f, 4f), new Rgba(RhythmColors.Judgement(band), 0.35f));
        }

        private void UpdateScore(ScoreKeeper keeper)
        {
            if (keeper.Score != shownScore)
            {
                shownScore = keeper.Score;
                score.Text = keeper.Score.ToString("N0", CultureInfo.InvariantCulture);
            }

            int hundredths = (int)Math.Round(keeper.Accuracy * 10000d);
            if (hundredths != shownAccuracy)
            {
                shownAccuracy = hundredths;
                accuracy.Text = (hundredths / 100d).ToString("0.00", CultureInfo.InvariantCulture) + "%";
            }

            if (keeper.Combo == shownCombo)
                return;

            if (keeper.Combo > shownCombo)
                comboAge = 0f;

            shownCombo = keeper.Combo;
            combo.Text = keeper.Combo >= 2 ? keeper.Combo.ToString(CultureInfo.InvariantCulture) : string.Empty;
        }

        private static float Position(double offset) => (float)(offset / HitWindows.Meh) * (TimingWidth / 2f);

        private static float Lerp(float from, float to, float weight) => from + ((to - from) * weight);
    }
}
