using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Car
{
    public sealed class CarHud
    {
        public const float BrakeLine = 0.5f;
        public const float SteerDeadZone = 0.5f;
        public const float SteerFullAt = 0.85f;

        private const float InstructionSeconds = 10f;
        private const string DirectionInstructions = "Look up to drive, down to stop and reverse, left or right to steer";
        private const string ScreenInstructions = "Look far left or right to turn, blink twice to stop";
        private const string StoppedInstructions = "Blink twice to drive";
        private const string BrakeLabel = "Look here to brake, keep looking to reverse";
        private const string BrakeShortLabel = "Brake";
        private const float LineThickness = 2f;
        private const float BrakeLineOpacity = 0.35f;
        private const float BrakeTextOpacity = 0.85f;
        private const float ZoneLineOpacity = 0.16f;
        private const float ZoneFillOpacity = 0.12f;
        private const float CaptionBottom = 120f;
        private const float CaptionHeight = 40f;
        private const float BrakeTextInset = 10f;

        private readonly IUiLayer layer;
        private readonly IUiBox leftFill;
        private readonly IUiBox rightFill;
        private readonly IUiBox leftLine;
        private readonly IUiBox rightLine;
        private readonly IUiBox brakeLine;
        private readonly IUiText brakeText;
        private readonly IUiText caption;
        private readonly IUiGazeMarker marker;
        private Vector2 laidOut;
        private bool shown;
        private bool directions;
        private float instructionTime;

        public CarHud(IUiLayers layers)
        {
            layer = layers.Layer("CarHud", UiLayerOrder.Hud);
            leftFill = layer.Solid(default, new Rgba(UiPalette.Accent, 0f));
            rightFill = layer.Solid(default, new Rgba(UiPalette.Accent, 0f));
            leftLine = layer.Solid(default, new Rgba(UiPalette.Text, ZoneLineOpacity));
            rightLine = layer.Solid(default, new Rgba(UiPalette.Text, ZoneLineOpacity));
            brakeLine = layer.Solid(default, new Rgba(UiPalette.Warning, BrakeLineOpacity));
            brakeText = layer.Text(default, UiType.Small, true, TextAlign.Left, new Rgba(UiPalette.Warning, BrakeTextOpacity));
            brakeText.Outline = 4;
            caption = layer.Text(default, UiType.Body, false, TextAlign.Center, UiPalette.Text);
            caption.Outline = 6;
            marker = layer.GazeMarker();
            Layout();
            SetVisible(false);
        }

        public static float SteerZone(float gazeX)
        {
            return MathF.Sign(gazeX) * Math.Clamp((MathF.Abs(gazeX) - SteerDeadZone) / (SteerFullAt - SteerDeadZone), 0f, 1f);
        }

        public void SetVisible(bool visible)
        {
            shown = visible;
            leftFill.Visible = visible && !directions;
            rightFill.Visible = visible && !directions;
            leftLine.Visible = visible && !directions;
            rightLine.Visible = visible && !directions;
            brakeLine.Visible = visible && !directions;
            brakeText.Visible = visible && !directions;
            caption.Visible = visible;
            if (!visible)
                marker.Show(null, 0f, 0f);
        }

        public void SetMode(bool directions)
        {
            this.directions = directions;
            instructionTime = InstructionSeconds;
            SetVisible(shown);
        }

        public void Tick(float steering, (float X, float Y)? gaze, bool stopped, bool overturned, string uprightKey, float deltaTime)
        {
            if (layer.Size != laidOut)
                Layout();

            instructionTime = MathF.Max(0f, instructionTime - deltaTime);
            if (overturned)
                caption.Text = $"Press {uprightKey} to put the car back on its wheels";
            else if (stopped)
                caption.Text = StoppedInstructions;
            else if (instructionTime > 0f)
                caption.Text = directions ? DirectionInstructions : ScreenInstructions;
            else
                caption.Text = string.Empty;

            brakeText.Text = instructionTime > 0f ? BrakeLabel : BrakeShortLabel;
            leftFill.Color = new Rgba(UiPalette.Accent, ZoneFillOpacity * Math.Clamp(-steering, 0f, 1f));
            rightFill.Color = new Rgba(UiPalette.Accent, ZoneFillOpacity * Math.Clamp(steering, 0f, 1f));
            marker.Show(shown && !directions && gaze.HasValue ? (0.5f + (gaze.Value.X * 0.5f), 0.5f + (gaze.Value.Y * 0.5f)) : null, 0f, deltaTime);
        }

        private void Layout()
        {
            laidOut = layer.Size;
            float width = laidOut.X;
            float height = laidOut.Y;
            float zone = width * (1f - SteerDeadZone) / 2f;
            float brake = height * (1f + BrakeLine) / 2f;
            leftFill.Rect = new UiRect(0f, 0f, zone, height);
            rightFill.Rect = new UiRect(width - zone, 0f, zone, height);
            leftLine.Rect = new UiRect(zone - (LineThickness / 2f), 0f, LineThickness, height);
            rightLine.Rect = new UiRect(width - zone - (LineThickness / 2f), 0f, LineThickness, height);
            brakeLine.Rect = new UiRect(0f, brake - (LineThickness / 2f), width, LineThickness);
            brakeText.Rect = new UiRect(UiType.Margin, brake + BrakeTextInset, width - (2f * UiType.Margin), CaptionHeight);
            caption.Rect = new UiRect(0f, height - CaptionBottom, width, CaptionHeight);
        }
    }
}
