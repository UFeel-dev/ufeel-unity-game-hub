using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    public readonly struct KeyHint
    {
        public const string Up = "↑";
        public const string Down = "↓";
        public const string Left = "←";
        public const string Right = "→";

        public KeyHint(string label, int action, params HintKey[] keys)
        {
            Label = label;
            Action = action;
            Keys = keys;
        }

        public string Label { get; }

        public int Action { get; }

        public IReadOnlyList<HintKey> Keys { get; }

        /// <summary>Adds the caps of the keys for the device used last. A gamepad shows the arrow keys as one stick.</summary>
        public void AddCaps(IHubKeys keys, List<HintCap> caps)
        {
            int stickIndex = -1;
            CapDirections stick = CapDirections.None;
            foreach (HintKey key in Keys)
            {
                if (keys.UsesGamepad && key.Direction != CapDirections.None)
                {
                    if (stickIndex < 0)
                    {
                        stickIndex = caps.Count;
                        caps.Add(default);
                    }

                    stick |= key.Direction;
                    continue;
                }

                key.AddCaps(keys, caps);
            }

            if (stickIndex >= 0)
                caps[stickIndex] = new HintCap(CapShape.Stick, string.Empty, stick);
        }
    }
}
