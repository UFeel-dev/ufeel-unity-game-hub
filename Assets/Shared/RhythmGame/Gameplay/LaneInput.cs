using System;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class LaneInput : ILaneInput
    {
        private readonly ILaneKeys source;
        private readonly LaneBindings bindings;
        private readonly int[] keys = new int[LaneMask.LaneCount * LaneBindings.SlotCount];
        private readonly bool[] held = new bool[LaneMask.LaneCount];
        private readonly bool[] pressed = new bool[LaneMask.LaneCount];
        private readonly bool[] released = new bool[LaneMask.LaneCount];

        public LaneInput(ILaneKeys source, LaneBindings bindings)
        {
            this.source = source;
            this.bindings = bindings;
            Reload();
        }

        public bool AnyPressed => Array.IndexOf(pressed, true) >= 0;

        public bool IsHeld(int lane) => held[lane];

        public bool WasPressed(int lane) => pressed[lane];

        public bool WasReleased(int lane) => released[lane];

        public void Reload()
        {
            for (int i = 0; i < keys.Length; i++)
                keys[i] = bindings.Get(i % LaneMask.LaneCount, i / LaneMask.LaneCount);
        }

        public void Tick()
        {
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
            {
                bool wasHeld = held[lane];
                PadButton button = PadBindings.Lane(lane, HubServices.Keys.PadStyle);
                bool down = source.Down(button);
                bool isHeld = source.Held(button);
                for (int i = lane; i < keys.Length; i += LaneMask.LaneCount)
                {
                    if (keys[i] == 0)
                        continue;

                    down |= source.Down(keys[i]);
                    isHeld |= source.Held(keys[i]);
                }

                pressed[lane] = down && !wasHeld;
                released[lane] = (wasHeld || pressed[lane]) && !isHeld;
                held[lane] = isHeld;
            }
        }
    }
}
