using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace GameHub.Survivor
{
    public sealed class SurvivorLaunch
    {
        public SurvivorLaunch(IReadOnlyList<string> arguments, bool isDebugBuild, bool fromHub)
        {
            Arguments = arguments;
            IsDebugBuild = isDebugBuild;
            FromHub = fromHub;
        }

        public IReadOnlyList<string> Arguments { get; }

        public bool IsDebugBuild { get; }

        public bool FromHub { get; }

        public Func<string> EngineStats { get; init; } = () => string.Empty;

        public Func<double> Milliseconds { get; init; } = () => Stopwatch.GetTimestamp() * 1000.0 / Stopwatch.Frequency;

        public bool Has(string flag) => Arguments.Contains(flag);

        public string? Value(string prefix)
        {
            foreach (string argument in Arguments)
            {
                if (argument.StartsWith(prefix, StringComparison.Ordinal))
                    return argument.Substring(prefix.Length);
            }

            return null;
        }

        public float? Seconds(string flag, float fallback)
        {
            if (Has(flag))
                return fallback;

            string? value = Value(flag + "=");
            return value != null && float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float seconds) && seconds > 0f
                ? seconds
                : null;
        }
    }
}
