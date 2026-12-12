using GameHub.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Car
{
    public sealed class CarHud
    {
        private const float Width = 440f;
        private const float RowHeight = 40f;
        private const float ArrowSize = 22f;
        private const float SideArrowX = 110f;
        private const float Bottom = 84f;
        private const float ShadeDepth = 320f;
        private const float ShadeOpacity = 0.6f;
        private const float OverlayOpacity = 0.85f;
        private const float InstructionSeconds = 10f;
        private const string DirectionInstructions = "Look up or down to shift, left or right to steer";
        private const string ScreenInstructions = "Look far left or right to turn, close your eyes to stop";
        private const string BrakeLabel = "Look here to brake, keep looking to reverse";
        private const string BrakeShortLabel = "Brake";
        private const float BrakeLabelInset = 10f;
        private const float BrakeLineOpacity = 0.35f;

        private static readonly string[] GearLabels = { "Drive", "Stop", "Reverse" };

        private readonly RectTransform canvas;
        private readonly TextMeshProUGUI[] gears = new TextMeshProUGUI[GearLabels.Length];
        private readonly Image up;
        private readonly Image down;
        private readonly Image left;
        private readonly Image right;
        private readonly TextMeshProUGUI caption;
        private readonly TextMeshProUGUI brakeText;
        private readonly GazeMarker marker;
        private readonly RectTransform brakeZone;
        private bool directions;
        private bool overturned;
        private int captionKeysVersion;
        private float instructionTime;

        public CarHud(UiKit kit, Transform owner)
        {
            canvas = UiCanvas.Create("CarHud", owner, UiCanvas.GameOrder);
            kit.NewShade("Shade", canvas, RectTransform.Edge.Bottom, ShadeDepth, ShadeOpacity);

            RectTransform pad = UiKit.NewRect("Gears", canvas);
            float height = (GearLabels.Length + 2) * RowHeight;
            UiLayout.Place(pad, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-Theme.Margin, Bottom), new Vector2(Width, height + RowHeight));

            up = Arrow(kit, pad, 0f, new Vector2(0f, -RowHeight / 2f));
            for (int i = 0; i < GearLabels.Length; i++)
            {
                gears[i] = kit.NewText(GearLabels[i], pad, Theme.Heading, true, TextAlignmentOptions.Center, Theme.TextFaint);
                UiLayout.Row(gears[i].rectTransform, (i + 1) * RowHeight, RowHeight);
                gears[i].text = GearLabels[i];
            }

            down = Arrow(kit, pad, 180f, new Vector2(0f, -(GearLabels.Length + 1.5f) * RowHeight));
            float middle = -(Row(Gear.Stop) + 1.5f) * RowHeight;
            left = Arrow(kit, pad, 90f, new Vector2(-SideArrowX, middle));
            right = Arrow(kit, pad, -90f, new Vector2(SideArrowX, middle));

            caption = kit.NewText("Caption", pad, Theme.Tiny, false, TextAlignmentOptions.Center, Theme.TextDim);
            UiLayout.Row(caption.rectTransform, height, RowHeight);

            brakeZone = UiKit.NewRect("BrakeZone", canvas);
            brakeZone.anchorMin = Vector2.zero;
            brakeZone.anchorMax = new Vector2(1f, (1f - VehicleController.BrakeLine) / 2f);
            brakeZone.offsetMin = Vector2.zero;
            brakeZone.offsetMax = Vector2.zero;
            RectTransform brakeLine = kit.NewSolid("Line", brakeZone, Theme.Fade(Theme.Warning, BrakeLineOpacity)).rectTransform;
            brakeLine.anchorMin = new Vector2(0f, 1f);
            brakeLine.anchorMax = Vector2.one;
            brakeLine.offsetMin = new Vector2(0f, -2f);
            brakeLine.offsetMax = Vector2.zero;
            brakeText = kit.NewText("Label", brakeZone, Theme.Small, true, TextAlignmentOptions.TopLeft, Theme.Fade(Theme.Warning, OverlayOpacity));
            UiLayout.Place(brakeText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(Theme.Margin, -BrakeLabelInset), new Vector2(Width * 2f, RowHeight));

            marker = new GazeMarker(kit, canvas);

            SetVisible(false);
        }

        public void SetVisible(bool visible)
        {
            canvas.gameObject.SetActive(visible);
        }

        public void SetMode(bool directions)
        {
            this.directions = directions;
            instructionTime = InstructionSeconds;
            ShowCaption();
            brakeZone.gameObject.SetActive(!directions);
        }

        public void SetOverturned(bool overturned)
        {
            if (this.overturned == overturned && captionKeysVersion == KeyBinds.Version)
                return;

            this.overturned = overturned;
            ShowCaption();
        }

        private void ShowCaption()
        {
            captionKeysVersion = KeyBinds.Version;
            if (overturned)
                caption.text = $"Press {KeyBinds.Label(KeyAction.UprightCar)} to put the car back on its wheels";
            else if (instructionTime <= 0f)
                caption.text = string.Empty;
            else
                caption.text = directions ? DirectionInstructions : ScreenInstructions;

            brakeText.text = instructionTime > 0f ? BrakeLabel : BrakeShortLabel;
        }

        public void Set(Gear gear, int shiftDirection, float shiftProgress, int steering, Vector2? gaze, float deltaTime)
        {
            marker.Set(gaze.HasValue ? (0.5f + (gaze.Value.x * 0.5f), 0.5f + (gaze.Value.y * 0.5f)) : null, 0f, deltaTime);

            for (int i = 0; i < gears.Length; i++)
                gears[i].color = i == Row(gear) ? Theme.Accent : Theme.TextDim;

            up.color = ArrowColor(shiftDirection > 0, shiftProgress);
            down.color = ArrowColor(shiftDirection < 0, shiftProgress);
            left.color = steering < 0 ? Theme.Accent : Theme.TextDim;
            right.color = steering > 0 ? Theme.Accent : Theme.TextDim;
            if (instructionTime > 0f)
            {
                instructionTime -= deltaTime;
                if (instructionTime <= 0f)
                    ShowCaption();
            }
        }

        private static int Row(Gear gear)
        {
            return (int)Gear.Drive - (int)gear;
        }

        private static Color ArrowColor(bool active, float progress)
        {
            return active ? Color.Lerp(Theme.Text, Theme.Accent, progress) : Theme.TextDim;
        }

        private static Image Arrow(UiKit kit, RectTransform parent, float angle, Vector2 position)
        {
            Image arrow = UiKit.NewImage("Arrow", parent, kit.Sprites.Triangle, Theme.TextFaint);
            UiLayout.Place(arrow.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), position, Vector2.one * ArrowSize);
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
            return arrow;
        }
    }
}
