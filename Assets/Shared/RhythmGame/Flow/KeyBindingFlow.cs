using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class KeyBindingFlow
    {
        private const int BackAction = 1;
        private const int ClearAction = 2;
        private const int ResetAction = 3;
        private const int CancelAction = 4;

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Left, KeyHint.Right, KeyHint.Up, KeyHint.Down),
            new("Change", 0, HintKey.Confirm),
            new("Clear", ClearAction, HintKey.Of("Backspace", PadBindings.Clear)),
            new("Defaults", ResetAction, HintKey.Of("R", PadBindings.Reset)),
            new("Back", BackAction, HintKey.Back),
        };

        private static readonly KeyHint[] ListeningHints =
        {
            new("Cancel", CancelAction, HintKey.Back),
        };

        private readonly SessionContext context;

        private RhythmKeys? view;
        private int selected;
        private bool listening;
        private bool skipFrame;

        public KeyBindingFlow(SessionContext context)
        {
            this.context = context;
        }

        private RhythmKeys View => view!;

        public void Enter()
        {
            listening = false;
            view = new RhythmKeys(context.Stage.Layers);
            RefreshLabels();
            SetListening(false);
            context.Host.ShowCursor(true);
        }

        public void Leave()
        {
            view?.Close();
            view = null;
        }

        public Navigation Tick(float deltaTime)
        {
            View.Tick(deltaTime);
            return listening ? Listen() : Browse();
        }

        private static int Lane(int index)
        {
            return index % LaneMask.LaneCount;
        }

        private static int Slot(int index)
        {
            return index / LaneMask.LaneCount;
        }

        private Navigation Browse()
        {
            switch (context.ClickedHint())
            {
                case BackAction:
                    context.Sounds.Back();
                    return Navigation.Back;
                case ClearAction:
                    Clear();
                    return Navigation.None;
                case ResetAction:
                    ResetDefaults();
                    return Navigation.None;
            }

            int? pressed = View.PressedSlot();
            if (pressed.HasValue)
            {
                selected = pressed.Value;
                SetListening(true);
                return Navigation.None;
            }

            if (MenuKeys.Back())
            {
                context.Sounds.Back();
                return Navigation.Back;
            }

            if (MenuKeys.Confirm())
                SetListening(true);
            else if (HubServices.Keys.Down(MenuKey.Clear))
                Clear();
            else if (MenuKeys.Reset())
                ResetDefaults();
            else
                Move();
            return Navigation.None;
        }

        private Navigation Listen()
        {
            if (skipFrame)
            {
                skipFrame = false;
                return Navigation.None;
            }

            if (context.ClickedHint() == CancelAction || MenuKeys.Back())
            {
                SetListening(false);
                return Navigation.None;
            }

            int key = context.Host.LaneKeys.PressedKey;
            if (key == 0)
                return Navigation.None;

            context.Bindings.Set(Lane(selected), Slot(selected), key);
            context.Sounds.Confirm();
            RefreshLabels();
            SetListening(false);
            return Navigation.None;
        }

        private void Move()
        {
            int lane = Lane(selected);
            int slot = Slot(selected);
            IHubKeys keys = HubServices.Keys;
            if (keys.Down(MenuKey.Left))
                lane = (lane + LaneMask.LaneCount - 1) % LaneMask.LaneCount;
            else if (keys.Down(MenuKey.Right))
                lane = (lane + 1) % LaneMask.LaneCount;
            else if (keys.Down(MenuKey.Up) || keys.Down(MenuKey.Down))
                slot = (slot + 1) % LaneBindings.SlotCount;
            else
                return;

            selected = RhythmKeys.Index(lane, slot);
            context.Sounds.Move();
            View.SetSelection(selected, false);
        }

        private void Clear()
        {
            context.Bindings.Set(Lane(selected), Slot(selected), 0);
            context.Sounds.Back();
            RefreshLabels();
        }

        private void ResetDefaults()
        {
            LaneBindings.Reset();
            context.Sounds.Confirm();
            RefreshLabels();
        }

        private void SetListening(bool value)
        {
            listening = value;
            skipFrame = value;
            View.SetSelection(selected, value);
            context.KeyBar.SetHints(value ? ListeningHints : Hints);
            if (value)
                context.Sounds.Confirm();
        }

        private void RefreshLabels()
        {
            for (int i = 0; i < LaneMask.LaneCount * LaneBindings.SlotCount; i++)
            {
                string label = context.Bindings.Label(Lane(i), Slot(i));
                View.SetLabel(i, label.Length == 0 ? "-" : label);
            }
        }
    }
}
