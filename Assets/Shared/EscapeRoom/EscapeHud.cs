using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.EscapeRoom
{
    public sealed class EscapeHud
    {
        private const int StepCount = 6;
        private const int MaxParts = 4;
        private const float TrailTop = 70f;
        private const float TrailGap = 96f;
        private const float TrailIcon = 44f;
        private const float TrailRing = 76f;
        private const float MarkerSize = 108f;
        private const float MarkerIcon = 62f;
        private const float StemLength = 56f;
        private const float WordSize = 40f;
        private const float WordHeight = 52f;
        private const float WordGap = 12f;
        private const float MicSize = 44f;
        private const float AlternativeSize = 24f;
        private const float Margin = 60f;
        private const float BottomRow = 150f;
        private const float EndShade = 0.6f;
        private const float SplitGap = 140f;
        private const float SplitIcon = 46f;

        private static readonly UiIcon[] StepIcons = { UiIcon.Bulb, UiIcon.Radio, UiIcon.Window, UiIcon.BulbLit, UiIcon.Screen, UiIcon.Door };

        private readonly IUiLayer layer;
        private readonly IUiIcon trailBack;
        private readonly IUiIcon trailRing;
        private readonly IUiIcon[] trail = new IUiIcon[StepCount];
        private readonly IUiIcon markerBack;
        private readonly IUiIcon markerRing;
        private readonly IUiIcon markerIcon;
        private readonly IUiBox stem;
        private readonly IUiIcon mic;
        private readonly IUiText[] words = new IUiText[MaxParts];
        private readonly IUiBox[] underlines = new IUiBox[MaxParts];
        private readonly IUiText alternative;
        private readonly IUiNode end;
        private readonly IUiBox endShade;
        private readonly IUiText endTitle;
        private readonly IUiText endTime;
        private readonly IUiIcon[] splitIcons = new IUiIcon[StepCount];
        private readonly IUiText[] splitTimes = new IUiText[StepCount];
        private IReadOnlyList<string> parts = Array.Empty<string>();
        private EscapeRoomTexts? shownTexts;
        private EscapeStep shownStep = EscapeStep.Finished;
        private float endFade;
        private float endAlpha;
        private float endTarget;

        public EscapeHud(IUiLayers layers)
        {
            layer = layers.Layer("EscapeRoomHud", UiLayerOrder.Hud);
            trailBack = layer.Icon(default, UiIcon.Circle, new Rgba(UiPalette.Backdrop, 0.6f));
            trailRing = layer.Icon(default, UiIcon.Ring, new Rgba(UiPalette.Text, 0.9f));
            for (int i = 0; i < StepCount; i++)
                trail[i] = layer.Icon(default, StepIcons[i], UiPalette.Text);

            stem = layer.Solid(default, new Rgba(UiPalette.Text, 0.5f));
            markerBack = layer.Icon(default, UiIcon.Circle, new Rgba(UiPalette.Backdrop, 0.5f));
            markerRing = layer.Icon(default, UiIcon.Ring, new Rgba(UiPalette.Text, 0.85f));
            markerIcon = layer.Icon(default, UiIcon.Bulb, UiPalette.Text);
            mic = layer.Icon(default, UiIcon.Microphone, UiPalette.TextDim);
            for (int i = 0; i < MaxParts; i++)
            {
                words[i] = layer.Text(default, WordSize, true, TextAlign.Left, UiPalette.Text);
                words[i].Outline = 6;
                underlines[i] = layer.Solid(default, UiPalette.Text);
            }

            alternative = layer.Text(default, AlternativeSize, false, TextAlign.Center, UiPalette.TextDim);
            alternative.Outline = 6;

            end = layer.Group(default);
            endShade = layer.Solid(default, new Rgba(UiPalette.Backdrop, EndShade), end);
            endTitle = layer.Text(default, 64f, true, TextAlign.Center, UiPalette.Text, end);
            endTime = layer.Text(default, 52f, true, TextAlign.Center, UiPalette.Text, end);
            for (int i = 0; i < StepCount; i++)
            {
                splitIcons[i] = layer.Icon(default, StepIcons[i], new Rgba(UiPalette.Text, 0.8f), end);
                splitTimes[i] = layer.Text(default, 24f, false, TextAlign.Center, UiPalette.TextDim, end);
            }

            end.Visible = false;
            ShowPrompt(false);
        }

        public void Update(EscapeRoomTexts texts, EscapeStep step, bool prompt, Vector2? anchor, bool[] heard, float deltaTime)
        {
            TickEnd(deltaTime);
            bool playing = step != EscapeStep.Finished;
            ShowTrail(playing ? (int)step : -1);
            if (texts != shownTexts || step != shownStep)
            {
                shownTexts = texts;
                shownStep = step;
                parts = texts.PromptParts(step);
                for (int i = 0; i < MaxParts; i++)
                    words[i].Text = i < parts.Count ? parts[i] : string.Empty;

                alternative.Text = texts.PromptAlternative(step);
                if (playing)
                    markerIcon.Icon = StepIcons[(int)step];
            }

            bool visible = playing && prompt && parts.Count > 0;
            ShowPrompt(visible);
            if (visible)
                PlacePrompt(anchor, heard);
        }

        public void ShowEnd(string title, EscapeRun run, float fadeSeconds)
        {
            ShowTrail(-1);
            ShowPrompt(false);
            LayoutEnd(title, run);
            endFade = fadeSeconds;
            endTarget = 1f;
            endAlpha = fadeSeconds > 0f ? 0f : 1f;
            end.Alpha = endAlpha;
            end.Visible = true;
        }

        public void HideEnd(float fadeSeconds)
        {
            endFade = fadeSeconds;
            endTarget = 0f;
        }

        public void Close() => layer.Close();

        private void ShowTrail(int current)
        {
            Vector2 size = layer.Size;
            bool visible = current >= 0;
            float left = (size.X / 2f) - (TrailGap * (StepCount - 1) / 2f);
            for (int i = 0; i < StepCount; i++)
            {
                trail[i].Visible = visible;
                if (!visible)
                    continue;

                Vector2 center = new(left + (i * TrailGap), TrailTop);
                trail[i].Rect = Square(center, TrailIcon);
                trail[i].Color = i < current ? new Rgba(UiPalette.Accent, 0.9f) : new Rgba(UiPalette.Text, i == current ? 1f : 0.3f);
            }

            trailBack.Visible = visible;
            trailRing.Visible = visible;
            if (visible)
            {
                Vector2 center = new(left + (current * TrailGap), TrailTop);
                trailBack.Rect = Square(center, TrailRing);
                trailRing.Rect = Square(center, TrailRing);
            }
        }

        private void ShowPrompt(bool visible)
        {
            markerBack.Visible = visible;
            markerRing.Visible = visible;
            markerIcon.Visible = visible;
            stem.Visible = visible;
            mic.Visible = visible;
            alternative.Visible = visible;
            for (int i = 0; i < MaxParts; i++)
            {
                words[i].Visible = visible && i < parts.Count;
                underlines[i].Visible = visible && i < parts.Count;
            }
        }

        private void PlacePrompt(Vector2? anchor, bool[] heard)
        {
            Vector2 size = layer.Size;
            float[] widths = new float[parts.Count];
            float row = MicSize + WordGap;
            for (int i = 0; i < parts.Count; i++)
            {
                widths[i] = words[i].Measure(parts[i]).X;
                row += widths[i] + (i > 0 ? WordGap : 0f);
            }

            bool hasMarker = anchor.HasValue;
            markerBack.Visible = hasMarker;
            markerRing.Visible = hasMarker;
            markerIcon.Visible = hasMarker;
            stem.Visible = hasMarker;
            float rowTop;
            float centerX;
            if (anchor is Vector2 point)
            {
                Vector2 center = point * size;
                bool below = center.Y < size.Y * 0.72f;
                markerBack.Rect = Square(center, MarkerSize);
                markerRing.Rect = Square(center, MarkerSize);
                markerIcon.Rect = Square(center, MarkerIcon);
                float stemStart = center.Y + ((below ? 1f : -1f) * MarkerSize / 2f);
                float stemEnd = stemStart + ((below ? 1f : -1f) * StemLength);
                stem.Rect = new UiRect(center.X - 1f, MathF.Min(stemStart, stemEnd), 2f, StemLength);
                rowTop = below ? stemEnd + 6f : stemEnd - 6f - WordHeight - (AlternativeSize * 1.6f);
                centerX = center.X;
            }
            else
            {
                rowTop = size.Y - BottomRow;
                centerX = size.X / 2f;
            }

            float x = Math.Clamp(centerX - (row / 2f), Margin, MathF.Max(Margin, size.X - Margin - row));
            mic.Rect = new UiRect(x, rowTop + ((WordHeight - MicSize) / 2f), MicSize, MicSize);
            x += MicSize + WordGap;
            for (int i = 0; i < parts.Count; i++)
            {
                bool done = i < heard.Length && heard[i];
                words[i].Rect = new UiRect(x, rowTop, widths[i] + 8f, WordHeight);
                words[i].Color = done ? UiPalette.Accent : UiPalette.Text;
                underlines[i].Rect = new UiRect(x, rowTop + WordHeight + 2f, widths[i], done ? 4f : 2f);
                underlines[i].Color = done ? UiPalette.Accent : new Rgba(UiPalette.Text, 0.35f);
                x += widths[i] + WordGap;
            }

            alternative.Rect = new UiRect(x - row - WordGap, rowTop + WordHeight + 10f, row, AlternativeSize * 1.6f);
        }

        private void LayoutEnd(string title, EscapeRun run)
        {
            Vector2 size = layer.Size;
            float cx = size.X / 2f;
            end.Rect = new UiRect(Vector2.Zero, size);
            endShade.Rect = new UiRect(Vector2.Zero, size);
            float textTop = (size.Y / 2f) - 160f;
            endTitle.Text = title;
            endTitle.Rect = new UiRect(0f, textTop, size.X, 80f);
            endTime.Text = EscapeRun.Clock(run.Total);
            endTime.Rect = new UiRect(0f, textTop + 74f, size.X, 66f);

            int slowest = run.Slowest();
            float left = cx - (SplitGap * (StepCount - 1) / 2f);
            float iconY = textTop + 186f;
            for (int i = 0; i < StepCount; i++)
            {
                float x = left + (i * SplitGap);
                splitIcons[i].Rect = Square(new Vector2(x, iconY), SplitIcon);
                bool has = i < run.Splits.Count;
                splitTimes[i].Text = has ? EscapeRun.Clock(run.Splits[i]) : string.Empty;
                splitTimes[i].Bold = i == slowest;
                splitTimes[i].Color = i == slowest ? UiPalette.Text : UiPalette.TextDim;
                splitTimes[i].Rect = new UiRect(x - (SplitGap / 2f), iconY + 34f, SplitGap, 34f);
            }
        }

        private void TickEnd(float deltaTime)
        {
            if (!end.Visible || endAlpha == endTarget)
                return;

            float step = endFade > 0f ? deltaTime / endFade : 1f;
            endAlpha = endTarget > endAlpha ? MathF.Min(endTarget, endAlpha + step) : MathF.Max(endTarget, endAlpha - step);
            end.Alpha = endAlpha;
            end.Visible = endAlpha > 0f || endTarget > 0f;
        }

        private static UiRect Square(Vector2 center, float side) => new(center.X - (side / 2f), center.Y - (side / 2f), side, side);
    }
}
