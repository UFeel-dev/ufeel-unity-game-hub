using UnityEngine;

namespace GameHub.Common
{
    public static class CursorState
    {
        private static CursorLockMode scriptedLock = CursorLockMode.None;
        private static bool scriptedVisible = true;

        public static CursorLockMode Lock => AutomatedRun.IsOn ? scriptedLock : Cursor.lockState;

        public static bool Visible => AutomatedRun.IsOn ? scriptedVisible : Cursor.visible;

        public static void Set(CursorLockMode lockMode, bool visible)
        {
            if (AutomatedRun.IsOn)
            {
                scriptedLock = lockMode;
                scriptedVisible = visible;
                return;
            }

            Cursor.lockState = lockMode;
            Cursor.visible = visible;
        }
    }
}
