using System;
using System.Collections.Generic;

namespace GameHub.Common
{
    public static class GamePause
    {
        private static readonly List<Action> FocusLostHandlers = new();

        public static void UseCustomPause(Action onFocusLost)
        {
            FocusLostHandlers.Add(onFocusLost);
        }

        public static void ReleaseCustomPause(Action onFocusLost)
        {
            FocusLostHandlers.Remove(onFocusLost);
        }

        public static bool HandleFocusLost()
        {
            if (AutomatedRun.IsOn)
                return true;

            if (FocusLostHandlers.Count == 0)
                return false;

            FocusLostHandlers[FocusLostHandlers.Count - 1]();
            return true;
        }
    }
}
