using UFeel;
using UnityEngine;

namespace GameHub.Common
{
    public static class UFeelVersion
    {
        public const string Required = "2.3.0";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Require() => UFeelAPI.RequireVersion(Required);
    }
}
