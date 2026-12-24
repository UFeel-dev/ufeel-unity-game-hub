using System.Collections.Generic;
using GameHub.Platform;

namespace GameHub.Common
{
    public static class CameraCapture
    {
        private static readonly HashSet<object> Owners = new();

        public static void Set(object owner, bool wanted)
        {
            if (wanted)
                Owners.Add(owner);
            else
                Owners.Remove(owner);

            HubServices.UFeel.IsCapturingCamera = Owners.Count > 0;
        }

        public static void Reset() => Owners.Clear();
    }
}
