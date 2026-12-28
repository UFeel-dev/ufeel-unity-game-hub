using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    /// <summary>
    /// A key shown in a key bar, drawn for the device used last: a menu key, a bound action, the rhythm lanes,
    /// or a fixed text such as 0-9 that shows on both devices.
    /// </summary>
    public readonly struct HintKey
    {
        private readonly string text;
        private readonly PadButton? button;
        private readonly PadButton? secondButton;
        private readonly KeyAction? action;
        private readonly bool lanes;

        private HintKey(string text, PadButton? button = null, PadButton? secondButton = null, KeyAction? action = null, bool lanes = false)
        {
            this.text = text;
            this.button = button;
            this.secondButton = secondButton;
            this.action = action;
            this.lanes = lanes;
        }

        public static HintKey Confirm => new("Enter", PadBindings.Confirm);

        public static HintKey Back => new("Esc", PadBindings.Back);

        public static HintKey Pause => new("Esc", PadBindings.Pause);

        public static HintKey Fine => new("Shift", PadBindings.Fine);

        public static HintKey Tabs => new("Tab", PadBindings.PreviousTab, PadBindings.NextTab);

        public static HintKey NextTab => new("Tab", PadBindings.NextTab);

        public static HintKey Reset => new("R", PadBindings.Reset);

        public static HintKey Lanes => new("Lane keys", lanes: true);

        /// <summary>Gets the direction of an arrow key, which a gamepad shows on its stick.</summary>
        public CapDirections Direction => action == null && button == null && !lanes ? HintCap.DirectionOf(text) : CapDirections.None;

        public static implicit operator HintKey(string text) => FromString(text);

        /// <summary>Gets a fixed text that shows on both devices.</summary>
        public static HintKey FromString(string text) => new(text);

        public static HintKey Of(KeyAction action) => new(string.Empty, action: action);

        public static HintKey Of(string key, PadButton button) => new(key, button);

        /// <summary>Adds one cap per key: two for the tab buttons and three for the lanes on a gamepad.</summary>
        public void AddCaps(IHubKeys keys, List<HintCap> caps)
        {
            PadStyle style = keys.PadStyle;
            if (action is KeyAction boundAction)
            {
                caps.Add(keys.UsesGamepad && PadBindings.Of(boundAction) is PadButton bound
                    ? HintCap.OfButton(bound, style)
                    : HintCap.OfKey(keys.KeyLabel(boundAction)));
                return;
            }

            if (!keys.UsesGamepad || (button == null && !lanes))
            {
                caps.Add(HintCap.OfKey(text));
                return;
            }

            if (lanes)
            {
                caps.Add(new HintCap(CapShape.Dpad, string.Empty, CapDirections.Left | CapDirections.Right));
                caps.Add(HintCap.OfButton(PadBindings.Lane(2, style), style));
                caps.Add(HintCap.OfButton(PadBindings.Lane(3, style), style));
                return;
            }

            caps.Add(HintCap.OfButton(button!.Value, style));
            if (secondButton is PadButton second)
                caps.Add(HintCap.OfButton(second, style));
        }
    }
}
