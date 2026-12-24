using GameHub.Platform;

namespace GameHub.Common
{
    public static class MenuKeys
    {
        private static long backFrame = -1;

        public static bool Fine() => HubServices.Keys.Held(MenuKey.Shift);

        public static bool Confirm() => HubServices.Keys.Down(MenuKey.Confirm);

        public static bool Back() => Consume(HubServices.Keys.Down(MenuKey.Back) || HandControl.Back || EyeControl.Back);

        public static bool GestureBack() => Consume(HandControl.Back || EyeControl.Back);

        public static bool Reset() => HubServices.Keys.Down(MenuKey.Reset);

        public static int TabStep()
        {
            if (HubServices.Keys.Down(MenuKey.PreviousTab))
                return -1;
            if (!HubServices.Keys.Down(MenuKey.Tab))
                return 0;

            return Fine() ? -1 : 1;
        }

        /// <summary>Gets whether the pause key went down. It shares the back key's once-per-frame use, since Esc is both.</summary>
        public static bool Pause() => Consume(HubServices.Keys.Down(MenuKey.Pause));

        /// <summary>Gets whether a fist or closed eyes were held long enough to pause. Call it every frame the game can pause.</summary>
        public static bool PauseGesture()
        {
            HandControl.Watch();
            EyeControl.Watch();
            return Consume(HandControl.PauseHeld || EyeControl.PauseHeld || HandControl.Back || EyeControl.Back);
        }

        public static bool Up(bool held) => Pressed(MenuKey.Up, KeyAction.MoveForward, held);

        public static bool Down(bool held) => Pressed(MenuKey.Down, KeyAction.MoveBack, held);

        public static bool Left(bool held) => Pressed(MenuKey.Left, KeyAction.MoveLeft, held);

        public static bool Right(bool held) => Pressed(MenuKey.Right, KeyAction.MoveRight, held);

        private static bool Consume(bool down)
        {
            long frame = HubServices.Clock.Frame;
            if (backFrame == frame || !down)
                return false;

            backFrame = frame;
            return true;
        }

        private static bool Pressed(MenuKey key, KeyAction action, bool held)
        {
            IHubKeys keys = HubServices.Keys;
            return held ? keys.Held(key) || keys.Held(action) : keys.Down(key) || keys.Down(action);
        }
    }
}
