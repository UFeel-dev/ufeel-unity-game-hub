using System;
using System.Collections.Generic;
using GameHub.Platform;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class KeyBar : IKeyBar
    {
        private const float CapHeight = 32f;
        private const float CapPadding = 10f;
        private const float CapGap = 5f;
        private const float LabelGap = 10f;
        private const float ItemGap = 34f;
        private const float ArrowSize = 12f;
        private const float BottomOffset = 36f;
        private const float SmallButtonSize = 24f;
        private const float ShoulderHeight = 26f;
        private const float ShoulderWidth = 44f;
        private const float TriggerWidth = 40f;
        private const float TriggerBarHeight = 4f;
        private const float TriggerBarMargin = 3f;
        private const float TriggerBarRoom = TriggerBarMargin + TriggerBarHeight;
        private const float StickThumbSize = 8f;
        private const float StickArrowOffset = 10f;
        private const float DpadArm = 12f;
        private const float DpadArrowOffset = 10f;
        private const float DirectionArrowSize = 8f;

        private static readonly CapDirections[] Directions = { CapDirections.Up, CapDirections.Down, CapDirections.Left, CapDirections.Right };

        private readonly UiKit kit;
        private readonly RectTransform root;
        private readonly List<RectTransform> items = new();
        private readonly List<int> actions = new();
        private readonly PointerPick pick = new(20f);
        private readonly List<HintCap> caps = new();
        private IReadOnlyList<KeyHint> hints = Array.Empty<KeyHint>();

        public KeyBar(UiKit kit, Transform parent)
        {
            this.kit = kit;
            root = UiKit.NewRect("KeyBar", parent);
            UiLayout.Place(root, Vector2.zero, Vector2.zero, new Vector2(Theme.Margin, BottomOffset), new Vector2(1600f, CapHeight));
            PadInput.ActiveChanged += Build;
        }

        public void SetVisible(bool visible)
        {
            root.gameObject.SetActive(visible);
        }

        public void Set(IReadOnlyList<KeyHint> hints)
        {
            root.gameObject.SetActive(true);
            this.hints = hints;
            Build();
        }

        void IKeyBar.SetHints(IReadOnlyList<KeyHint> hints) => Set(hints);

        int IKeyBar.Clicked(IPointer mouse) => Clicked((PointerInput)mouse);

        public int Clicked(PointerInput mouse)
        {
            if (!mouse.Pressed || !root.gameObject.activeInHierarchy)
                return -1;

            pick.Clear();
            for (int i = 0; i < items.Count; i++)
                pick.Offer(i, mouse.DistanceTo(items[i]));
            return pick.Index < 0 ? -1 : actions[pick.Index];
        }

        private static float ArrowAngle(CapDirections direction)
        {
            return direction switch
            {
                CapDirections.Down => 180f,
                CapDirections.Left => 90f,
                CapDirections.Right => -90f,
                _ => 0f,
            };
        }

        private static Vector2 DirectionOffset(CapDirections direction)
        {
            return direction switch
            {
                CapDirections.Down => Vector2.down,
                CapDirections.Left => Vector2.left,
                CapDirections.Right => Vector2.right,
                _ => Vector2.up,
            };
        }

        /// <summary>Lays out the hints again, labelled for the device used last.</summary>
        private void Build()
        {
            if (root == null)
            {
                PadInput.ActiveChanged -= Build;
                return;
            }

            foreach (RectTransform item in items)
                UnityEngine.Object.Destroy(item.gameObject);
            items.Clear();
            actions.Clear();

            float x = 0f;
            foreach (KeyHint hint in hints)
            {
                RectTransform item = UiKit.NewRect("Hint", root);
                float width = BuildItem(item, hint);
                UiLayout.Place(item, Vector2.zero, Vector2.zero, new Vector2(x, 0f), new Vector2(width, CapHeight));
                items.Add(item);
                actions.Add(hint.Action);
                x += width + ItemGap;
            }
        }

        private float BuildItem(RectTransform item, KeyHint hint)
        {
            caps.Clear();
            hint.AddCaps(HubServices.Keys, caps);

            float x = 0f;
            foreach (HintCap cap in caps)
                x += BuildCap(item, cap, x) + CapGap;

            TextMeshProUGUI label = kit.NewText("Label", item, Theme.Small, false, TextAlignmentOptions.MidlineLeft, Theme.TextDim);
            label.text = hint.Label;
            float labelWidth = kit.TextWidth(hint.Label, Theme.Small, false);
            float labelX = x - CapGap + LabelGap;
            UiLayout.Place(label.rectTransform, Vector2.zero, Vector2.zero, new Vector2(labelX, 0f), new Vector2(labelWidth + 4f, CapHeight));
            return labelX + labelWidth;
        }

        private float BuildCap(RectTransform item, HintCap cap, float x)
        {
            return cap.Shape switch
            {
                CapShape.Arrow => BuildArrowKey(item, cap, x),
                CapShape.FaceButton => BuildRoundButton(item, cap, x, CapHeight),
                CapShape.SmallButton => BuildRoundButton(item, cap, x, SmallButtonSize),
                CapShape.Shoulder => BuildShoulder(item, cap, x),
                CapShape.Trigger => BuildTrigger(item, cap, x),
                CapShape.Stick => BuildStick(item, cap, x),
                CapShape.Dpad => BuildDpad(item, cap, x),
                _ => BuildKey(item, cap, x),
            };
        }

        private float BuildKey(RectTransform item, HintCap cap, float x)
        {
            Image key = kit.NewRounded("Key", item, Theme.Fade(Theme.Text, 0.12f), 6f);
            float width = Mathf.Max(CapHeight, AddText(key.rectTransform, cap.Text) + (2f * CapPadding));
            UiLayout.Place(key.rectTransform, Vector2.zero, Vector2.zero, new Vector2(x, 0f), new Vector2(width, CapHeight));
            return width;
        }

        private float BuildArrowKey(RectTransform item, HintCap cap, float x)
        {
            Image key = kit.NewRounded("Key", item, Theme.Fade(Theme.Text, 0.12f), 6f);
            AddArrow(key.rectTransform, cap.Directions, Vector2.zero, ArrowSize);
            UiLayout.Place(key.rectTransform, Vector2.zero, Vector2.zero, new Vector2(x, 0f), new Vector2(CapHeight, CapHeight));
            return CapHeight;
        }

        private float BuildRoundButton(RectTransform item, HintCap cap, float x, float size)
        {
            Image button = UiKit.NewImage("Button", item, kit.Sprites[UiIcon.Circle], Theme.Fade(Theme.Text, 0.16f));
            AddText(button.rectTransform, cap.Text);
            UiLayout.Place(button.rectTransform, Vector2.zero, Vector2.zero, new Vector2(x, (CapHeight - size) / 2f), new Vector2(size, size));
            return size;
        }

        private float BuildShoulder(RectTransform item, HintCap cap, float x)
        {
            Image shoulder = UiKit.NewImage("Shoulder", item, kit.Sprites[UiIcon.Pill], Theme.Fade(Theme.Text, 0.16f));
            float width = Mathf.Max(ShoulderWidth, AddText(shoulder.rectTransform, cap.Text, TriggerBarRoom) + (2f * CapPadding));
            AddTriggerBar(shoulder.rectTransform, width - ShoulderHeight);
            UiLayout.Place(shoulder.rectTransform, Vector2.zero, Vector2.zero, new Vector2(x, (CapHeight - ShoulderHeight) / 2f), new Vector2(width, ShoulderHeight));
            return width;
        }

        private float BuildTrigger(RectTransform item, HintCap cap, float x)
        {
            Image trigger = kit.NewRounded("Trigger", item, Theme.Fade(Theme.Text, 0.16f), 10f);
            float width = Mathf.Max(TriggerWidth, AddText(trigger.rectTransform, cap.Text, TriggerBarRoom) + (2f * CapPadding));
            AddTriggerBar(trigger.rectTransform, width - (2f * CapPadding));
            UiLayout.Place(trigger.rectTransform, Vector2.zero, Vector2.zero, new Vector2(x, 0f), new Vector2(width, CapHeight));
            return width;
        }

        private float BuildStick(RectTransform item, HintCap cap, float x)
        {
            Image stick = UiKit.NewImage("Stick", item, kit.Sprites[UiIcon.Circle], Theme.Fade(Theme.Text, 0.16f));
            Image ring = UiKit.NewImage("Ring", stick.rectTransform, kit.Sprites[UiIcon.Ring], Theme.Fade(Theme.Text, 0.4f));
            UiLayout.Stretch(ring.rectTransform);
            Image thumb = UiKit.NewImage("Thumb", stick.rectTransform, kit.Sprites[UiIcon.Circle], Theme.Text);
            UiLayout.Place(thumb.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(StickThumbSize, StickThumbSize));
            AddArrows(stick.rectTransform, cap.Directions, StickArrowOffset);
            UiLayout.Place(stick.rectTransform, Vector2.zero, Vector2.zero, new Vector2(x, 0f), new Vector2(CapHeight, CapHeight));
            return CapHeight;
        }

        private float BuildDpad(RectTransform item, HintCap cap, float x)
        {
            RectTransform pad = UiKit.NewRect("Dpad", item);
            Color arm = Theme.Fade(Theme.Text, 0.16f);
            UiLayout.Place(kit.NewRounded("Vertical", pad, arm, 3f).rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(DpadArm, CapHeight));
            UiLayout.Place(kit.NewRounded("Horizontal", pad, arm, 3f).rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(CapHeight, DpadArm));
            AddArrows(pad, cap.Directions, DpadArrowOffset);
            UiLayout.Place(pad, Vector2.zero, Vector2.zero, new Vector2(x, 0f), new Vector2(CapHeight, CapHeight));
            return CapHeight;
        }

        private void AddTriggerBar(RectTransform cap, float width)
        {
            Image bar = kit.NewRounded("Bar", cap, Theme.Fade(Theme.Accent, 0.8f), TriggerBarHeight / 2f);
            UiLayout.Place(bar.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -TriggerBarMargin), new Vector2(width, TriggerBarHeight));
        }

        /// <summary>Adds the centred text of a cap below <paramref name="topInset"/> and returns its width.</summary>
        private float AddText(RectTransform cap, string value, float topInset = 0f)
        {
            TextMeshProUGUI text = kit.NewText("Text", cap, Theme.Tiny, true, TextAlignmentOptions.Center, Theme.Text);
            text.text = value;
            UiLayout.Stretch(text.rectTransform);
            text.rectTransform.offsetMax = new Vector2(0f, -topInset);
            return kit.TextWidth(value, Theme.Tiny, true);
        }

        private void AddArrows(RectTransform cap, CapDirections directions, float offset)
        {
            foreach (CapDirections direction in Directions)
            {
                if (directions.HasFlag(direction))
                    AddArrow(cap, direction, DirectionOffset(direction) * offset, DirectionArrowSize);
            }
        }

        private void AddArrow(RectTransform cap, CapDirections direction, Vector2 position, float size)
        {
            Image arrow = UiKit.NewImage("Arrow", cap, kit.Sprites[UiIcon.Triangle], Theme.Text);
            UiLayout.Place(arrow.rectTransform, new Vector2(0.5f, 0.5f), position, new Vector2(size, size));
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, ArrowAngle(direction));
        }
    }
}
