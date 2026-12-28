using System;

namespace GameHub.Common
{
    public static class AutomatedRun
    {
        public const string Variable = "GAMEHUB_AUTOMATED";

        public static bool IsOn { get; set; } = Environment.GetEnvironmentVariable(Variable) == "1";
    }
}
