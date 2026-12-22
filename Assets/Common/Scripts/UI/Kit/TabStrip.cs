using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class TabStrip : ITabStrip
    {
        private const float TextInset = 22f;
        private const float Gap = 36f;
        private const float UnderlineHeight = 3f;
        private const float AnimationSpeed = 18f;

        private readonly List<TextMeshProUGUI> labels = new();
        private readonly List<Image> underlines = new();
        private readonly List<float> selection = new();
        private readonly PointerPick pick = new(30f);
        private readonly float height;

        private bool isLaidOut;

        public TabStrip(UiKit kit, RectTransform parent, float height, IReadOnlyList<string> names)
        {
            RectTransform line = kit.NewSolid("Line", parent, Theme.Line).rectTransform;
            line.anchorMin = Vector2.zero;
            line.anchorMax = new Vector2(1f, 0f);
            line.offsetMin = Vector2.zero;
            line.offsetMax = new Vector2(0f, 1f);

            this.height = height;
            foreach (string name in names)
            {
                TextMeshProUGUI label = kit.NewText(name, parent, Theme.Body, true, TextAlignmentOptions.Center, Theme.TextDim);
                label.text = name;
                labels.Add(label);
                underlines.Add(kit.NewSolid("Underline", parent, Theme.Accent));
                selection.Add(0f);
            }

            Animate(1f);
        }

        public int Selected { get; private set; }

        public bool PlaysSounds { get; set; } = true;

        public void Layout()
        {
            if (isLaidOut || !labels[0].isActiveAndEnabled)
                return;

            isLaidOut = true;
            float x = TextInset;
            for (int i = 0; i < labels.Count; i++)
            {
                float width = labels[i].GetPreferredValues(labels[i].text).x;
                UiLayout.Place(labels[i].rectTransform, Vector2.zero, Vector2.zero, new Vector2(x, UnderlineHeight), new Vector2(width, height - UnderlineHeight));
                UiLayout.Place(underlines[i].rectTransform, Vector2.zero, Vector2.zero, new Vector2(x, 0f), new Vector2(width, UnderlineHeight));
                x += width + Gap;
            }
        }

        public void Select(int index)
        {
            Selected = Mathf.Clamp(index, 0, labels.Count - 1);
            Animate(1f);
        }

        void ITabStrip.SelectTab(int index) => Select(index);

        bool ITabStrip.HandleInput(IPointer mouse) => HandleInput((PointerInput)mouse);

        public bool HandleInput(PointerInput mouse)
        {
            int next = Selected;
            bool previous = PadInput.Down(PadBindings.PreviousTab) || (LayoutInput.GetKeyDown(KeyCode.Tab) && MenuKeys.Fine());
            if (previous || LayoutInput.GetKeyDown(KeyCode.Tab) || PadInput.Down(PadBindings.NextTab))
                next = (Selected + (previous ? labels.Count - 1 : 1)) % labels.Count;
            else if (mouse.Pressed)
                next = Pick(mouse);

            if (next == Selected)
                return false;

            Selected = next;
            if (PlaysSounds)
                GameSounds.Play(SoundCue.MenuMove);
            return true;
        }

        public void Tick(float deltaTime)
        {
            Animate(1f - Mathf.Exp(-AnimationSpeed * deltaTime));
        }

        private int Pick(PointerInput mouse)
        {
            pick.Clear();
            for (int i = 0; i < labels.Count; i++)
                pick.Offer(i, mouse.DistanceTo(labels[i].rectTransform));
            return pick.Index < 0 ? Selected : pick.Index;
        }

        private void Animate(float blend)
        {
            for (int i = 0; i < labels.Count; i++)
            {
                selection[i] = Mathf.Lerp(selection[i], i == Selected ? 1f : 0f, blend);
                labels[i].color = Color.Lerp(Theme.TextFaint, Theme.Text, selection[i]);
                underlines[i].color = Theme.Fade(Theme.Accent, selection[i]);
            }
        }
    }
}
