using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmPlayfield
    {
        public const float LaneWidth = 120f;
        public const float Width = LaneWidth * LaneMask.LaneCount;
        public const float JudgeInset = 150f;
        public const float NoteSize = 84f;
        public const float BarHeight = 560f;

        private const float BodyWidth = 28f;
        private const float TopFade = 160f;
        private const float BarWidth = 6f;
        private const float BarGap = 18f;
        private const float LowHealth = 0.3f;
        private const float MidHealth = 0.6f;
        private const float KeyLabelFade = 3f;
        private const float BurstSeconds = 0.22f;
        private const float BurstScale = 0.7f;
        private const float PressSpeed = 30f;
        private const float ReleaseSpeed = 8f;
        private const float PulseScale = 0.06f;
        private const int MaxBars = 8;

        private static readonly Rgba HealthMid = new(0.98f, 0.86f, 0.35f);

        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly IUiText[] keyLabels = new IUiText[LaneMask.LaneCount];
        private readonly List<NoteSprite> notes = new();
        private readonly float[] bars = new float[MaxBars];
        private readonly float[] press = new float[LaneMask.LaneCount];
        private readonly float[] burstTime = new float[LaneMask.LaneCount];
        private readonly Rgba[] burstColor = new Rgba[LaneMask.LaneCount];
        private Vector2 laidOut;
        private float height;
        private int barCount;
        private float health = 1f;
        private float progress;
        private float keyLabelAlpha;
        private float keyLabelTarget;

        public RhythmPlayfield(IUiLayer layer)
        {
            this.layer = layer;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, layer.Size));
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
            {
                keyLabels[lane] = layer.Text(default, UiType.Heading, true, TextAlign.Center, UiPalette.Text);
                keyLabels[lane].Alpha = 0f;
            }

            Arrange();
        }

        public NoteStyle Style { get; set; } = NoteStyle.Hearts;

        public RhythmSkin Skin { get; set; } = RhythmSkin.Monitor;

        public float JudgeY { get; private set; }

        public float Left { get; private set; }

        public float LaneCenter(int lane) => Left + ((lane + 0.5f) * LaneWidth);

        public void Fit()
        {
            if (layer.Size != laidOut)
                Arrange();
        }

        public void SetVisible(bool visible)
        {
            drawing.Visible = visible;
            foreach (IUiText label in keyLabels)
                label.Visible = visible;
        }

        public void SetKeyLabels(IReadOnlyList<string> labels, bool visible)
        {
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
                keyLabels[lane].Text = labels[lane];

            keyLabelTarget = visible ? 1f : 0f;
        }

        public void ShowKeyLabels(bool visible) => keyLabelTarget = visible ? 1f : 0f;

        public void SetHealth(float value) => health = Math.Clamp(value, 0f, 1f);

        public void SetProgress(float value) => progress = Math.Clamp(value, 0f, 1f);

        public void Burst(int lane, Rgba color)
        {
            burstColor[lane] = color;
            burstTime[lane] = BurstSeconds;
        }

        public void Clear()
        {
            notes.Clear();
            barCount = 0;
        }

        public void Render(double songTime, IReadOnlyList<PlayableNote> playable, double scrollTime, SongAnalysis? analysis)
        {
            const float top = -NoteSize / 2f;
            float pixelsPerSecond = (float)((JudgeY - top) / scrollTime);
            notes.Clear();
            foreach (PlayableNote note in playable)
            {
                if (note.IsCleared)
                    continue;

                float headY = note.IsHolding ? JudgeY : JudgeY - (float)((note.Time - songTime) * pixelsPerSecond);
                if (headY < top - NoteSize)
                    break;

                float tailY = JudgeY - (float)((note.EndTime - songTime) * pixelsPerSecond);
                if (Math.Min(headY, tailY) > height + NoteSize)
                    continue;

                notes.Add(new NoteSprite(note.Lane, headY, note.IsHold ? tailY : headY, note.IsHold, note.IsHolding, note.IsBroken));
            }

            barCount = 0;
            if (analysis == null)
                return;

            int first = analysis.MeasureAt(songTime - ((height - JudgeY) / pixelsPerSecond));
            for (int i = 0; i < MaxBars && barCount < MaxBars; i++)
            {
                if (first + i < 0)
                    continue;

                float y = JudgeY - (float)((analysis.MeasureTime(first + i) - songTime) * pixelsPerSecond);
                if (y >= 0f && y <= height)
                    bars[barCount++] = y;
            }
        }

        public void Tick(float deltaTime, ILaneInput? input, float pulse, Rgba levelColor)
        {
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
            {
                bool held = input?.IsHeld(lane) ?? false;
                float target = held ? 1f : 0f;
                float step = deltaTime * (held ? PressSpeed : ReleaseSpeed);
                press[lane] = press[lane] < target ? Math.Min(target, press[lane] + step) : Math.Max(target, press[lane] - step);
                burstTime[lane] = Math.Max(0f, burstTime[lane] - deltaTime);
            }

            float labelStep = deltaTime * KeyLabelFade;
            keyLabelAlpha = keyLabelAlpha < keyLabelTarget ? Math.Min(keyLabelTarget, keyLabelAlpha + labelStep) : Math.Max(keyLabelTarget, keyLabelAlpha - labelStep);
            foreach (IUiText label in keyLabels)
                label.Alpha = 0.8f * keyLabelAlpha;

            Draw(pulse, levelColor);
        }

        private void Arrange()
        {
            laidOut = layer.Size;
            height = laidOut.Y;
            Left = (laidOut.X - Width) / 2f;
            JudgeY = laidOut.Y - JudgeInset;
            drawing.Rect = new UiRect(Vector2.Zero, laidOut);
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
                keyLabels[lane].Rect = new UiRect(LaneCenter(lane) - (LaneWidth / 2f), JudgeY + (NoteSize / 2f) + 8f, LaneWidth, 40f);
        }

        private void Draw(float pulse, Rgba levelColor)
        {
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            bool monitor = Skin == RhythmSkin.Monitor;
            canvas.Rect(new UiRect(Left, 0f, Width, height), new Rgba(monitor ? RhythmColors.Screen : RhythmColors.Plain, 0.92f));
            Rgba divider = monitor ? RhythmColors.Grid : new Rgba(UiPalette.Text, 0.04f);
            for (int lane = 1; lane < LaneMask.LaneCount; lane++)
                canvas.Line(new Vector2(Left + (lane * LaneWidth), 0f), new Vector2(Left + (lane * LaneWidth), height), divider, 1f);

            for (int i = 0; i < barCount; i++)
                canvas.Line(new Vector2(Left, bars[i]), new Vector2(Left + Width, bars[i]), new Rgba(UiPalette.Text, 0.07f), 1f);

            Rgba edge = new(levelColor, 0.25f + (0.25f * pulse));
            canvas.Line(new Vector2(Left, 0f), new Vector2(Left, height), edge, 2f);
            canvas.Line(new Vector2(Left + Width, 0f), new Vector2(Left + Width, height), edge, 2f);

            DrawReceptors(canvas, pulse);
            foreach (NoteSprite note in notes)
                DrawNote(canvas, note);

            DrawTopFade(canvas, monitor ? RhythmColors.Screen : RhythmColors.Plain);
            DrawBars(canvas, pulse);
            canvas.End();
        }

        private void DrawReceptors(UiMeshCanvas canvas, float pulse)
        {
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
            {
                Vector2 center = new(LaneCenter(lane), JudgeY);
                Rgba color = RhythmColors.Lane(lane);
                float amount = press[lane];
                float size = NoteSize * (1f + (PulseScale * pulse) - (0.06f * amount));
                Rgba outline = new(UiPalette.Text.Lerp(color, amount), 0.45f + (0.45f * Math.Max(amount, pulse * 0.5f)));
                RhythmShapes.Note(canvas, Style, lane, center, size, new Rgba(color, 0.32f * amount), outline, 2.5f);
                if (burstTime[lane] <= 0f)
                    continue;

                float done = 1f - (burstTime[lane] / BurstSeconds);
                RhythmShapes.Note(canvas, Style, lane, center, NoteSize * (1f + (BurstScale * done)), default, new Rgba(burstColor[lane], 0.85f * (1f - done)), 3f);
            }
        }

        private void DrawNote(UiMeshCanvas canvas, NoteSprite note)
        {
            float x = LaneCenter(note.Lane);
            Rgba color = note.Broken ? RhythmColors.Missed : RhythmColors.Lane(note.Lane);
            if (note.Hold)
            {
                float top = Math.Min(note.HeadY, note.TailY);
                float length = Math.Abs(note.HeadY - note.TailY);
                Rgba body = note.Broken ? RhythmColors.Missed : new Rgba(color, note.Holding ? 0.8f : 0.45f);
                canvas.Rect(new UiRect(x - (BodyWidth / 2f), top, BodyWidth, length), body);
                RhythmShapes.Note(canvas, Style, note.Lane, new Vector2(x, note.TailY), NoteSize * 0.5f, new Rgba(color, 0.9f));
            }

            RhythmShapes.Note(canvas, Style, note.Lane, new Vector2(x, note.HeadY), NoteSize, color);
        }

        private void DrawTopFade(UiMeshCanvas canvas, Rgba background)
        {
            Span<Vector2> shape = stackalloc Vector2[] { new(Left, 0f), new(Left + Width, 0f), new(Left + Width, TopFade), new(Left, TopFade) };
            Span<Rgba> shades = stackalloc Rgba[] { background, background, new Rgba(background, 0f), new Rgba(background, 0f) };
            canvas.Polygon(shape, shades);
        }

        private void DrawBars(UiMeshCanvas canvas, float pulse)
        {
            float top = JudgeY - BarHeight;
            float healthX = Left - BarGap - BarWidth;
            canvas.Rect(new UiRect(healthX, top, BarWidth, BarHeight), new Rgba(UiPalette.Text, 0.1f));
            canvas.Rect(new UiRect(healthX, JudgeY - (BarHeight * health), BarWidth, BarHeight * health), HealthColor(pulse));

            float progressX = Left + Width + BarGap;
            canvas.Rect(new UiRect(progressX, top, BarWidth, BarHeight), new Rgba(UiPalette.Text, 0.1f));
            canvas.Rect(new UiRect(progressX, JudgeY - (BarHeight * progress), BarWidth, BarHeight * progress), new Rgba(UiPalette.Text, 0.45f));
        }

        private Rgba HealthColor(float pulse)
        {
            Rgba full = Skin == RhythmSkin.Monitor ? RhythmColors.Trace : UiPalette.Accent;
            if (health < LowHealth)
                return new Rgba(UiPalette.Danger, 0.6f + (0.4f * pulse));

            return health < MidHealth
                ? UiPalette.Danger.Lerp(HealthMid, (health - LowHealth) / (MidHealth - LowHealth))
                : HealthMid.Lerp(full, (health - MidHealth) / (1f - MidHealth));
        }

        private readonly struct NoteSprite
        {
            public NoteSprite(int lane, float headY, float tailY, bool hold, bool holding, bool broken)
            {
                Lane = lane;
                HeadY = headY;
                TailY = tailY;
                Hold = hold;
                Holding = holding;
                Broken = broken;
            }

            public int Lane { get; }

            public float HeadY { get; }

            public float TailY { get; }

            public bool Hold { get; }

            public bool Holding { get; }

            public bool Broken { get; }
        }
    }
}
