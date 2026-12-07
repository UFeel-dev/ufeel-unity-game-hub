using System;

namespace GameHub.Survivor
{
    public sealed record SurvivorDebugButton(string Label, Func<string>? Run = null, Action? Resume = null, Func<bool>? IsEnabled = null);
}
